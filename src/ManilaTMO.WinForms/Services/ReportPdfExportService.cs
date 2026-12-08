using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

public sealed class ReportPdfExportService : IReportPdfExportService
{
    private readonly SessionContext _session;
    private readonly AuthenticatedSession? _identity;
    private readonly IExceptionLogger _logger;
    private readonly AtomicPdfFilePublisher _files;
    private readonly Action<ReportSnapshot, DateTimeOffset, Stream, CancellationToken> _render;
    private readonly Func<DateTimeOffset> _clock;
    private readonly CancellationTokenSource _ended = new();
    private readonly object _gate = new();
    private bool _busy, _disposed;
    public bool IsCurrent { get { lock (_gate) return !_disposed && _identity is not null && ReferenceEquals(_session.Current, _identity); } }

    public ReportPdfExportService(SessionContext session, IExceptionLogger logger)
        : this(session, logger, new AtomicPdfFilePublisher(), ReportPdfDocument.Render) { }

    internal ReportPdfExportService(SessionContext session, IExceptionLogger logger, AtomicPdfFilePublisher files,
        Action<ReportSnapshot, DateTimeOffset, Stream, CancellationToken> render, Func<DateTimeOffset>? clock = null)
    {
        (_session, _identity, _logger, _files, _render, _clock) = (session, session.Current, logger, files, render, clock ?? (() => DateTimeOffset.UtcNow));
        session.SessionEnded += Ended;
    }
    private void Ended(object? sender, EventArgs e) { lock (_gate) if (!_disposed) _ended.Cancel(); }

    public Task<ReportPdfResult> ExportAsync(ReportSnapshot snapshot, ReportPdfDestination destination, CancellationToken token = default)
        => ExportCoreAsync(snapshot, destination, null, token);

    public Task<ReportPdfResult> ExportPreparedAsync(ReportPdfPreview preview, ReportPdfDestination destination, CancellationToken token = default)
        => ReferenceEquals(preview.Owner, this)
            ? ExportCoreAsync(preview.Snapshot, destination, preview, token)
            : Task.FromResult(new ReportPdfResult(ReportPdfStatus.Failed, "This preview belongs to another session. Open a new preview."));

    public async Task<ReportPdfPreviewResult> PreparePreviewAsync(ReportSnapshot snapshot, CancellationToken token = default)
    {
        CancellationTokenSource linked;
        lock (_gate)
        {
            if (!IsCurrent) return new(new(ReportPdfStatus.SessionEnded, "Your session ended. Sign in again."));
            if (_busy) return new(new(ReportPdfStatus.Busy, "A PDF operation is already running."));
            _busy = true;
            linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
        }
        try
        {
            return await Task.Run(() =>
            {
                try
                {
                    linked.Token.ThrowIfCancellationRequested();
                    var generated = _clock().ToOffset(TimeSpan.FromHours(8));
                    using var bytes = new MemoryStream();
                    _render(snapshot, generated, bytes, linked.Token);
                    linked.Token.ThrowIfCancellationRequested();
                    if (bytes.Length < 5 || !bytes.GetBuffer().AsSpan(0, 5).SequenceEqual("%PDF-"u8))
                        throw new InvalidDataException("Invalid PDF signature.");
                    var pages = ReportPdfDocument.PreviewPages(snapshot, generated, linked.Token);
                    linked.Token.ThrowIfCancellationRequested();
                    return new ReportPdfPreviewResult(new(ReportPdfStatus.Success, "Preview ready."),
                        new ReportPdfPreview(this, snapshot, bytes.ToArray(), pages));
                }
                catch (OperationCanceledException)
                {
                    return new ReportPdfPreviewResult(new(IsCurrent ? ReportPdfStatus.Cancelled : ReportPdfStatus.SessionEnded,
                        "PDF preview cancelled. No PDF was saved."));
                }
                catch (Exception error)
                {
                    Log(error, snapshot.ReportId);
                    return new ReportPdfPreviewResult(new(ReportPdfStatus.Failed, "The PDF preview could not be prepared. Try again. No PDF was saved."));
                }
            }).ConfigureAwait(false);
        }
        finally
        {
            linked.Dispose();
            lock (_gate) { _busy = false; if (_disposed) _ended.Dispose(); }
        }
    }

    private async Task<ReportPdfResult> ExportCoreAsync(ReportSnapshot snapshot, ReportPdfDestination destination, ReportPdfPreview? preview, CancellationToken token)
    {
        CancellationTokenSource linked;
        lock (_gate)
        {
            if (!IsCurrent) return new(ReportPdfStatus.SessionEnded, "Your session ended. Sign in again.");
            if (_busy) return new(ReportPdfStatus.Busy, "A PDF export is already running.");
            _busy = true;
            linked = CancellationTokenSource.CreateLinkedTokenSource(token, _ended.Token);
        }
        try
        {
            return await Task.Run(() => Generate(snapshot, destination, preview, linked.Token)).ConfigureAwait(false);
        }
        finally
        {
            linked.Dispose();
            lock (_gate) { _busy = false; if (_disposed) _ended.Dispose(); }
        }
    }

    private ReportPdfResult Generate(ReportSnapshot snapshot, ReportPdfDestination destination, ReportPdfPreview? preview, CancellationToken token)
    {
        string? temporary = null;
        ReportPdfResult result;
        try
        {
            token.ThrowIfCancellationRequested();
            if (AtomicPdfFilePublisher.Capture(destination.Path) != destination)
                throw new IOException("The destination changed.");
            using (var output = _files.CreateTemporary(destination.Path, out temporary))
            {
                if (preview is null) _render(snapshot, _clock().ToOffset(TimeSpan.FromHours(8)), output, token);
                else preview.CopyPdfTo(output, token);
                token.ThrowIfCancellationRequested();
                if (output.Length < 5) throw new InvalidDataException("The renderer did not produce a PDF.");
                output.Position = 0;
                Span<byte> signature = stackalloc byte[5]; output.ReadExactly(signature);
                if (!signature.SequenceEqual("%PDF-"u8)) throw new InvalidDataException("Invalid PDF signature.");
                output.Flush(flushToDisk: true);
            }
            token.ThrowIfCancellationRequested();
            if (_identity is null || !_session.TryAuthorizeReportExport(_identity, token)) throw new OperationCanceledException(token);
            // Admission is ordered against logout. An admitted atomic rename may complete after logout.
            _files.Publish(temporary, destination);
            temporary = null;
            result = new(ReportPdfStatus.Success, $"Saved {snapshot.TotalCount:N0} matching rows to {destination.Path}", destination.Path);
        }
        catch (OperationCanceledException)
        {
            result = IsCurrent ? new(ReportPdfStatus.Cancelled, "PDF export cancelled. No new PDF was published.")
                : new(ReportPdfStatus.SessionEnded, "Your session ended. The pending PDF was not published.");
        }
        catch (Exception error)
        {
            Log(error, snapshot.ReportId);
            string message = error switch
            {
                UnauthorizedAccessException => "Cannot write to this location. Choose a folder you can write to.",
                IOException => "Cannot save the PDF. The file may be locked, the destination may have changed, or the location is unavailable. Choose it again and retry.",
                ArgumentException or NotSupportedException => "Choose a valid .pdf file in a supported local folder.",
                _ => "The PDF could not be rendered. Check the report text/fonts or try again. No new PDF was published."
            };
            result = new(ReportPdfStatus.Failed, message);
        }
        if (temporary is not null)
        {
            try { _files.Cleanup(temporary); }
            catch (Exception cleanupError)
            {
                Log(cleanupError, snapshot.ReportId);
                result = result with { Message = result.Message + " Temporary-file cleanup failed: " + temporary };
            }
        }
        return result;
    }
    private void Log(Exception error, ReportId report)
    {
        // Renderer exception messages can contain whole report paragraphs. Preserve type/stack, never their data.
        try
        {
            var diagnostic = System.Runtime.ExceptionServices.ExceptionDispatchInfo.SetRemoteStackTrace(new Exception(), error.StackTrace ?? "PDF export");
            _logger.TryLog(diagnostic, $"Report PDF export / {report} / {error.GetType().Name} / 0x{error.HResult:X8}");
        }
        catch { }
    }
    public void Dispose()
    {
        lock (_gate)
        {
            if (_disposed) return;
            _disposed = true; _session.SessionEnded -= Ended; _ended.Cancel();
            if (!_busy) _ended.Dispose();
        }
    }
}
