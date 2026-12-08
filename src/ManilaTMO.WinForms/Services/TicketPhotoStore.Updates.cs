using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

internal sealed partial class TicketPhotoStore
{
    private string UpdateFile(string id, string extension) => Path.Combine(_root, ".updates", ValidID(id) + extension);
    private FileStream UpdateLease(string id) => Open(UpdateFile(id, ".lock"), FileMode.OpenOrCreate,
        FileAccess.ReadWrite, FileShare.None, FileOptions.DeleteOnClose);
    public Task<PreparedTicketUpdatePhoto> PrepareUpdateAsync(TicketPhotoSelection photo, AuthenticatedSession actor,
        TicketEditSnapshot original, TicketUpdateRequest request, CancellationToken token) => Task.Run(() =>
    {
        token.ThrowIfCancellationRequested();
        foreach (string directory in new[] { _root, Path.Combine(_root, ".updates") })
        { CheckPath(directory); Directory.CreateDirectory(directory); CheckPath(directory); }
        string id = Guid.NewGuid().ToString("N"), relative = id + photo.Extension;
        FileStream? lease = null; bool staged = false, writing = false, marked = false;
        try
        {
            lease = UpdateLease(id);
            byte[] bytes = photo.CopyContent(); Decode(bytes, photo.DisplayName, photo.Extension, token);
            var retained = request.Charges.Where(c => c.RetainedRowID.HasValue).Select(c => c.RetainedRowID!.Value).Order().ToArray();
            var desired = (request with { PhotoRelativePath = relative }).Desired(original);
            var marker = new TicketUpdatePhotoMarker(1, "TicketUpdate", id, relative, _database(), original.Header.TicketID,
                original.Header.TicketNumber, actor.PersonnelID, actor.UserAccountID, original.StateHash(),
                desired.LogicalHash(retained.ToHashSet()), retained,
                original.Charges.Select(c => c.TicketViolationID).Except(retained).Order().ToArray(), bytes.Length,
                Convert.ToHexString(SHA256.HashData(bytes)));
            Hook?.Invoke(PhotoStoreStage.BeforeCopy);
            using (var target = Open(UpdateFile(id, ".tmp"), FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { staged = true; target.Write(bytes); target.Flush(true); }
            Hook?.Invoke(PhotoStoreStage.AfterCopy);
            using (var check = Open(UpdateFile(id, ".tmp"), FileMode.Open, FileAccess.Read, FileShare.Read))
                if (Convert.ToHexString(SHA256.HashData(check)) != marker.ContentHash) throw new IOException();
            token.ThrowIfCancellationRequested(); Hook?.Invoke(PhotoStoreStage.BeforeMarker);
            byte[] json = JsonSerializer.SerializeToUtf8Bytes(marker);
            if (json.Length > 65536) throw new InvalidDataException();
            using (var target = Open(UpdateFile(id, ".writing"), FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { writing = true; target.Write(json); target.Flush(true); }
            CheckPath(UpdateFile(id, ".writing")); CheckPath(UpdateFile(id, ".json"));
            File.Move(UpdateFile(id, ".writing"), UpdateFile(id, ".json"), overwrite: false);
            marked = true; writing = false;
            return new PreparedTicketUpdatePhoto(marker, lease);
        }
        catch
        {
            if (staged) TryDelete(UpdateFile(id, ".tmp"));
            if (writing) TryDelete(UpdateFile(id, ".writing"));
            if (marked) TryDelete(UpdateFile(id, ".json"));
            lease?.Dispose(); throw;
        }
    });
    private void ValidateUpdateMarker(TicketUpdatePhotoMarker m, TicketEditSnapshot current)
    {
        if (current.IsVerificationOnly || current.Header.IsDeleted || m.Version != 1 || m.Kind != "TicketUpdate"
            || m.Database != _database() || m.TicketID != current.Header.TicketID || m.TicketNumber != current.Header.TicketNumber
            || !TicketPhotoPath.IsValid(m.RelativePath) || m.Attempt != m.RelativePath[..32]
            || m.RelativePath != current.Header.PhotoRelativePath || m.Length is < 1 || m.Length > _options.MaximumBytes
            || m.RetainedRows is null || m.RemovedRows is null || !Regex.IsMatch(m.OriginalHash ?? "", "\\A[0-9A-F]{64}\\z")
            || !Regex.IsMatch(m.ContentHash ?? "", "\\A[0-9A-F]{64}\\z")
            || m.RemovedRows.Any(id => current.Charges.Any(c => c.TicketViolationID == id))
            || m.RetainedRows.Any(id => !current.Charges.Any(c => c.TicketViolationID == id))
            || m.DesiredHash != current.LogicalHash(m.RetainedRows.ToHashSet())) throw new InvalidDataException();
    }
    private TicketPhotoResult PromoteUpdate(TicketUpdatePhotoMarker m)
    {
        string final = Final(m.RelativePath), stage = UpdateFile(m.Attempt, ".tmp");
        CheckPath(final); CheckPath(stage);
        string source = File.Exists(final) ? final : stage;
        using (var stream = Open(source, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            byte[] bytes = ReadBounded(stream, _options.MaximumBytes, CancellationToken.None);
            if (bytes.Length != m.Length || Convert.ToHexString(SHA256.HashData(bytes)) != m.ContentHash) throw new InvalidDataException();
            Decode(bytes, "Updated ticket photo", Path.GetExtension(m.RelativePath), CancellationToken.None);
        }
        if (source == stage)
        {
            Hook?.Invoke(PhotoStoreStage.BeforePromote); CheckPath(stage); CheckPath(final);
            File.Move(stage, final, overwrite: false);
        }
        var result = Load(m.RelativePath, CancellationToken.None);
        TryDelete(UpdateFile(m.Attempt, ".json"));
        return result;
    }
    public Task<TicketPhotoResult> FinishUpdateAsync(PreparedTicketUpdatePhoto attempt, TicketEditSnapshot saved) => Task.Run(() =>
    {
        try { ValidateUpdateMarker(attempt.Marker, saved); return PromoteUpdate(attempt.Marker); }
        catch (Exception e) { Log(e); return new TicketPhotoResult(TicketPhotoAvailability.Pending, "Changes saved; photo finalization pending. Use Check saved result / photo."); }
    });
    public Task<string?> CleanupUpdateAsync(PreparedTicketUpdatePhoto attempt) => Task.Run<string?>(() =>
    {
        try
        {
            Hook?.Invoke(PhotoStoreStage.BeforeCleanup);
            DeleteChecked(UpdateFile(attempt.Marker.Attempt, ".tmp"));
            DeleteChecked(UpdateFile(attempt.Marker.Attempt, ".json"));
            return null;
        }
        catch (Exception e) { Log(e); return "New temporary photo files were retained because cleanup could not finish."; }
    });
    public Task<TicketPhotoResult> RecoverUpdateAsync(AuthenticatedSession actor, TicketEditSnapshot current, CancellationToken token) => Task.Run(() =>
    {
        if (current.Header.PhotoRelativePath is not { } relative) return new TicketPhotoResult(TicketPhotoAvailability.None, "No photograph attached.");
        try
        {
            token.ThrowIfCancellationRequested();
            if (current.IsVerificationOnly || current.Header.IsDeleted || !TicketPhotoPath.IsValid(relative)) throw new InvalidDataException();
            string id = relative[..32], markerFile = UpdateFile(id, ".json"); CheckPath(markerFile);
            if (!File.Exists(markerFile)) return Load(relative, token);
            using var lease = UpdateLease(id);
            TicketUpdatePhotoMarker marker;
            using (var stream = Open(markerFile, FileMode.Open, FileAccess.Read, FileShare.Read))
                marker = JsonSerializer.Deserialize<TicketUpdatePhotoMarker>(ReadBounded(stream, 65536, token)) ?? throw new InvalidDataException();
            if (marker.Account != actor.UserAccountID || marker.Personnel != actor.PersonnelID) throw new InvalidDataException();
            ValidateUpdateMarker(marker, current); token.ThrowIfCancellationRequested(); return PromoteUpdate(marker);
        }
        catch (Exception e) { Log(e); return new TicketPhotoResult(TicketPhotoAvailability.Unavailable,
            "The ticket remains valid. Its photo could not be finalized or read; all retained files and the stored association are unchanged."); }
    });
}
