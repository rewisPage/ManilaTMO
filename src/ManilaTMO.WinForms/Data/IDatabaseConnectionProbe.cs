namespace ManilaTMO.WinForms.Data;

public interface IDatabaseConnectionProbe
{
    Task CheckAsync(string connectionString, CancellationToken cancellationToken);
}
