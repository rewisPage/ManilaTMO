#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!, credentialsLayout = null!;
    private Panel posterPanel = null!, rightHostPanel = null!, brandHeaderPanel = null!;
    private Panel usernameInputWrapper = null!, passwordInputWrapper = null!;
    private PictureBox logoPictureBox = null!, loginPosterPictureBox = null!;
    private Label brandLabel = null!, brandSubLabel = null!, titleLabel = null!, subtitleLabel = null!, usernameLabel = null!, passwordLabel = null!, statusLabel = null!;
    private TextBox usernameTextBox = null!, passwordTextBox = null!;
    private Button loginButton = null!, exitButton = null!, togglePasswordButton = null!;
    private ProgressBar progressBar = null!;
    private FlowLayoutPanel buttonPanel = null!;
    private bool isPasswordToggleHovered;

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
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
        rootLayout = new TableLayoutPanel();
        posterPanel = new Panel();
        loginPosterPictureBox = new PictureBox();
        rightHostPanel = new Panel();
        credentialsLayout = new TableLayoutPanel();
        brandHeaderPanel = new Panel();
        logoPictureBox = new PictureBox();
        brandLabel = new Label();
        brandSubLabel = new Label();
        titleLabel = new Label();
        subtitleLabel = new Label();
        usernameLabel = new Label();
        usernameInputWrapper = new Panel();
        usernameTextBox = new TextBox();
        passwordLabel = new Label();
        passwordInputWrapper = new Panel();
        passwordTextBox = new TextBox();
        togglePasswordButton = new Button();
        buttonPanel = new FlowLayoutPanel();
        loginButton = new Button();
        exitButton = new Button();
        progressBar = new ProgressBar();
        statusLabel = new Label();
        rootLayout.SuspendLayout();
        posterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)loginPosterPictureBox).BeginInit();
        rightHostPanel.SuspendLayout();
        credentialsLayout.SuspendLayout();
        brandHeaderPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).BeginInit();
        usernameInputWrapper.SuspendLayout();
        passwordInputWrapper.SuspendLayout();
        buttonPanel.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.White;
        rootLayout.ColumnCount = 2;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        rootLayout.Controls.Add(posterPanel, 0, 0);
        rootLayout.Controls.Add(rightHostPanel, 1, 0);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 1;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(980, 620);
        rootLayout.TabIndex = 0;
        // 
        // posterPanel
        // 
        posterPanel.BackColor = Color.White;
        posterPanel.Controls.Add(loginPosterPictureBox);
        posterPanel.Dock = DockStyle.Fill;
        posterPanel.Location = new Point(0, 0);
        posterPanel.Margin = new Padding(0);
        posterPanel.Name = "posterPanel";
        posterPanel.Size = new Size(431, 620);
        posterPanel.TabIndex = 0;
        // 
        // loginPosterPictureBox
        // 
        loginPosterPictureBox.AccessibleName = "Login poster";
        loginPosterPictureBox.BackColor = Color.White;
        loginPosterPictureBox.Dock = DockStyle.Fill;
        loginPosterPictureBox.Image = (Image)resources.GetObject("loginPosterPictureBox.Image");
        loginPosterPictureBox.Location = new Point(0, 0);
        loginPosterPictureBox.Margin = new Padding(0);
        loginPosterPictureBox.Name = "loginPosterPictureBox";
        loginPosterPictureBox.Size = new Size(431, 620);
        loginPosterPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
        loginPosterPictureBox.TabIndex = 0;
        loginPosterPictureBox.TabStop = false;
        // 
        // rightHostPanel
        // 
        rightHostPanel.BackColor = Color.White;
        rightHostPanel.Controls.Add(credentialsLayout);
        rightHostPanel.Dock = DockStyle.Fill;
        rightHostPanel.Location = new Point(431, 0);
        rightHostPanel.Margin = new Padding(0);
        rightHostPanel.Name = "rightHostPanel";
        rightHostPanel.Size = new Size(549, 620);
        rightHostPanel.TabIndex = 1;
        rightHostPanel.Paint += rightHostPanel_Paint;
        rightHostPanel.Resize += rightHostPanel_Resize;
        // 
        // credentialsLayout
        // 
        credentialsLayout.BackColor = Color.White;
        credentialsLayout.ColumnCount = 1;
        credentialsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        credentialsLayout.Controls.Add(brandHeaderPanel, 0, 0);
        credentialsLayout.Controls.Add(titleLabel, 0, 1);
        credentialsLayout.Controls.Add(subtitleLabel, 0, 2);
        credentialsLayout.Controls.Add(usernameLabel, 0, 3);
        credentialsLayout.Controls.Add(usernameInputWrapper, 0, 4);
        credentialsLayout.Controls.Add(passwordLabel, 0, 5);
        credentialsLayout.Controls.Add(passwordInputWrapper, 0, 6);
        credentialsLayout.Controls.Add(buttonPanel, 0, 7);
        credentialsLayout.Controls.Add(progressBar, 0, 8);
        credentialsLayout.Controls.Add(statusLabel, 0, 9);
        credentialsLayout.Location = new Point(84, 58);
        credentialsLayout.Margin = new Padding(0);
        credentialsLayout.Name = "credentialsLayout";
        credentialsLayout.RowCount = 10;
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        credentialsLayout.Size = new Size(380, 504);
        credentialsLayout.TabIndex = 0;
        // 
        // brandHeaderPanel
        // 
        brandHeaderPanel.BackColor = Color.White;
        brandHeaderPanel.Controls.Add(logoPictureBox);
        brandHeaderPanel.Controls.Add(brandLabel);
        brandHeaderPanel.Controls.Add(brandSubLabel);
        brandHeaderPanel.Dock = DockStyle.Fill;
        brandHeaderPanel.Location = new Point(0, 0);
        brandHeaderPanel.Margin = new Padding(0, 0, 0, 14);
        brandHeaderPanel.Name = "brandHeaderPanel";
        brandHeaderPanel.Size = new Size(380, 70);
        brandHeaderPanel.TabIndex = 0;
        brandHeaderPanel.Paint += brandHeaderPanel_Paint;
        // 
        // logoPictureBox
        // 
        logoPictureBox.Image = (Image)resources.GetObject("logoPictureBox.Image");
        logoPictureBox.Location = new Point(0, 2);
        logoPictureBox.Margin = new Padding(0);
        logoPictureBox.Name = "logoPictureBox";
        logoPictureBox.Size = new Size(56, 56);
        logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        logoPictureBox.TabIndex = 0;
        logoPictureBox.TabStop = false;
        // 
        // brandLabel
        // 
        brandLabel.AutoSize = true;
        brandLabel.Font = new Font("Segoe UI", 17.5F, FontStyle.Bold);
        brandLabel.ForeColor = Color.FromArgb(15, 39, 68);
        brandLabel.Location = new Point(68, 4);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(176, 32);
        brandLabel.TabIndex = 1;
        brandLabel.Text = "MANILA-TMO";
        // 
        // brandSubLabel
        // 
        brandSubLabel.AutoSize = true;
        brandSubLabel.Font = new Font("Segoe UI", 9.25F);
        brandSubLabel.ForeColor = Color.FromArgb(82, 102, 122);
        brandSubLabel.Location = new Point(70, 35);
        brandSubLabel.Name = "brandSubLabel";
        brandSubLabel.Size = new Size(162, 17);
        brandSubLabel.TabIndex = 2;
        brandSubLabel.Text = "Traffic Management Office";
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 19.5F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        titleLabel.Location = new Point(0, 84);
        titleLabel.Margin = new Padding(0);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(380, 36);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Personnel sign in";
        titleLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // subtitleLabel
        // 
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.Font = new Font("Segoe UI", 9.5F);
        subtitleLabel.ForeColor = Color.FromArgb(82, 102, 122);
        subtitleLabel.Location = new Point(0, 122);
        subtitleLabel.Margin = new Padding(0, 2, 0, 4);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(380, 24);
        subtitleLabel.TabIndex = 2;
        subtitleLabel.Text = "Driver Violations Management System";
        // 
        // usernameLabel
        // 
        usernameLabel.Dock = DockStyle.Fill;
        usernameLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        usernameLabel.ForeColor = Color.FromArgb(51, 65, 85);
        usernameLabel.Location = new Point(0, 150);
        usernameLabel.Margin = new Padding(0);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Size = new Size(380, 24);
        usernameLabel.TabIndex = 0;
        usernameLabel.Text = "&Username";
        usernameLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // usernameInputWrapper
        // 
        usernameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        usernameInputWrapper.Controls.Add(usernameTextBox);
        usernameInputWrapper.Dock = DockStyle.Top;
        usernameInputWrapper.Location = new Point(0, 179);
        usernameInputWrapper.Margin = new Padding(0, 5, 0, 5);
        usernameInputWrapper.Name = "usernameInputWrapper";
        usernameInputWrapper.Padding = new Padding(12, 9, 12, 7);
        usernameInputWrapper.Size = new Size(380, 38);
        usernameInputWrapper.TabIndex = 1;
        usernameInputWrapper.Paint += inputWrapper_Paint;
        // 
        // usernameTextBox
        // 
        usernameTextBox.AccessibleName = "Username";
        usernameTextBox.BackColor = Color.FromArgb(248, 250, 252);
        usernameTextBox.BorderStyle = BorderStyle.None;
        usernameTextBox.Dock = DockStyle.Fill;
        usernameTextBox.Font = new Font("Segoe UI", 10F);
        usernameTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        usernameTextBox.Location = new Point(12, 9);
        usernameTextBox.MaxLength = 50;
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.Size = new Size(356, 18);
        usernameTextBox.TabIndex = 1;
        usernameTextBox.Enter += inputControl_FocusChanged;
        usernameTextBox.Leave += inputControl_FocusChanged;
        // 
        // passwordLabel
        // 
        passwordLabel.Dock = DockStyle.Fill;
        passwordLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        passwordLabel.ForeColor = Color.FromArgb(51, 65, 85);
        passwordLabel.Location = new Point(0, 222);
        passwordLabel.Margin = new Padding(0);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(380, 24);
        passwordLabel.TabIndex = 2;
        passwordLabel.Text = "&Password";
        passwordLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // passwordInputWrapper
        // 
        passwordInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        passwordInputWrapper.Controls.Add(passwordTextBox);
        passwordInputWrapper.Controls.Add(togglePasswordButton);
        passwordInputWrapper.Dock = DockStyle.Top;
        passwordInputWrapper.Location = new Point(0, 251);
        passwordInputWrapper.Margin = new Padding(0, 5, 0, 11);
        passwordInputWrapper.Name = "passwordInputWrapper";
        passwordInputWrapper.Padding = new Padding(12, 8, 6, 6);
        passwordInputWrapper.Size = new Size(380, 38);
        passwordInputWrapper.TabIndex = 3;
        passwordInputWrapper.Paint += inputWrapper_Paint;
        // 
        // passwordTextBox
        // 
        passwordTextBox.AccessibleName = "Password";
        passwordTextBox.BackColor = Color.FromArgb(248, 250, 252);
        passwordTextBox.BorderStyle = BorderStyle.None;
        passwordTextBox.Dock = DockStyle.Fill;
        passwordTextBox.Font = new Font("Segoe UI", 10F);
        passwordTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        passwordTextBox.Location = new Point(12, 8);
        passwordTextBox.MaxLength = 128;
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(328, 18);
        passwordTextBox.TabIndex = 3;
        passwordTextBox.UseSystemPasswordChar = true;
        passwordTextBox.Enter += inputControl_FocusChanged;
        passwordTextBox.Leave += inputControl_FocusChanged;
        // 
        // togglePasswordButton
        // 
        togglePasswordButton.AccessibleName = "Show password";
        togglePasswordButton.BackColor = Color.FromArgb(248, 250, 252);
        togglePasswordButton.Cursor = Cursors.Hand;
        togglePasswordButton.Dock = DockStyle.Right;
        togglePasswordButton.FlatAppearance.BorderSize = 0;
        togglePasswordButton.FlatStyle = FlatStyle.Flat;
        togglePasswordButton.Location = new Point(340, 8);
        togglePasswordButton.Margin = new Padding(0);
        togglePasswordButton.Name = "togglePasswordButton";
        togglePasswordButton.Size = new Size(34, 24);
        togglePasswordButton.TabIndex = 4;
        togglePasswordButton.TabStop = false;
        togglePasswordButton.UseVisualStyleBackColor = false;
        togglePasswordButton.Click += togglePasswordButton_Click;
        togglePasswordButton.Paint += togglePasswordButton_Paint;
        togglePasswordButton.MouseEnter += togglePasswordButton_MouseEnter;
        togglePasswordButton.MouseLeave += togglePasswordButton_MouseLeave;
        // 
        // buttonPanel
        // 
        buttonPanel.BackColor = Color.White;
        buttonPanel.Controls.Add(loginButton);
        buttonPanel.Controls.Add(exitButton);
        buttonPanel.Dock = DockStyle.Fill;
        buttonPanel.Location = new Point(0, 300);
        buttonPanel.Margin = new Padding(0);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Size = new Size(380, 52);
        buttonPanel.TabIndex = 4;
        buttonPanel.WrapContents = false;
        // 
        // loginButton
        // 
        loginButton.BackColor = Color.FromArgb(15, 39, 68);
        loginButton.Cursor = Cursors.Hand;
        loginButton.FlatAppearance.BorderSize = 0;
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        loginButton.ForeColor = Color.White;
        loginButton.Location = new Point(0, 2);
        loginButton.Margin = new Padding(0, 2, 10, 0);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(254, 40);
        loginButton.TabIndex = 0;
        loginButton.Text = "&Sign in";
        loginButton.UseVisualStyleBackColor = false;
        loginButton.EnabledChanged += actionButton_EnabledChanged;
        loginButton.Click += loginButton_Click;
        loginButton.Paint += roundedButton_Paint;
        // 
        // exitButton
        // 
        exitButton.BackColor = Color.FromArgb(244, 247, 250);
        exitButton.Cursor = Cursors.Hand;
        exitButton.FlatAppearance.BorderSize = 0;
        exitButton.FlatStyle = FlatStyle.Flat;
        exitButton.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        exitButton.ForeColor = Color.FromArgb(82, 102, 122);
        exitButton.Location = new Point(264, 2);
        exitButton.Margin = new Padding(0, 2, 0, 0);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(116, 40);
        exitButton.TabIndex = 1;
        exitButton.Text = "E&xit";
        exitButton.UseVisualStyleBackColor = false;
        exitButton.Click += exitButton_Click;
        exitButton.Paint += roundedButton_Paint;
        // 
        // progressBar
        // 
        progressBar.Dock = DockStyle.Top;
        progressBar.Location = new Point(0, 356);
        progressBar.Margin = new Padding(0, 4, 0, 4);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(380, 4);
        progressBar.Style = ProgressBarStyle.Marquee;
        progressBar.TabIndex = 5;
        progressBar.Visible = false;
        // 
        // statusLabel
        // 
        statusLabel.AccessibleName = "Sign-in status";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9.25F);
        statusLabel.ForeColor = Color.FromArgb(185, 28, 28);
        statusLabel.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
        statusLabel.Location = new Point(0, 364);
        statusLabel.Margin = new Padding(0);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(380, 140);
        statusLabel.TabIndex = 6;
        // 
        // LoginForm
        // 
        AcceptButton = loginButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        CancelButton = exitButton;
        ClientSize = new Size(980, 620);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimumSize = new Size(900, 620);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Manila-TMO | Personnel sign in";
        FormClosing += LoginForm_FormClosing;
        rootLayout.ResumeLayout(false);
        posterPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)loginPosterPictureBox).EndInit();
        rightHostPanel.ResumeLayout(false);
        credentialsLayout.ResumeLayout(false);
        brandHeaderPanel.ResumeLayout(false);
        brandHeaderPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).EndInit();
        usernameInputWrapper.ResumeLayout(false);
        usernameInputWrapper.PerformLayout();
        passwordInputWrapper.ResumeLayout(false);
        passwordInputWrapper.PerformLayout();
        buttonPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Website Rendering Helpers (Manila-TMO Design System)
    // -------------------------------------------------------------------------

    private void rightHostPanel_Paint(object? sender, PaintEventArgs e)
    {
        using var dividerPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
        e.Graphics.DrawLine(dividerPen, 0, 0, 0, rightHostPanel.Height);
    }

    private void brandHeaderPanel_Paint(object? sender, PaintEventArgs e)
    {
        using var dividerPen = new Pen(Color.FromArgb(235, 240, 245), 1f);
        e.Graphics.DrawLine(dividerPen, 0, brandHeaderPanel.Height - 1, brandHeaderPanel.Width, brandHeaderPanel.Height - 1);
    }

    private void rightHostPanel_Resize(object? sender, EventArgs e)
    {
        int x = Math.Max(24, (rightHostPanel.ClientSize.Width - credentialsLayout.Width) / 2);
        int y = Math.Max(24, (rightHostPanel.ClientSize.Height - credentialsLayout.Height) / 2);
        credentialsLayout.Location = new Point(x, y);
    }

    private void inputWrapper_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel wrapper) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        bool isFocused = wrapper.ContainsFocus;
        Color borderColor = isFocused
            ? Color.FromArgb(15, 39, 68)
            : Color.FromArgb(203, 213, 225);

        Rectangle bounds = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
        using var path = CreateRoundedRect(bounds, 6);
        using var borderPen = new Pen(borderColor, isFocused ? 1.5f : 1f);
        e.Graphics.DrawPath(borderPen, path);
    }

    private void inputControl_FocusChanged(object? sender, EventArgs e)
    {
        if (sender is Control ctrl && ctrl.Parent is Panel wrapper)
        {
            Color bg = ctrl.Focused ? Color.White : Color.FromArgb(248, 250, 252);
            wrapper.BackColor = bg;
            ctrl.BackColor = bg;
            if (wrapper == passwordInputWrapper)
            {
                togglePasswordButton.BackColor = bg;
                togglePasswordButton.Invalidate();
            }
            wrapper.Invalidate();
        }
    }

    private void togglePasswordButton_Click(object? sender, EventArgs e)
    {
        bool isCurrentlyHidden = passwordTextBox.UseSystemPasswordChar;
        passwordTextBox.UseSystemPasswordChar = !isCurrentlyHidden;
        togglePasswordButton.AccessibleName = isCurrentlyHidden ? "Hide password" : "Show password";
        togglePasswordButton.Invalidate();
        passwordTextBox.Focus();
        passwordTextBox.SelectionStart = passwordTextBox.TextLength;
    }

    private void togglePasswordButton_MouseEnter(object? sender, EventArgs e)
    {
        isPasswordToggleHovered = true;
        togglePasswordButton.Invalidate();
    }

    private void togglePasswordButton_MouseLeave(object? sender, EventArgs e)
    {
        isPasswordToggleHovered = false;
        togglePasswordButton.Invalidate();
    }

    private void togglePasswordButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Color baseBg = passwordInputWrapper.BackColor;
        using (var bgBrush = new SolidBrush(baseBg))
        {
            e.Graphics.FillRectangle(bgBrush, btn.ClientRectangle);
        }

        if (isPasswordToggleHovered)
        {
            Rectangle hoverBounds = new Rectangle(2, 1, btn.Width - 5, btn.Height - 3);
            using var hoverPath = CreateRoundedRect(hoverBounds, 4);
            using var hoverBrush = new SolidBrush(Color.FromArgb(226, 232, 240));
            e.Graphics.FillPath(hoverBrush, hoverPath);
        }

        bool isPasswordVisible = !passwordTextBox.UseSystemPasswordChar;
        Color iconColor = (isPasswordToggleHovered || isPasswordVisible)
            ? Color.FromArgb(15, 39, 68)
            : Color.FromArgb(100, 116, 139);

        float cx = btn.Width / 2f;
        float cy = btn.Height / 2f;

        using var eyePath = new System.Drawing.Drawing2D.GraphicsPath();
        eyePath.AddBezier(cx - 8f, cy, cx - 4f, cy - 5.5f, cx + 4f, cy - 5.5f, cx + 8f, cy);
        eyePath.AddBezier(cx + 8f, cy, cx + 4f, cy + 5.5f, cx - 4f, cy + 5.5f, cx - 8f, cy);
        eyePath.CloseFigure();

        using var strokePen = new Pen(iconColor, 1.5f)
        {
            StartCap = System.Drawing.Drawing2D.LineCap.Round,
            EndCap = System.Drawing.Drawing2D.LineCap.Round
        };
        e.Graphics.DrawPath(strokePen, eyePath);

        using (var pupilBrush = new SolidBrush(iconColor))
        {
            e.Graphics.FillEllipse(pupilBrush, cx - 2.2f, cy - 2.2f, 4.4f, 4.4f);
        }

        if (isPasswordVisible)
        {
            Color maskColor = isPasswordToggleHovered ? Color.FromArgb(226, 232, 240) : baseBg;
            using var gapPen = new Pen(maskColor, 3.2f)
            {
                StartCap = System.Drawing.Drawing2D.LineCap.Round,
                EndCap = System.Drawing.Drawing2D.LineCap.Round
            };
            e.Graphics.DrawLine(gapPen, cx - 6.5f, cy + 5.5f, cx + 6.5f, cy - 5.5f);
            e.Graphics.DrawLine(strokePen, cx - 6.5f, cy + 5.5f, cx + 6.5f, cy - 5.5f);
        }
    }

    private void roundedButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
        const int radius = 6;

        bool isPrimary = btn == loginButton;
        Color fillColor;
        Color borderColor;
        Color textColor;

        if (!btn.Enabled)
        {
            fillColor = Color.FromArgb(148, 163, 184);
            borderColor = fillColor;
            textColor = Color.White;
        }
        else if (isPrimary)
        {
            fillColor = Color.FromArgb(15, 39, 68);
            borderColor = fillColor;
            textColor = Color.White;
        }
        else
        {
            fillColor = Color.FromArgb(244, 247, 250);
            borderColor = Color.FromArgb(203, 213, 225);
            textColor = Color.FromArgb(82, 102, 122);
        }

        btn.Region = new Region(CreateRoundedRect(new Rectangle(0, 0, btn.Width, btn.Height), radius));
        using var path = CreateRoundedRect(bounds, radius);
        using (var fillBrush = new SolidBrush(fillColor))
        {
            e.Graphics.FillPath(fillBrush, path);
        }

        if (!isPrimary)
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
