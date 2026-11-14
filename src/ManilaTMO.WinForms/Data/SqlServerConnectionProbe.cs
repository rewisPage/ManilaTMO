using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlServerConnectionProbe : IDatabaseConnectionProbe
{
    public async Task CheckAsync(string connectionString, CancellationToken cancellationToken)
    {
        // The startup probe must attempt a fresh login on Retry instead of replaying
        // a connection pool's temporarily cached login failure.
        var settings = new SqlConnectionStringBuilder(connectionString) { Pooling = false };
        await using var connection = new SqlConnection(settings.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        // Read-only probe: no application database, tables, or seed data are created.
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1;";
        command.CommandTimeout = 5;
        var result = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        if (result is not int value || value != 1)
        {
            throw new InvalidOperationException("SQL Server returned an unexpected probe result.");
        }
    }
}
