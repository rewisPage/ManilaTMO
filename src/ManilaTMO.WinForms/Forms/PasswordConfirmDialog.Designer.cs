#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class PasswordConfirmDialog
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label breadcrumbLabel = null!;

    private Panel summaryCardPanel = null!;
    private Label summarySectionLabel = null!;
    private Label summaryLabel = null!;

    private Panel policyBannerPanel = null!;
    private Label policyLabel = null!;

    private Panel authCardPanel = null!;
    private TableLayoutPanel authLayout = null!;
    private Label authSectionLabel = null!;
    private Label accountHeaderLabel = null!;
    private Label accountLabel = null!;
    private Label passwordLabel = null!;
    private Panel passwordInputWrapper = null!;
    private TextBox passwordTextBox = null!;
    private Button togglePasswordButton = null!;

    private Label statusLabel = null!;
    private FlowLayoutPanel actionsLayout = null!;
    private Button continueButton = null!;
    private Button deleteButton = null!;
    private Button reloadButton = null!;
    private Button checkButton = null!;
    private Button cancelButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ReleaseResources();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        breadcrumbLabel = new Label();
        summaryCardPanel = new Panel();
        summaryLabel = new Label();
        summarySectionLabel = new Label();
        policyBannerPanel = new Panel();
        policyLabel = new Label();
        authCardPanel = new Panel();
        authLayout = new TableLayoutPanel();
        authSectionLabel = new Label();
        accountHeaderLabel = new Label();
        accountLabel = new Label();
        passwordLabel = new Label();
        passwordInputWrapper = new Panel();
        passwordTextBox = new TextBox();
        togglePasswordButton = new Button();
        statusLabel = new Label();
        actionsLayout = new FlowLayoutPanel();
        continueButton = new Button();
        deleteButton = new Button();
        reloadButton = new Button();
        checkButton = new Button();
        cancelButton = new Button();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        summaryCardPanel.SuspendLayout();
        policyBannerPanel.SuspendLayout();
        authCardPanel.SuspendLayout();
        authLayout.SuspendLayout();
        passwordInputWrapper.SuspendLayout();
        actionsLayout.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(summaryCardPanel, 0, 1);
        rootLayout.Controls.Add(policyBannerPanel, 0, 2);
        rootLayout.Controls.Add(authCardPanel, 0, 3);
        rootLayout.Controls.Add(statusLabel, 0, 4);
        rootLayout.Controls.Add(actionsLayout, 0, 5);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 20, 26, 16);
        rootLayout.RowCount = 6;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.Size = new Size(720, 670);
        rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.Transparent;
        headerPanel.Controls.Add(headerAccentBar);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(breadcrumbLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(26, 20);
        headerPanel.Margin = new Padding(0, 0, 0, 6);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(668, 52);
        headerPanel.TabIndex = 0;
        // 
        // headerAccentBar
        // 
        headerAccentBar.BackColor = Color.FromArgb(185, 28, 28);
        headerAccentBar.Location = new Point(0, 5);
        headerAccentBar.Name = "headerAccentBar";
        headerAccentBar.Size = new Size(4, 38);
        headerAccentBar.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        titleLabel.Location = new Point(14, 1);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(166, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Delete ticket";
        // 
        // breadcrumbLabel
        // 
        breadcrumbLabel.AutoEllipsis = true;
        breadcrumbLabel.Font = new Font("Segoe UI", 9F);
        breadcrumbLabel.ForeColor = Color.FromArgb(82, 102, 122);
        breadcrumbLabel.Location = new Point(15, 33);
        breadcrumbLabel.Name = "breadcrumbLabel";
        breadcrumbLabel.Size = new Size(645, 17);
        breadcrumbLabel.TabIndex = 2;
        breadcrumbLabel.Text = "MANILA-TMO  •  Ticket Removal — Verification && Audit Confirmation";
        breadcrumbLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // summaryCardPanel
        // 
        summaryCardPanel.BackColor = Color.White;
        summaryCardPanel.Controls.Add(summaryLabel);
        summaryCardPanel.Controls.Add(summarySectionLabel);
        summaryCardPanel.Dock = DockStyle.Fill;
        summaryCardPanel.Location = new Point(26, 78);
        summaryCardPanel.Margin = new Padding(0, 0, 0, 10);
        summaryCardPanel.Name = "summaryCardPanel";
        summaryCardPanel.Padding = new Padding(20, 12, 20, 14);
        summaryCardPanel.Size = new Size(668, 242);
        summaryCardPanel.TabIndex = 1;
        summaryCardPanel.Paint += cardPanel_Paint;
        // 
        // summaryLabel
        // 
        summaryLabel.AccessibleName = "Selected ticket summary";
        summaryLabel.AutoEllipsis = true;
        summaryLabel.BackColor = Color.White;
        summaryLabel.Dock = DockStyle.Fill;
        summaryLabel.Font = new Font("Segoe UI", 9.5F);
        summaryLabel.ForeColor = Color.FromArgb(15, 39, 68);
        summaryLabel.Location = new Point(20, 36);
        summaryLabel.Name = "summaryLabel";
        summaryLabel.Padding = new Padding(0, 8, 0, 0);
        summaryLabel.Size = new Size(628, 192);
        summaryLabel.TabIndex = 1;
        summaryLabel.Text = "Selected ticket will appear here.";
        // 
        // summarySectionLabel
        // 
        summarySectionLabel.Dock = DockStyle.Top;
        summarySectionLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        summarySectionLabel.ForeColor = Color.FromArgb(15, 39, 68);
        summarySectionLabel.Location = new Point(20, 12);
        summarySectionLabel.Name = "summarySectionLabel";
        summarySectionLabel.Size = new Size(628, 24);
        summarySectionLabel.TabIndex = 0;
        summarySectionLabel.Text = "SELECTED TICKET SUMMARY";
        summarySectionLabel.TextAlign = ContentAlignment.MiddleLeft;
        summarySectionLabel.Paint += sectionHeader_Paint;
        // 
        // policyBannerPanel
        // 
        policyBannerPanel.BackColor = Color.FromArgb(254, 242, 242);
        policyBannerPanel.Controls.Add(policyLabel);
        policyBannerPanel.Dock = DockStyle.Fill;
        policyBannerPanel.Location = new Point(26, 330);
        policyBannerPanel.Margin = new Padding(0, 0, 0, 10);
        policyBannerPanel.Name = "policyBannerPanel";
        policyBannerPanel.Padding = new Padding(16, 8, 16, 8);
        policyBannerPanel.Size = new Size(668, 66);
        policyBannerPanel.TabIndex = 2;
        policyBannerPanel.Paint += policyBannerPanel_Paint;
        // 
        // policyLabel
        // 
        policyLabel.BackColor = Color.Transparent;
        policyLabel.Dock = DockStyle.Fill;
        policyLabel.Font = new Font("Segoe UI", 8.75F);
        policyLabel.ForeColor = Color.FromArgb(127, 29, 29);
        policyLabel.Location = new Point(16, 8);
        policyLabel.Name = "policyLabel";
        policyLabel.Size = new Size(636, 50);
        policyLabel.TabIndex = 0;
        policyLabel.Text = "The ticket will disappear from normal searches. Its historical records, charges and photos remain stored. The ticket number cannot be reused. Continue only if you intend to delete this ticket.";
        policyLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // authCardPanel
        // 
        authCardPanel.BackColor = Color.White;
        authCardPanel.Controls.Add(authLayout);
        authCardPanel.Dock = DockStyle.Fill;
        authCardPanel.Location = new Point(26, 406);
        authCardPanel.Margin = new Padding(0, 0, 0, 8);
        authCardPanel.Name = "authCardPanel";
        authCardPanel.Padding = new Padding(1);
        authCardPanel.Size = new Size(668, 156);
        authCardPanel.TabIndex = 3;
        authCardPanel.Paint += cardPanel_Paint;
        // 
        // authLayout
        // 
        authLayout.BackColor = Color.White;
        authLayout.ColumnCount = 1;
        authLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        authLayout.Controls.Add(authSectionLabel, 0, 0);
        authLayout.Controls.Add(accountHeaderLabel, 0, 1);
        authLayout.Controls.Add(accountLabel, 0, 2);
        authLayout.Controls.Add(passwordLabel, 0, 3);
        authLayout.Controls.Add(passwordInputWrapper, 0, 4);
        authLayout.Dock = DockStyle.Fill;
        authLayout.Location = new Point(1, 1);
        authLayout.Name = "authLayout";
        authLayout.Padding = new Padding(20, 12, 20, 14);
        authLayout.RowCount = 5;
        authLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        authLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        authLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        authLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        authLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        authLayout.Size = new Size(666, 154);
        authLayout.TabIndex = 0;
        // 
        // authSectionLabel
        // 
        authSectionLabel.Dock = DockStyle.Fill;
        authSectionLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        authSectionLabel.ForeColor = Color.FromArgb(15, 39, 68);
        authSectionLabel.Location = new Point(20, 12);
        authSectionLabel.Margin = new Padding(0, 0, 0, 2);
        authSectionLabel.Name = "authSectionLabel";
        authSectionLabel.Size = new Size(626, 22);
        authSectionLabel.TabIndex = 0;
        authSectionLabel.Text = "OPERATOR AUTHORIZATION";
        authSectionLabel.TextAlign = ContentAlignment.MiddleLeft;
        authSectionLabel.Paint += sectionHeader_Paint;
        // 
        // accountHeaderLabel
        // 
        accountHeaderLabel.Dock = DockStyle.Fill;
        accountHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        accountHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        accountHeaderLabel.Location = new Point(20, 38);
        accountHeaderLabel.Margin = new Padding(0, 2, 0, 0);
        accountHeaderLabel.Name = "accountHeaderLabel";
        accountHeaderLabel.Size = new Size(626, 16);
        accountHeaderLabel.TabIndex = 1;
        accountHeaderLabel.Text = "SIGNING OPERATOR";
        accountHeaderLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // accountLabel
        // 
        accountLabel.Dock = DockStyle.Fill;
        accountLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        accountLabel.ForeColor = Color.FromArgb(15, 39, 68);
        accountLabel.Location = new Point(20, 54);
        accountLabel.Margin = new Padding(0);
        accountLabel.Name = "accountLabel";
        accountLabel.Size = new Size(626, 24);
        accountLabel.TabIndex = 2;
        accountLabel.Text = "Current account";
        accountLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // passwordLabel
        // 
        passwordLabel.Dock = DockStyle.Fill;
        passwordLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        passwordLabel.ForeColor = Color.FromArgb(82, 102, 122);
        passwordLabel.Location = new Point(20, 80);
        passwordLabel.Margin = new Padding(0, 2, 0, 0);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(626, 20);
        passwordLabel.TabIndex = 3;
        passwordLabel.Text = "YOUR CURRENT &PASSWORD *";
        passwordLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // passwordInputWrapper
        // 
        passwordInputWrapper.BackColor = Color.FromArgb(241, 245, 249);
        passwordInputWrapper.Controls.Add(passwordTextBox);
        passwordInputWrapper.Controls.Add(togglePasswordButton);
        passwordInputWrapper.Dock = DockStyle.Fill;
        passwordInputWrapper.Location = new Point(20, 102);
        passwordInputWrapper.Margin = new Padding(0, 2, 0, 0);
        passwordInputWrapper.Name = "passwordInputWrapper";
        passwordInputWrapper.Padding = new Padding(10, 7, 4, 5);
        passwordInputWrapper.Size = new Size(626, 38);
        passwordInputWrapper.TabIndex = 4;
        passwordInputWrapper.Paint += inputWrapper_Paint;
        // 
        // passwordTextBox
        // 
        passwordTextBox.AccessibleName = "Your current account password";
        passwordTextBox.BackColor = Color.FromArgb(241, 245, 249);
        passwordTextBox.BorderStyle = BorderStyle.None;
        passwordTextBox.Dock = DockStyle.Fill;
        passwordTextBox.Enabled = false;
        passwordTextBox.Font = new Font("Segoe UI", 9.5F);
        passwordTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        passwordTextBox.Location = new Point(10, 7);
        passwordTextBox.MaxLength = 128;
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(578, 17);
        passwordTextBox.TabIndex = 1;
        passwordTextBox.UseSystemPasswordChar = true;
        passwordTextBox.EnabledChanged += passwordTextBox_StateChanged;
        passwordTextBox.Enter += passwordTextBox_StateChanged;
        passwordTextBox.Leave += passwordTextBox_StateChanged;
        // 
        // togglePasswordButton
        // 
        togglePasswordButton.AccessibleName = "Show or hide password";
        togglePasswordButton.BackColor = Color.Transparent;
        togglePasswordButton.Cursor = Cursors.Hand;
        togglePasswordButton.Dock = DockStyle.Right;
        togglePasswordButton.Enabled = false;
        togglePasswordButton.FlatAppearance.BorderSize = 0;
        togglePasswordButton.FlatAppearance.MouseDownBackColor = Color.Transparent;
        togglePasswordButton.FlatAppearance.MouseOverBackColor = Color.Transparent;
        togglePasswordButton.FlatStyle = FlatStyle.Flat;
        togglePasswordButton.Location = new Point(588, 7);
        togglePasswordButton.Name = "togglePasswordButton";
        togglePasswordButton.Size = new Size(34, 26);
        togglePasswordButton.TabIndex = 2;
        togglePasswordButton.TabStop = false;
        togglePasswordButton.UseVisualStyleBackColor = false;
        togglePasswordButton.Click += togglePasswordButton_Click;
        togglePasswordButton.Paint += togglePasswordButton_Paint;
        // 
        // statusLabel
        // 
        statusLabel.AccessibleName = "Deletion status";
        statusLabel.AutoEllipsis = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(26, 570);
        statusLabel.Margin = new Padding(0, 0, 0, 4);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(15, 0, 8, 0);
        statusLabel.Size = new Size(668, 28);
        statusLabel.TabIndex = 4;
        statusLabel.Text = "Review the selected ticket.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // actionsLayout
        // 
        actionsLayout.BackColor = Color.Transparent;
        actionsLayout.Controls.Add(continueButton);
        actionsLayout.Controls.Add(deleteButton);
        actionsLayout.Controls.Add(reloadButton);
        actionsLayout.Controls.Add(checkButton);
        actionsLayout.Controls.Add(cancelButton);
        actionsLayout.Dock = DockStyle.Fill;
        actionsLayout.Location = new Point(26, 602);
        actionsLayout.Margin = new Padding(0);
        actionsLayout.Name = "actionsLayout";
        actionsLayout.Padding = new Padding(0, 6, 0, 4);
        actionsLayout.Size = new Size(668, 52);
        actionsLayout.TabIndex = 5;
        actionsLayout.WrapContents = false;
        // 
        // continueButton
        // 
        continueButton.BackColor = Color.FromArgb(15, 39, 68);
        continueButton.Cursor = Cursors.Hand;
        continueButton.FlatAppearance.BorderSize = 0;
        continueButton.FlatStyle = FlatStyle.Flat;
        continueButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        continueButton.ForeColor = Color.White;
        continueButton.Location = new Point(0, 6);
        continueButton.Margin = new Padding(0, 0, 8, 0);
        continueButton.Name = "continueButton";
        continueButton.Size = new Size(106, 36);
        continueButton.TabIndex = 0;
        continueButton.Text = "C&ontinue";
        continueButton.UseVisualStyleBackColor = false;
        continueButton.EnabledChanged += actionButton_EnabledChanged;
        continueButton.Click += continueButton_Click;
        continueButton.Paint += roundedButton_Paint;
        // 
        // deleteButton
        // 
        deleteButton.BackColor = Color.FromArgb(185, 28, 28);
        deleteButton.Cursor = Cursors.Hand;
        deleteButton.Enabled = false;
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        deleteButton.ForeColor = Color.White;
        deleteButton.Location = new Point(114, 6);
        deleteButton.Margin = new Padding(0, 0, 8, 0);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(156, 36);
        deleteButton.TabIndex = 1;
        deleteButton.Text = "&Verify and Delete";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.EnabledChanged += actionButton_EnabledChanged;
        deleteButton.Click += deleteButton_Click;
        deleteButton.Paint += roundedButton_Paint;
        // 
        // reloadButton
        // 
        reloadButton.BackColor = Color.White;
        reloadButton.Cursor = Cursors.Hand;
        reloadButton.FlatAppearance.BorderSize = 0;
        reloadButton.FlatStyle = FlatStyle.Flat;
        reloadButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        reloadButton.ForeColor = Color.FromArgb(15, 39, 68);
        reloadButton.Location = new Point(278, 6);
        reloadButton.Margin = new Padding(0, 0, 8, 0);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(92, 36);
        reloadButton.TabIndex = 2;
        reloadButton.Text = "&Reload";
        reloadButton.UseVisualStyleBackColor = false;
        reloadButton.EnabledChanged += actionButton_EnabledChanged;
        reloadButton.Click += reloadButton_Click;
        reloadButton.Paint += roundedButton_Paint;
        // 
        // checkButton
        // 
        checkButton.BackColor = Color.White;
        checkButton.Cursor = Cursors.Hand;
        checkButton.Enabled = false;
        checkButton.FlatAppearance.BorderSize = 0;
        checkButton.FlatStyle = FlatStyle.Flat;
        checkButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        checkButton.ForeColor = Color.FromArgb(15, 39, 68);
        checkButton.Location = new Point(378, 6);
        checkButton.Margin = new Padding(0, 0, 8, 0);
        checkButton.Name = "checkButton";
        checkButton.Size = new Size(122, 36);
        checkButton.TabIndex = 3;
        checkButton.Text = "Check &Result";
        checkButton.UseVisualStyleBackColor = false;
        checkButton.EnabledChanged += actionButton_EnabledChanged;
        checkButton.Click += checkButton_Click;
        checkButton.Paint += roundedButton_Paint;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = Color.FromArgb(244, 247, 250);
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        cancelButton.ForeColor = Color.FromArgb(51, 65, 85);
        cancelButton.Location = new Point(508, 6);
        cancelButton.Margin = new Padding(0);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(96, 36);
        cancelButton.TabIndex = 4;
        cancelButton.Text = "&Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.EnabledChanged += actionButton_EnabledChanged;
        cancelButton.Click += cancelButton_Click;
        cancelButton.Paint += roundedButton_Paint;
        // 
        // PasswordConfirmDialog
        // 
        AcceptButton = cancelButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = cancelButton;
        ClientSize = new Size(720, 670);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(15, 39, 68);
        MinimumSize = new Size(670, 650);
        Name = "PasswordConfirmDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Manila-TMO | Confirm Ticket Deletion";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        summaryCardPanel.ResumeLayout(false);
        policyBannerPanel.ResumeLayout(false);
        authCardPanel.ResumeLayout(false);
        authLayout.ResumeLayout(false);
        passwordInputWrapper.ResumeLayout(false);
        passwordInputWrapper.PerformLayout();
        actionsLayout.ResumeLayout(false);
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Rendering & Password Eye-Toggle Helpers
    // -------------------------------------------------------------------------

    private void togglePasswordButton_Click(object? sender, EventArgs e)
    {
        if (!passwordTextBox.Enabled) return;
        passwordTextBox.UseSystemPasswordChar = !passwordTextBox.UseSystemPasswordChar;
        togglePasswordButton.Invalidate();
        passwordTextBox.Focus();
    }

    private void togglePasswordButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Color bg = !passwordTextBox.Enabled
            ? Color.FromArgb(241, 245, 249)
            : passwordTextBox.Focused
                ? Color.White
                : Color.FromArgb(248, 250, 252);

        using (var bgBrush = new SolidBrush(bg))
        {
            e.Graphics.FillRectangle(bgBrush, btn.ClientRectangle);
        }

        Color iconColor = !passwordTextBox.Enabled
            ? Color.FromArgb(148, 163, 184)
            : Color.FromArgb(82, 102, 122);

        int cx = btn.Width / 2;
        int cy = btn.Height / 2;
        Rectangle eyeRect = new Rectangle(cx - 8, cy - 5, 16, 10);

        using var pen = new Pen(iconColor, 1.5f);
        e.Graphics.DrawArc(pen, eyeRect, 195, 150);
        e.Graphics.DrawArc(pen, eyeRect, 15, 150);

        using (var pupilBrush = new SolidBrush(iconColor))
        {
            e.Graphics.FillEllipse(pupilBrush, cx - 2.2f, cy - 2.2f, 4.4f, 4.4f);
        }

        // Draw diagonal slash when password is visible (click to hide)
        if (!passwordTextBox.UseSystemPasswordChar)
        {
            e.Graphics.DrawLine(pen, cx - 7, cy + 6, cx + 7, cy - 6);
        }
    }

    private void cardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
        using var borderPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
        e.Graphics.DrawRectangle(borderPen, bounds);
    }

    private void policyBannerPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

        using var path = CreateRoundedRect(bounds, 6);
        using (var bgBrush = new SolidBrush(Color.FromArgb(254, 242, 242)))
        {
            e.Graphics.FillPath(bgBrush, path);
        }

        var prevClip = e.Graphics.Clip;
        e.Graphics.SetClip(path);
        using (var accentBrush = new SolidBrush(Color.FromArgb(185, 28, 28)))
        {
            e.Graphics.FillRectangle(accentBrush, 0, 0, 4, panel.Height);
        }
        e.Graphics.Clip = prevClip;

        using var borderPen = new Pen(Color.FromArgb(254, 202, 202), 1f);
        e.Graphics.DrawPath(borderPen, path);
    }

    private void sectionHeader_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Label lbl) return;
        using var borderPen = new Pen(Color.FromArgb(235, 240, 245), 1f);
        e.Graphics.DrawLine(borderPen, 0, lbl.Height - 1, lbl.Width, lbl.Height - 1);
    }

    private void inputWrapper_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel wrapper) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        bool isEnabled = passwordTextBox.Enabled;
        bool isFocused = wrapper.ContainsFocus && isEnabled;
        Color borderColor = !isEnabled
            ? Color.FromArgb(226, 232, 240)
            : isFocused
                ? Color.FromArgb(15, 39, 68)
                : Color.FromArgb(203, 213, 225);

        Rectangle bounds = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
        using var path = CreateRoundedRect(bounds, 6);
        using var borderPen = new Pen(borderColor, isFocused ? 1.5f : 1f);
        e.Graphics.DrawPath(borderPen, path);
    }

    private void passwordTextBox_StateChanged(object? sender, EventArgs e)
    {
        Color bg = !passwordTextBox.Enabled
            ? Color.FromArgb(241, 245, 249)
            : passwordTextBox.Focused
                ? Color.White
                : Color.FromArgb(248, 250, 252);

        passwordInputWrapper.BackColor = bg;
        passwordTextBox.BackColor = bg;
        togglePasswordButton.Enabled = passwordTextBox.Enabled;
        togglePasswordButton.BackColor = bg;
        passwordInputWrapper.Invalidate();
        togglePasswordButton.Invalidate();
    }

    private void roundedButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
        const int radius = 6;

        bool isPrimary = btn == continueButton;
        bool isDanger = btn == deleteButton;
        Color fillColor;
        Color borderColor;
        Color textColor;

        if (!btn.Enabled)
        {
            fillColor = Color.FromArgb(241, 245, 249);
            borderColor = Color.FromArgb(226, 232, 240);
            textColor = Color.FromArgb(148, 163, 184);
        }
        else if (isDanger)
        {
            fillColor = Color.FromArgb(185, 28, 28);
            borderColor = fillColor;
            textColor = Color.White;
        }
        else if (isPrimary)
        {
            fillColor = Color.FromArgb(15, 39, 68);
            borderColor = fillColor;
            textColor = Color.White;
        }
        else if (btn == cancelButton)
        {
            fillColor = Color.FromArgb(244, 247, 250);
            borderColor = Color.FromArgb(203, 213, 225);
            textColor = Color.FromArgb(51, 65, 85);
        }
        else
        {
            fillColor = Color.White;
            borderColor = Color.FromArgb(203, 213, 225);
            textColor = Color.FromArgb(15, 39, 68);
        }

        btn.Region = new Region(CreateRoundedRect(new Rectangle(0, 0, btn.Width, btn.Height), radius));
        using var path = CreateRoundedRect(bounds, radius);
        using (var fillBrush = new SolidBrush(fillColor))
        {
            e.Graphics.FillPath(fillBrush, path);
        }

        if ((!isPrimary && !isDanger) || !btn.Enabled)
        {
            using var borderPen = new Pen(borderColor, 1f);
            e.Graphics.DrawPath(borderPen, path);
        }

        TextRenderer.DrawText(
            e.Graphics,
            btn.Text.Replace("&", string.Empty),
            btn.Font,
            new Rectangle(0, 0, btn.Width, btn.Height),
            textColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private void actionButton_EnabledChanged(object? sender, EventArgs e)
    {
        if (sender is Button btn) btn.Invalidate();
    }

    private void statusLabel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int dotY = (statusLabel.Height - 7) / 2;
        using var dotBrush = new SolidBrush(Color.FromArgb(185, 28, 28));
        e.Graphics.FillEllipse(dotBrush, 2, dotY, 7, 7);
    }

    private static System.Drawing.Drawing2D.GraphicsPath CreateRoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new System.Drawing.Drawing2D.GraphicsPath();
        if (bounds.Width <= diameter || bounds.Height <= diameter)
        {
            path.AddRectangle(bounds);
            return path;
        }

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
