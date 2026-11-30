using System.ComponentModel;
using System.Globalization;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class ViolationEditForm : Form
{
    private readonly ViolationService? _service;
    private readonly CancellationTokenSource _lifetime = new();
    private int? _id;
    private bool _closed, _busy, _loading, _loaded, _dirty, _inactive, _mustReload;
    public event EventHandler? ViolationSaved;
    public ViolationEditForm() => InitializeComponent();
    public ViolationEditForm(ViolationService service, int? id = null) : this() => (_service, _id) = (service, id);
    private bool Alive => !_closed && _service?.IsCurrent == true;
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Enabled = false; BeginInvoke(new Action(Close)); return; }
        await LoadRecordAsync();
    }
    private void Busy(bool busy)
    {
        _busy = busy;
        fieldsPanel.Enabled = !busy && _loaded && !_mustReload;
        saveButton.Enabled = fieldsPanel.Enabled && !_inactive;
        nameTextBox.ReadOnly = descriptionTextBox.ReadOnly = fineTextBox.ReadOnly = _inactive;
        categoryComboBox.Enabled = !_inactive;
        reloadButton.Enabled = !busy;
    }
    private async Task LoadRecordAsync()
    {
        if (!Alive || _busy) return;
        _loading = true; _loaded = false; Busy(true); errorProvider.Clear(); statusLabel.Text = "Loading violation…";
        try
        {
            if (_id is null && _mustReload)
            {
                var found = await _service!.FindCodeAsync(codeTextBox.Text, _lifetime.Token);
                if (!Alive) return;
                if (!found.Success) { statusLabel.Text = found.Message; return; }
                _id = found.Value?.ViolationID;
            }
            ViolationRecord? row = null;
            if (_id is int id)
            {
                var result = await _service!.LoadAsync(id, _lifetime.Token);
                if (!Alive) return;
                if (!result.Success) { statusLabel.Text = result.Message; return; }
                row = result.Value!;
            }
            string retainedCategory = categoryComboBox.Text;
            categoryComboBox.Items.Clear(); categoryComboBox.Items.AddRange(ViolationService.Categories.Cast<object>().ToArray());
            if (row is not null)
            {
                codeTextBox.Text = row.ViolationCode; nameTextBox.Text = row.ViolationName;
                descriptionTextBox.Text = row.ViolationDescription.ReplaceLineEndings("\r\n"); fineTextBox.Text = row.FineAmount.ToString("F2", CultureInfo.InvariantCulture);
                if (!categoryComboBox.Items.Contains(row.Category)) categoryComboBox.Items.Add(row.Category);
                categoryComboBox.SelectedItem = row.Category;
            }
            else if (!_mustReload)
            {
                codeTextBox.Clear(); nameTextBox.Clear(); descriptionTextBox.Clear(); fineTextBox.Clear(); categoryComboBox.SelectedIndex = -1;
            }
            else categoryComboBox.SelectedItem = retainedCategory;
            _inactive = row is { IsActive: false };
            codeTextBox.ReadOnly = row?.HasCharges == true || _inactive;
            metadataLabel.Text = row is null ? "New definition · Required fields are marked *" :
                $"Violation #{row.ViolationID} · {row.Status} · Created {row.CreatedAt:dd MMM yyyy HH:mm} · Updated {row.UpdatedAt?.ToString("dd MMM yyyy HH:mm") ?? "—"}";
            statusLabel.Text = _inactive ? "Inactive definition: view only. Historical charges remain accessible." :
                row?.HasCharges == true ? "Referenced code is protected. Current name, description, category and fine may be edited." : "Enter the catalog definition. No official penalty verification is implied.";
            _loaded = true; _mustReload = false; _dirty = false;
        }
        finally { if (Alive) { _loading = false; Busy(false); } }
    }
    private void edited(object? sender, EventArgs e) { if (!_loading) _dirty = true; }
    private async void saveButton_Click(object? sender, EventArgs e)
    {
        if (!Alive || _busy || !_loaded || _inactive || _mustReload) return;
        errorProvider.Clear();
        if (!ViolationService.TryParseFine(fineTextBox.Text, out decimal fine))
        {
            errorProvider.SetError(fineTextBox, "Enter 0 to 9999999999.99 using a decimal point and at most two decimal places.");
            statusLabel.Text = "Correct the current fine; no rounding or currency symbols are accepted."; return;
        }
        var edit = new ViolationEdit(codeTextBox.Text, nameTextBox.Text, descriptionTextBox.Text, categoryComboBox.Text, fine);
        Busy(true); statusLabel.Text = "Saving violation…";
        var result = _id is null ? await _service!.CreateAsync(edit, _lifetime.Token) : await _service!.UpdateAsync(edit, _lifetime.Token);
        if (!Alive) return;
        statusLabel.Text = result.Message; _mustReload = result.RequiresReload;
        if (result.Success) { _dirty = false; ViolationSaved?.Invoke(this, EventArgs.Empty); Close(); return; }
        if (result.Errors is not null)
            foreach (var error in result.Errors)
                errorProvider.SetError(error.Key switch { "ViolationCode" => codeTextBox, "ViolationName" => nameTextBox,
                    "ViolationDescription" => descriptionTextBox, "Category" => categoryComboBox, _ => fineTextBox }, error.Value);
        Busy(false);
    }
    private bool DiscardConfirmed() => !_dirty || MessageBox.Show(this, "Discard unsaved violation changes?", "Violation details",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
    private async void reloadButton_Click(object? sender, EventArgs e)
    { if (!_busy && (_mustReload || DiscardConfirmed())) await LoadRecordAsync(); }
    private void cancelButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (Alive && e.CloseReason == CloseReason.UserClosing && !DiscardConfirmed()) { e.Cancel = true; return; }
        _closed = true; _lifetime.Cancel(); base.OnFormClosing(e);
    }
    private void ReleaseResources() { _closed = true; _lifetime.Cancel(); _service?.Dispose(); }
}
