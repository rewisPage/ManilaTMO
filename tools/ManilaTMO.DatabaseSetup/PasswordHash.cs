using System.Globalization;
using System.Security.Cryptography;

namespace ManilaTMO.DatabaseSetup;

// Setup-only format contract. No application authentication or session behavior here.
internal static class PasswordHash
{
    private const int Iterations = 600_000;
    private const string Prefix = "PBKDF2-SHA256$v1$600000$";

    internal static string Create(ReadOnlySpan<char> password)
    {
        if (password.Length is < 15 or > 128)
            throw new InvalidOperationException("Use a passphrase of 15 to 128 characters.");
        byte[] salt = RandomNumberGenerator.GetBytes(16);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        try { return Prefix + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash); }
        finally { CryptographicOperations.ZeroMemory(hash); }
    }

    internal static bool HasSupportedFormat(string encoded)
    {
        return TryParse(encoded, out _, out _);
    }

    private static bool TryParse(string encoded, out byte[] salt, out byte[] hash)
    {
        salt = []; hash = [];
        string[] parts = encoded.Split('$');
        if (parts.Length != 5 || !encoded.StartsWith(Prefix, StringComparison.Ordinal) ||
            !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations) || iterations != Iterations)
            return false;
        try
        {
            salt = Convert.FromBase64String(parts[3]);
            hash = Convert.FromBase64String(parts[4]);
            return salt.Length == 16 && hash.Length == 32 &&
                Convert.ToBase64String(salt) == parts[3] && Convert.ToBase64String(hash) == parts[4];
        }
        catch (FormatException) { return false; }
    }

    internal static bool Verify(ReadOnlySpan<char> password, string encoded)
    {
        if (password.Length > 128 || !TryParse(encoded, out byte[] salt, out byte[] expected)) return false;
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
        try { return CryptographicOperations.FixedTimeEquals(expected, actual); }
        finally { CryptographicOperations.ZeroMemory(actual); }
    }

    internal static char[] ReadConfirmed(string username)
    {
        if (Console.IsInputRedirected)
            throw new InvalidOperationException("Provisioning requires an interactive terminal; password arguments/files/pipes are not accepted.");
        char[] first = ReadSecret($"New passphrase for {username}: ");
        try
        {
            char[] confirmation = ReadSecret("Confirm passphrase: ");
            try
            {
                if (first.Length is < 15 or > 128 || !first.AsSpan().SequenceEqual(confirmation))
                    throw new InvalidOperationException("Passphrases differ or length is outside 15 to 128 characters. No accounts were changed.");
                return first.ToArray();
            }
            finally { Array.Clear(confirmation); }
        }
        finally { Array.Clear(first); }
    }

    private static char[] ReadSecret(string prompt)
    {
        Console.Write(prompt);
        char[] buffer = new char[128];
        int length = 0;
        try
        {
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Escape) throw new InvalidOperationException("Provisioning cancelled; no accounts changed.");
                if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return buffer[..length]; }
                if (key.Key == ConsoleKey.Backspace) { if (length > 0) buffer[--length] = '\0'; continue; }
                if (!char.IsControl(key.KeyChar))
                {
                    if (length == buffer.Length) throw new InvalidOperationException("Passphrase exceeds 128 characters; no accounts changed.");
                    buffer[length++] = key.KeyChar;
                }
            }
        }
        finally { Array.Clear(buffer); }
    }
}
