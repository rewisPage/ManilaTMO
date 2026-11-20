#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!, credentialsLayout = null!;
    private Panel posterPanel = null!;
    private PictureBox logoPictureBox = null!, loginPosterPictureBox = null!;
    private Label brandLabel = null!, titleLabel = null!, subtitleLabel = null!, usernameLabel = null!, passwordLabel = null!, statusLabel = null!;
    private TextBox usernameTextBox = null!, passwordTextBox = null!;
    private Button loginButton = null!, exitButton = null!;
    private ProgressBar progressBar = null!;
    private FlowLayoutPanel buttonPanel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
        rootLayout = new TableLayoutPanel();
        posterPanel = new Panel();
        loginPosterPictureBox = new PictureBox();
        brandLabel = new Label();
        credentialsLayout = new TableLayoutPanel();
        logoPictureBox = new PictureBox();
        titleLabel = new Label();
        subtitleLabel = new Label();
        usernameLabel = new Label();
        usernameTextBox = new TextBox();
        passwordLabel = new Label();
        passwordTextBox = new TextBox();
        buttonPanel = new FlowLayoutPanel();
        loginButton = new Button();
        exitButton = new Button();
        progressBar = new ProgressBar();
        statusLabel = new Label();
        rootLayout.SuspendLayout();
        posterPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)loginPosterPictureBox).BeginInit();
        credentialsLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).BeginInit();
        buttonPanel.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.ColumnCount = 2;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56F));
        rootLayout.Controls.Add(posterPanel, 0, 0);
        rootLayout.Controls.Add(credentialsLayout, 1, 0);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(24);
        rootLayout.RowCount = 1;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(960, 620);
        rootLayout.TabIndex = 0;
        //
        // posterPanel
        //
        posterPanel.BackColor = Color.FromArgb(20, 42, 67);
        posterPanel.Controls.Add(loginPosterPictureBox);
        posterPanel.Controls.Add(brandLabel);
        posterPanel.Dock = DockStyle.Fill;
        posterPanel.Location = new Point(24, 24);
        posterPanel.Margin = new Padding(0, 0, 28, 0);
        posterPanel.Name = "posterPanel";
        posterPanel.Padding = new Padding(18);
        posterPanel.Size = new Size(373, 572);
        posterPanel.TabIndex = 0;
        //
        // loginPosterPictureBox
        //
        loginPosterPictureBox.AccessibleName = "Login poster";
        loginPosterPictureBox.BackColor = Color.FromArgb(230, 237, 243);
        loginPosterPictureBox.BorderStyle = BorderStyle.FixedSingle;
        loginPosterPictureBox.Dock = DockStyle.Fill;
        loginPosterPictureBox.Image = (Image)resources.GetObject("loginPosterPictureBox.Image");
        loginPosterPictureBox.Location = new Point(18, 18);
        loginPosterPictureBox.Name = "loginPosterPictureBox";
        loginPosterPictureBox.Size = new Size(337, 470);
        loginPosterPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
        loginPosterPictureBox.TabIndex = 0;
        loginPosterPictureBox.TabStop = false;
        //
        // brandLabel
        //
        brandLabel.Dock = DockStyle.Bottom;
        brandLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        brandLabel.ForeColor = Color.White;
        brandLabel.Location = new Point(18, 488);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(337, 66);
        brandLabel.TabIndex = 1;
        brandLabel.Text = "MANILA-TMO\r\nTraffic Management Office";
        brandLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // credentialsLayout
        //
        credentialsLayout.ColumnCount = 1;
        credentialsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        credentialsLayout.Controls.Add(logoPictureBox, 0, 0);
        credentialsLayout.Controls.Add(titleLabel, 0, 1);
        credentialsLayout.Controls.Add(subtitleLabel, 0, 2);
        credentialsLayout.Controls.Add(usernameLabel, 0, 3);
        credentialsLayout.Controls.Add(usernameTextBox, 0, 4);
        credentialsLayout.Controls.Add(passwordLabel, 0, 5);
        credentialsLayout.Controls.Add(passwordTextBox, 0, 6);
        credentialsLayout.Controls.Add(buttonPanel, 0, 7);
        credentialsLayout.Controls.Add(progressBar, 0, 8);
        credentialsLayout.Controls.Add(statusLabel, 0, 9);
        credentialsLayout.Dock = DockStyle.Fill;
        credentialsLayout.Location = new Point(425, 24);
        credentialsLayout.Margin = new Padding(0);
        credentialsLayout.Name = "credentialsLayout";
        credentialsLayout.RowCount = 11;
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        credentialsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        credentialsLayout.Size = new Size(511, 572);
        credentialsLayout.TabIndex = 1;
        //
        // logoPictureBox
        //
        logoPictureBox.Image = (Image)resources.GetObject("logoPictureBox.Image");
        logoPictureBox.Location = new Point(3, 3);
        logoPictureBox.Name = "logoPictureBox";
        logoPictureBox.Size = new Size(78, 78);
        logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        logoPictureBox.TabIndex = 0;
        logoPictureBox.TabStop = false;
        //
        // titleLabel
        //
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 23F, FontStyle.Bold);
        titleLabel.Location = new Point(3, 88);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(505, 48);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Personnel sign in";
        //
        // subtitleLabel
        //
        subtitleLabel.Dock = DockStyle.Fill;
        subtitleLabel.ForeColor = Color.FromArgb(84, 100, 117);
        subtitleLabel.Location = new Point(3, 136);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(505, 55);
        subtitleLabel.TabIndex = 2;
        subtitleLabel.Text = "Driver Violations Management System";
        //
        // usernameLabel
        //
        usernameLabel.Dock = DockStyle.Fill;
        usernameLabel.Location = new Point(3, 191);
        usernameLabel.Name = "usernameLabel";
        usernameLabel.Size = new Size(505, 28);
        usernameLabel.TabIndex = 0;
        usernameLabel.Text = "&Username";
        //
        // usernameTextBox
        //
        usernameTextBox.AccessibleName = "Username";
        usernameTextBox.Dock = DockStyle.Top;
        usernameTextBox.Location = new Point(3, 222);
        usernameTextBox.MaxLength = 50;
        usernameTextBox.Name = "usernameTextBox";
        usernameTextBox.Size = new Size(505, 27);
        usernameTextBox.TabIndex = 1;
        //
        // passwordLabel
        //
        passwordLabel.Dock = DockStyle.Fill;
        passwordLabel.Location = new Point(3, 267);
        passwordLabel.Name = "passwordLabel";
        passwordLabel.Size = new Size(505, 28);
        passwordLabel.TabIndex = 2;
        passwordLabel.Text = "&Password";
        //
        // passwordTextBox
        //
        passwordTextBox.AccessibleName = "Password";
        passwordTextBox.Dock = DockStyle.Top;
        passwordTextBox.Location = new Point(3, 298);
        passwordTextBox.MaxLength = 128;
        passwordTextBox.Name = "passwordTextBox";
        passwordTextBox.Size = new Size(505, 27);
        passwordTextBox.TabIndex = 3;
        passwordTextBox.UseSystemPasswordChar = true;
        //
        // buttonPanel
        //
        buttonPanel.Controls.Add(loginButton);
        buttonPanel.Controls.Add(exitButton);
        buttonPanel.Dock = DockStyle.Fill;
        buttonPanel.Location = new Point(3, 346);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Size = new Size(505, 52);
        buttonPanel.TabIndex = 4;
        buttonPanel.WrapContents = false;
        //
        // loginButton
        //
        loginButton.BackColor = Color.FromArgb(20, 66, 101);
        loginButton.FlatStyle = FlatStyle.Flat;
        loginButton.ForeColor = Color.White;
        loginButton.Location = new Point(3, 3);
        loginButton.Name = "loginButton";
        loginButton.Size = new Size(148, 44);
        loginButton.TabIndex = 0;
        loginButton.Text = "&Sign in";
        loginButton.UseVisualStyleBackColor = false;
        loginButton.Click += loginButton_Click;
        //
        // exitButton
        //
        exitButton.Location = new Point(157, 3);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(100, 44);
        exitButton.TabIndex = 1;
        exitButton.Text = "E&xit";
        exitButton.Click += exitButton_Click;
        //
        // progressBar
        //
        progressBar.Dock = DockStyle.Fill;
        progressBar.Location = new Point(3, 404);
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(505, 6);
        progressBar.Style = ProgressBarStyle.Marquee;
        progressBar.TabIndex = 5;
        progressBar.Visible = false;
        //
        // statusLabel
        //
        statusLabel.AccessibleName = "Sign-in status";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.ForeColor = Color.Firebrick;
        statusLabel.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
        statusLabel.Location = new Point(3, 413);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(505, 64);
        statusLabel.TabIndex = 6;
        //
        // LoginForm
        //
        AcceptButton = loginButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        CancelButton = exitButton;
        ClientSize = new Size(960, 620);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 11F);
        ForeColor = Color.FromArgb(20, 42, 67);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimumSize = new Size(900, 630);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Manila-TMO | Personnel sign in";
        FormClosing += LoginForm_FormClosing;
        rootLayout.ResumeLayout(false);
        posterPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)loginPosterPictureBox).EndInit();
        credentialsLayout.ResumeLayout(false);
        credentialsLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).EndInit();
        buttonPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
