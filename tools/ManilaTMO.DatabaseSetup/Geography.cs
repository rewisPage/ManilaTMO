using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic.FileIO;

namespace ManilaTMO.DatabaseSetup;

internal static partial class Geography
{
    internal const string Version = "PSA PSGC 2026-Q3 (2026-09-30)";
    internal const string CsvHash = "ab4c7fba62d365f7ccaf6bfde17223d929a95532ab0d94d7e5f587a5dab06877";
    internal static readonly string[] Columns = ["RegionCode", "RegionName", "ProvinceCode", "ProvinceName",
        "CityMunicipalityCode", "CityMunicipalityName", "BarangayCode", "BarangayName", "SourceVersion"];
    private static readonly int[] Lengths = [10, 100, 10, 100, 10, 120, 10, 150, 40];

    internal static DataTable Load(string root)
    {
        string folder = Path.Combine(root, "database", "p1-b", "reference");
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "manifest.json")));
        JsonElement m = manifest.RootElement;
        byte[] bytes = File.ReadAllBytes(Path.Combine(folder, "psgc-2026-q3.csv"));
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != CsvHash ||
            m.GetProperty("csvSha256").GetString() != CsvHash || m.GetProperty("sourceVersion").GetString() != Version ||
            m.GetProperty("sourceSha256").GetString() != "8aad47f84e4f6317dc4222b9fe35d36b5d71f2b74ad8f0c7622289c131dc9a59" ||
            m.GetProperty("rowCount").GetInt32() != 42010 || m.GetProperty("manilaCount").GetInt32() != 897)
            throw new InvalidOperationException("PSGC provenance/checksum differs from inspected release. Stop for review.");
        // Parse the bytes just hashed, preventing a file replacement between checking and reading.
        using var parser = new TextFieldParser(new MemoryStream(bytes), new UTF8Encoding(false, true));
        parser.SetDelimiters(","); parser.HasFieldsEnclosedInQuotes = true; parser.TrimWhiteSpace = false;
        if (!(parser.ReadFields() ?? []).SequenceEqual(Columns)) throw new InvalidOperationException("CSV headers differ.");
        var table = new DataTable();
        foreach (string column in Columns) table.Columns.Add(column, typeof(string));
        while (!parser.EndOfData)
        {
            string[] values = parser.ReadFields() ?? [];
            ValidateRow(values);
            table.Rows.Add(values.Select((s, i) => i is 2 or 3 && s.Length == 0 ? (object)DBNull.Value : s).ToArray());
        }
        ValidateSet(table);
        return table;
    }

    internal static void ValidateRow(string[] values)
    {
        if (values.Length != Columns.Length) throw new InvalidOperationException("CSV column count differs.");
        for (int i = 0; i < values.Length; i++)
        {
            if (values[i].Length > Lengths[i] || values[i] != values[i].Trim() ||
                (i is not (2 or 3) && string.IsNullOrWhiteSpace(values[i])) || values[i].Any(char.IsControl))
                throw new InvalidOperationException("Invalid geographic text or field length.");
        }
        foreach (int i in new[] { 0, 2, 4, 6 })
            if (!(i == 2 && values[i] == "") && !Digits().IsMatch(values[i])) throw new InvalidOperationException("Invalid ten-digit code.");
        if ((values[2] == "") != (values[3] == "") || values[8] != Version ||
            !values[6].StartsWith(values[0][..2], StringComparison.Ordinal) ||
            !values[4].StartsWith(values[0][..2], StringComparison.Ordinal))
            throw new InvalidOperationException("Invalid hierarchy or source version.");
    }

    internal static void ValidateSet(DataTable table)
    {
        DataRow[] rows = table.Select();
        if (rows.Length != 42010 || rows.Select(r => (string)r[6]).Distinct(StringComparer.Ordinal).Count() != rows.Length ||
            rows.Count(r => (string)r[4] == "1380600000") != 897 ||
            rows.Select(r => (string)r[0]).Distinct().Count() != 18 ||
            rows.Select(r => (string)r[4]).Distinct().Count() != 1642 ||
            rows.Where(r => r[2] != DBNull.Value).Select(r => (string)r[2]).Distinct().Count() != 82)
            throw new InvalidOperationException("Geographic counts/uniqueness differ from the selected release.");
        foreach (var group in rows.GroupBy(r => (string)r[4]))
            if (group.Select(r => string.Join("|", r.ItemArray.Take(6))).Distinct().Count() != 1)
                throw new InvalidOperationException("Inconsistent city parent or name.");
    }

    [GeneratedRegex("^[0-9]{10}$", RegexOptions.CultureInvariant)]
    private static partial Regex Digits();
}
