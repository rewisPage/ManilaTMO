namespace ManilaTMO.SmokeTests;

internal static class GridChecks
{
    // A repository count is not proof that the UI exposes the returned values.
    internal static void AssertBoundValues(DataGridView grid)
    {
        if (grid.Columns.Count == 0 || grid.Rows.Count == 0)
            throw new InvalidOperationException("Expected populated grid with columns.");
        foreach (DataGridViewRow row in grid.Rows)
        {
            object item = row.DataBoundItem ?? throw new InvalidOperationException("Missing bound row.");
            foreach (DataGridViewColumn column in grid.Columns)
            {
                var property = item.GetType().GetProperty(column.DataPropertyName);
                if (!column.Visible || property is null || !Equals(row.Cells[column.Index].Value, property.GetValue(item)))
                    throw new InvalidOperationException($"Missing or incorrect visible binding: {column.Name} / {column.DataPropertyName}.");
            }
        }
    }
}
