using ManilaTMO.WinForms.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ManilaTMO.WinForms.Data;

// Shared exact persisted state and lock order for edit/delete. Normal public loads still reject deleted rows.
internal static class TicketSnapshotReader
{
    private static SqlCommand Command(string sql, SqlConnection c, SqlTransaction tx) => new(sql, c, tx) { CommandTimeout = 5 };
    internal static async Task<TicketEditSnapshot?> Read(SqlConnection c, SqlTransaction tx, int id, bool writing, CancellationToken token)
    {
        // Both lock modes wait for an in-flight writer; HOLDLOCK protects the child-key range.
        string locks = writing ? "UPDLOCK,HOLDLOCK" : "HOLDLOCK";
        await using var cmd = Command($"""
            SELECT TicketID,TicketNumber,EncodedByPersonnelID,EncodedAt,DriverID,VehicleID,TrafficEnforcerID,
                ViolationDateTime,GeographicLocationID,StreetLandmark,PlateConfiscated,Towed,Impounded,Remarks,
                PhotoRelativePath,UpdatedAt,IsDeleted,DeletedAt,DeletedByPersonnelID
            FROM dbo.Tickets WITH({locks}) WHERE TicketID=@id;
            SELECT TicketViolationID,TicketID,ViolationID,ViolationNameAtRecording,FineAmountAtRecording
            FROM dbo.TicketViolations WITH({locks}) WHERE TicketID=@id ORDER BY TicketViolationID;
            SELECT CONCAT(d.LicenseNumber,' | ',d.FirstName,' ',d.LastName,CASE WHEN d.IsActive=0 THEN ' (inactive)' ELSE '' END),
                CONCAT(v.PlateNumber,' | ',v.VehicleMake,' | owner: ',o.FirstName,' ',o.LastName,' | ',o.LicenseNumber,
                    CASE WHEN v.IsActive=0 THEN ' (inactive vehicle)' ELSE '' END),
                CONCAT(e.BadgeNumber,' | ',e.FirstName,' ',e.LastName,CASE WHEN e.IsActive=0 THEN ' (inactive)' ELSE '' END),
                CONCAT(p.PersonnelNumber,' | ',p.FirstName,' ',p.LastName),g.BarangayName
            FROM dbo.Tickets t JOIN dbo.Drivers d ON d.DriverID=t.DriverID
            JOIN dbo.Vehicles v ON v.VehicleID=t.VehicleID JOIN dbo.Drivers o ON o.LicenseNumber=v.OwnerLicenseNumber
            JOIN dbo.TrafficEnforcers e ON e.TrafficEnforcerID=t.TrafficEnforcerID
            JOIN dbo.AgencyPersonnel p ON p.PersonnelID=t.EncodedByPersonnelID
            JOIN dbo.GeographicLocations g ON g.GeographicLocationID=t.GeographicLocationID WHERE t.TicketID=@id;
            """, c, tx);
        cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
        await using var r = await cmd.ExecuteReaderAsync(token).ConfigureAwait(false);
        if (!await r.ReadAsync(token).ConfigureAwait(false)) return null;
        var fields = new TicketEditableFields(r.GetInt32(4), r.GetInt32(5), r.GetInt32(6), r.GetDateTime(7), r.GetInt32(8),
            r.GetString(9), r.GetBoolean(10), r.GetBoolean(11), r.GetBoolean(12), r.IsDBNull(13) ? null : r.GetString(13));
        var header = new TicketUpdateHeader(r.GetInt32(0), r.GetString(1), r.GetInt32(2), r.GetDateTime(3), fields,
            r.IsDBNull(14) ? null : r.GetString(14), r.IsDBNull(15) ? null : r.GetDateTime(15), r.GetBoolean(16),
            r.IsDBNull(17) ? null : r.GetDateTime(17), r.IsDBNull(18) ? null : r.GetInt32(18));
        await r.NextResultAsync(token).ConfigureAwait(false);
        var charges = new List<TicketStoredCharge>();
        while (await r.ReadAsync(token).ConfigureAwait(false)) charges.Add(new(r.GetInt32(0), r.GetInt32(1), r.GetInt32(2), r.GetString(3), r.GetDecimal(4)));
        await r.NextResultAsync(token).ConfigureAwait(false);
        TicketEditDisplay? display = await r.ReadAsync(token).ConfigureAwait(false) ? new(r.GetString(0), r.GetString(1), r.GetString(2), r.GetString(3), r.GetString(4)) : null;
        return new(header, charges.AsReadOnly(), display);
    }
}
