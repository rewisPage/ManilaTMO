using System.ComponentModel;
using System.Globalization;
using ManilaTMO.WinForms.Infrastructure;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class ReportsForm : Form
{
    private readonly IReportService? _service;
    private readonly IReportPdfExportService? _pdf;
    private readonly IReportExportDialog _exportDialog = new ReportExportDialog();
    private CancellationTokenSource? _exportRequest;
    private bool _exporting;
    internal bool CanExport => Alive && _pdf?.IsCurrent == true && !_busy && !_exporting && Active.Snapshot is not null && !Pending(Active);
    private readonly List<ReportTabState> _tabs = [];
    private CancellationTokenSource? _request;
    private ReportTabState? _operationTab;
    private long _version;
    private bool _closed, _initializing, _busy, _findingDriver;
    private bool Alive => !_closed && !IsDisposed && !Disposing && _service?.IsCurrent == true;
    private ReportTabState Active => _tabs[Math.Max(0, managementTabs.SelectedIndex)];
    internal ReportSnapshot? CurrentSnapshot => _tabs.Count == 0 ? null : Active.Snapshot;
    internal int CurrentPageIndex => Active.PageIndex;
    public ReportsForm()
    {
        InitializeComponent();
        _tabs.Add(new("drivers", driversTab, ReportId.R01, ReportId.R02, ReportId.R03));
        _tabs.Add(new("vehicles", vehiclesTab, ReportId.R04, ReportId.R05));
        _tabs.Add(new("personnel", personnelTab, ReportId.R06));
        _tabs.Add(new("catalog", catalogTab, ReportId.R07, ReportId.R08));
        _tabs.Add(new("charges", chargesTab, ReportId.R09, ReportId.R10));
        foreach (var tab in _tabs)
        {
            // ReportDefinition owns the columns; Designer serialization can omit this setting.
            // Keep the runtime contract without changing the owner's Designer layout.
            tab.Control<DataGridView>("Grid").AutoGenerateColumns = false;
            tab.Control<Button>("ExportButton").Click += exportButton_Click;
        }
        managementTabs.Selecting += (_, e) => { if (_exporting) e.Cancel = true; };
    }
    public ReportsForm(IReportService service) : this()
    { _service = service; service.SessionEnded += SessionEnded; }
    public ReportsForm(IReportService service, IReportPdfExportService? pdf) : this(service) { _pdf = pdf; }
    internal ReportsForm(IReportService service, IReportPdfExportService pdf, IReportExportDialog dialog) : this(service, pdf)
    { _exportDialog = dialog; }
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Close(); return; }
        _initializing = true;
        foreach (var tab in _tabs)
        {
            var combo = tab.Control<ComboBox>("ReportComboBox");
            combo.DisplayMember = nameof(ReportDefinition.Title);
            combo.DataSource = tab.Reports.Select(ReportDefinition.Get).ToArray();
        }
        _initializing = false;
        await ActivateTabAsync();
    }
    protected override void OnActivated(EventArgs e)
    { base.OnActivated(e); if (_service is not null && !Alive) Close(); }
    private async void managementTabs_SelectedIndexChanged(object? sender, EventArgs e)
    { if (!_initializing && Alive && _tabs.Count > 0) await ActivateTabAsync(); }
    private async Task ActivateTabAsync()
    {
        CancelRequest();
        if (!Active.Initialized) await ResetAndLoadAsync(Active);
        else { ReflowFilters(Active); UpdateState(); ShowSelectedCell(Active); }
    }
    private async void reportComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    { if (!_initializing && !_exporting && Alive && _tabs.Count > 0) await ResetAndLoadAsync(Active); }
    private async Task ResetAndLoadAsync(ReportTabState tab)
    {
        CancelRequest(); ClearSnapshot(tab); errors.Clear(); _initializing = true;
        try
        {
            tab.Initialized = true; tab.LookupReady = false; tab.DriverQuery = "";
            var id = tab.Definition.Id;
            tab.Control<Panel>("ReportPanel").Visible = tab.Reports.Length > 1;
            foreach (var (suffix, visible) in new[] { ("AgePanel", id == ReportId.R01), ("GenderPanel", id == ReportId.R03),
                ("ColorPanel", id == ReportId.R04), ("MakePanel", id == ReportId.R05),
                ("MinimumFinePanel", id == ReportId.R08), ("MaximumFinePanel", id == ReportId.R08),
                ("BarangayPanel", id == ReportId.R10), ("StreetPanel", id == ReportId.R10) })
                if (tab.Optional<Panel>(suffix) is { } panel) panel.Visible = visible;
            if (tab.Optional<ComboBox>("StatusComboBox") is { } status)
            { status.DataSource = Enum.GetValues<ReportStatusFilter>(); status.SelectedItem = tab.Definition.DefaultStatus ?? ReportStatusFilter.All; }
            foreach (string name in new[] { "Age", "MinimumFine", "MaximumFine" })
            {
                if (tab.Optional<CheckBox>(name + "CheckBox") is { } check) check.Checked = false;
                if (tab.Optional<NumericUpDown>(name + "Numeric") is { } number) number.Value = 0;
            }
            tab.Control<TextBox>("SearchTextBox").Clear();
            tab.Control<Label>("SearchLabel").Text = id switch {
                ReportId.R02 => "City / municipality",
                ReportId.R04 or ReportId.R05 => "Plate or registered owner",
                ReportId.R06 => "Personnel number or name",
                ReportId.R07 or ReportId.R08 => "Violation code or name",
                _ => "Driver name or license number"
            };
            tab.Control<TextBox>("SearchTextBox").PlaceholderText = id >= ReportId.R09 ? "Find and select a driver..." : "Search matching records...";
            tab.Optional<TextBox>("StreetTextBox")?.Clear();
            foreach (string name in new[] { "Gender", "Color", "Make", "Category", "Barangay" })
                if (tab.Optional<ComboBox>(name + "ComboBox") is { } combo) SetOptions(combo, []);
            if (tab.Optional<ComboBox>("DriverComboBox") is { } drivers) SetDrivers(drivers, [], "All drivers");
            foreach (string name in new[] { "FromDatePicker", "ThroughDatePicker" })
                if (tab.Optional<DateTimePicker>(name) is { } date)
                { date.Value = DateTime.UtcNow.AddHours(8).Date; date.Checked = false; }
            tab.Control<Label>("TitleLabel").Text = tab.Definition.Title;
            tab.Control<Label>("AppliedLabel").Text = "Loading default report...";
            SetOptionalControls(tab);
        }
        finally { _initializing = false; }
        ReflowFilters(tab);
        await LoadReportAsync();
    }
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (_tabs.Count > 0 && !_closed && Active.Initialized) ReflowFilters(Active);
    }
    private static void ReflowFilters(ReportTabState tab)
    {
        var flow = tab.Control<FlowLayoutPanel>("FiltersLayout");
        int available = Math.Max(1, flow.ClientSize.Width - flow.Padding.Horizontal), used = 0, rowHeight = 0, height = 0;
        foreach (Control control in flow.Controls)
        {
            if (!control.Visible) continue;
            int width = control.Width + control.Margin.Horizontal;
            if (used > 0 && used + width > available) { height += rowHeight; used = 0; rowHeight = 0; }
            used += width; rowHeight = Math.Max(rowHeight, control.Height + control.Margin.Vertical);
        }
        tab.Control<TableLayoutPanel>("Layout").RowStyles[0].Height = height + rowHeight + flow.Padding.Vertical + 8;
    }
    private static void SetOptions(ComboBox combo, IReadOnlyList<ReportOption> options)
    {
        combo.DisplayMember = nameof(ReportOption.Label);
        combo.DataSource = new[] { new ReportOption("", "All") }.Concat(options).ToArray();
    }
    private static void SetDrivers(ComboBox combo, IEnumerable<ReportDriverSelection> drivers, string placeholder)
    {
        combo.DisplayMember = nameof(ReportDriverSelection.Label);
        combo.DataSource = new[] { new ReportDriverSelection(0, "", placeholder) }.Concat(drivers).ToArray();
    }
    private (ReportLookup Lookup, ComboBox Combo)? RequiredLookup(ReportTabState tab) => tab.Definition.Id switch
    {
        ReportId.R03 => (ReportLookup.Gender, tab.Control<ComboBox>("GenderComboBox")),
        ReportId.R04 => (ReportLookup.Color, tab.Control<ComboBox>("ColorComboBox")),
        ReportId.R05 => (ReportLookup.Make, tab.Control<ComboBox>("MakeComboBox")),
        ReportId.R07 or ReportId.R08 => (ReportLookup.Category, tab.Control<ComboBox>("CategoryComboBox")),
        ReportId.R10 => (ReportLookup.ManilaBarangay, tab.Control<ComboBox>("BarangayComboBox")),
        _ => null
    };
    private async Task<bool> LoadLookupsAsync(ReportTabState tab)
    {
        if (!Alive) return false;
        if (RequiredLookup(tab) is not { } lookup) { tab.LookupReady = true; return true; }
        var (version, cancellation) = StartRequest();
        Status(tab, "Loading filter choices...");
        try
        {
            var result = await _service!.OptionsAsync(lookup.Lookup, cancellation.Token);
            if (!IsCurrent(tab, version)) return false;
            if (result.Status == ReportLoadStatus.SessionEnded) { Close(); return false; }
            if (!result.Success || result.Value is null) { Status(tab, "Filter choices unavailable. Apply Filters to retry."); return false; }
            _initializing = true;
            try { SetOptions(lookup.Combo, result.Value); } finally { _initializing = false; }
            tab.LookupReady = true; return true;
        }
        catch (OperationCanceledException) { if (IsCurrent(tab, version)) Status(tab, "Loading cancelled. Apply Filters to retry."); return false; }
        catch (Exception error) { ShowFailure(tab, version, error); return false; }
        finally { FinishRequest(tab, version, cancellation); }
    }
    private (long Version, CancellationTokenSource Cancellation) StartRequest(bool finding = false)
    {
        CancelRequest(); _request = new(); _operationTab = Active; _busy = true; _findingDriver = finding; UpdateState();
        return (_version, _request);
    }
    private void CancelRequest()
    { _version++; if (_busy && !_closed && _operationTab is { } previous) Status(previous, "Loading cancelled. Apply Filters to retry."); _request?.Cancel(); _request = null; _busy = false; _findingDriver = false; }
    private bool IsCurrent(ReportTabState tab, long version) => Alive && ReferenceEquals(tab, Active) && version == _version;
    private void FinishRequest(ReportTabState tab, long version, CancellationTokenSource cancellation)
    { if (IsCurrent(tab, version)) { _request = null; _busy = false; _findingDriver = false; UpdateState(); } cancellation.Dispose(); }
    private static void Status(ReportTabState tab, string text) => tab.Control<Label>("StatusLabel").Text = text;
    private void ShowFailure(ReportTabState tab, long version, Exception error)
    {
        if (!IsCurrent(tab, version)) return;
        new FileExceptionLogger().TryLog(error, "Report center");
        Status(tab, "The request could not be completed. Check connectivity and try again.");
    }
    private ReportDriverSelection? Driver(ReportTabState tab)
        => tab.Optional<ComboBox>("DriverComboBox")?.SelectedItem is ReportDriverSelection { DriverId: > 0 } driver ? driver : null;
    private bool UnresolvedDriver(ReportTabState tab) => tab.Definition.Id >= ReportId.R09
        && tab.Control<TextBox>("SearchTextBox").Text.Trim().Length > 0
        && (Driver(tab) is null || tab.DriverQuery != tab.Control<TextBox>("SearchTextBox").Text.Trim());
    private ReportRequest ReadInputs(ReportTabState tab)
    {
        var id = tab.Definition.Id;
        string Option(string name) => (tab.Optional<ComboBox>(name + "ComboBox")?.SelectedItem as ReportOption)?.Value ?? "";
        decimal? Number(string name) => tab.Optional<CheckBox>(name + "CheckBox")?.Checked == true ? tab.Control<NumericUpDown>(name + "Numeric").Value : null;
        DateOnly? Date(string name) => tab.Optional<DateTimePicker>(name) is { Checked: true } picker ? DateOnly.FromDateTime(picker.Value) : null;
        return new(id, id < ReportId.R09 ? (ReportStatusFilter?)tab.Control<ComboBox>("StatusComboBox").SelectedItem : null,
            Age: id == ReportId.R01 ? (int?)Number("Age") : null,
            Gender: id == ReportId.R03 ? Option("Gender") : "", Color: id == ReportId.R04 ? Option("Color") : "",
            Make: id == ReportId.R05 ? Option("Make") : "", Category: id is ReportId.R07 or ReportId.R08 ? Option("Category") : "",
            MinimumFine: id == ReportId.R08 ? Number("MinimumFine") : null, MaximumFine: id == ReportId.R08 ? Number("MaximumFine") : null,
            FromDate: id >= ReportId.R09 ? Date("FromDatePicker") : null, ToDate: id >= ReportId.R09 ? Date("ThroughDatePicker") : null,
            BarangayId: id == ReportId.R10 && int.TryParse(Option("Barangay"), NumberStyles.None, CultureInfo.InvariantCulture, out int barangay) ? barangay : null,
            Street: id == ReportId.R10 ? tab.Control<TextBox>("StreetTextBox").Text : "",
            Search: id < ReportId.R09 ? tab.Control<TextBox>("SearchTextBox").Text : "", DriverId: Driver(tab)?.DriverId);
    }
    private bool Pending(ReportTabState tab) => UnresolvedDriver(tab) || tab.Snapshot is { } s && ReportService.Normalize(ReadInputs(tab)) != s.AppliedFilters;
    private void inputs_Changed(object? sender, EventArgs e)
    {
        if (_initializing || _closed || _tabs.Count == 0) return;
        var tab = Active;
        if (tab.Definition.Id >= ReportId.R09 && ReferenceEquals(sender, tab.Control<TextBox>("SearchTextBox")))
        {
            if (_findingDriver) CancelRequest();
            tab.DriverQuery = "";
            _initializing = true;
            try { SetDrivers(tab.Control<ComboBox>("DriverComboBox"), [], tab.Control<TextBox>("SearchTextBox").Text.Trim().Length == 0 ? "All drivers" : "Find and select a driver"); }
            finally { _initializing = false; }
        }
        SetOptionalControls(tab); errors.Clear();
        Status(tab, Pending(tab) ? "Not applied — Apply Filters to update the displayed report." : tab.Snapshot is null ? "Apply Filters to load this report." : ResultStatus(tab));
        UpdateState();
    }
    private static void SetOptionalControls(ReportTabState tab)
    {
        foreach (string name in new[] { "Age", "MinimumFine", "MaximumFine" })
            if (tab.Optional<NumericUpDown>(name + "Numeric") is { } value) value.Enabled = tab.Control<CheckBox>(name + "CheckBox").Checked;
    }
    private async void applyButton_Click(object? sender, EventArgs e) => await LoadReportAsync();
    internal async Task LoadReportAsync()
    {
        if (!Alive || _busy || _exporting) return;
        var tab = Active;
        if (!tab.LookupReady && !await LoadLookupsAsync(tab)) return;
        if (!Alive || !ReferenceEquals(tab, Active)) return;
        errors.Clear(); var request = ReadInputs(tab);
        if (UnresolvedDriver(tab))
        { errors.SetError(tab.Control<ComboBox>("DriverComboBox"), "Find and select a specific driver, or clear the search for all drivers."); Status(tab, "Select a driver from the search results before applying."); return; }
        if (request.FromDate > request.ToDate || request.MinimumFine > request.MaximumFine)
        { Status(tab, "Correct the range: the end date or maximum fine must not precede the start or minimum."); return; }
        if (ReportService.Normalize(request) is null) { Status(tab, "Review the selected report filters."); return; }
        var barangay = request.BarangayId.HasValue ? tab.Control<ComboBox>("BarangayComboBox").SelectedItem as ReportOption : null;
        await LoadAsync(tab, request, barangay, Driver(tab));
    }
    private async Task LoadAsync(ReportTabState tab, ReportRequest request, ReportOption? barangay, ReportDriverSelection? driver)
    {
        var (version, cancellation) = StartRequest(); ClearSnapshot(tab); Status(tab, "Loading report...");
        try
        {
            var result = await _service!.LoadAsync(request, cancellation.Token);
            if (!IsCurrent(tab, version)) return;
            if (result.Status == ReportLoadStatus.SessionEnded) { Close(); return; }
            if (!result.Success || result.Value is null) { Status(tab, result.Message.Length > 0 ? result.Message : "Report unavailable. Apply Filters to retry."); return; }
            var snapshot = result.Value;
            if (snapshot.ReportId != request.ReportId || snapshot.AppliedFilters != ReportService.Normalize(request))
                throw new InvalidOperationException("Report result does not match requested filters.");
            if (barangay is not null) snapshot = snapshot.WithBarangayLabel(barangay);
            if (driver is not null) snapshot = snapshot.WithDriver(driver);
            Publish(tab, snapshot);
        }
        catch (OperationCanceledException) { if (IsCurrent(tab, version)) Status(tab, "Loading cancelled. Apply Filters to retry."); }
        catch (Exception error) { if (IsCurrent(tab, version)) ClearSnapshot(tab); ShowFailure(tab, version, error); }
        finally { FinishRequest(tab, version, cancellation); }
    }
    private async void findDriverButton_Click(object? sender, EventArgs e) => await FindDriversAsync();
    internal async Task FindDriversAsync()
    {
        if (!Alive || _busy || _exporting || Active.Definition.Id < ReportId.R09) return;
        var tab = Active; var search = tab.Control<TextBox>("SearchTextBox").Text.Trim();
        if (search.Length == 0) { Status(tab, "Enter a driver name or license number to find a specific driver."); return; }
        var (version, cancellation) = StartRequest(true); Status(tab, "Finding drivers, including inactive historical drivers...");
        try
        {
            // Reuse the protected driver report query; selection is by stable ID, never ambiguous name text.
            var result = await _service!.LoadAsync(new(ReportId.R01, ReportStatusFilter.All, Search: search), cancellation.Token);
            if (!IsCurrent(tab, version) || search != tab.Control<TextBox>("SearchTextBox").Text.Trim()) return;
            if (result.Status == ReportLoadStatus.SessionEnded) { Close(); return; }
            if (!result.Success || result.Value is null) { Status(tab, "Driver search unavailable. Try Find Driver again."); return; }
            var choices = result.Value.Rows.Cast<DriverAgeReportRow>().Select(r => new ReportDriverSelection(r.DriverID, r.LicenseNumber, r.DriverName)).ToArray();
            _initializing = true;
            try { SetDrivers(tab.Control<ComboBox>("DriverComboBox"), choices, choices.Length == 0 ? "No matching drivers" : "Select a driver"); tab.DriverQuery = search; }
            finally { _initializing = false; }
            Status(tab, choices.Length == 0 ? "No matching drivers. Change the name or license number." : $"{choices.Length:N0} matching driver(s). Select a name and license, then Apply Filters.");
        }
        catch (OperationCanceledException) { if (IsCurrent(tab, version)) Status(tab, "Driver search cancelled."); }
        catch (Exception error) { ShowFailure(tab, version, error); }
        finally { FinishRequest(tab, version, cancellation); }
    }
    private void clearDriverButton_Click(object? sender, EventArgs e)
    { if (Alive && !_busy) Active.Control<TextBox>("SearchTextBox").Clear(); }
    private void Publish(ReportTabState tab, ReportSnapshot snapshot)
    {
        var grid = tab.Control<DataGridView>("Grid"); grid.SuspendLayout();
        try
        {
            grid.RowCount = 0; grid.Columns.Clear(); tab.Snapshot = snapshot; tab.PageIndex = 0;
            foreach (var column in snapshot.Columns)
            {
                bool longText = column.Key is "Description" or "RecordedName" or "ViolationName" or "Street";
                var display = new DataGridViewTextBoxColumn { Name = column.Key, HeaderText = column.Header, ValueType = column.DataType,
                    ReadOnly = true, SortMode = DataGridViewColumnSortMode.NotSortable,
                    Width = longText ? 290 : column.DataType == typeof(DateTime) ? 180 : column.DataType == typeof(int) || column.DataType == typeof(bool) ? 100 : 165,
                    MinimumWidth = longText ? 180 : column.DataType == typeof(int) || column.DataType == typeof(bool) ? 80 : 140 };
                display.FillWeight = display.Width;
                display.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                if (column.DataType == typeof(decimal) || column.DataType == typeof(int)) display.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                grid.Columns.Add(display);
            }
            grid.AutoSizeColumnsMode = snapshot.Columns.Count <= 7 ? DataGridViewAutoSizeColumnsMode.Fill : DataGridViewAutoSizeColumnsMode.None;
            ShowPage(tab);
        }
        finally { grid.ResumeLayout(); }
        tab.Control<Label>("TitleLabel").Text = snapshot.Title;
        tab.Control<Label>("AppliedLabel").Text = "Applied: " + (snapshot.FilterDescriptions.Count == 0 ? "All records" : string.Join(" · ", snapshot.FilterDescriptions));
        tab.Control<Label>("UpdatedLabel").Text = "Updated " + snapshot.LoadedAt.ToString("dd MMM yyyy, HH:mm:ss", CultureInfo.InvariantCulture) + " Manila";
        Status(tab, ResultStatus(tab));
    }
    private static string ResultStatus(ReportTabState tab) => tab.Snapshot?.TotalCount == 0 ? "No matching records. You can export this empty report or adjust the filters."
        : $"Applied report ready · Export includes all {tab.Snapshot?.TotalCount:N0} matching rows, across all pages.";
    private void ShowPage(ReportTabState tab)
    {
        var grid = tab.Control<DataGridView>("Grid");
        grid.RowCount = 0;
        grid.RowCount = tab.VisibleRows;
        var snapshot = tab.Snapshot;
        string unit = snapshot?.ReportId >= ReportId.R09 ? "charge rows" : snapshot?.ReportId == ReportId.R02 ? "municipalities" : "records";
        tab.Control<Label>("CountLabel").Text = snapshot is null ? "No report loaded"
            : snapshot.TotalCount == 0 ? "0 matching " + unit
            : $"Showing {tab.PageStart + 1:N0}–{tab.PageStart + tab.VisibleRows:N0} of {snapshot.TotalCount:N0} {unit}"
                + (snapshot.ReportId >= ReportId.R09 ? $" · {snapshot.Rows.Cast<DriverViolationReportRow>().Select(r => r.TicketID).Distinct().Count():N0} tickets" : "");
        tab.Control<Label>("PageLabel").Text = tab.PageCount == 0 ? "No pages" : $"Page {tab.PageIndex + 1} of {tab.PageCount}";
        tab.Control<Button>("PreviousButton").Enabled = tab.PageIndex > 0;
        tab.Control<Button>("NextButton").Enabled = tab.PageIndex + 1 < tab.PageCount;
        ShowSelectedCell(tab);
    }
    private void ClearSnapshot(ReportTabState tab)
    {
        tab.Snapshot = null; tab.PageIndex = 0;
        var grid = tab.Control<DataGridView>("Grid"); grid.RowCount = 0; grid.Columns.Clear();
        tab.Control<TextBox>("DetailsTextBox").Clear();
        tab.Control<Label>("AppliedLabel").Text = "No applied report";
        tab.Control<Label>("UpdatedLabel").Text = "";
        ShowPage(tab);
    }
    private ReportTabState GridTab(object? sender) => _tabs.Single(t => ReferenceEquals(t.Control<DataGridView>("Grid"), sender));
    private void grid_CellValueNeeded(object? sender, DataGridViewCellValueEventArgs e)
    {
        if (_closed) return;
        var tab = GridTab(sender);
        if (tab.Snapshot is { } s && e.RowIndex >= 0 && e.RowIndex < tab.VisibleRows && e.ColumnIndex >= 0 && e.ColumnIndex < s.Columns.Count)
            e.Value = s.Columns[e.ColumnIndex].GetValue(s.Rows[tab.PageStart + e.RowIndex]);
    }
    private void grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (_closed) return;
        var tab = GridTab(sender);
        if (tab.Snapshot is { } s && e.RowIndex >= 0 && e.RowIndex < tab.VisibleRows && e.ColumnIndex >= 0 && e.ColumnIndex < s.Columns.Count)
        { e.Value = s.Columns[e.ColumnIndex].FormatValue(s.Rows[tab.PageStart + e.RowIndex]); e.FormattingApplied = true; }
    }
    private void grid_CurrentCellChanged(object? sender, EventArgs e)
    { if (_tabs.Count > 0 && !_closed) ShowSelectedCell(GridTab(sender)); }
    private void ShowSelectedCell(ReportTabState tab)
    {
        if (_closed) return;
        var cell = tab.Control<DataGridView>("Grid").CurrentCell;
        tab.Control<TextBox>("DetailsTextBox").Text = tab.Snapshot is { } s && cell is not null && cell.RowIndex >= 0 && cell.RowIndex < tab.VisibleRows
            ? s.Columns[cell.ColumnIndex].Header + ": " + s.Columns[cell.ColumnIndex].FormatValue(s.Rows[tab.PageStart + cell.RowIndex]) : "";
    }
    private void previousButton_Click(object? sender, EventArgs e) { if (Alive && !_busy && Active.PageIndex > 0) { Active.PageIndex--; ShowPage(Active); } }
    private void nextButton_Click(object? sender, EventArgs e) { if (Alive && !_busy && Active.PageIndex + 1 < Active.PageCount) { Active.PageIndex++; ShowPage(Active); } }
    private void detailsButton_Click(object? sender, EventArgs e)
    {
        if (!Alive) return;
        var tab = Active; tab.DetailsExpanded = !tab.DetailsExpanded;
        tab.Control<TextBox>("DetailsTextBox").Visible = tab.DetailsExpanded;
        tab.Control<TableLayoutPanel>("Layout").RowStyles[4].Height = tab.DetailsExpanded ? 90 : 0;
        tab.Control<Button>("DetailsButton").Text = tab.DetailsExpanded ? "Hide full cell text" : "View full cell text";
        ShowSelectedCell(tab);
    }
    private async void refreshButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || _exporting || Active.Snapshot is not { } snapshot || Pending(Active)) return;
        await LoadAsync(Active, snapshot.AppliedFilters,
            snapshot.AppliedFilters.BarangayId is { } id && snapshot.AppliedBarangayLabel is { } label ? new(id.ToString(CultureInfo.InvariantCulture), label) : null,
            snapshot.AppliedDriver);
    }
    private async void resetButton_Click(object? sender, EventArgs e) { if (Alive && !_exporting) await ResetAndLoadAsync(Active); }
    private void cancelButton_Click(object? sender, EventArgs e)
    {
        if (!Alive) return;
        if (_exporting) { _exportRequest?.Cancel(); Status(Active, "Cancelling PDF export; waiting for the renderer to finish..."); return; }
        bool finding = _findingDriver; CancelRequest();
        if (!finding) ClearSnapshot(Active);
        Status(Active, "Cancelled. Apply Filters or Find Driver to retry."); UpdateState();
    }
    private void closeButton_Click(object? sender, EventArgs e) => Close();
    private async void exportButton_Click(object? sender, EventArgs e) => await ExportPdfAsync();
    internal async Task ExportPdfAsync()
    {
        if (!CanExport) return;
        var tab = Active; var snapshot = tab.Snapshot!;
        _exporting = true;
        using var cancellation = new CancellationTokenSource(); _exportRequest = cancellation;
        UpdateState();
        try
        {
            Status(tab, $"Preparing PDF preview · All {snapshot.TotalCount:N0} matching rows. You can cancel.");
            var prepared = await _pdf!.PreparePreviewAsync(snapshot, cancellation.Token);
            using var preview = prepared.Preview;
            if (!Alive) return;
            if (cancellation.IsCancellationRequested) { Status(tab, "PDF preview cancelled. No PDF was saved."); return; }
            if (preview is null)
            {
                Status(tab, prepared.Result.Message); _exportDialog.ShowResult(this, prepared.Result); return;
            }
            Status(tab, "PDF preview open. Choose Save PDF in the preview to export.");
            await _exportDialog.PreviewAsync(this, preview, async (owner, previewToken) =>
            {
                if (!Alive || previewToken.IsCancellationRequested || Pending(tab)) return;
                var destination = _exportDialog.Choose(owner, snapshot);
                if (destination is null) return;
                if (!Alive || previewToken.IsCancellationRequested || !ReferenceEquals(Active, tab) || !ReferenceEquals(tab.Snapshot, snapshot) || Pending(tab)) return;
                var result = await _pdf.ExportPreparedAsync(preview, destination, previewToken);
                if (!Alive || previewToken.IsCancellationRequested || !ReferenceEquals(tab.Snapshot, snapshot)) return;
                Status(tab, result.Success ? $"PDF saved · All {snapshot.TotalCount:N0} matching rows exported." : result.Message);
                _exportDialog.ShowResult(owner, result);
            }, cancellation.Token);
            if (Alive) Status(tab, ResultStatus(tab));
        }
        catch (Exception error)
        {
            if (!Alive) return;
            new FileExceptionLogger().TryLogTechnical(error, "Report PDF interaction");
            Status(tab, "PDF export could not be completed. Choose the destination again and retry.");
        }
        finally
        {
            _exportRequest = null; _exporting = false;
            if (Alive) UpdateState();
        }
    }
    private async void searchTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.Handled = true; e.SuppressKeyPress = true;
        if (Alive && Active.Definition.Id >= ReportId.R09 && ReferenceEquals(sender, Active.Control<TextBox>("SearchTextBox"))) await FindDriversAsync();
        else await LoadReportAsync();
    }
    private void UpdateState()
    {
        if (_closed || _tabs.Count == 0) return;
        foreach (var tab in _tabs)
        {
            bool busy = _exporting || ReferenceEquals(tab, Active) && _busy;
            tab.Control<FlowLayoutPanel>("FiltersLayout").Enabled = Alive && !busy;
            tab.Control<Button>("ApplyButton").Enabled = Alive && !busy;
            tab.Control<Button>("ResetButton").Enabled = Alive && !_exporting;
            tab.Control<Button>("CancelButton").Visible = busy && ReferenceEquals(tab, Active);
            tab.Control<Button>("CancelButton").Text = _exporting ? "Cancel Export" : "Cancel";
            tab.Control<Button>("ExportButton").Enabled = ReferenceEquals(tab, Active) && CanExport;
            tab.Control<Button>("ExportButton").Text = "Preview PDF";
            tab.Control<Button>("ExportButton").AccessibleDescription = $"Preview all {tab.Snapshot?.TotalCount ?? 0:N0} applied matching rows, then choose Save PDF to export.";
            tab.Control<Button>("PreviousButton").Enabled = Alive && !busy && tab.PageIndex > 0;
            tab.Control<Button>("NextButton").Enabled = Alive && !busy && tab.PageIndex + 1 < tab.PageCount;
        }
        refreshButton.Enabled = Alive && !_busy && !_exporting && Active.Snapshot is not null && !Pending(Active);
    }
    private void managementTabs_DrawItem(object? sender, DrawItemEventArgs e)
    {
        bool selected = e.Index == managementTabs.SelectedIndex;
        using var fill = new SolidBrush(selected ? Color.White : Color.FromArgb(235, 239, 240));
        e.Graphics.FillRectangle(fill, e.Bounds);
        using var tabFont = new Font(Font, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, managementTabs.TabPages[e.Index].Text, tabFont, e.Bounds,
            selected ? Color.FromArgb(19, 70, 57) : Color.FromArgb(88, 103, 105), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        if (selected) { using var pen = new Pen(Color.FromArgb(19, 111, 85), 3); e.Graphics.DrawLine(pen, e.Bounds.Left + 12, e.Bounds.Bottom - 2, e.Bounds.Right - 12, e.Bounds.Bottom - 2); }
    }
    private void SessionEnded(object? sender, EventArgs e)
    {
        if (_closed || IsDisposed || Disposing) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(() => { if (!IsDisposed) Close(); })); }
            catch (InvalidOperationException) when (IsDisposed || Disposing || !IsHandleCreated) { }
        }
        else Close();
    }
    protected override void OnFormClosing(FormClosingEventArgs e) { ReleaseResources(); base.OnFormClosing(e); }
    private void ReleaseResources()
    {
        if (_closed) return;
        _closed = true; CancelRequest();
        _exportRequest?.Cancel(); _pdf?.Dispose();
        foreach (var tab in _tabs) tab.Snapshot = null;
        if (_service is not null) { _service.SessionEnded -= SessionEnded; _service.Dispose(); }
    }
}

