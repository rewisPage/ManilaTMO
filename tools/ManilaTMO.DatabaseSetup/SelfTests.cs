using System.Data;
using System.Security.Cryptography;

namespace ManilaTMO.DatabaseSetup;

internal static class SelfTests
{
    internal static void Run(string root)
    {
        int passed = 0;
        void Check(bool result, string label)
        {
            if (!result) throw new InvalidOperationException("Self-test failed: " + label);
            Console.WriteLine("PASS: " + label); passed++;
        }
        void Reject(Action action, string label)
        {
            try { action(); }
            catch (InvalidOperationException) { Check(true, label); return; }
            throw new InvalidOperationException("Self-test accepted invalid input: " + label);
        }
        char[] secret = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).ToCharArray();
        try
        {
            string first = PasswordHash.Create(secret), second = PasswordHash.Create(secret);
            Check(first.Length <= 255 && PasswordHash.HasSupportedFormat(first), "hash fits schema and versioned format");
            Check(first != second, "independent random salts");
            Check(PasswordHash.Verify(secret, first), "correct passphrase verifies");
            secret[0] = secret[0] == 'A' ? 'B' : 'A';
            Check(!PasswordHash.Verify(secret, first), "wrong passphrase rejected");
            Check(!PasswordHash.Verify(secret, first.Replace("600000", "1", StringComparison.Ordinal)), "tampered work factor rejected");
            Check(!PasswordHash.Verify(secret, "plaintext") && !PasswordHash.Verify(secret, "PBKDF2-SHA256$v1$600000$bad$bad"), "malformed hash rejected");
            Reject(() => PasswordHash.Create(new char[14]), "short passphrase rejected");
            Reject(() => PasswordHash.Create(new char[129]), "oversize passphrase rejected");
        }
        finally { Array.Clear(secret); }
        Reject(() => Program.CheckArguments(["import-psgc", "ManilaTMO"]), "missing execution gate rejected");
        Reject(() => Program.CheckArguments(["provision", "ManilaTMO", "--password=unsafe"]), "password command arguments rejected");
        Reject(() => Program.CheckArguments(["import-psgc", "master", "--execute"]), "system database rejected");
        Reject(() => Program.CheckArguments(["import-psgc", "Other", "--execute"]), "unknown database rejected");
        Program.CheckArguments(["import-psgc", "ManilaTMO_P1A_Verification", "--execute"]);
        Check(true, "explicit scratch target recognized without connecting");
        using DataTable data = Geography.Load(root);
        Check(data.Rows.Count == 42010, "pinned full official CSV and provenance validated");
        Check(data.Select("CityMunicipalityCode = '1380600000'").Length == 897, "Manila districts resolve to city");
        Check(data.Select("RegionCode = '0100000000'").Length == 3267, "leading-zero codes retained");
        Check(data.Select("CityMunicipalityCode = '0990101000'").All(r => r.IsNull("ProvinceCode")), "Isabela grouping is not a province");
        string[] row = data.Rows[0].ItemArray.Select(x => x as string ?? "").ToArray();
        row[6] = "123";
        Reject(() => Geography.ValidateRow(row), "short code rejected");
        row = data.Rows[0].ItemArray.Select(x => x as string ?? "").ToArray();
        row[3] = "";
        Reject(() => Geography.ValidateRow(row), "unpaired province rejected");
        data.Rows[1]["BarangayCode"] = data.Rows[0]["BarangayCode"];
        Reject(() => Geography.ValidateSet(data), "duplicate barangay rejected");
        Console.WriteLine($"PASS: {passed}/{passed} offline checks. No database connection or write performed.");
    }
}
