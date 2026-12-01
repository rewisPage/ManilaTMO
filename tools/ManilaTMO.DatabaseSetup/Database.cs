using System.Data;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.DatabaseSetup;

internal static class Database
{
    internal static readonly (string Personnel, string Username)[] Accounts =
        [("DEMO-P001", "demo.encoder01"), ("DEMO-P002", "demo.encoder02")];

    internal static void ValidateTarget(string database)
    {
        if (database is not ("ManilaTMO" or "ManilaTMO_P1A_Verification"))
            throw new InvalidOperationException("Target must be ManilaTMO or ManilaTMO_P1A_Verification.");
    }

    internal static SqlConnection Open(string database, string root)
    {
        ValidateTarget(database);
        var connection = new SqlConnection(new SqlConnectionStringBuilder
        {
            DataSource = @".\SQLEXPRESS", InitialCatalog = database, IntegratedSecurity = true,
            Encrypt = true, TrustServerCertificate = true, ConnectTimeout = 5,
            ApplicationName = "ManilaTMO P1-B setup", Pooling = false
        }.ConnectionString);
        try
        {
            connection.Open();
            // Reuse the entire reviewed P1-A contract; no new database objects.
            string sql = string.Join("\n", new[] { "expected_schema.sql", "expected_indexes_and_guards.sql", "assert_schema.sql" }
                .Select(name => File.ReadAllText(Path.Combine(root, "database", "verification", name))));
            using var command = new SqlCommand(sql.Replace("$(SchemaStage)", "COMPLETE", StringComparison.Ordinal), connection) { CommandTimeout = 120 };
            command.ExecuteNonQuery();
            return connection;
        }
        catch { connection.Dispose(); throw; }
    }

    internal static int Import(SqlConnection connection, DataTable rows, string root)
    {
        using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        try
        {
            using var create = new SqlCommand("SELECT TOP (0) " + string.Join(",", Geography.Columns) + " INTO #PSGC FROM dbo.GeographicLocations;", connection, transaction);
            create.ExecuteNonQuery();
            using (var bulk = new SqlBulkCopy(connection, SqlBulkCopyOptions.CheckConstraints, transaction)
            { DestinationTableName = "#PSGC", BulkCopyTimeout = 120 })
            {
                foreach (string column in Geography.Columns) bulk.ColumnMappings.Add(column, column);
                bulk.WriteToServer(rows);
            }
            // Binary SQL comparison detects case, accents, trailing bytes and NULL differences.
            using var insert = new SqlCommand(File.ReadAllText(Path.Combine(root, "database", "p1-b", "import_geography.sql")),
                connection, transaction) { CommandTimeout = 120 };
            insert.Parameters.Add("@AllowChanges", SqlDbType.Bit).Value = true;
            int inserted = Convert.ToInt32(insert.ExecuteScalar());
            VerifyGeography(connection, rows, transaction);
            transaction.Commit();
            return inserted;
        }
        catch { transaction.Rollback(); throw; }
    }

    internal static void VerifyGeography(SqlConnection connection, DataTable expected, SqlTransaction? transaction = null)
    {
        using var command = new SqlCommand("SELECT " + string.Join(",", Geography.Columns) + " FROM dbo.GeographicLocations ORDER BY BarangayCode;", connection, transaction) { CommandTimeout = 120 };
        using var reader = command.ExecuteReader();
        DataRow[] ordered = expected.Select("", "BarangayCode ASC");
        int row = 0;
        while (reader.Read())
        {
            if (row >= ordered.Length) throw new InvalidOperationException("Database has unexpected geographic rows.");
            for (int col = 0; col < Geography.Columns.Length; col++)
                if (!Equals(reader.GetValue(col), ordered[row][col]))
                    throw new InvalidOperationException("Database geography differs from the verified CSV.");
            row++;
        }
        if (row != ordered.Length) throw new InvalidOperationException("Database geography is incomplete.");
    }

    // Returns true only for an existing compatible account. A conflict never triggers a reset.
    private static bool InspectAccount(SqlConnection connection, SqlTransaction? transaction, string personnel, string username)
    {
        using var command = new SqlCommand("""
            SELECT p.PersonnelID,p.IsActive,u.Username,u.PasswordHash,u.IsActive
            FROM dbo.AgencyPersonnel p WITH (UPDLOCK,HOLDLOCK)
            LEFT JOIN dbo.UserAccounts u WITH (UPDLOCK,HOLDLOCK) ON u.PersonnelID=p.PersonnelID
            WHERE p.PersonnelNumber=@personnel;
            """, connection, transaction);
        command.Parameters.Add("@personnel", SqlDbType.VarChar, 20).Value = personnel;
        using var reader = command.ExecuteReader();
        if (!reader.Read() || !reader.GetBoolean(1)) throw new InvalidOperationException("Required fictional personnel is missing/inactive; seed first.");
        if (reader.IsDBNull(2)) return false;
        if (reader.GetString(2) != username || !reader.GetBoolean(4) || !PasswordHash.HasSupportedFormat(reader.GetString(3)))
            throw new InvalidOperationException("Existing personnel account conflicts; no replacement allowed.");
        return true;
    }

    internal static void VerifyAccounts(SqlConnection connection)
    {
        foreach (var account in Accounts)
            if (!InspectAccount(connection, null, account.Personnel, account.Username))
                throw new InvalidOperationException("Predefined account is not yet provisioned.");
    }

    internal static int Provision(SqlConnection connection)
    {
        var hashes = new Dictionary<string, string>();
        foreach (var account in Accounts)
        {
            if (InspectAccount(connection, null, account.Personnel, account.Username)) continue;
            char[] password = PasswordHash.ReadConfirmed(account.Username);
            try { hashes.Add(account.Username, PasswordHash.Create(password)); }
            finally { Array.Clear(password); }
        }
        using SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable);
        int inserted = 0;
        try
        {
            foreach (var account in Accounts)
            {
                if (InspectAccount(connection, transaction, account.Personnel, account.Username)) continue;
                if (!hashes.TryGetValue(account.Username, out string? hash))
                    throw new InvalidOperationException("Account state changed; stop and review.");
                using var command = new SqlCommand("""
                    INSERT dbo.UserAccounts(PersonnelID,Username,PasswordHash)
                    SELECT PersonnelID,@username,@hash FROM dbo.AgencyPersonnel WHERE PersonnelNumber=@personnel;
                    """, connection, transaction);
                command.Parameters.Add("@personnel", SqlDbType.VarChar, 20).Value = account.Personnel;
                command.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = account.Username;
                command.Parameters.Add("@hash", SqlDbType.NVarChar, 255).Value = hash;
                inserted += command.ExecuteNonQuery();
            }
            transaction.Commit();
            return inserted;
        }
        catch { transaction.Rollback(); throw; }
    }
}
