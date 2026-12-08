using ManilaTMO.WinForms.Models;

namespace ManilaTMO.WinForms.Forms;

internal sealed class ReportPdfPreviewForm : Form
{
    private readonly ReportPdfPreview _preview;
    private readonly Func<IWin32Window, CancellationToken, Task> _save;
    private readonly CancellationTokenSource _lifetime;
    private readonly CancellationTokenRegistration _registration;
    private readonly Panel _viewport = new() { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.FromArgb(225, 231, 229) };
    private readonly PictureBox _page = new() { Name = "PageImage", SizeMode = PictureBoxSizeMode.StretchImage, BackColor = Color.White, TabStop = false };
    private readonly NumericUpDown _number = new() { Name = "PageNumber", Minimum = 1, Width = 75, AccessibleName = "Preview page number" };
    private readonly ComboBox _zoom = new() { Name = "Zoom", DropDownStyle = ComboBoxStyle.DropDownList, Width = 125, AccessibleName = "Preview zoom" };
    private readonly Button _previous = new() { Name = "PreviousPage", Text = "Previous", AutoSize = true };
    private readonly Button _next = new() { Name = "NextPage", Text = "Next", AutoSize = true };
    private readonly Button _saveButton = new() { Name = "SavePdf", Text = "Save PDF...", AutoSize = true, Padding = new Padding(16, 6, 16, 6), BackColor = Color.FromArgb(19, 70, 57), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
    private readonly Button _close = new() { Name = "ClosePreview", Text = "Close", AutoSize = true, Padding = new Padding(16, 6, 16, 6) };
    private readonly Label _status = new() { AutoSize = true, Text = "Review the pages, then choose Save PDF. Closing does not save a file.", Padding = new Padding(0, 12, 16, 0) };
    private bool _saving, _closeRequested, _resizing;

    internal ReportPdfPreviewForm(ReportPdfPreview preview, Func<IWin32Window, CancellationToken, Task> save, CancellationToken token)
    {
        (_preview, _save) = (preview, save);
        _lifetime = CancellationTokenSource.CreateLinkedTokenSource(token);
        Text = "PDF Preview - " + preview.Snapshot.Title;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(1120, 780); MinimumSize = new Size(820, 560);
        Font = new Font("Segoe UI", 10); AutoScaleMode = AutoScaleMode.Dpi;
        ShowInTaskbar = false; KeyPreview = true;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, BackColor = Color.White };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        var heading = new Label { Dock = DockStyle.Fill, Margin = Padding.Empty, Padding = new Padding(20, 12, 12, 8),
            BackColor = Color.FromArgb(19, 70, 57), ForeColor = Color.White,
            Text = $"{preview.Snapshot.Title}\n{preview.Snapshot.Definition.Identifier}  |  All {preview.Snapshot.TotalCount:N0} matching rows  |  {preview.PageCount:N0} pages",
            Font = new Font("Segoe UI", 12, FontStyle.Bold), AutoEllipsis = true };
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 9, 8, 4), WrapContents = false };
        _number.Maximum = preview.PageCount;
        _zoom.Items.AddRange(["Fit page", "Fit width", "100%", "150%", "200%"]); _zoom.SelectedIndex = 0;
        toolbar.Controls.AddRange([_previous, new Label { Text = "Page", AutoSize = true, Padding = new Padding(4, 5, 0, 0) }, _number,
            new Label { Text = $"of {preview.PageCount:N0}", AutoSize = true, Padding = new Padding(0, 5, 8, 0) }, _next,
            new Label { Text = "Zoom", AutoSize = true, Padding = new Padding(20, 5, 0, 0) }, _zoom]);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16, 8, 8, 8), FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        actions.Controls.AddRange([_close, _saveButton, _status]);
        _viewport.Controls.Add(_page);
        layout.Controls.Add(heading, 0, 0); layout.Controls.Add(toolbar, 0, 1); layout.Controls.Add(_viewport, 0, 2); layout.Controls.Add(actions, 0, 3);
        Controls.Add(layout);
        _previous.Click += (_, _) => { if (_number.Value > 1) _number.Value--; };
        _next.Click += (_, _) => { if (_number.Value < _number.Maximum) _number.Value++; };
        _number.ValueChanged += (_, _) => ShowPage();
        _zoom.SelectedIndexChanged += (_, _) => ResizePage();
        _viewport.Resize += (_, _) => ResizePage();
        _close.Click += (_, _) => Close(); CancelButton = _close;
        _saveButton.Click += async (_, _) => await SaveAsync();
        Shown += (_, _) => { if (_lifetime.IsCancellationRequested) Close(); else ShowPage(); };
        _registration = _lifetime.Token.Register(() =>
        {
            if (!IsHandleCreated || IsDisposed) return;
            try { BeginInvoke(new Action(() => { if (!IsDisposed) Close(); })); }
            catch (InvalidOperationException) { }
        });
    }

    private void ShowPage()
    {
        using var stream = _preview.OpenPage((int)_number.Value - 1);
        using var decoded = Image.FromStream(stream);
        var old = _page.Image; _page.Image = new Bitmap(decoded); old?.Dispose();
        _page.AccessibleName = $"Report preview page {_number.Value} of {_preview.PageCount}";
        _previous.Enabled = _number.Value > 1; _next.Enabled = _number.Value < _number.Maximum;
        _viewport.AutoScrollPosition = Point.Empty; ResizePage();
    }

    private void ResizePage()
    {
        if (_resizing || _page.Image is not { } image) return;
        _resizing = true;
        try
        {
            _viewport.AutoScrollPosition = Point.Empty;
            _viewport.AutoScrollMinSize = Size.Empty;
            int width = Math.Max(100, _viewport.ClientSize.Width - 48), height = Math.Max(100, _viewport.ClientSize.Height - 40);
            double factor = _zoom.SelectedIndex switch
            {
                0 => Math.Min((double)width / image.Width, (double)height / image.Height),
                1 => (double)width / image.Width,
                3 => 1.5 * DeviceDpi / 120d,
                4 => 2 * DeviceDpi / 120d,
                _ => DeviceDpi / 120d
            };
            _viewport.SuspendLayout();
            _viewport.AutoScrollPosition = Point.Empty;
            _page.Size = new Size(Math.Max(1, (int)(image.Width * factor)), Math.Max(1, (int)(image.Height * factor)));
            _page.Location = new Point(Math.Max(16, (_viewport.ClientSize.Width - _page.Width - 20) / 2), 16);
            _viewport.AutoScrollMinSize = new Size(_page.Right + 16, _page.Bottom + 16);
            _viewport.ResumeLayout();
        }
        finally { _resizing = false; }
    }

    private async Task SaveAsync()
    {
        if (_saving || _lifetime.IsCancellationRequested) return;
        _saving = true; _saveButton.Enabled = false; _status.Text = "Saving PDF... Close cancels the pending save.";
        string message = "Review the pages, then choose Save PDF. Closing does not save a file.";
        try { await _save(this, _lifetime.Token); }
        catch (Exception error)
        {
            new Infrastructure.FileExceptionLogger().TryLog(new Exception($"PDF preview interaction: {error.GetType().FullName}; {error.StackTrace}"), "Report PDF preview");
            message = "The save could not be completed. Choose Save PDF to retry.";
        }
        finally
        {
            _saving = false;
            if (!IsDisposed)
            {
                _saveButton.Enabled = true;
                _status.Text = message;
                if (_closeRequested || _lifetime.IsCancellationRequested) Close();
            }
        }
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_saving) { e.Cancel = true; _closeRequested = true; if (!_lifetime.IsCancellationRequested) _lifetime.Cancel(); }
        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _registration.Dispose(); _lifetime.Dispose();
            var image = _page.Image; _page.Image = null; image?.Dispose();
        }
        base.Dispose(disposing);
    }
}
