using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class TicketUpdateForm : Form
{
    private readonly ITicketUpdateService? _service;
    private readonly int _ticketID;
    private readonly CancellationTokenSource _lifetime = new();
    private readonly BindingList<TicketUpdateCharge> _charges = new();
    private TicketEditSnapshot? _snapshot;
    private TicketPhotoSelection? _photo;
    private bool _busy, _loading, _dirty, _closed;
    private int _generation, _catalogPage = 1, _catalogPages = 1;
    private string _catalogQuery = "";
    private sealed record Choice(int ID, string Text) { public override string ToString() => Text; }
    private bool Alive => !_closed && !IsDisposed && !Disposing && _service?.IsCurrent == true;
    private bool Pending => _service?.RequiresReconciliation == true;
    public event EventHandler? TicketConfirmed;
    internal Func<bool>? ConfirmDiscard { get; set; }
    public TicketUpdateForm() => InitializeComponent();
    public TicketUpdateForm(ITicketUpdateService service, int ticketID) : this()
    {
        _service = service; _ticketID = ticketID; service.SessionEnded += SessionEnded;
        chargesBindingSource.DataSource = _charges;
    }
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Close(); return; }
        await ReloadAsync();
    }
    protected override void OnActivated(EventArgs e) { base.OnActivated(e); if (_service is not null && !Alive) Close(); }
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
    private async Task RunAsync(Func<Task> action)
    {
        if (!Alive || _busy) return;
        _busy = true; UpdateState();
        try { await action(); }
        catch (OperationCanceledException) { if (Alive) statusLabel.Text = "Operation cancelled."; }
        catch (Exception) { if (Alive) statusLabel.Text = "Operation could not finish. Check the connection and saved result before retrying."; }
        finally { _busy = false; if (Alive) UpdateState(); }
    }
    private async Task ReloadAsync()
    {
        if (Pending) return;
        await RunAsync(async () =>
        {
            int generation = ++_generation;
            statusLabel.Text = "Loading ticket...";
            var result = await _service!.LoadAsync(_ticketID, _lifetime.Token);
            if (!Alive || generation != _generation) return;
            if (result.Snapshot is not { } s || result.Status != TicketUpdateStatus.Success)
            { _snapshot = null; statusLabel.Text = result.Message; return; }
            BindSnapshot(s);
            var geography = await _service.ManilaBarangaysAsync(_lifetime.Token);
            if (!Alive || generation != _generation) return;
            _loading = true;
            if (geography.Success && geography.Value is { } rows)
            {
                var choices = rows.Select(g => new Choice(int.Parse(g.Code, System.Globalization.CultureInfo.InvariantCulture), g.Name)).ToList();
                SetChoices(barangayComboBox, choices, s.Header.Fields.GeographicLocationID,
                    s.Display?.Barangay ?? $"Barangay {s.Header.Fields.GeographicLocationID}");
            }
            _loading = false;
            await CatalogAsync(1);
            if (!Alive || generation != _generation) return;
            var photo = await _service.PreviewAsync(_lifetime.Token);
            if (!Alive || generation != _generation) return;
            ShowPhoto(photo.Selection); photoStatusLabel.Text = photo.Message;
            statusLabel.Text = geography.Success ? "Edit the ticket, review the final charges, then Save Changes." : geography.Message + " Reload to retry barangay choices.";
        });
    }
    private static void SetChoices(ComboBox combo, IEnumerable<Choice> rows, int selected, string fallback)
    {
        var choices = rows.GroupBy(c => c.ID).Select(g => g.First()).ToList();
        if (!choices.Any(c => c.ID == selected)) choices.Insert(0, new(selected, fallback));
        combo.DataSource = choices; combo.SelectedItem = choices.First(c => c.ID == selected);
    }
    private void BindSnapshot(TicketEditSnapshot s)
    {
        _loading = true; _snapshot = s; _photo = null; _dirty = false;
        var h = s.Header; var f = h.Fields;
        historyTextBox.Text = $"Ticket {h.TicketNumber} | ID {h.TicketID}\r\nOriginal encoder: {s.Display?.Encoder ?? h.EncodedByPersonnelID.ToString()} | Encoded: {h.EncodedAt:yyyy-MM-dd HH:mm:ss}";
        SetChoices(driverComboBox, [], f.DriverID, s.Display?.Driver ?? $"Driver {f.DriverID}");
        SetChoices(vehicleComboBox, [], f.VehicleID, s.Display?.Vehicle ?? $"Vehicle {f.VehicleID}");
        SetChoices(enforcerComboBox, [], f.TrafficEnforcerID, s.Display?.Enforcer ?? $"Enforcer {f.TrafficEnforcerID}");
        SetChoices(barangayComboBox, [], f.GeographicLocationID, s.Display?.Barangay ?? $"Barangay {f.GeographicLocationID}");
        incidentPicker.Value = f.ViolationDateTime;
        streetTextBox.Text = f.StreetLandmark; remarksTextBox.Text = f.Remarks ?? "";
        plateCheckBox.Checked = f.PlateConfiscated; towedCheckBox.Checked = f.Towed; impoundedCheckBox.Checked = f.Impounded;
        _charges.Clear(); foreach (var charge in TicketUpdateRequest.From(s).Charges) _charges.Add(charge);
        photoActionComboBox.SelectedIndex = 0;
        _loading = false; Review();
    }
    private void Changed(object? sender, EventArgs e) { if (!_loading && !_closed) { _dirty = true; Review(); UpdateState(); } }
    private TicketUpdateRequest Draft()
    {
        var prior = _snapshot!.Header.Fields;
        // Preserve NULL and untouched original text rather than round-tripping display normalization.
        string? remarks = remarksTextBox.Text == (prior.Remarks ?? "") ? prior.Remarks : remarksTextBox.Text;
        var fields = new TicketEditableFields(((Choice)driverComboBox.SelectedItem!).ID, ((Choice)vehicleComboBox.SelectedItem!).ID,
            ((Choice)enforcerComboBox.SelectedItem!).ID, DateTime.SpecifyKind(incidentPicker.Value, DateTimeKind.Unspecified),
            ((Choice)barangayComboBox.SelectedItem!).ID, streetTextBox.Text, plateCheckBox.Checked, towedCheckBox.Checked,
            impoundedCheckBox.Checked, remarks);
        var action = (TicketPhotoAction)Math.Max(0, photoActionComboBox.SelectedIndex);
        return new(fields, _charges.ToArray(), action, action is TicketPhotoAction.Add or TicketPhotoAction.Replace ? _photo : null);
    }
    private void Review()
    {
        totalLabel.Text = $"Final recorded total: PHP {_charges.Sum(c => c.Fine):N2} | {_charges.Count} charge(s)";
        if (_snapshot is null) return;
        reviewTextBox.Text = $"Ticket number and original encoder/time remain unchanged.\r\n\r\nDriver: {driverComboBox.SelectedItem}\r\nVehicle: {vehicleComboBox.SelectedItem}\r\nEnforcer: {enforcerComboBox.SelectedItem}\r\nIncident: {incidentPicker.Value:yyyy-MM-dd HH:mm:ss}\r\nLocation: {barangayComboBox.SelectedItem} — {streetTextBox.Text}\r\nPlate confiscated: {plateCheckBox.Checked}; towed: {towedCheckBox.Checked}; impounded: {impoundedCheckBox.Checked}\r\nRemarks: {remarksTextBox.Text}\r\nPhoto action: {photoActionComboBox.SelectedItem}\r\n\r\n"
            + string.Join("\r\n", _charges.Select(c => $"{c.ViolationID}: {c.Name} — PHP {c.Fine:N2} ({c.Pricing})"))
            + $"\r\n\r\n{totalLabel.Text}\r\n\r\nChanges: {ChangeSummary()}\r\nRemoved or replaced photos remain stored. Removing and re-adding a charge uses its current catalog price.";
    }
    private string ChangeSummary()
    {
        var before = _snapshot!.Header.Fields; var request = Draft(); var after = request.Fields;
        var changed = new List<string>();
        if (before.DriverID != after.DriverID) changed.Add("driver");
        if (before.VehicleID != after.VehicleID) changed.Add("vehicle");
        if (before.TrafficEnforcerID != after.TrafficEnforcerID) changed.Add("enforcer");
        if (before.ViolationDateTime != after.ViolationDateTime) changed.Add("incident date/time");
        if (before.GeographicLocationID != after.GeographicLocationID) changed.Add("barangay");
        if (before.StreetLandmark != after.StreetLandmark) changed.Add("street/landmark");
        if (before.PlateConfiscated != after.PlateConfiscated || before.Towed != after.Towed || before.Impounded != after.Impounded) changed.Add("flags");
        if (before.Remarks != after.Remarks) changed.Add("remarks");
        foreach (var charge in _snapshot.Charges.Where(c => !_charges.Any(n => n.RetainedRowID == c.TicketViolationID)))
            changed.Add("remove recorded charge " + charge.ViolationID);
        foreach (var charge in _charges.Where(c => !c.RetainedRowID.HasValue)) changed.Add("add charge " + charge.ViolationID + " at current price");
        if (request.PhotoAction != TicketPhotoAction.Keep) changed.Add("photo: " + request.PhotoAction);
        return changed.Count == 0 ? "none" : string.Join("; ", changed);
    }
    private async void driverSearchButton_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        var r = await _service!.FindDriversAsync(driverQueryTextBox.Text, _lifetime.Token);
        if (Alive && r.Success && r.Value is { } rows && driverComboBox.SelectedItem is Choice selected)
        { _loading = true; SetChoices(driverComboBox, rows.Where(x => x.IsActive).Select(x => new Choice(x.DriverID, x.LicenseNumber + " | " + x.DisplayName)), selected.ID, selected.Text); _loading = false; }
        if (Alive) statusLabel.Text = r.Success ? "Choose an active driver replacement, or keep the current selection." : r.Message;
    });
    private async void vehicleSearchButton_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        var r = await _service!.FindVehiclesAsync(vehicleQueryTextBox.Text, _lifetime.Token);
        if (Alive && r.Success && r.Value is { } rows && vehicleComboBox.SelectedItem is Choice selected)
        { _loading = true; SetChoices(vehicleComboBox, rows.Where(x => x.IsActive).Select(x => new Choice(x.VehicleID, x.PlateNumber + " | " + x.VehicleMake + " | owner: " + x.OwnerName + " | " + x.OwnerLicenseNumber)), selected.ID, selected.Text); _loading = false; }
        if (Alive) statusLabel.Text = r.Success ? "Choose an active vehicle replacement. Driver and registered owner may differ." : r.Message;
    });
    private async void enforcerSearchButton_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        var r = await _service!.FindEnforcersAsync(enforcerQueryTextBox.Text, "", _lifetime.Token);
        if (Alive && r.Success && r.Value is { } rows && enforcerComboBox.SelectedItem is Choice selected)
        { _loading = true; SetChoices(enforcerComboBox, rows.Where(x => x.IsActive).Select(x => new Choice(x.TrafficEnforcerID, x.BadgeNumber + " | " + x.FullName)), selected.ID, selected.Text); _loading = false; }
        if (Alive) statusLabel.Text = r.Success ? "Choose an active enforcer replacement, or keep the current selection." : r.Message;
    });
    private async Task CatalogAsync(int page)
    {
        var r = await _service!.FindViolationsAsync(_catalogQuery, page, _lifetime.Token);
        if (!Alive) return;
        if (r.Success && r.Value is { } p)
        { catalogBindingSource.DataSource = p.Rows.Where(x => x.IsActive).ToList(); _catalogPage = p.Page; _catalogPages = p.Pages; }
        else { catalogBindingSource.DataSource = Array.Empty<ViolationRecord>(); statusLabel.Text = r.Message; }
        catalogPageLabel.Text = $"Page {_catalogPage} of {_catalogPages}";
        catalogGrid.ClearSelection(); catalogGrid.CurrentCell = null;
    }
    private async void catalogSearchButton_Click(object? sender, EventArgs e) => await RunAsync(async () => { _catalogQuery = catalogQueryTextBox.Text; await CatalogAsync(1); });
    private async void previousButton_Click(object? sender, EventArgs e) => await RunAsync(() => CatalogAsync(Math.Max(1, _catalogPage - 1)));
    private async void nextButton_Click(object? sender, EventArgs e) => await RunAsync(() => CatalogAsync(Math.Min(_catalogPages, _catalogPage + 1)));
    private void addButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || Pending || catalogGrid.CurrentRow?.DataBoundItem is not ViolationRecord row) return;
        if (_charges.Any(c => c.ViolationID == row.ViolationID)) { statusLabel.Text = "That violation is already selected."; return; }
        if (_snapshot!.Charges.Any(c => c.ViolationID == row.ViolationID)
            && MessageBox.Show(this, "Re-adding this charge uses its current catalog name and fine, replacing the recorded price. Continue?", "Re-add charge", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _charges.Add(new(row.ViolationID, row.ViolationName, row.FineAmount)); Changed(sender, e);
    }
    private void removeButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || Pending || chargesGrid.CurrentRow?.DataBoundItem is not TicketUpdateCharge charge) return;
        _charges.Remove(charge); Changed(sender, e);
    }
    private async void photoActionChanged(object? sender, EventArgs e)
    {
        if (_loading) return;
        if (photoActionComboBox.SelectedIndex is 0 or 3) _photo = null;
        Changed(sender, e);
        if (photoActionComboBox.SelectedIndex == 3) { ShowPhoto(null); photoStatusLabel.Text = "The association will be removed on Save. The old file is retained."; }
        else if (photoActionComboBox.SelectedIndex == 0) await RunAsync(async () =>
        {
            var result = await _service!.PreviewAsync(_lifetime.Token);
            if (Alive) { ShowPhoto(result.Selection); photoStatusLabel.Text = result.Message; }
        });
    }
    private async void choosePhotoButton_Click(object? sender, EventArgs e)
    {
        using var picker = new OpenFileDialog { Filter = "JPEG / PNG|*.jpg;*.jpeg;*.png", CheckFileExists = true, Multiselect = false };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        await RunAsync(async () =>
        {
            var result = await _service!.CaptureAsync(picker.FileName, _lifetime.Token);
            if (!Alive) return;
            if (result.Success) { _photo = result.Selection; ShowPhoto(_photo); Changed(sender, e); }
            photoStatusLabel.Text = result.Message;
        });
    }
    private void ShowPhoto(TicketPhotoSelection? selection)
    {
        var old = photoPreview.Image; photoPreview.Image = null; old?.Dispose();
        if (selection is null) return;
        using var stream = new MemoryStream(selection.CopyContent()); using var decoded = Image.FromStream(stream);
        photoPreview.Image = new Bitmap(decoded);
    }
    private async void saveButton_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        if (_snapshot is null || Pending) return;
        var result = await _service!.SaveAsync(Draft(), _lifetime.Token);
        if (!Alive) return;
        if (result.Confirmed && result.Snapshot is { } saved) { BindSnapshot(saved); TicketConfirmed?.Invoke(this, EventArgs.Empty); }
        else if (result.Status == TicketUpdateStatus.NoChanges) _dirty = false;
        if (result.Photo is { } photo) { photoStatusLabel.Text = photo.Message; ShowPhoto(photo.Selection); }
        else if (result.Confirmed)
        {
            var preview = await _service.PreviewAsync(_lifetime.Token);
            if (!Alive) return;
            photoStatusLabel.Text = preview.Message; ShowPhoto(preview.Selection);
        }
        statusLabel.Text = result.Message;
    });
    private async void checkButton_Click(object? sender, EventArgs e) => await RunAsync(async () =>
    {
        var result = await _service!.CheckAsync(_lifetime.Token);
        if (!Alive) return;
        if (result.Confirmed && result.Snapshot is { } s) { BindSnapshot(s); TicketConfirmed?.Invoke(this, EventArgs.Empty); }
        if (result.Photo is { } photo) { photoStatusLabel.Text = photo.Message; ShowPhoto(photo.Selection); }
        statusLabel.Text = result.Message;
    });
    private bool DiscardAllowed() => !_dirty || (ConfirmDiscard?.Invoke() ?? MessageBox.Show(this,
        "Discard unsaved ticket changes?", "Ticket changes", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
    private async void reloadButton_Click(object? sender, EventArgs e) { if (!Pending && !_busy && DiscardAllowed()) await ReloadAsync(); }
    private void cancelButton_Click(object? sender, EventArgs e) => Close();
    private void UpdateState()
    {
        if (_closed) return;
        tabs.Enabled = Alive && !_busy && !Pending && _snapshot is not null;
        saveButton.Enabled = tabs.Enabled;
        reloadButton.Enabled = Alive && !_busy && !Pending;
        checkButton.Enabled = Alive && !_busy && _snapshot is not null;
        choosePhotoButton.Enabled = tabs.Enabled && photoActionComboBox.SelectedIndex is 1 or 2;
        previousButton.Enabled = tabs.Enabled && _catalogPage > 1;
        nextButton.Enabled = tabs.Enabled && _catalogPage < _catalogPages;
        cancelButton.Text = Pending || _busy ? "&Hide" : "&Cancel";
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive)
        {
            if (_busy || Pending) { e.Cancel = true; Hide(); }
            else if (!DiscardAllowed()) e.Cancel = true;
        }
        if (!e.Cancel) ReleaseResources();
        base.OnFormClosing(e);
    }
    private void ReleaseResources()
    {
        if (_closed) return; _closed = true; ++_generation; _lifetime.Cancel();
        var old = photoPreview.Image; photoPreview.Image = null; old?.Dispose();
        if (_service is not null) { _service.SessionEnded -= SessionEnded; _service.Dispose(); }
    }
}
