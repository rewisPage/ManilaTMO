namespace ManilaTMO.WinForms.Models;

// Short-lived, memory-only output. Saving copies these PDF bytes rather than re-querying or re-rendering.
public sealed class ReportPdfPreview : IDisposable
{
    private readonly object _gate = new();
    private byte[] _pdf;
    private byte[][] _pages;
    private bool _disposed;
    internal object Owner { get; }
    public ReportSnapshot Snapshot { get; }
    public int PageCount { get; }

    internal ReportPdfPreview(object owner, ReportSnapshot snapshot, byte[] pdf, byte[][] pages)
    {
        (Owner, Snapshot, _pdf, _pages, PageCount) = (owner, snapshot, pdf, pages, pages.Length);
        if (pages.Length == 0) throw new InvalidDataException("The preview has no pages.");
    }

    public Stream OpenPage(int index)
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            return new MemoryStream(_pages[index], writable: false);
        }
    }

    internal void CopyPdfTo(Stream output, CancellationToken token)
    {
        lock (_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            token.ThrowIfCancellationRequested();
            output.Write(_pdf);
        }
    }

    public void Dispose()
    {
        lock (_gate) { _disposed = true; _pdf = []; _pages = []; }
    }
}

public sealed record ReportPdfPreviewResult(ReportPdfResult Result, ReportPdfPreview? Preview = null);
