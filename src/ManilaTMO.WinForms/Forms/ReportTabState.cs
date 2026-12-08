using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Forms;

// Presentation state is local to one management tab and is discarded on logout.
internal sealed class ReportTabState
{
    internal const int PageSize = 50;
    internal readonly string Prefix;
    internal readonly TabPage Tab;
    internal readonly ReportId[] Reports;
    internal bool Initialized, LookupReady, DetailsExpanded;
    internal int PageIndex;
    internal string DriverQuery = "";
    internal ReportSnapshot? Snapshot;
    internal ReportTabState(string prefix, TabPage tab, params ReportId[] reports)
        => (Prefix, Tab, Reports) = (prefix, tab, reports);
    internal T Control<T>(string suffix) where T : Control
        => (T)Tab.Controls.Find(Prefix + suffix, true).Single();
    internal T? Optional<T>(string suffix) where T : Control
        => Tab.Controls.Find(Prefix + suffix, true).SingleOrDefault() as T;
    internal ReportDefinition Definition => Control<ComboBox>("ReportComboBox").SelectedItem as ReportDefinition ?? ReportDefinition.Get(Reports[0]);
    internal int PageCount => Snapshot is null || Snapshot.Rows.Count == 0 ? 0 : (Snapshot.Rows.Count - 1) / PageSize + 1;
    internal int PageStart => PageIndex * PageSize;
    internal int VisibleRows => Snapshot is null ? 0 : Math.Min(PageSize, Math.Max(0, Snapshot.Rows.Count - PageStart));
}

