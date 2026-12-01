using System.Security.Cryptography;

namespace ManilaTMO.WinForms.Infrastructure;

public sealed class Pbkdf2PasswordVerifier
{
    // P1-B PasswordHash.cs is the provisioning format authority. No rehash/write path.
    private const int Iterations = 600_000;
    private const string Prefix = "PBKDF2-SHA256$v1$600000$";

    public bool Verify(ReadOnlySpan<char> password, string? encodedHash)
    {
        if (password.Length > 128 || encodedHash is null || encodedHash.Length > 255
            || !encodedHash.StartsWith(Prefix, StringComparison.Ordinal)) return false;
        string[] parts = encodedHash.Split('$');
        if (parts.Length != 5) return false;
        byte[] salt = [], expected = [], actual = [];
        try
        {
            salt = Convert.FromBase64String(parts[3]);
            expected = Convert.FromBase64String(parts[4]);
            if (salt.Length != 16 || expected.Length != 32
                || Convert.ToBase64String(salt) != parts[3]
                || Convert.ToBase64String(expected) != parts[4]) return false;
            actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(expected, actual);
        }
        catch (FormatException) { return false; }
        finally
        {
            CryptographicOperations.ZeroMemory(salt);
            CryptographicOperations.ZeroMemory(expected);
            CryptographicOperations.ZeroMemory(actual);
        }
    }
}
