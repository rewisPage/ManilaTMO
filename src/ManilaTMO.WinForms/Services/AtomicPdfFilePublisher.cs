using System.Security.Cryptography;
using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Services;

internal class AtomicPdfFilePublisher
{
    internal static ReportPdfDestination Capture(string path)
    {
        path = System.IO.Path.GetFullPath(path);
        if (!string.Equals(System.IO.Path.GetExtension(path), ".pdf", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Choose a file with the .pdf extension.");
        if (!Directory.Exists(System.IO.Path.GetDirectoryName(path))) throw new DirectoryNotFoundException();
        if (Directory.Exists(path)) throw new IOException("The destination is a directory.");
        // File.Exists alone hides access errors; open existing files to establish their actual state.
        string? hash;
        try { hash = Hash(path); }
        catch (FileNotFoundException) { hash = null; }
        return new(path, hash);
    }

    private static string Hash(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        return Convert.ToHexString(SHA256.HashData(stream));
    }

    internal virtual FileStream CreateTemporary(string destination, out string path)
    {
        string candidate = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(destination)!, ".manilatmo-" + Guid.NewGuid().ToString("N") + ".partial");
        var stream = new FileStream(candidate, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);
        path = candidate; // Ownership transfers only after successful exclusive creation.
        return stream;
    }

    internal virtual void Publish(string temporary, ReportPdfDestination destination)
    {
        var current = Capture(destination.Path);
        if (current != destination)
            throw new IOException("The destination changed. Choose it again and confirm replacement.");
        if (destination.ExistingHash is null) File.Move(temporary, destination.Path, overwrite: false);
        else File.Replace(temporary, destination.Path, null); // No delete/copy fallback on unsupported filesystems.
    }

    internal virtual void Cleanup(string path) => File.Delete(path);
}
