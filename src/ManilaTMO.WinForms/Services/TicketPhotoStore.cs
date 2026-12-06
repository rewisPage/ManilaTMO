using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Win32.SafeHandles;
using ManilaTMO.WinForms.Configuration;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

internal enum PhotoStoreStage { BeforeCopy, AfterCopy, BeforeMarker, BeforePromote, BeforeCleanup }
internal sealed partial class TicketPhotoStore : ITicketPhotoStore, ITicketPhotoReader, ITicketUpdatePhotoStore
{
    private readonly TicketPhotoOptions _options;
    private readonly string _root;
    private readonly Func<string> _database;
    private readonly IExceptionLogger _logger;
    internal Action<PhotoStoreStage>? Hook { get; init; }
    internal TicketPhotoStore(TicketPhotoOptions options, Func<string> database, IExceptionLogger logger)
    {
        if (options.MaximumBytes is < 1 or > 5 * 1024 * 1024 || options.MaximumPixels is < 1 or > 25_000_000
            || options.MaximumDimension is < 1 or > 10_000) throw new ArgumentOutOfRangeException(nameof(options));
        _options = options; _root = Path.GetFullPath(options.Root).TrimEnd(Path.DirectorySeparatorChar);
        _database = database; _logger = logger;
    }
    internal static bool IsRelativePhotoPath(string? path) => TicketPhotoPath.IsValid(path);
    // Viewing finalized attachments never acquires a lease or promotes/cleans recovery files.
    public Task<TicketPhotoResult> LoadStoredAsync(string? relativePath, CancellationToken token) => Task.Run(() =>
    {
        token.ThrowIfCancellationRequested();
        if (relativePath is null) return new TicketPhotoResult(TicketPhotoAvailability.None, "No photograph attached.");
        try { return Load(relativePath, token); }
        catch (OperationCanceledException) { throw; }
        catch (Exception e)
        {
            Log(e);
            return new TicketPhotoResult(TicketPhotoAvailability.Unavailable,
                "The ticket is valid, but its optional photograph is missing, inaccessible or invalid. Stored files are unchanged.");
        }
    }, token);
    internal static string RequestHash(TicketCreateRequest request) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new
    {
        request.TicketNumber, request.DriverID, request.VehicleID, request.TrafficEnforcerID, request.ViolationDateTime,
        request.GeographicLocationID, request.StreetLandmark, request.PlateConfiscated, request.Towed, request.Impounded,
        request.Remarks, Charges = request.Charges.OrderBy(x => x.ViolationID).ToArray()
    })));

    public Task<TicketPhotoCaptureResult> CaptureAsync(string path, CancellationToken token) => Task.Run<TicketPhotoCaptureResult>(() =>
    {
        try
        {
            token.ThrowIfCancellationRequested();
            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (extension == ".jpeg") extension = ".jpg";
            if (extension is not ".jpg" and not ".png") return new(false, "Choose a JPEG or PNG photograph.");
            using var source = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            byte[] content = ReadBounded(source, _options.MaximumBytes, token);
            var photo = Decode(content, Path.GetFileName(path), extension, token);
            return new(true, "Photo selected. It will be copied when the ticket is saved.", photo);
        }
        catch (OperationCanceledException) { return new(false, "Photo selection cancelled."); }
        catch (Exception e) { Log(e); return new(false, "Photo could not be read. Use a valid JPEG/PNG up to 5 MiB, 25 million pixels and 10,000 pixels per dimension."); }
    });

    private TicketPhotoSelection Decode(byte[] content, string name, string extension, CancellationToken token)
    {
        if (content.Length < 12 || content.Length > _options.MaximumBytes) throw new InvalidDataException();
        bool png = content.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        bool jpeg = content[0] == 255 && content[1] == 216 && content[2] == 255;
        if ((extension == ".png" && !png) || (extension == ".jpg" && !jpeg)) throw new InvalidDataException();
        if (png && !content.AsSpan(content.Length - 12).SequenceEqual(new byte[] { 0, 0, 0, 0, 73, 69, 78, 68, 174, 66, 96, 130 })) throw new InvalidDataException();
        if (jpeg && (content[^2] != 255 || content[^1] != 217)) throw new InvalidDataException();
        using var stream = new MemoryStream(content, false);
        using var decoded = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
        if (decoded.RawFormat.Guid != (png ? ImageFormat.Png.Guid : ImageFormat.Jpeg.Guid)
            || decoded.Width < 1 || decoded.Height < 1 || decoded.Width > _options.MaximumDimension || decoded.Height > _options.MaximumDimension
            || (long)decoded.Width * decoded.Height > _options.MaximumPixels) throw new InvalidDataException();
        // Force a complete pixel decode, then release all GDI/source resources.
        using var pixels = new Bitmap(decoded.Width, decoded.Height, PixelFormat.Format32bppArgb);
        using (var graphics = Graphics.FromImage(pixels)) graphics.DrawImageUnscaled(decoded, 0, 0);
        token.ThrowIfCancellationRequested();
        return new(content, name, extension, decoded.Width, decoded.Height);
    }
    private static byte[] ReadBounded(Stream stream, int maximum, CancellationToken token)
    {
        if (stream.CanSeek && (stream.Length <= 0 || stream.Length > maximum)) throw new InvalidDataException();
        using var result = new MemoryStream(); byte[] buffer = new byte[64 * 1024];
        int count;
        while ((count = stream.Read(buffer, 0, Math.Min(buffer.Length, maximum + 1 - (int)result.Length))) != 0)
        {
            token.ThrowIfCancellationRequested(); result.Write(buffer, 0, count);
            if (result.Length > maximum) throw new InvalidDataException();
        }
        return result.ToArray();
    }

    public Task<PreparedTicketPhoto> PrepareAsync(TicketPhotoSelection photo, AuthenticatedSession actor, TicketCreateRequest request, CancellationToken token)
        => Task.Run(() =>
    {
        token.ThrowIfCancellationRequested();
        EnsureDirectories();
        string id = Guid.NewGuid().ToString("N"), relative = id + photo.Extension;
        FileStream? lease = null; bool staged = false, marked = false, writing = false;
        try
        {
            lease = Lease(id);
            byte[] content = photo.CopyContent();
            Decode(content, photo.DisplayName, photo.Extension, token);
            var marker = new PhotoMarker(1, id, relative, _database(), actor.PersonnelID, actor.UserAccountID,
                request.TicketNumber, RequestHash(request), content.Length, Convert.ToHexString(SHA256.HashData(content)));
            Hook?.Invoke(PhotoStoreStage.BeforeCopy);
            using (var target = Open(Stage(id), FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                staged = true;
                for (int offset = 0; offset < content.Length; offset += 64 * 1024)
                { token.ThrowIfCancellationRequested(); target.Write(content, offset, Math.Min(64 * 1024, content.Length - offset)); }
                target.Flush(true);
            }
            Hook?.Invoke(PhotoStoreStage.AfterCopy);
            using (var check = Open(Stage(id), FileMode.Open, FileAccess.Read, FileShare.Read))
                if (!SHA256.HashData(content).SequenceEqual(SHA256.HashData(check))) throw new IOException();
            token.ThrowIfCancellationRequested(); Hook?.Invoke(PhotoStoreStage.BeforeMarker);
            // Publish a complete marker atomically on the same filesystem before SQL dispatch.
            using (var target = Open(Marker(id) + ".writing", FileMode.CreateNew, FileAccess.Write, FileShare.None))
            { writing = true; JsonSerializer.Serialize(target, marker); target.Flush(true); }
            CheckPath(Marker(id)); CheckPath(Marker(id) + ".writing");
            File.Move(Marker(id) + ".writing", Marker(id), overwrite: false);
            writing = false; marked = true;
            return new PreparedTicketPhoto(id, relative, lease, marker);
        }
        catch
        {
            if (staged) TryDelete(Stage(id));
            if (marked) TryDelete(Marker(id));
            if (writing) TryDelete(Marker(id) + ".writing");
            lease?.Dispose(); throw;
        }
    });

    public Task<TicketPhotoResult> FinishAsync(PreparedTicketPhoto attempt, TicketSaveReceipt receipt) => Task.Run<TicketPhotoResult>(() =>
    {
        try
        {
            if (receipt.PhotoRelativePath != attempt.RelativePath || receipt.TicketNumber != attempt.Marker.TicketNumber
                || receipt.EncodedByPersonnelID != attempt.Marker.Personnel) throw new InvalidDataException();
            return Promote(attempt.Marker);
        }
        catch (Exception e) { Log(e); return new(TicketPhotoAvailability.Pending, "Ticket saved. Photo finalization is pending; use Check photo to retry. Do not save this ticket again."); }
    });

    public Task<string?> CleanupAsync(PreparedTicketPhoto attempt) => Task.Run<string?>(() =>
    {
        try
        {
            Hook?.Invoke(PhotoStoreStage.BeforeCleanup);
            // Only a live, exclusively leased attempt with a known noncommit reaches this method.
            DeleteChecked(Stage(attempt.ID)); DeleteChecked(Marker(attempt.ID)); return null;
        }
        catch (Exception e) { Log(e); return "The ticket was not saved, but its temporary photo could not be removed. It has been retained for review."; }
    });

    public Task<TicketPhotoResult> RecoverAsync(AuthenticatedSession actor, TicketCreateRequest request, TicketSaveReceipt receipt, CancellationToken token)
        => Task.Run(() =>
    {
        if (receipt.PhotoRelativePath is null) return new TicketPhotoResult(TicketPhotoAvailability.None, "No photograph attached.");
        try
        {
            token.ThrowIfCancellationRequested();
            if (!IsRelativePhotoPath(receipt.PhotoRelativePath) || receipt.EncodedByPersonnelID != actor.PersonnelID) throw new InvalidDataException();
            string id = receipt.PhotoRelativePath[..32];
            // No directory creation for read-only loading of a stored file.
            CheckPath(_root);
            if (File.Exists(Marker(id)))
            {
                using var lease = Lease(id);
                PhotoMarker marker;
                using (var file = Open(Marker(id), FileMode.Open, FileAccess.Read, FileShare.Read))
                    marker = JsonSerializer.Deserialize<PhotoMarker>(ReadBounded(file, 4096, token)) ?? throw new InvalidDataException();
                if (marker.Version != 1 || marker.Attempt != id || marker.RelativePath != receipt.PhotoRelativePath
                    || marker.Database != _database() || marker.Personnel != actor.PersonnelID || marker.Account != actor.UserAccountID
                    || marker.TicketNumber != request.TicketNumber || marker.RequestHash != RequestHash(request)
                    || marker.Length is < 1 || marker.Length > _options.MaximumBytes || !Regex.IsMatch(marker.ContentHash, "\\A[0-9A-F]{64}\\z")) throw new InvalidDataException();
                token.ThrowIfCancellationRequested(); return Promote(marker);
            }
            return Load(receipt.PhotoRelativePath, token);
        }
        catch (Exception e) { Log(e); return new TicketPhotoResult(TicketPhotoAvailability.Unavailable, "The ticket is valid, but its optional photo is unavailable. Retained files and the SQL reference have not been removed."); }
    });

    private TicketPhotoResult Promote(PhotoMarker marker)
    {
        string final = Final(marker.RelativePath), stage = Stage(marker.Attempt);
        CheckPath(final); CheckPath(stage);
        if (File.Exists(final))
        {
            using var current = Open(final, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (current.Length != marker.Length || Convert.ToHexString(SHA256.HashData(current)) != marker.ContentHash) throw new IOException();
        }
        else
        {
            using (var source = Open(stage, FileMode.Open, FileAccess.Read, FileShare.Read))
                if (source.Length != marker.Length || Convert.ToHexString(SHA256.HashData(source)) != marker.ContentHash) throw new InvalidDataException();
            Hook?.Invoke(PhotoStoreStage.BeforePromote);
            CheckPath(stage); CheckPath(final); File.Move(stage, final, overwrite: false);
        }
        var result = Load(marker.RelativePath, CancellationToken.None);
        // Final content has been verified; failure to remove a marker must not erase it.
        TryDelete(Marker(marker.Attempt));
        return result;
    }
    private TicketPhotoResult Load(string relative, CancellationToken token)
    {
        using var file = Open(Final(relative), FileMode.Open, FileAccess.Read, FileShare.Read);
        var selection = Decode(ReadBounded(file, _options.MaximumBytes, token), "Stored ticket photo", Path.GetExtension(relative), token);
        return new(TicketPhotoAvailability.Available, "Stored photograph is available.", selection);
    }
    private string Final(string relative)
    {
        if (!IsRelativePhotoPath(relative)) throw new InvalidDataException();
        return Path.Combine(_root, relative);
    }
    private string Stage(string id) => Path.Combine(_root, ".staging", ValidID(id) + ".tmp");
    private string Marker(string id) => Path.Combine(_root, ".pending", ValidID(id) + ".json");
    private static string ValidID(string id) => Regex.IsMatch(id, "\\A[0-9a-f]{32}\\z") ? id : throw new InvalidDataException();
    private FileStream Lease(string id) => Open(Path.Combine(_root, ".pending", ValidID(id) + ".lock"), FileMode.OpenOrCreate,
        FileAccess.ReadWrite, FileShare.None, FileOptions.DeleteOnClose);
    private void EnsureDirectories()
    {
        foreach (string directory in new[] { _root, Path.Combine(_root, ".staging"), Path.Combine(_root, ".pending") })
        { CheckPath(directory); Directory.CreateDirectory(directory); CheckPath(directory); }
    }
    private void CheckPath(string path)
    {
        string full = Path.GetFullPath(path);
        if (!full.Equals(_root, StringComparison.OrdinalIgnoreCase) && !full.StartsWith(_root + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new IOException();
        // Check existing ancestors too: reject junction-based roots, not only the final filename.
        for (string? part = full; part is not null; part = Path.GetDirectoryName(part))
        {
            try { if ((File.GetAttributes(part) & FileAttributes.ReparsePoint) != 0) throw new IOException("Reparse storage path."); }
            catch (FileNotFoundException) { }
            catch (DirectoryNotFoundException) { }
        }
    }
    private FileStream Open(string path, FileMode mode, FileAccess access, FileShare share, FileOptions options = FileOptions.None)
    {
        CheckPath(path);
        var stream = new FileStream(path, mode, access, share, 64 * 1024, options);
        try
        {
            var resolved = new StringBuilder(32768);
            uint length = GetFinalPathNameByHandle(stream.SafeFileHandle, resolved, (uint)resolved.Capacity, 0);
            if (length == 0 || length >= resolved.Capacity) throw new IOException();
            string full = resolved.ToString(); if (full.StartsWith("\\\\?\\", StringComparison.Ordinal)) full = full[4..];
            if (!full.Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase)) throw new IOException();
            CheckPath(path); return stream;
        }
        catch { stream.Dispose(); throw; }
    }
    private void DeleteChecked(string path) { CheckPath(path); File.Delete(path); }
    private void TryDelete(string path) { try { DeleteChecked(path); } catch (Exception e) { Log(e); } }
    // I/O/decoder exception messages can contain source paths or image metadata.
    private void Log(Exception e) { try { _logger.TryLog(new IOException("Photo operation: " + e.GetType().Name), "Ticket photograph operation"); } catch { } }
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint GetFinalPathNameByHandle(SafeFileHandle file, StringBuilder path, uint length, uint flags);
}
