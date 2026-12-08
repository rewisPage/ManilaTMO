using System.ComponentModel;
using ManilaTMO.WinForms.Models;
using ManilaTMO.WinForms.Services;

namespace ManilaTMO.WinForms.Forms;

public partial class TicketDetailsForm : Form
{
    private readonly ITicketReadService? _service;
    private CancellationTokenSource? _request;
    private int _ticketID;
    internal int CurrentTicketID => _ticketID;
    private long _version;
    private bool _closed;
    private bool Alive => !_closed && !IsDisposed && !Disposing && _service?.IsCurrent == true;
    public TicketDetailsForm() => InitializeComponent();
    public TicketDetailsForm(ITicketReadService service, int ticketID) : this()
    { _service = service; _ticketID = ticketID; service.SessionEnded += SessionEnded; }
    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
        if (!Alive) { Close(); return; }
        await LoadTicketAsync(_ticketID);
    }
    protected override void OnActivated(EventArgs e)
    { base.OnActivated(e); if (_service is not null && !Alive) Close(); }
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
    public async Task LoadTicketAsync(int id)
    {
        if (!Alive) return;
        _ticketID = id; _request?.Cancel(); var request = new CancellationTokenSource(); _request = request;
        long version = ++_version; ClearDetails(); statusLabel.Text = "Loading ticket...";
        try
        {
            var result = await _service!.GetDetailsAsync(id, request.Token);
            if (!Alive || version != _version) return;
            if (!result.Success || result.Value is null)
            { statusLabel.Text = result.Message; if (result.Status == TicketReadStatus.SessionEnded) Close(); return; }
            var d = result.Value; var h = d.Header;
            titleLabel.Text = "Ticket " + h.TicketNumber;
            peopleTextBox.Text = $"Ticket number: {h.TicketNumber}\r\n\r\nOriginal encoder: {h.EncoderName}\r\nPersonnel: {d.EncoderNumber} (ID {d.EncoderPersonnelID})\r\nEncoded (Manila): {h.EncodedAt:dd MMM yyyy HH:mm:ss}\r\n\r\nViolating driver: {h.DriverName}\r\nDriver license: {h.LicenseNumber}\r\n\r\nVehicle plate: {h.PlateNumber}\r\nVehicle: {d.VehicleDescription}\r\nRegistered owner: {d.OwnerName}\r\nOwner license: {d.OwnerLicenseNumber}\r\n\r\nTraffic enforcer: {h.EnforcerName}\r\nBadge: {d.BadgeNumber}\r\n\r\nNames and vehicle descriptions reflect current master records. Charge names and fines are recorded snapshots.";
            incidentTextBox.Text = $"Incident (Manila): {h.ViolationDateTime:dd MMM yyyy HH:mm:ss}\r\nLocation: {h.Location}\r\nPlate confiscated: {(d.PlateConfiscated ? "Yes" : "No")}    Towed: {(d.Towed ? "Yes" : "No")}    Impounded: {(d.Impounded ? "Yes" : "No")}\r\nRemarks: {d.Remarks}";
            chargesBindingSource.DataSource = d.Charges.ToList();
            totalLabel.Text = $"{d.Charges.Count} charge(s) | Total recorded fine: PHP {d.TotalFine:N2}";
            statusLabel.Text = d.Charges.Count == 0 ? "Warning: this ticket has no recorded charges." : "Read-only ticket details.";
            photoStatusLabel.Text = "Loading optional photograph...";
            var photo = await _service.GetPhotoAsync(id, request.Token);
            if (!Alive || version != _version) return;
            if (!photo.Success)
            {
                if (photo.Status is TicketReadStatus.NotFound or TicketReadStatus.SessionEnded)
                { ClearDetails(); statusLabel.Text = photo.Message; if (photo.Status == TicketReadStatus.SessionEnded) Close(); }
                else photoStatusLabel.Text = photo.Message;
                return;
            }
            photoStatusLabel.Text = photo.Value?.Message ?? "No photograph attached.";
            if (photo.Value?.Selection is { } selection)
            {
                try
                {
                    using var stream = new MemoryStream(selection.CopyContent(), false);
                    using var image = Image.FromStream(stream);
                    photoPictureBox.Image = new Bitmap(image);
                }
                catch (Exception e) when (e is ArgumentException or IOException or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
                { photoStatusLabel.Text = "The ticket is valid, but its optional photograph could not be displayed."; }
            }
        }
        finally { request.Dispose(); if (ReferenceEquals(_request, request)) _request = null; }
    }
    private void ClearDetails()
    {
        titleLabel.Text = "Ticket details"; peopleTextBox.Clear(); incidentTextBox.Clear();
        chargesBindingSource.DataSource = Array.Empty<TicketChargeDetail>(); totalLabel.Text = ""; photoStatusLabel.Text = "";
        var image = photoPictureBox.Image; photoPictureBox.Image = null; image?.Dispose();
    }
    private async void refreshButton_Click(object? sender, EventArgs e) => await LoadTicketAsync(_ticketID);
    private void closeButton_Click(object? sender, EventArgs e) => Close();
    protected override void OnFormClosing(FormClosingEventArgs e) { ReleaseResources(); base.OnFormClosing(e); }
    private void ReleaseResources()
    {
        if (_closed) return; _closed = true; _request?.Cancel();
        if (_service is not null) { _service.SessionEnded -= SessionEnded; _service.Dispose(); }
        ClearDetails();
    }
}
