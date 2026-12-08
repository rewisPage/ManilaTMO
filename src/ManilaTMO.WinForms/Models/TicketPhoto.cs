namespace ManilaTMO.WinForms.Models;

// Shared persistence contract; repositories need no dependency on the photo service.
internal static class TicketPhotoPath
{
    internal static bool IsValid(string? path) => path is not null
        && System.Text.RegularExpressions.Regex.IsMatch(path, "\\A[0-9a-f]{32}\\.(jpg|png)\\z",
            System.Text.RegularExpressions.RegexOptions.CultureInvariant);
}

// Only validated captures can be constructed. Callers receive copies, never mutable stored bytes.
public sealed class TicketPhotoSelection
{
    private readonly byte[] _content;
    internal TicketPhotoSelection(byte[] content, string name, string extension, int width, int height)
        => (_content, DisplayName, Extension, Width, Height) = ((byte[])content.Clone(), name, extension, width, height);
    public string DisplayName { get; }
    public string Extension { get; }
    public int Width { get; }
    public int Height { get; }
    public int ByteLength => _content.Length;
    public byte[] CopyContent() => (byte[])_content.Clone();
}

public enum TicketPhotoAvailability { None, Available, Pending, Unavailable }
public sealed record TicketPhotoResult(TicketPhotoAvailability Availability, string Message, TicketPhotoSelection? Selection = null);
public sealed record TicketPhotoCaptureResult(bool Success, string Message, TicketPhotoSelection? Selection = null);
