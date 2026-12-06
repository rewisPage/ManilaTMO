using System.ComponentModel;
using System.Globalization;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class TicketEditForm : Form
{
    public event EventHandler? TicketConfirmed;
    private readonly ITicketEntryService? _service;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly Dictionary<string, CancellationTokenSource> _lookups = new();
    private readonly BindingList<TicketChargeRow> _charges = new();
    private IReadOnlyList<GeographicOption> _barangays = [];
    private TicketCreateRequest? _reviewed, _submitted;
    private TicketPhotoSelection? _photo;
    private bool _hasStoredPhoto;
    private bool _closed, _cleaned, _loading, _busy, _dirty, _complete, _uncertain;
    private int _page = 1, _pages = 1, _revision, _blockedRevision = -1, _catalogVersion;
    private string _catalogQuery = "";
    private bool Alive => !_closed && !IsDisposed && !Disposing && _service?.IsCurrent == true;
    private bool Pending => _uncertain || _service?.RequiresReconciliation == true;
    private bool Frozen => _busy || Pending || _complete;
    private DriverRecord? Driver => driverComboBox.SelectedItem as DriverRecord;
    private VehicleRecord? Vehicle => vehicleComboBox.SelectedItem as VehicleRecord;
    private TrafficEnforcerRecord? Enforcer => enforcerComboBox.SelectedItem as TrafficEnforcerRecord;
    private ViolationRecord? CatalogSelection => !_closed && catalogGrid.CurrentCell is { RowIndex: >= 0 } cell
        && cell.RowIndex < catalogBindingSource.Count ? catalogBindingSource[cell.RowIndex] as ViolationRecord : null;

    public TicketEditForm()
    {
        InitializeComponent();
        catalogGrid.AutoGenerateColumns = chargesGrid.AutoGenerateColumns = false;
    }

    public TicketEditForm(ITicketEntryService service) : this()
    {
        _service = service;
        service.SessionEnded += SessionEnded;
        chargesBindingSource.DataSource = _charges;
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        var encoder = _service?.Encoder;
        if (!Alive || encoder is null) { Enabled = false; BeginInvoke(new Action(Close)); return; }
        _loading = true;
        DateTime now = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(8)).DateTime;
        datePicker.Value = now; timePicker.Value = now;
        encoderLabel.Text = $"Encoding personnel: {encoder.DisplayName} | {encoder.PersonnelNumber}";
        _loading = false;
        UpdateState();
        // Separate operations: a failed catalog lookup does not prevent geography retry.
        await LoadBarangaysAsync();
        await LoadCatalogAsync(1);
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (_service is not null && !Alive) Close();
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

    private void Changed(object? sender, EventArgs e)
    {
        if (_loading || _closed) return;
        _dirty = true; _revision++; _reviewed = null;
        UpdateState();
    }

    private void InvalidateLookup(string key)
    {
        if (_lookups.Remove(key, out var previous)) { previous.Cancel(); previous.Dispose(); }
    }

    private async Task LookupAsync<T>(string key, Func<CancellationToken, Task<TicketLookupResult<T>>> action,
        Action<T> apply)
    {
        if (!Alive || Frozen) return;
        InvalidateLookup(key);
        var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        _lookups[key] = cancellation;
        statusLabel.Text = "Loading choices…"; UpdateState();
        try
        {
            var result = await action(cancellation.Token);
            if (!Alive || Frozen || !_lookups.TryGetValue(key, out var current) || !ReferenceEquals(current, cancellation)) return;
            if (result.Success && result.Value is not null) { apply(result.Value); }
            else statusLabel.Text = result.Message;
        }
        finally
        {
            if (_lookups.TryGetValue(key, out var current) && ReferenceEquals(current, cancellation))
                _lookups.Remove(key);
            cancellation.Dispose();
            if (Alive) UpdateState();
        }
    }

    private void personQueryChanged(object? sender, EventArgs e)
    {
        string key = sender == licenseTextBox ? "driver" : sender == plateTextBox ? "vehicle" : "enforcer";
        InvalidateLookup(key);
        ComboBox combo = key == "driver" ? driverComboBox : key == "vehicle" ? vehicleComboBox : enforcerComboBox;
        combo.DataSource = null; combo.Items.Clear();
        personSelected(sender, e); Changed(sender, e);
    }

    private void personSelected(object? sender, EventArgs e)
    {
        driverDetailsLabel.Text = Driver is { } d ? $"Driver: {d.DisplayName} | {d.LicenseNumber} | {d.LicenseTypeName}" : "No driver selected.";
        vehicleDetailsLabel.Text = Vehicle is { } v ? $"{v.VehicleType} · {v.VehicleMake} · {v.VehicleColor}\r\nRegistered owner: {v.OwnerName} | {v.OwnerLicenseNumber} ({v.OwnerStatus})" : "No vehicle selected. Driver and registered owner may be different people.";
        enforcerDetailsLabel.Text = Enforcer is { } en ? $"Enforcer: {en.FullName} | Badge {en.BadgeNumber}" : "No enforcer selected.";
        Changed(sender, e);
    }

    private static void BindChoices<T>(ComboBox combo, IEnumerable<T> choices, string display)
    {
        combo.DisplayMember = display;
        combo.DataSource = choices.ToList();
        combo.SelectedIndex = -1;
    }

    private async void driverSearchButton_Click(object? sender, EventArgs e)
    {
        if (Frozen || !Alive) return;
        driverComboBox.DataSource = null;
        string query = licenseTextBox.Text;
        await LookupAsync("driver", t => _service!.FindDriversAsync(query, t), rows =>
        {
            BindChoices(driverComboBox, rows.Where(x => x.IsActive), nameof(DriverRecord.DisplayName));
            statusLabel.Text = driverComboBox.Items.Count == 0 ? "No active driver found. Register/correct the record in Main → Drivers, then search again." : "Select the violating driver.";
        });
    }

    private async void vehicleSearchButton_Click(object? sender, EventArgs e)
    {
        if (Frozen || !Alive) return;
        vehicleComboBox.DataSource = null;
        string query = plateTextBox.Text;
        await LookupAsync("vehicle", t => _service!.FindVehiclesAsync(query, t), rows =>
        {
            BindChoices(vehicleComboBox, rows.Where(x => x.IsActive), nameof(VehicleRecord.PlateNumber));
            statusLabel.Text = vehicleComboBox.Items.Count == 0 ? "No active vehicle found. Register/correct the record in Main → Vehicles, then search again." : "Select the vehicle; its owner does not replace the violating driver.";
        });
    }

    private async void enforcerSearchButton_Click(object? sender, EventArgs e)
    {
        if (Frozen || !Alive) return;
        enforcerComboBox.DataSource = null;
        string badge = badgeTextBox.Text, name = enforcerNameTextBox.Text;
        await LookupAsync("enforcer", t => _service!.FindEnforcersAsync(badge, name, t), rows =>
        {
            BindChoices(enforcerComboBox, rows.Where(x => x.IsActive), nameof(TrafficEnforcerRecord.FullName));
            statusLabel.Text = enforcerComboBox.Items.Count == 0 ? "No active enforcer found. Register/correct the record in Main → Traffic Enforcers, then search again." : "Select the issuing traffic enforcer.";
        });
    }

    private Task LoadBarangaysAsync() => LookupAsync("geography", t => _service!.ManilaBarangaysAsync(t), rows =>
    {
        _barangays = rows; FilterBarangays();
        statusLabel.Text = $"{rows.Count} Manila barangays loaded. Select the incident barangay.";
    });
    private async void geographyRetryButton_Click(object? sender, EventArgs e) => await LoadBarangaysAsync();
    private void barangayFilterTextBox_TextChanged(object? sender, EventArgs e) => FilterBarangays();
    private void FilterBarangays()
    {
        BindChoices(barangayComboBox, _barangays.Where(x => x.Name.Contains(barangayFilterTextBox.Text.Trim(), StringComparison.CurrentCultureIgnoreCase)), nameof(GeographicOption.Name));
        Changed(this, EventArgs.Empty);
    }

    private void catalogTextBox_TextChanged(object? sender, EventArgs e)
    {
        InvalidateLookup("catalog");
        _catalogVersion++;
        catalogBindingSource.DataSource = new List<ViolationRecord>();
        _page = _pages = 1; pageLabel.Text = "Search to load matching violations."; UpdateState();
    }
    private async void catalogSearchButton_Click(object? sender, EventArgs e)
    { _catalogQuery = catalogTextBox.Text; await LoadCatalogAsync(1); }
    private async void catalogClearButton_Click(object? sender, EventArgs e)
    { catalogTextBox.Clear(); _catalogQuery = ""; await LoadCatalogAsync(1); }
    private async void previousPageButton_Click(object? sender, EventArgs e) => await LoadCatalogAsync(_page - 1);
    private async void nextPageButton_Click(object? sender, EventArgs e) => await LoadCatalogAsync(_page + 1);
    private async Task LoadCatalogAsync(int page)
    {
        if (!Alive || Frozen || page < 1) return;
        catalogBindingSource.DataSource = new List<ViolationRecord>();
        string query = _catalogQuery;
        int version = ++_catalogVersion, retryPage = 0;
        await LookupAsync("catalog", t => _service!.FindViolationsAsync(query, page, token: t), result =>
        {
            if (result.Page > result.Pages)
            {
                retryPage = result.Pages;
                statusLabel.Text = "The catalog changed. Loading the last available page…";
                return;
            }
            _page = result.Page; _pages = result.Pages;
            catalogBindingSource.DataSource = result.Rows.Where(x => x.IsActive).ToList();
            catalogGrid.ClearSelection(); catalogGrid.CurrentCell = null;
            pageLabel.Text = $"Page {_page} of {_pages} · {result.Total} active matches";
            statusLabel.Text = "Select a definition to read its complete designation. Offense tiers are selected manually.";
        });
        if (retryPage > 0 && version == _catalogVersion && Alive && !Frozen) await LoadCatalogAsync(retryPage);
    }
    private void catalogGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_closed || IsDisposed || Disposing || catalogDetailsTextBox is null) return;
        catalogDetailsTextBox.Text = CatalogSelection is { } row
            ? $"{row.ViolationCode} — {row.ViolationName}\r\nCurrent fine: PHP {row.FineAmount:N2}\r\n{row.ViolationDescription}"
            : "Select a catalog row to view its full name, description and current fine.";
        UpdateState();
    }
    private void addChargeButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || Frozen || _lookups.ContainsKey("catalog") || CatalogSelection is not { IsActive: true } row) return;
        if (_charges.Any(x => x.ViolationID == row.ViolationID)) { statusLabel.Text = "This violation is already included."; return; }
        _charges.Add(new(row.ViolationID, row.ViolationCode, row.ViolationName, row.FineAmount));
        Changed(sender, e); UpdateTotal();
    }
    private void removeChargeButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || Frozen || chargesGrid.CurrentRow?.DataBoundItem is not TicketChargeRow row) return;
        _charges.Remove(row); Changed(sender, e); UpdateTotal();
    }
    private void UpdateTotal() => totalLabel.Text = $"Total fine: PHP {_charges.Sum(x => x.FineAmount):N2} ({_charges.Count} charge(s))";

    private TicketCreateRequest? Review(bool focusErrors)
    {
        if (!Alive || Frozen) return null;
        errorProvider.Clear();
        int.TryParse((barangayComboBox.SelectedItem as GeographicOption)?.Code, out int location);
        DateTime incident = DateTime.SpecifyKind(datePicker.Value.Date.Add(timePicker.Value.TimeOfDay), DateTimeKind.Unspecified);
        var request = new TicketCreateRequest(ticketNumberTextBox.Text, Driver?.DriverID ?? 0, Vehicle?.VehicleID ?? 0,
            Enforcer?.TrafficEnforcerID ?? 0, incident, location, streetTextBox.Text,
            plateConfiscatedCheckBox.Checked, towedCheckBox.Checked, impoundedCheckBox.Checked, remarksTextBox.Text,
            _charges.Select(x => new TicketChargeSelection(x.ViolationID, x.ViolationName, x.FineAmount)).ToArray(), _photo);
        _reviewed = TicketService.Validate(request, DateTimeOffset.UtcNow, out var errors);
        if (_reviewed is null)
        {
            reviewTextBox.Text = "Complete the required fields before saving. Your entries are retained.\r\n\r\n"
                + string.Join("\r\n", errors.Select(x => $"{FieldLabel(x.Key)}: {x.Value}"));
            ShowErrors(errors, focusErrors); UpdateState(); return null;
        }
        var r = _reviewed;
        reviewTextBox.Text = $"PHYSICAL TICKET: {r.TicketNumber}\r\n\r\n{driverDetailsLabel.Text}\r\nVehicle: {Vehicle!.PlateNumber}\r\n{vehicleDetailsLabel.Text}\r\n{enforcerDetailsLabel.Text}\r\n{encoderLabel.Text}\r\n\r\nIncident (Manila time): {r.ViolationDateTime:dd MMM yyyy HH:mm:ss}\r\nNCR · City of Manila · {barangayComboBox.Text}\r\n{r.StreetLandmark}\r\n\r\nCHARGES\r\n"
            + string.Join("\r\n", _charges.Select(x => $"{x.ViolationCode} — {x.ViolationName} — PHP {x.FineAmount:N2}"))
            + $"\r\n\r\nTOTAL: PHP {_charges.Sum(x => x.FineAmount):N2}\r\nPlate confiscated: {YesNo(r.PlateConfiscated)} | Towed: {YesNo(r.Towed)} | Impounded: {YesNo(r.Impounded)}\r\nRemarks: {r.Remarks ?? "None"}";
        reviewTextBox.AppendText("\r\n\r\nPhoto: " + (_photo is null ? "None (optional)" : $"{_photo.DisplayName} · {_photo.ByteLength:N0} bytes · {_photo.Width} × {_photo.Height}"));
        statusLabel.Text = _blockedRevision == _revision ? "Correct the reported conflict before saving again, or check the ticket number." : "Review these details before saving. No ticket has been saved yet.";
        UpdateState(); return r;
    }
    private static string YesNo(bool value) => value ? "Yes" : "No";
    private static string FieldLabel(string field) => field switch
    {
        "TicketNumber" => "Ticket number", "DriverID" => "Violating driver", "VehicleID" => "Vehicle",
        "TrafficEnforcerID" => "Traffic enforcer", "GeographicLocationID" => "Manila barangay",
        "ViolationDateTime" => "Incident date/time", "StreetLandmark" => "Street / road / landmark", _ => field
    };
    private void ShowErrors(IReadOnlyDictionary<string, string>? errors, bool focus)
    {
        Control? first = null;
        if (errors is not null)
            foreach (var error in errors)
            {
                Control control = error.Key switch
                {
                    "TicketNumber" => ticketNumberTextBox, "DriverID" => driverComboBox, "VehicleID" => vehicleComboBox,
                    "TrafficEnforcerID" => enforcerComboBox, "GeographicLocationID" => barangayComboBox,
                    "ViolationDateTime" => datePicker, "StreetLandmark" => streetTextBox, "Remarks" => remarksTextBox,
                    "Charges" => chargesGrid, "Photo" => choosePhotoButton, _ => reviewTextBox
                };
                errorProvider.SetError(control, error.Value); first ??= control;
            }
        if (focus && first is not null)
        {
            Control? parent = first;
            while (parent is not null && parent is not TabPage) parent = parent.Parent;
            if (parent is TabPage tab) tabs.SelectedTab = tab;
            first.Focus();
        }
    }
    private void tabs_SelectedIndexChanged(object? sender, EventArgs e)
    { if (tabs.SelectedTab == reviewTab && Alive && !Frozen) Review(false); UpdateState(); }
    private void backButton_Click(object? sender, EventArgs e) { if (!_busy && tabs.SelectedIndex > 0) tabs.SelectedIndex--; }
    private void nextButton_Click(object? sender, EventArgs e)
    {
        if (_busy) return;
        if (tabs.SelectedTab != reviewTab) tabs.SelectedIndex++;
        else if (!Frozen) Review(true);
    }

    private async void saveButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || Frozen || _blockedRevision == _revision) return;
        var request = _reviewed ?? Review(true);
        if (request is null) return;
        _submitted = request; _busy = true; UpdateState(); statusLabel.Text = "Saving ticket…";
        var result = await _service!.CreateAsync(request, _lifetime.Token);
        if (!Alive) return;
        _busy = false; _uncertain = result.RequiresReconciliation || _service.RequiresReconciliation;
        statusLabel.Text = result.Message;
        if (result.Success && result.Receipt is { } receipt) Complete(receipt, "Saved successfully.");
        else if (result.Status == TicketSaveStatus.SessionEnded) { _closed = true; Close(); return; }
        else if (result.Status == TicketSaveStatus.Conflict)
        { _blockedRevision = _revision; _reviewed = null; ShowErrors(result.Errors, true); }
        else if (result.Status == TicketSaveStatus.ValidationFailure)
        { _reviewed = null; ShowErrors(result.Errors, true); }
        if (result.Photo is not null) ShowPhotoResult(result.Photo, result.Success);
        UpdateState();
    }

    private async void checkSavedButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || _complete) return;
        var request = Pending ? _submitted : _reviewed ?? Review(true);
        if (request is null) return;
        _submitted = request; _busy = true; UpdateState(); statusLabel.Text = "Checking the saved ticket number…";
        var result = await _service!.ReconcileAsync(request, _lifetime.Token);
        if (!Alive) return;
        _busy = false;
        _uncertain = result.Status is TicketReconciliationStatus.Unresolved or TicketReconciliationStatus.Busy || _service.RequiresReconciliation;
        statusLabel.Text = result.Message;
        if (result.Status == TicketReconciliationStatus.Matching && result.Receipt is { } receipt)
            Complete(receipt, result.IsDeleted ? "Matching ticket is deleted. Its number remains reserved." : "Matching stored ticket found. This does not identify which identical request created it.", !result.IsDeleted);
        else if (result.Status == TicketReconciliationStatus.Absent)
        { _submitted = null; _reviewed = null; _blockedRevision = -1; Review(false); statusLabel.Text = "No ticket found. Review the retained entries and choose Save to retry."; }
        else if (result.Status == TicketReconciliationStatus.Conflict)
        { _blockedRevision = _revision; _reviewed = null; }
        else if (result.Status == TicketReconciliationStatus.SessionEnded) { _closed = true; Close(); return; }
        if (result.Photo is not null) ShowPhotoResult(result.Photo, result.Status == TicketReconciliationStatus.Matching);
        UpdateState();
    }
    private void Complete(TicketSaveReceipt receipt, string message, bool notify = true)
    {
        bool first = !_complete;
        _complete = true; _dirty = false; _uncertain = false;
        _hasStoredPhoto = receipt.PhotoRelativePath is not null;
        reviewTextBox.Text = $"{message}\r\n\r\nTicket: {receipt.TicketNumber}\r\nEncoded by personnel ID: {receipt.EncodedByPersonnelID}\r\nEncoded (Manila): {receipt.EncodedAt:dd MMM yyyy HH:mm:ss}\r\n\r\n"
            + string.Join("\r\n", receipt.Charges.Select(x => $"{x.ViolationNameAtRecording} — PHP {x.FineAmountAtRecording:N2}"))
            + $"\r\n\r\n{receipt.Charges.Count} charge(s) · Total: PHP {receipt.TotalFine:N2}\r\n\r\nChoose Close when finished.";
        tabs.SelectedTab = reviewTab; statusLabel.Text = message;
        if (first && notify && !receipt.IsVerificationOnly && Alive) TicketConfirmed?.Invoke(this, EventArgs.Empty);
    }

    private void UpdateState()
    {
        if (_closed || tabs is null || saveButton is null) return;
        bool edit = Alive && !Frozen;
        peopleLayout.Enabled = placeLayout.Enabled = chargesLayout.Enabled = edit;
        choosePhotoButton.Enabled = edit && _service is ITicketPhotoEntryService;
        removePhotoButton.Enabled = edit && _photo is not null;
        checkPhotoButton.Enabled = Alive && !_busy && _complete && _hasStoredPhoto && _service is ITicketPhotoEntryService;
        driverSearchButton.Enabled = edit && !_lookups.ContainsKey("driver");
        vehicleSearchButton.Enabled = edit && !_lookups.ContainsKey("vehicle");
        enforcerSearchButton.Enabled = edit && !_lookups.ContainsKey("enforcer");
        geographyRetryButton.Enabled = edit && !_lookups.ContainsKey("geography");
        bool catalogReady = edit && !_lookups.ContainsKey("catalog");
        catalogSearchButton.Enabled = catalogClearButton.Enabled = catalogReady;
        previousPageButton.Enabled = catalogReady && _page > 1;
        nextPageButton.Enabled = catalogReady && _page < _pages;
        addChargeButton.Enabled = catalogReady && CatalogSelection is { IsActive: true };
        saveButton.Enabled = edit && _reviewed is not null && _blockedRevision != _revision;
        checkSavedButton.Enabled = Alive && !_busy && !_complete && (Pending ? _submitted is not null : _reviewed is not null);
        backButton.Enabled = !_busy && tabs.SelectedIndex > 0;
        nextButton.Enabled = !_busy && (tabs.SelectedTab != reviewTab || (!Frozen && _reviewed is null));
        nextButton.Text = tabs.SelectedTab == reviewTab && _reviewed is null && !Frozen ? "Correct &fields" : "&Next";
        cancelButton.Enabled = !_busy;
        cancelButton.Text = _complete ? "&Close" : Pending ? "Hide &draft" : "&Cancel";
    }
    private void searchTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        (sender == licenseTextBox ? driverSearchButton : sender == plateTextBox ? vehicleSearchButton :
            sender == catalogTextBox ? catalogSearchButton : enforcerSearchButton).PerformClick();
    }
    private void cancelButton_Click(object? sender, EventArgs e) => Close();
    private async void choosePhotoButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || Frozen) return;
        if (photoDialog.ShowDialog(this) == DialogResult.OK) await SelectPhotoAsync(photoDialog.FileName);
    }
    // The dialog and automated UI checks share the same selection path.
    internal async Task SelectPhotoAsync(string? path)
    {
        if (path is null || !Alive || Frozen || _service is not ITicketPhotoEntryService service) return;
        _busy = true; UpdateState(); photoStatusLabel.Text = "Validating photograph…";
        try
        {
            var result = await service.CapturePhotoAsync(path, _lifetime.Token);
            if (!Alive) return;
            if (result.Success && result.Selection is { } selected)
            {
                SetPhotoPreview(selected); _photo = selected; Changed(this, EventArgs.Empty);
            }
            photoStatusLabel.Text = result.Message;
        }
        catch (Exception) { if (Alive) photoStatusLabel.Text = "Photo preview could not be loaded. The previous selection is retained."; }
        finally { if (Alive) { _busy = false; UpdateState(); } }
    }
    private void removePhotoButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || Frozen) return;
        SetPhotoPreview(null); _photo = null; Changed(sender, e);
        photoStatusLabel.Text = "No photograph attached. This field is optional.";
    }
    private async void checkPhotoButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || !_complete || _service is not ITicketPhotoEntryService service) return;
        _busy = true; UpdateState();
        try
        {
            var result = await service.CheckPhotoAsync(_lifetime.Token);
            if (Alive) ShowPhotoResult(result, true);
        }
        catch (Exception) { if (Alive) photoStatusLabel.Text = "The saved ticket remains valid. Its photograph could not be checked."; }
        finally { if (Alive) { _busy = false; UpdateState(); } }
    }
    private void ShowPhotoResult(TicketPhotoResult result, bool confirmed)
    {
        photoStatusLabel.Text = result.Message;
        if (confirmed)
        {
            try { SetPhotoPreview(result.Selection); }
            catch (Exception)
            {
                SetPhotoPreview(null);
                result = new(TicketPhotoAvailability.Unavailable, "Ticket confirmed. The photograph preview is unavailable.");
                photoStatusLabel.Text = result.Message;
            }
            reviewTextBox.AppendText("\r\n\r\nPhotograph: " + result.Message);
            statusLabel.Text = result.Availability is TicketPhotoAvailability.Pending or TicketPhotoAvailability.Unavailable
                ? "Ticket confirmed. " + result.Message : statusLabel.Text;
        }
    }
    private void SetPhotoPreview(TicketPhotoSelection? photo)
    {
        Image? preview = null, review = null;
        try
        {
            if (photo is not null)
            {
                using var content = new MemoryStream(photo.CopyContent(), false);
                using var source = Image.FromStream(content);
                double scale = Math.Min(1d, 1200d / Math.Max(source.Width, source.Height));
                var bitmap = new Bitmap(Math.Max(1, (int)(source.Width * scale)), Math.Max(1, (int)(source.Height * scale)));
                try { using var graphics = Graphics.FromImage(bitmap); graphics.DrawImage(source, new Rectangle(Point.Empty, bitmap.Size)); preview = bitmap; }
                catch { bitmap.Dispose(); throw; }
                review = (Image)preview.Clone();
            }
            var previous = photoPictureBox.Image; var previousReview = reviewPhotoPictureBox.Image;
            photoPictureBox.Image = preview; reviewPhotoPictureBox.Image = review;
            preview = review = null; previous?.Dispose(); previousReview?.Dispose();
            reviewPhotoPictureBox.Visible = photo is not null;
            reviewLayout.RowStyles[1].Height = photo is null ? 0 : 150;
            photoDetailsLabel.Text = photo is null ? "No photo preview." : $"{photo.DisplayName}\r\n{photo.Extension.ToUpperInvariant()[1..]} · {photo.ByteLength:N0} bytes · {photo.Width} × {photo.Height} pixels";
        }
        finally { preview?.Dispose(); review?.Dispose(); }
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive && e.CloseReason == CloseReason.UserClosing)
        {
            if (_busy) { e.Cancel = true; statusLabel.Text = "Wait for the save/check result before closing. Logout remains available."; return; }
            if (Pending)
            {
                e.Cancel = true;
                if (MessageBox.Show(this, "The save outcome is unresolved. Hide this draft and choose Driver Violations, then New Ticket to resume it? Do not encode it under another number.",
                    "Unresolved ticket", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes) Hide();
                return;
            }
            if (_dirty && MessageBox.Show(this, "Discard this unsaved ticket draft?", "Ticket Entry", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) { e.Cancel = true; return; }
        }
        _closed = true; _lifetime.Cancel(); base.OnFormClosing(e);
    }
    private void ReleaseResources()
    {
        if (_cleaned) return;
        _cleaned = _closed = true; _lifetime.Cancel();
        foreach (var lookup in _lookups.Values) lookup.Cancel();
        if (_service is not null) { _service.SessionEnded -= SessionEnded; _service.Dispose(); }
        _reviewed = _submitted = null;
        _photo = null; photoPictureBox.Image?.Dispose(); reviewPhotoPictureBox.Image?.Dispose();
        photoPictureBox.Image = reviewPhotoPictureBox.Image = null;
        _lifetime.Dispose();
    }
}
