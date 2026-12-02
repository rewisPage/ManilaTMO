#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class MyProfileForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label identityLabel = null!;
    private Panel profileCardPanel = null!;
    private TableLayoutPanel fieldsPanel = null!;
    private Panel footerPanel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Label statusLabel = null!;
    private Button saveButton = null!;
    private Button reloadButton = null!;
    private Button closeButton = null!;

    private Label houseLabel = null!;
    private Panel houseInputWrapper = null!;
    private TextBox houseTextBox = null!;

    private Label streetLabel = null!;
    private Panel streetInputWrapper = null!;
    private TextBox streetTextBox = null!;

    private Label regionLabel = null!;
    private Panel regionComboWrapper = null!;
    private ComboBox regionComboBox = null!;

    private Label cityLabel = null!;
    private Panel cityComboWrapper = null!;
    private ComboBox cityComboBox = null!;

    private Label barangayLabel = null!;
    private Panel barangayComboWrapper = null!;
    private ComboBox barangayComboBox = null!;

    private Label zipLabel = null!;
    private Panel zipInputWrapper = null!;
    private TextBox zipTextBox = null!;

    private Label mobileLabel = null!;
    private Panel mobileInputWrapper = null!;
    private TextBox mobileTextBox = null!;

    private Label landlineLabel = null!;
    private Panel landlineInputWrapper = null!;
    private TextBox landlineTextBox = null!;

    private Label emailLabel = null!;
    private Panel emailInputWrapper = null!;
    private TextBox emailTextBox = null!;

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
        identityLabel = new Label();
        profileCardPanel = new Panel();
        fieldsPanel = new TableLayoutPanel();
        houseLabel = new Label();
        streetLabel = new Label();
        houseInputWrapper = new Panel();
        houseTextBox = new TextBox();
        streetInputWrapper = new Panel();
        streetTextBox = new TextBox();
        regionLabel = new Label();
        cityLabel = new Label();
        regionComboWrapper = new Panel();
        regionComboBox = new ComboBox();
        cityComboWrapper = new Panel();
        cityComboBox = new ComboBox();
        barangayLabel = new Label();
        zipLabel = new Label();
        barangayComboWrapper = new Panel();
        barangayComboBox = new ComboBox();
        zipInputWrapper = new Panel();
        zipTextBox = new TextBox();
        mobileLabel = new Label();
        landlineLabel = new Label();
        mobileInputWrapper = new Panel();
        mobileTextBox = new TextBox();
        landlineInputWrapper = new Panel();
        landlineTextBox = new TextBox();
        emailLabel = new Label();
        emailInputWrapper = new Panel();
        emailTextBox = new TextBox();
        footerPanel = new Panel();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        closeButton = new Button();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        profileCardPanel.SuspendLayout();
        fieldsPanel.SuspendLayout();
        houseInputWrapper.SuspendLayout();
        streetInputWrapper.SuspendLayout();
        regionComboWrapper.SuspendLayout();
        cityComboWrapper.SuspendLayout();
        barangayComboWrapper.SuspendLayout();
        zipInputWrapper.SuspendLayout();
        mobileInputWrapper.SuspendLayout();
        landlineInputWrapper.SuspendLayout();
        emailInputWrapper.SuspendLayout();
        footerPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(profileCardPanel, 0, 1);
        rootLayout.Controls.Add(footerPanel, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(28, 22, 28, 20);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        rootLayout.Size = new Size(860, 620);
        rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.Transparent;
        headerPanel.Controls.Add(headerAccentBar);
        headerPanel.Controls.Add(identityLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(28, 22);
        headerPanel.Margin = new Padding(0, 0, 0, 6);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(804, 42);
        headerPanel.TabIndex = 0;
        // 
        // headerAccentBar
        // 
        headerAccentBar.BackColor = Color.FromArgb(15, 39, 68);
        headerAccentBar.Location = new Point(0, 5);
        headerAccentBar.Name = "headerAccentBar";
        headerAccentBar.Size = new Size(4, 30);
        headerAccentBar.TabIndex = 0;
        // 
        // identityLabel
        // 
        identityLabel.AccessibleName = "Personnel identity";
        identityLabel.AutoEllipsis = true;
        identityLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        identityLabel.ForeColor = Color.FromArgb(15, 39, 68);
        identityLabel.Location = new Point(14, 1);
        identityLabel.Name = "identityLabel";
        identityLabel.Size = new Size(786, 38);
        identityLabel.TabIndex = 1;
        identityLabel.Text = "My Profile";
        identityLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // profileCardPanel
        // 
        profileCardPanel.BackColor = Color.White;
        profileCardPanel.Controls.Add(fieldsPanel);
        profileCardPanel.Dock = DockStyle.Fill;
        profileCardPanel.Location = new Point(28, 74);
        profileCardPanel.Margin = new Padding(0, 4, 0, 12);
        profileCardPanel.Name = "profileCardPanel";
        profileCardPanel.Padding = new Padding(24, 20, 24, 20);
        profileCardPanel.Size = new Size(804, 460);
        profileCardPanel.TabIndex = 1;
        profileCardPanel.Paint += cardPanel_Paint;
        // 
        // fieldsPanel
        // 
        fieldsPanel.BackColor = Color.White;
        fieldsPanel.ColumnCount = 2;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fieldsPanel.Controls.Add(houseLabel, 0, 0);
        fieldsPanel.Controls.Add(streetLabel, 1, 0);
        fieldsPanel.Controls.Add(houseInputWrapper, 0, 1);
        fieldsPanel.Controls.Add(streetInputWrapper, 1, 1);
        fieldsPanel.Controls.Add(regionLabel, 0, 2);
        fieldsPanel.Controls.Add(cityLabel, 1, 2);
        fieldsPanel.Controls.Add(regionComboWrapper, 0, 3);
        fieldsPanel.Controls.Add(cityComboWrapper, 1, 3);
        fieldsPanel.Controls.Add(barangayLabel, 0, 4);
        fieldsPanel.Controls.Add(zipLabel, 1, 4);
        fieldsPanel.Controls.Add(barangayComboWrapper, 0, 5);
        fieldsPanel.Controls.Add(zipInputWrapper, 1, 5);
        fieldsPanel.Controls.Add(mobileLabel, 0, 6);
        fieldsPanel.Controls.Add(landlineLabel, 1, 6);
        fieldsPanel.Controls.Add(mobileInputWrapper, 0, 7);
        fieldsPanel.Controls.Add(landlineInputWrapper, 1, 7);
        fieldsPanel.Controls.Add(emailLabel, 0, 8);
        fieldsPanel.Controls.Add(emailInputWrapper, 0, 9);
        fieldsPanel.Dock = DockStyle.Fill;
        fieldsPanel.Location = new Point(24, 20);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.RowCount = 11;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        fieldsPanel.Size = new Size(756, 420);
        fieldsPanel.TabIndex = 0;
        // 
        // houseLabel
        // 
        houseLabel.Dock = DockStyle.Fill;
        houseLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        houseLabel.ForeColor = Color.FromArgb(82, 102, 122);
        houseLabel.Location = new Point(0, 0);
        houseLabel.Margin = new Padding(0, 0, 12, 0);
        houseLabel.Name = "houseLabel";
        houseLabel.Size = new Size(366, 22);
        houseLabel.TabIndex = 0;
        houseLabel.Text = "House number";
        houseLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // streetLabel
        // 
        streetLabel.Dock = DockStyle.Fill;
        streetLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        streetLabel.ForeColor = Color.FromArgb(82, 102, 122);
        streetLabel.Location = new Point(390, 0);
        streetLabel.Margin = new Padding(12, 0, 0, 0);
        streetLabel.Name = "streetLabel";
        streetLabel.Size = new Size(366, 22);
        streetLabel.TabIndex = 2;
        streetLabel.Text = "Street / subdivision *";
        streetLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // houseInputWrapper
        // 
        houseInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        houseInputWrapper.Controls.Add(houseTextBox);
        houseInputWrapper.Dock = DockStyle.Fill;
        houseInputWrapper.Location = new Point(0, 26);
        houseInputWrapper.Margin = new Padding(0, 4, 12, 4);
        houseInputWrapper.Name = "houseInputWrapper";
        houseInputWrapper.Padding = new Padding(10, 8, 10, 6);
        houseInputWrapper.Size = new Size(366, 34);
        houseInputWrapper.TabIndex = 1;
        houseInputWrapper.Paint += inputWrapper_Paint;
        // 
        // houseTextBox
        // 
        houseTextBox.AccessibleName = "House number";
        houseTextBox.BackColor = Color.FromArgb(248, 250, 252);
        houseTextBox.BorderStyle = BorderStyle.None;
        houseTextBox.Dock = DockStyle.Fill;
        houseTextBox.Font = new Font("Segoe UI", 9.5F);
        houseTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        houseTextBox.Location = new Point(10, 8);
        houseTextBox.MaxLength = 30;
        houseTextBox.Name = "houseTextBox";
        houseTextBox.Size = new Size(346, 17);
        houseTextBox.TabIndex = 0;
        houseTextBox.TextChanged += edited;
        houseTextBox.Enter += inputControl_FocusChanged;
        houseTextBox.Leave += inputControl_FocusChanged;
        // 
        // streetInputWrapper
        // 
        streetInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        streetInputWrapper.Controls.Add(streetTextBox);
        streetInputWrapper.Dock = DockStyle.Fill;
        streetInputWrapper.Location = new Point(390, 26);
        streetInputWrapper.Margin = new Padding(12, 4, 0, 4);
        streetInputWrapper.Name = "streetInputWrapper";
        streetInputWrapper.Padding = new Padding(10, 8, 10, 6);
        streetInputWrapper.Size = new Size(366, 34);
        streetInputWrapper.TabIndex = 3;
        streetInputWrapper.Paint += inputWrapper_Paint;
        // 
        // streetTextBox
        // 
        streetTextBox.AccessibleName = "Street / subdivision *";
        streetTextBox.BackColor = Color.FromArgb(248, 250, 252);
        streetTextBox.BorderStyle = BorderStyle.None;
        streetTextBox.Dock = DockStyle.Fill;
        streetTextBox.Font = new Font("Segoe UI", 9.5F);
        streetTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        streetTextBox.Location = new Point(10, 8);
        streetTextBox.MaxLength = 150;
        streetTextBox.Name = "streetTextBox";
        streetTextBox.Size = new Size(346, 17);
        streetTextBox.TabIndex = 1;
        streetTextBox.TextChanged += edited;
        streetTextBox.Enter += inputControl_FocusChanged;
        streetTextBox.Leave += inputControl_FocusChanged;
        // 
        // regionLabel
        // 
        regionLabel.Dock = DockStyle.Fill;
        regionLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        regionLabel.ForeColor = Color.FromArgb(82, 102, 122);
        regionLabel.Location = new Point(0, 68);
        regionLabel.Margin = new Padding(0, 4, 12, 0);
        regionLabel.Name = "regionLabel";
        regionLabel.Size = new Size(366, 22);
        regionLabel.TabIndex = 4;
        regionLabel.Text = "Region *";
        regionLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // cityLabel
        // 
        cityLabel.Dock = DockStyle.Fill;
        cityLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        cityLabel.ForeColor = Color.FromArgb(82, 102, 122);
        cityLabel.Location = new Point(390, 68);
        cityLabel.Margin = new Padding(12, 4, 0, 0);
        cityLabel.Name = "cityLabel";
        cityLabel.Size = new Size(366, 22);
        cityLabel.TabIndex = 6;
        cityLabel.Text = "City / municipality *";
        cityLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // regionComboWrapper
        // 
        regionComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        regionComboWrapper.Controls.Add(regionComboBox);
        regionComboWrapper.Dock = DockStyle.Fill;
        regionComboWrapper.Location = new Point(0, 94);
        regionComboWrapper.Margin = new Padding(0, 4, 12, 4);
        regionComboWrapper.Name = "regionComboWrapper";
        regionComboWrapper.Padding = new Padding(6, 5, 6, 4);
        regionComboWrapper.Size = new Size(366, 34);
        regionComboWrapper.TabIndex = 5;
        regionComboWrapper.Paint += inputWrapper_Paint;
        // 
        // regionComboBox
        // 
        regionComboBox.AccessibleName = "Region *";
        regionComboBox.BackColor = Color.FromArgb(248, 250, 252);
        regionComboBox.Dock = DockStyle.Fill;
        regionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        regionComboBox.FlatStyle = FlatStyle.Flat;
        regionComboBox.Font = new Font("Segoe UI", 9.5F);
        regionComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        regionComboBox.Location = new Point(6, 5);
        regionComboBox.Name = "regionComboBox";
        regionComboBox.Size = new Size(354, 25);
        regionComboBox.TabIndex = 2;
        regionComboBox.SelectedIndexChanged += regionComboBox_SelectedIndexChanged;
        regionComboBox.Enter += inputControl_FocusChanged;
        regionComboBox.Leave += inputControl_FocusChanged;
        // 
        // cityComboWrapper
        // 
        cityComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        cityComboWrapper.Controls.Add(cityComboBox);
        cityComboWrapper.Dock = DockStyle.Fill;
        cityComboWrapper.Location = new Point(390, 94);
        cityComboWrapper.Margin = new Padding(12, 4, 0, 4);
        cityComboWrapper.Name = "cityComboWrapper";
        cityComboWrapper.Padding = new Padding(6, 5, 6, 4);
        cityComboWrapper.Size = new Size(366, 34);
        cityComboWrapper.TabIndex = 7;
        cityComboWrapper.Paint += inputWrapper_Paint;
        // 
        // cityComboBox
        // 
        cityComboBox.AccessibleName = "City / municipality *";
        cityComboBox.BackColor = Color.FromArgb(248, 250, 252);
        cityComboBox.Dock = DockStyle.Fill;
        cityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cityComboBox.FlatStyle = FlatStyle.Flat;
        cityComboBox.Font = new Font("Segoe UI", 9.5F);
        cityComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        cityComboBox.Location = new Point(6, 5);
        cityComboBox.Name = "cityComboBox";
        cityComboBox.Size = new Size(354, 25);
        cityComboBox.TabIndex = 3;
        cityComboBox.SelectedIndexChanged += cityComboBox_SelectedIndexChanged;
        cityComboBox.Enter += inputControl_FocusChanged;
        cityComboBox.Leave += inputControl_FocusChanged;
        // 
        // barangayLabel
        // 
        barangayLabel.Dock = DockStyle.Fill;
        barangayLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        barangayLabel.ForeColor = Color.FromArgb(82, 102, 122);
        barangayLabel.Location = new Point(0, 136);
        barangayLabel.Margin = new Padding(0, 4, 12, 0);
        barangayLabel.Name = "barangayLabel";
        barangayLabel.Size = new Size(366, 22);
        barangayLabel.TabIndex = 8;
        barangayLabel.Text = "Barangay *";
        barangayLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // zipLabel
        // 
        zipLabel.Dock = DockStyle.Fill;
        zipLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        zipLabel.ForeColor = Color.FromArgb(82, 102, 122);
        zipLabel.Location = new Point(390, 136);
        zipLabel.Margin = new Padding(12, 4, 0, 0);
        zipLabel.Name = "zipLabel";
        zipLabel.Size = new Size(366, 22);
        zipLabel.TabIndex = 10;
        zipLabel.Text = "ZIP code *";
        zipLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // barangayComboWrapper
        // 
        barangayComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        barangayComboWrapper.Controls.Add(barangayComboBox);
        barangayComboWrapper.Dock = DockStyle.Fill;
        barangayComboWrapper.Location = new Point(0, 162);
        barangayComboWrapper.Margin = new Padding(0, 4, 12, 4);
        barangayComboWrapper.Name = "barangayComboWrapper";
        barangayComboWrapper.Padding = new Padding(6, 5, 6, 4);
        barangayComboWrapper.Size = new Size(366, 34);
        barangayComboWrapper.TabIndex = 9;
        barangayComboWrapper.Paint += inputWrapper_Paint;
        // 
        // barangayComboBox
        // 
        barangayComboBox.AccessibleName = "Barangay *";
        barangayComboBox.BackColor = Color.FromArgb(248, 250, 252);
        barangayComboBox.Dock = DockStyle.Fill;
        barangayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        barangayComboBox.FlatStyle = FlatStyle.Flat;
        barangayComboBox.Font = new Font("Segoe UI", 9.5F);
        barangayComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        barangayComboBox.Location = new Point(6, 5);
        barangayComboBox.Name = "barangayComboBox";
        barangayComboBox.Size = new Size(354, 25);
        barangayComboBox.TabIndex = 4;
        barangayComboBox.SelectedIndexChanged += edited;
        barangayComboBox.Enter += inputControl_FocusChanged;
        barangayComboBox.Leave += inputControl_FocusChanged;
        // 
        // zipInputWrapper
        // 
        zipInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        zipInputWrapper.Controls.Add(zipTextBox);
        zipInputWrapper.Dock = DockStyle.Fill;
        zipInputWrapper.Location = new Point(390, 162);
        zipInputWrapper.Margin = new Padding(12, 4, 0, 4);
        zipInputWrapper.Name = "zipInputWrapper";
        zipInputWrapper.Padding = new Padding(10, 8, 10, 6);
        zipInputWrapper.Size = new Size(366, 34);
        zipInputWrapper.TabIndex = 11;
        zipInputWrapper.Paint += inputWrapper_Paint;
        // 
        // zipTextBox
        // 
        zipTextBox.AccessibleName = "ZIP code *";
        zipTextBox.BackColor = Color.FromArgb(248, 250, 252);
        zipTextBox.BorderStyle = BorderStyle.None;
        zipTextBox.Dock = DockStyle.Fill;
        zipTextBox.Font = new Font("Segoe UI", 9.5F);
        zipTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        zipTextBox.Location = new Point(10, 8);
        zipTextBox.MaxLength = 4;
        zipTextBox.Name = "zipTextBox";
        zipTextBox.Size = new Size(346, 17);
        zipTextBox.TabIndex = 5;
        zipTextBox.TextChanged += edited;
        zipTextBox.Enter += inputControl_FocusChanged;
        zipTextBox.Leave += inputControl_FocusChanged;
        // 
        // mobileLabel
        // 
        mobileLabel.Dock = DockStyle.Fill;
        mobileLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        mobileLabel.ForeColor = Color.FromArgb(82, 102, 122);
        mobileLabel.Location = new Point(0, 204);
        mobileLabel.Margin = new Padding(0, 4, 12, 0);
        mobileLabel.Name = "mobileLabel";
        mobileLabel.Size = new Size(366, 22);
        mobileLabel.TabIndex = 12;
        mobileLabel.Text = "Mobile number";
        mobileLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // landlineLabel
        // 
        landlineLabel.Dock = DockStyle.Fill;
        landlineLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        landlineLabel.ForeColor = Color.FromArgb(82, 102, 122);
        landlineLabel.Location = new Point(390, 204);
        landlineLabel.Margin = new Padding(12, 4, 0, 0);
        landlineLabel.Name = "landlineLabel";
        landlineLabel.Size = new Size(366, 22);
        landlineLabel.TabIndex = 14;
        landlineLabel.Text = "Landline number";
        landlineLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // mobileInputWrapper
        // 
        mobileInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        mobileInputWrapper.Controls.Add(mobileTextBox);
        mobileInputWrapper.Dock = DockStyle.Fill;
        mobileInputWrapper.Location = new Point(0, 230);
        mobileInputWrapper.Margin = new Padding(0, 4, 12, 4);
        mobileInputWrapper.Name = "mobileInputWrapper";
        mobileInputWrapper.Padding = new Padding(10, 8, 10, 6);
        mobileInputWrapper.Size = new Size(366, 34);
        mobileInputWrapper.TabIndex = 13;
        mobileInputWrapper.Paint += inputWrapper_Paint;
        // 
        // mobileTextBox
        // 
        mobileTextBox.AccessibleName = "Mobile number";
        mobileTextBox.BackColor = Color.FromArgb(248, 250, 252);
        mobileTextBox.BorderStyle = BorderStyle.None;
        mobileTextBox.Dock = DockStyle.Fill;
        mobileTextBox.Font = new Font("Segoe UI", 9.5F);
        mobileTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        mobileTextBox.Location = new Point(10, 8);
        mobileTextBox.MaxLength = 25;
        mobileTextBox.Name = "mobileTextBox";
        mobileTextBox.Size = new Size(346, 17);
        mobileTextBox.TabIndex = 6;
        mobileTextBox.TextChanged += edited;
        mobileTextBox.Enter += inputControl_FocusChanged;
        mobileTextBox.Leave += inputControl_FocusChanged;
        // 
        // landlineInputWrapper
        // 
        landlineInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        landlineInputWrapper.Controls.Add(landlineTextBox);
        landlineInputWrapper.Dock = DockStyle.Fill;
        landlineInputWrapper.Location = new Point(390, 230);
        landlineInputWrapper.Margin = new Padding(12, 4, 0, 4);
        landlineInputWrapper.Name = "landlineInputWrapper";
        landlineInputWrapper.Padding = new Padding(10, 8, 10, 6);
        landlineInputWrapper.Size = new Size(366, 34);
        landlineInputWrapper.TabIndex = 15;
        landlineInputWrapper.Paint += inputWrapper_Paint;
        // 
        // landlineTextBox
        // 
        landlineTextBox.AccessibleName = "Landline number";
        landlineTextBox.BackColor = Color.FromArgb(248, 250, 252);
        landlineTextBox.BorderStyle = BorderStyle.None;
        landlineTextBox.Dock = DockStyle.Fill;
        landlineTextBox.Font = new Font("Segoe UI", 9.5F);
        landlineTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        landlineTextBox.Location = new Point(10, 8);
        landlineTextBox.MaxLength = 25;
        landlineTextBox.Name = "landlineTextBox";
        landlineTextBox.Size = new Size(346, 17);
        landlineTextBox.TabIndex = 7;
        landlineTextBox.TextChanged += edited;
        landlineTextBox.Enter += inputControl_FocusChanged;
        landlineTextBox.Leave += inputControl_FocusChanged;
        // 
        // emailLabel
        // 
        fieldsPanel.SetColumnSpan(emailLabel, 2);
        emailLabel.Dock = DockStyle.Fill;
        emailLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        emailLabel.ForeColor = Color.FromArgb(82, 102, 122);
        emailLabel.Location = new Point(0, 272);
        emailLabel.Margin = new Padding(0, 4, 0, 0);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(756, 22);
        emailLabel.TabIndex = 16;
        emailLabel.Text = "Email address";
        emailLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // emailInputWrapper
        // 
        emailInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        fieldsPanel.SetColumnSpan(emailInputWrapper, 2);
        emailInputWrapper.Controls.Add(emailTextBox);
        emailInputWrapper.Dock = DockStyle.Fill;
        emailInputWrapper.Location = new Point(0, 298);
        emailInputWrapper.Margin = new Padding(0, 4, 0, 4);
        emailInputWrapper.Name = "emailInputWrapper";
        emailInputWrapper.Padding = new Padding(10, 8, 10, 6);
        emailInputWrapper.Size = new Size(756, 34);
        emailInputWrapper.TabIndex = 17;
        emailInputWrapper.Paint += inputWrapper_Paint;
        // 
        // emailTextBox
        // 
        emailTextBox.AccessibleName = "Email address";
        emailTextBox.BackColor = Color.FromArgb(248, 250, 252);
        emailTextBox.BorderStyle = BorderStyle.None;
        emailTextBox.Dock = DockStyle.Fill;
        emailTextBox.Font = new Font("Segoe UI", 9.5F);
        emailTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        emailTextBox.Location = new Point(10, 8);
        emailTextBox.MaxLength = 254;
        emailTextBox.Name = "emailTextBox";
        emailTextBox.Size = new Size(736, 17);
        emailTextBox.TabIndex = 8;
        emailTextBox.TextChanged += edited;
        emailTextBox.Enter += inputControl_FocusChanged;
        emailTextBox.Leave += inputControl_FocusChanged;
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Controls.Add(actionsPanel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(28, 546);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(804, 54);
        footerPanel.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.AccessibleName = "Profile status";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9.25F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(432, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(14, 0, 0, 0);
        statusLabel.Size = new Size(372, 54);
        statusLabel.TabIndex = 1;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // actionsPanel
        // 
        actionsPanel.BackColor = Color.Transparent;
        actionsPanel.Controls.Add(saveButton);
        actionsPanel.Controls.Add(reloadButton);
        actionsPanel.Controls.Add(closeButton);
        actionsPanel.Dock = DockStyle.Left;
        actionsPanel.Location = new Point(0, 0);
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 8, 0, 8);
        actionsPanel.Size = new Size(432, 54);
        actionsPanel.TabIndex = 0;
        actionsPanel.WrapContents = false;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(15, 39, 68);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(0, 8);
        saveButton.Margin = new Padding(0, 0, 8, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(104, 38);
        saveButton.TabIndex = 0;
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.EnabledChanged += actionButton_EnabledChanged;
        saveButton.Click += saveButton_Click;
        saveButton.Paint += roundedButton_Paint;
        // 
        // reloadButton
        // 
        reloadButton.BackColor = Color.White;
        reloadButton.Cursor = Cursors.Hand;
        reloadButton.FlatAppearance.BorderSize = 0;
        reloadButton.FlatStyle = FlatStyle.Flat;
        reloadButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        reloadButton.ForeColor = Color.FromArgb(15, 39, 68);
        reloadButton.Location = new Point(112, 8);
        reloadButton.Margin = new Padding(0, 0, 8, 0);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(192, 38);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "Reload / discard changes";
        reloadButton.UseVisualStyleBackColor = false;
        reloadButton.EnabledChanged += actionButton_EnabledChanged;
        reloadButton.Click += reloadButton_Click;
        reloadButton.Paint += roundedButton_Paint;
        // 
        // closeButton
        // 
        closeButton.BackColor = Color.FromArgb(244, 247, 250);
        closeButton.Cursor = Cursors.Hand;
        closeButton.FlatAppearance.BorderSize = 0;
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        closeButton.ForeColor = Color.FromArgb(82, 102, 122);
        closeButton.Location = new Point(312, 8);
        closeButton.Margin = new Padding(0);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(104, 38);
        closeButton.TabIndex = 2;
        closeButton.Text = "Close";
        closeButton.UseVisualStyleBackColor = false;
        closeButton.Click += closeButton_Click;
        closeButton.Paint += roundedButton_Paint;
        // 
        // MyProfileForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = closeButton;
        ClientSize = new Size(860, 620);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(760, 600);
        Name = "MyProfileForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "My Profile — Manila-TMO";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        profileCardPanel.ResumeLayout(false);
        fieldsPanel.ResumeLayout(false);
        houseInputWrapper.ResumeLayout(false);
        houseInputWrapper.PerformLayout();
        streetInputWrapper.ResumeLayout(false);
        streetInputWrapper.PerformLayout();
        regionComboWrapper.ResumeLayout(false);
        cityComboWrapper.ResumeLayout(false);
        barangayComboWrapper.ResumeLayout(false);
        zipInputWrapper.ResumeLayout(false);
        zipInputWrapper.PerformLayout();
        mobileInputWrapper.ResumeLayout(false);
        mobileInputWrapper.PerformLayout();
        landlineInputWrapper.ResumeLayout(false);
        landlineInputWrapper.PerformLayout();
        emailInputWrapper.ResumeLayout(false);
        emailInputWrapper.PerformLayout();
        footerPanel.ResumeLayout(false);
        actionsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Rendering Helpers (Manila-TMO Workspace Palette)
    // -------------------------------------------------------------------------

    private void cardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
        using var borderPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
        e.Graphics.DrawRectangle(borderPen, bounds);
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
            wrapper.Invalidate();
        }
    }

    private void roundedButton_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Button btn) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = new Rectangle(0, 0, btn.Width - 1, btn.Height - 1);
        const int radius = 6;

        bool isPrimary = btn == saveButton;
        Color fillColor;
        Color borderColor;
        Color textColor;

        if (!btn.Enabled)
        {
            fillColor = Color.FromArgb(241, 245, 249);
            borderColor = Color.FromArgb(226, 232, 240);
            textColor = Color.FromArgb(148, 163, 184);
        }
        else if (isPrimary)
        {
            fillColor = Color.FromArgb(15, 39, 68);
            borderColor = fillColor;
            textColor = Color.White;
        }
        else if (btn == closeButton)
        {
            fillColor = Color.FromArgb(244, 247, 250);
            borderColor = Color.FromArgb(203, 213, 225);
            textColor = Color.FromArgb(82, 102, 122);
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

        if (!isPrimary || !btn.Enabled)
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
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
