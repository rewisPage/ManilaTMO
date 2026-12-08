#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!, headerLayout = null!, bodyLayout = null!, contentLayout = null!, navigationLayout = null!;
    private PictureBox logoPictureBox = null!, mainBannerPictureBox = null!, mainPosterPictureBox = null!;
    private Label brandLabel = null!, identityLabel = null!, titleLabel = null!, descriptionLabel = null!, posterLabel = null!;
    private Button logoutButton = null!, driversButton = null!, vehiclesButton = null!, violationsButton = null!,
        enforcersButton = null!, personnelButton = null!, profileButton = null!, ticketsButton = null!, reportsButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        rootLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        logoPictureBox = new PictureBox();
        brandLabel = new Label();
        identityLabel = new Label();
        logoutButton = new Button();
        bodyLayout = new TableLayoutPanel();
        navigationLayout = new TableLayoutPanel();
        driversButton = new Button();
        vehiclesButton = new Button();
        violationsButton = new Button();
        enforcersButton = new Button();
        personnelButton = new Button();
        profileButton = new Button();
        ticketsButton = new Button();
        reportsButton = new Button();
        contentLayout = new TableLayoutPanel();
        mainBannerPictureBox = new PictureBox();
        titleLabel = new Label();
        descriptionLabel = new Label();
        mainPosterPictureBox = new PictureBox();
        posterLabel = new Label();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).BeginInit();
        bodyLayout.SuspendLayout();
        navigationLayout.SuspendLayout();
        contentLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)mainBannerPictureBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)mainPosterPictureBox).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(bodyLayout, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(24);
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1584, 861);
        rootLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.ColumnCount = 3;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 122F));
        headerLayout.Controls.Add(logoPictureBox, 0, 0);
        headerLayout.Controls.Add(brandLabel, 1, 0);
        headerLayout.Controls.Add(identityLabel, 1, 1);
        headerLayout.Controls.Add(logoutButton, 2, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(27, 27);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 2;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Size = new Size(1530, 90);
        headerLayout.TabIndex = 0;
        // 
        // logoPictureBox
        // 
        logoPictureBox.Image = (Image)resources.GetObject("logoPictureBox.Image");
        logoPictureBox.Location = new Point(3, 3);
        logoPictureBox.Name = "logoPictureBox";
        headerLayout.SetRowSpan(logoPictureBox, 2);
        logoPictureBox.Size = new Size(76, 76);
        logoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        logoPictureBox.TabIndex = 0;
        logoPictureBox.TabStop = false;
        // 
        // brandLabel
        // 
        brandLabel.Dock = DockStyle.Fill;
        brandLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        brandLabel.Location = new Point(89, 0);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(1316, 42);
        brandLabel.TabIndex = 1;
        brandLabel.Text = "MANILA-TMO";
        // 
        // identityLabel
        // 
        identityLabel.AccessibleName = "Signed-in personnel";
        identityLabel.AutoEllipsis = true;
        identityLabel.Dock = DockStyle.Fill;
        identityLabel.ForeColor = Color.FromArgb(84, 100, 117);
        identityLabel.Location = new Point(89, 42);
        identityLabel.Name = "identityLabel";
        identityLabel.Size = new Size(1316, 48);
        identityLabel.TabIndex = 2;
        // 
        // logoutButton
        // 
        logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        logoutButton.Location = new Point(1411, 3);
        logoutButton.Name = "logoutButton";
        headerLayout.SetRowSpan(logoutButton, 2);
        logoutButton.Size = new Size(116, 44);
        logoutButton.TabIndex = 0;
        logoutButton.Text = "&Logout";
        logoutButton.Click += logoutButton_Click;
        // 
        // bodyLayout
        // 
        bodyLayout.ColumnCount = 2;
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 216F));
        bodyLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bodyLayout.Controls.Add(navigationLayout, 0, 0);
        bodyLayout.Controls.Add(contentLayout, 1, 0);
        bodyLayout.Dock = DockStyle.Fill;
        bodyLayout.Location = new Point(27, 123);
        bodyLayout.Name = "bodyLayout";
        bodyLayout.RowCount = 1;
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        bodyLayout.Size = new Size(1530, 711);
        bodyLayout.TabIndex = 1;
        // 
        // navigationLayout
        // 
        navigationLayout.BackColor = Color.FromArgb(20, 42, 67);
        navigationLayout.ColumnCount = 1;
        navigationLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        navigationLayout.Controls.Add(driversButton, 0, 0);
        navigationLayout.Controls.Add(vehiclesButton, 0, 1);
        navigationLayout.Controls.Add(violationsButton, 0, 2);
        navigationLayout.Controls.Add(enforcersButton, 0, 3);
        navigationLayout.Controls.Add(personnelButton, 0, 4);
        navigationLayout.Controls.Add(profileButton, 0, 5);
        navigationLayout.Controls.Add(ticketsButton, 0, 6);
        navigationLayout.Controls.Add(reportsButton, 0, 7);
        navigationLayout.Dock = DockStyle.Fill;
        navigationLayout.Location = new Point(0, 0);
        navigationLayout.Margin = new Padding(0, 0, 20, 0);
        navigationLayout.Name = "navigationLayout";
        navigationLayout.Padding = new Padding(12);
        navigationLayout.RowCount = 9;
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        navigationLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        navigationLayout.Size = new Size(196, 711);
        navigationLayout.TabIndex = 0;
        // 
        // driversButton
        // 
        driversButton.BackColor = Color.FromArgb(235, 240, 245);
        driversButton.Dock = DockStyle.Fill;
        driversButton.Enabled = false;
        driversButton.Location = new Point(15, 15);
        driversButton.Name = "driversButton";
        driversButton.Size = new Size(166, 42);
        driversButton.TabIndex = 0;
        driversButton.Text = "Drivers";
        driversButton.UseVisualStyleBackColor = false;
        driversButton.Click += driversButton_Click;
        // 
        // vehiclesButton
        // 
        vehiclesButton.BackColor = Color.FromArgb(235, 240, 245);
        vehiclesButton.Dock = DockStyle.Fill;
        vehiclesButton.Enabled = false;
        vehiclesButton.Location = new Point(15, 63);
        vehiclesButton.Name = "vehiclesButton";
        vehiclesButton.Size = new Size(166, 42);
        vehiclesButton.TabIndex = 1;
        vehiclesButton.Text = "Vehicles";
        vehiclesButton.UseVisualStyleBackColor = false;
        vehiclesButton.Click += vehiclesButton_Click;
        // 
        // violationsButton
        // 
        violationsButton.BackColor = Color.FromArgb(235, 240, 245);
        violationsButton.Dock = DockStyle.Fill;
        violationsButton.Enabled = false;
        violationsButton.Location = new Point(15, 111);
        violationsButton.Name = "violationsButton";
        violationsButton.Size = new Size(166, 42);
        violationsButton.TabIndex = 2;
        violationsButton.Text = "Violations";
        violationsButton.UseVisualStyleBackColor = false;
        violationsButton.Click += violationsButton_Click;
        // 
        // enforcersButton
        // 
        enforcersButton.BackColor = Color.FromArgb(235, 240, 245);
        enforcersButton.Dock = DockStyle.Fill;
        enforcersButton.Enabled = false;
        enforcersButton.Location = new Point(15, 159);
        enforcersButton.Name = "enforcersButton";
        enforcersButton.Size = new Size(166, 42);
        enforcersButton.TabIndex = 3;
        enforcersButton.Text = "Traffic Enforcers";
        enforcersButton.UseVisualStyleBackColor = false;
        enforcersButton.Click += enforcersButton_Click;
        // 
        // personnelButton
        // 
        personnelButton.BackColor = Color.FromArgb(235, 240, 245);
        personnelButton.Dock = DockStyle.Fill;
        personnelButton.Enabled = false;
        personnelButton.Location = new Point(15, 207);
        personnelButton.Name = "personnelButton";
        personnelButton.Size = new Size(166, 42);
        personnelButton.TabIndex = 4;
        personnelButton.Text = "Agency Personnel";
        personnelButton.UseVisualStyleBackColor = false;
        personnelButton.Click += personnelButton_Click;
        // 
        // profileButton
        // 
        profileButton.BackColor = Color.FromArgb(235, 240, 245);
        profileButton.Dock = DockStyle.Fill;
        profileButton.Enabled = false;
        profileButton.Location = new Point(15, 255);
        profileButton.Name = "profileButton";
        profileButton.Size = new Size(166, 42);
        profileButton.TabIndex = 5;
        profileButton.Text = "My Profile";
        profileButton.UseVisualStyleBackColor = false;
        profileButton.Click += profileButton_Click;
        // 
        // ticketsButton
        // 
        ticketsButton.BackColor = Color.FromArgb(235, 240, 245);
        ticketsButton.Dock = DockStyle.Fill;
        ticketsButton.Enabled = false;
        ticketsButton.Location = new Point(15, 303);
        ticketsButton.Name = "ticketsButton";
        ticketsButton.Size = new Size(166, 42);
        ticketsButton.TabIndex = 6;
        ticketsButton.Text = "Driver Violations";
        ticketsButton.UseVisualStyleBackColor = false;
        ticketsButton.Click += ticketsButton_Click;
        // 
        // reportsButton
        // 
        reportsButton.BackColor = Color.FromArgb(235, 240, 245);
        reportsButton.Dock = DockStyle.Fill;
        reportsButton.Enabled = false;
        reportsButton.Location = new Point(15, 351);
        reportsButton.Name = "reportsButton";
        reportsButton.Size = new Size(166, 42);
        reportsButton.TabIndex = 7;
        reportsButton.Text = "Reports";
        reportsButton.UseVisualStyleBackColor = false;
        // 
        // contentLayout
        // 
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        contentLayout.Controls.Add(mainBannerPictureBox, 0, 0);
        contentLayout.Controls.Add(titleLabel, 0, 1);
        contentLayout.Controls.Add(descriptionLabel, 0, 2);
        contentLayout.Controls.Add(mainPosterPictureBox, 1, 1);
        contentLayout.Controls.Add(posterLabel, 1, 3);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Location = new Point(219, 3);
        contentLayout.Name = "contentLayout";
        contentLayout.RowCount = 4;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 164F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        contentLayout.Size = new Size(1308, 705);
        contentLayout.TabIndex = 1;
        // 
        // mainBannerPictureBox
        // 
        mainBannerPictureBox.AccessibleName = "Main banner";
        mainBannerPictureBox.BackColor = Color.FromArgb(230, 237, 243);
        mainBannerPictureBox.BorderStyle = BorderStyle.FixedSingle;
        contentLayout.SetColumnSpan(mainBannerPictureBox, 2);
        mainBannerPictureBox.Dock = DockStyle.Fill;
        mainBannerPictureBox.Image = (Image)resources.GetObject("mainBannerPictureBox.Image");
        mainBannerPictureBox.Location = new Point(0, 0);
        mainBannerPictureBox.Margin = new Padding(0, 0, 0, 16);
        mainBannerPictureBox.Name = "mainBannerPictureBox";
        mainBannerPictureBox.Size = new Size(1308, 148);
        mainBannerPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
        mainBannerPictureBox.TabIndex = 0;
        mainBannerPictureBox.TabStop = false;
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        titleLabel.Location = new Point(3, 164);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(804, 64);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Your workspace";
        // 
        // descriptionLabel
        // 
        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.ForeColor = Color.FromArgb(84, 100, 117);
        descriptionLabel.Location = new Point(3, 228);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(804, 445);
        descriptionLabel.TabIndex = 2;
        descriptionLabel.Text = "Driver Violations Management System\r\n\r\nManila Traffic Management Office";
        // 
        // mainPosterPictureBox
        // 
        mainPosterPictureBox.AccessibleName = "Main poster";
        mainPosterPictureBox.BackColor = Color.FromArgb(230, 237, 243);
        mainPosterPictureBox.BorderStyle = BorderStyle.FixedSingle;
        mainPosterPictureBox.Dock = DockStyle.Fill;
        mainPosterPictureBox.Image = (Image)resources.GetObject("mainPosterPictureBox.Image");
        mainPosterPictureBox.Location = new Point(830, 164);
        mainPosterPictureBox.Margin = new Padding(20, 0, 0, 0);
        mainPosterPictureBox.Name = "mainPosterPictureBox";
        contentLayout.SetRowSpan(mainPosterPictureBox, 2);
        mainPosterPictureBox.Size = new Size(478, 509);
        mainPosterPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
        mainPosterPictureBox.TabIndex = 3;
        mainPosterPictureBox.TabStop = false;
        // 
        // posterLabel
        // 
        posterLabel.Dock = DockStyle.Fill;
        posterLabel.ForeColor = Color.FromArgb(84, 100, 117);
        posterLabel.Location = new Point(813, 673);
        posterLabel.Name = "posterLabel";
        posterLabel.Size = new Size(492, 32);
        posterLabel.TabIndex = 4;
        posterLabel.Text = "Road safety information";
        posterLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.White;
        ClientSize = new Size(1584, 861);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 11F);
        ForeColor = Color.FromArgb(20, 42, 67);
        FormBorderStyle = FormBorderStyle.None;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimumSize = new Size(980, 660);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Manila-TMO | Workspace";
        rootLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)logoPictureBox).EndInit();
        bodyLayout.ResumeLayout(false);
        navigationLayout.ResumeLayout(false);
        contentLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)mainBannerPictureBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)mainPosterPictureBox).EndInit();
        ResumeLayout(false);
    }
}
