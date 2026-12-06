using System.Data;
using ManilaTMO.WinForms.Configuration;
using Microsoft.Data.SqlClient;

namespace ManilaTMO.WinForms.Data;

public sealed class SqlAuthenticationRepository : IAuthenticationRepository
{
    private readonly ConnectionSettingsProvider? _settings;
    private readonly SqlConnection? _testConnection;
    private readonly SqlTransaction? _testTransaction;

    public SqlAuthenticationRepository(ConnectionSettingsProvider settings) => _settings = settings;

    // The test harness owns and rolls back this transaction; production owns fresh connections.
    internal SqlAuthenticationRepository(SqlConnection connection, SqlTransaction transaction)
    {
        _testConnection = connection;
        _testTransaction = transaction;
    }

    public async Task<AuthenticationAccount?> FindByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        if (username.Length > 50) throw new ArgumentException("Username exceeds the supported length.");
        cancellationToken.ThrowIfCancellationRequested();
        if (_testConnection is not null)
            return await ReadAsync(_testConnection, _testTransaction, username, cancellationToken).ConfigureAwait(false);

        var settings = new SqlConnectionStringBuilder(_settings!.ReadConnectionString()) { Pooling = false };
        await using var connection = new SqlConnection(settings.ConnectionString);
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
        return await ReadAsync(connection, null, username, cancellationToken).ConfigureAwait(false);
    }

    public async Task<AuthenticationAccount?> FindBySessionAsync(Models.AuthenticatedSession actor, CancellationToken token)
    {
        if (_testConnection is not null) return await ReadAsync(_testConnection, _testTransaction, actor.Username, token, actor).ConfigureAwait(false);
        var settings = new SqlConnectionStringBuilder(_settings!.ReadConnectionString()) { Pooling = false };
        await using var connection = new SqlConnection(settings.ConnectionString);
        await connection.OpenAsync(token).ConfigureAwait(false);
        return await ReadAsync(connection, null, actor.Username, token, actor).ConfigureAwait(false);
    }

    private static async Task<AuthenticationAccount?> ReadAsync(SqlConnection connection,
        SqlTransaction? transaction, string username, CancellationToken cancellationToken, Models.AuthenticatedSession? actor = null)
    {
        await using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandTimeout = 5;
        command.CommandText = """
            SELECT u.UserAccountID, u.PersonnelID, u.Username, u.PasswordHash,
                   u.IsActive AS AccountIsActive,
                   p.PersonnelNumber, p.FirstName, p.MiddleName, p.LastName, p.Suffix,
                   p.IsActive AS PersonnelIsActive
            FROM dbo.UserAccounts AS u
            INNER JOIN dbo.AgencyPersonnel AS p ON p.PersonnelID = u.PersonnelID
            WHERE (@account IS NULL AND u.Username = @username)
               OR (u.UserAccountID=@account AND u.PersonnelID=@person);
            """;
        command.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = username;
        command.Parameters.Add("@account", SqlDbType.Int).Value = (object?)actor?.UserAccountID ?? DBNull.Value;
        command.Parameters.Add("@person", SqlDbType.Int).Value = (object?)actor?.PersonnelID ?? DBNull.Value;
        await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false)) return null;
        return new AuthenticationAccount
        {
            UserAccountID = reader.GetInt32(0), PersonnelID = reader.GetInt32(1),
            Username = reader.GetString(2), PasswordHash = reader.GetString(3),
            AccountIsActive = reader.GetBoolean(4), PersonnelNumber = reader.GetString(5),
            FirstName = reader.GetString(6), MiddleName = reader.IsDBNull(7) ? null : reader.GetString(7),
            LastName = reader.GetString(8), Suffix = reader.IsDBNull(9) ? null : reader.GetString(9),
            PersonnelIsActive = reader.GetBoolean(10)
        };
    }
}
