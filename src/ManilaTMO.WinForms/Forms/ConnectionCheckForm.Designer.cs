#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class ConnectionCheckForm
{
    private System.ComponentModel.IContainer? components = null;
    private Label titleLabel = null!;
    private Label descriptionLabel = null!;
    private Label statusLabel = null!;
    private Label helpLabel = null!;
    private Label logPathLabel = null!;
    private ProgressBar progressBar = null!;
    private Button retryButton = null!;
    private Button exitButton = null!;
    private TableLayoutPanel layout = null!;
    private FlowLayoutPanel buttonPanel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_lifetimeDisposed)
        {
            _closing = true;
            _lifetimeDisposed = true;
            _lifetime.Cancel();
            _lifetime.Dispose();
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ConnectionCheckForm));
        titleLabel = new Label();
        descriptionLabel = new Label();
        statusLabel = new Label();
        helpLabel = new Label();
        logPathLabel = new Label();
        progressBar = new ProgressBar();
        retryButton = new Button();
        exitButton = new Button();
        layout = new TableLayoutPanel();
        buttonPanel = new FlowLayoutPanel();
        pictureBox1 = new PictureBox();
        pictureBox2 = new PictureBox();
        pictureBox3 = new PictureBox();
        layout.SuspendLayout();
        buttonPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
        SuspendLayout();
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.Location = new Point(24, 24);
        titleLabel.Margin = new Padding(0, 0, 0, 8);
        titleLabel.Name = "titleLabel";
        titleLabel.Padding = new Padding(100, 0, 0, 0);
        titleLabel.Size = new Size(278, 37);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Manila-TMO";
        // 
        // descriptionLabel
        // 
        descriptionLabel.AutoSize = true;
        descriptionLabel.Location = new Point(24, 69);
        descriptionLabel.Margin = new Padding(0, 0, 0, 20);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Padding = new Padding(100, 0, 0, 0);
        descriptionLabel.Size = new Size(308, 30);
        descriptionLabel.TabIndex = 1;
        descriptionLabel.Text = "Driver Violations Management System\nLocal SQL Server connection";
        // 
        // statusLabel
        // 
        statusLabel.Location = new Point(24, 119);
        statusLabel.Margin = new Padding(0, 0, 0, 12);
        statusLabel.MinimumSize = new Size(0, 95);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(317, 158);
        statusLabel.TabIndex = 2;
        statusLabel.Text = "Ready to check the connection.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // helpLabel
        // 
        helpLabel.AutoSize = true;
        helpLabel.Dock = DockStyle.Fill;
        helpLabel.Location = new Point(24, 321);
        helpLabel.Margin = new Padding(0, 12, 0, 12);
        helpLabel.Name = "helpLabel";
        helpLabel.Size = new Size(632, 30);
        helpLabel.TabIndex = 4;
        helpLabel.Text = "If the connection fails, start your local SQL Server instance and check appsettings.json beside the application. Then select Retry.";
        // 
        // logPathLabel
        // 
        logPathLabel.AutoSize = true;
        logPathLabel.Dock = DockStyle.Fill;
        logPathLabel.Location = new Point(24, 363);
        logPathLabel.Margin = new Padding(0, 0, 0, 16);
        logPathLabel.Name = "logPathLabel";
        logPathLabel.Size = new Size(632, 15);
        logPathLabel.TabIndex = 5;
        logPathLabel.Text = "Diagnostic logs";
        // 
        // progressBar
        // 
        progressBar.Dock = DockStyle.Fill;
        progressBar.Location = new Point(24, 289);
        progressBar.Margin = new Padding(0, 0, 0, 6);
        progressBar.MarqueeAnimationSpeed = 30;
        progressBar.Name = "progressBar";
        progressBar.Size = new Size(632, 14);
        progressBar.Style = ProgressBarStyle.Marquee;
        progressBar.TabIndex = 3;
        progressBar.Visible = false;
        // 
        // retryButton
        // 
        retryButton.AutoSize = true;
        retryButton.Location = new Point(403, 3);
        retryButton.MinimumSize = new Size(120, 36);
        retryButton.Name = "retryButton";
        retryButton.Size = new Size(120, 36);
        retryButton.TabIndex = 1;
        retryButton.Text = "&Retry";
        retryButton.Click += retryButton_Click;
        // 
        // exitButton
        // 
        exitButton.AutoSize = true;
        exitButton.Location = new Point(529, 3);
        exitButton.MinimumSize = new Size(100, 36);
        exitButton.Name = "exitButton";
        exitButton.Size = new Size(100, 36);
        exitButton.TabIndex = 0;
        exitButton.Text = "E&xit";
        exitButton.Click += exitButton_Click;
        // 
        // layout
        // 
        layout.BackColor = Color.WhiteSmoke;
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(statusLabel, 0, 2);
        layout.Controls.Add(titleLabel, 0, 0);
        layout.Controls.Add(descriptionLabel, 0, 1);
        layout.Controls.Add(progressBar, 0, 3);
        layout.Controls.Add(helpLabel, 0, 4);
        layout.Controls.Add(logPathLabel, 0, 5);
        layout.Controls.Add(buttonPanel, 0, 6);
        layout.Dock = DockStyle.Fill;
        layout.Location = new Point(0, 0);
        layout.Name = "layout";
        layout.Padding = new Padding(24);
        layout.RowCount = 7;
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle());
        layout.RowStyles.Add(new RowStyle());
        layout.Size = new Size(680, 460);
        layout.TabIndex = 0;
        // 
        // buttonPanel
        // 
        buttonPanel.AutoSize = true;
        buttonPanel.Controls.Add(exitButton);
        buttonPanel.Controls.Add(retryButton);
        buttonPanel.Dock = DockStyle.Fill;
        buttonPanel.FlowDirection = FlowDirection.RightToLeft;
        buttonPanel.Location = new Point(24, 394);
        buttonPanel.Margin = new Padding(0);
        buttonPanel.Name = "buttonPanel";
        buttonPanel.Size = new Size(632, 42);
        buttonPanel.TabIndex = 6;
        // 
        // pictureBox1
        // 
        pictureBox1.BackColor = Color.Transparent;
        pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
        pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
        pictureBox1.InitialImage = null;
        pictureBox1.Location = new Point(24, 24);
        pictureBox1.Name = "pictureBox1";
        pictureBox1.Size = new Size(90, 90);
        pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox1.TabIndex = 1;
        pictureBox1.TabStop = false;
        // 
        // pictureBox2
        // 
        pictureBox2.Location = new Point(24, 119);
        pictureBox2.Name = "pictureBox2";
        pictureBox2.Size = new Size(632, 158);
        pictureBox2.TabIndex = 2;
        pictureBox2.TabStop = false;
        // 
        // pictureBox3
        // 
        pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
        pictureBox3.Location = new Point(344, 24);
        pictureBox3.Name = "pictureBox3";
        pictureBox3.Size = new Size(312, 253);
        pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
        pictureBox3.TabIndex = 3;
        pictureBox3.TabStop = false;
        // 
        // ConnectionCheckForm
        // 
        AcceptButton = retryButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.WhiteSmoke;
        CancelButton = exitButton;
        ClientSize = new Size(680, 460);
        Controls.Add(pictureBox3);
        Controls.Add(pictureBox1);
        Controls.Add(layout);
        Controls.Add(pictureBox2);
        Font = new Font("Segoe UI", 9F);
        Icon = (Icon)resources.GetObject("$this.Icon");
        MaximizeBox = false;
        MinimumSize = new Size(650, 490);
        Name = "ConnectionCheckForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Manila-TMO - Connection Check";
        FormClosing += ConnectionCheckForm_FormClosing;
        Shown += ConnectionCheckForm_Shown;
        layout.ResumeLayout(false);
        layout.PerformLayout();
        buttonPanel.ResumeLayout(false);
        buttonPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
        ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
        ResumeLayout(false);
    }

    private PictureBox pictureBox1 = null!;
    private PictureBox pictureBox2 = null!;
    private PictureBox pictureBox3 = null!;
}
