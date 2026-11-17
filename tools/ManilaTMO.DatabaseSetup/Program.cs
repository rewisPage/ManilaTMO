using Microsoft.Data.SqlClient;

namespace ManilaTMO.DatabaseSetup;

internal static class Program
{
    internal static void CheckArguments(string[] args)
    {
        bool valid = args.Length == 1 && args[0] is "validate-psgc" or "self-test" ||
            args.Length == 2 && args[0] == "verify" ||
            args.Length == 3 && args[0] is "import-psgc" or "provision" && args[2] == "--execute";
        if (!valid) throw new InvalidOperationException("From repository root: validate-psgc | self-test | verify <database> | import-psgc <database> --execute | provision <database> --execute. Mutations require separate owner approval.");
        if (args.Length > 1) Database.ValidateTarget(args[1]);
    }

    private static int Main(string[] args)
    {
        try
        {
            CheckArguments(args);
            string root = Directory.GetCurrentDirectory();
            if (args[0] == "self-test") { SelfTests.Run(root); return 0; }
            if (args[0] == "validate-psgc")
            {
                using var data = Geography.Load(root);
                Console.WriteLine($"PASS: {data.Rows.Count} official barangays, 897 Manila; checksums and hierarchy counts match.");
                return 0;
            }
            // All inputs for geography are validated before any SQL connection is attempted.
            using var geography = args[0] is "import-psgc" or "verify" ? Geography.Load(root) : null;
            using SqlConnection connection = Database.Open(args[1], root);
            switch (args[0])
            {
                case "import-psgc":
                    Console.WriteLine($"PASS: inserted {Database.Import(connection, geography!, root)} geographic rows; complete dataset verified."); break;
                case "provision":
                    Console.WriteLine($"PASS: inserted {Database.Provision(connection)} predefined accounts; existing accounts retained."); break;
                case "verify":
                    Database.VerifyGeography(connection, geography!);
                    Database.VerifyAccounts(connection);
                    Console.WriteLine("PASS: all geographic fields match the pinned CSV; both predefined accounts have supported salted-hash format. Password knowledge/login not tested."); break;
            }
            return 0;
        }
        catch (SqlException error)
        {
            // SQL exceptions can contain row values. Do not print credentials, hashes or raw messages.
            Console.Error.WriteLine($"FAIL SQL {error.Number}; transaction not reported successful. Inspect target state and schema before retrying.");
            return 1;
        }
        catch (Exception error) when (error is IOException or InvalidOperationException or System.Text.Json.JsonException or System.Xml.XmlException or System.FormatException or System.ArgumentException)
        {
            Console.Error.WriteLine($"FAIL: {error.Message}");
            return 1;
        }
    }
}
