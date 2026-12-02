#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class TrafficEnforcerEditForm
{
    private System.ComponentModel.IContainer? components;
    private ErrorProvider errorProvider = null!;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label breadcrumbLabel = null!;
    private Button cancelButton = null!;

    private Panel metadataBannerPanel = null!;
    private Label metadataLabel = null!;

    private Panel formCardPanel = null!;
    private Panel scrollPanel = null!;
    private TableLayoutPanel fieldsPanel = null!;
    private Label identityHeading = null!;

    private Label badgeLabel = null!;
    private Panel badgeInputWrapper = null!;
    private TextBox badgeTextBox = null!;

    private Label firstNameLabel = null!;
    private Panel firstNameInputWrapper = null!;
    private TextBox firstNameTextBox = null!;

    private Label middleNameLabel = null!;
    private Panel middleNameInputWrapper = null!;
    private TextBox middleNameTextBox = null!;

    private Label lastNameLabel = null!;
    private Panel lastNameInputWrapper = null!;
    private TextBox lastNameTextBox = null!;

    private Label suffixLabel = null!;
    private Panel suffixInputWrapper = null!;
    private TextBox suffixTextBox = null!;

    private Panel footerPanel = null!;
    private Label statusLabel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button saveButton = null!;
    private Button reloadButton = null!;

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
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        breadcrumbLabel = new Label();
        cancelButton = new Button();
        metadataBannerPanel = new Panel();
        metadataLabel = new Label();
        formCardPanel = new Panel();
        scrollPanel = new Panel();
        fieldsPanel = new TableLayoutPanel();
        identityHeading = new Label();
        badgeLabel = new Label();
        badgeInputWrapper = new Panel();
        badgeTextBox = new TextBox();
        firstNameLabel = new Label();
        middleNameLabel = new Label();
        firstNameInputWrapper = new Panel();
        firstNameTextBox = new TextBox();
        middleNameInputWrapper = new Panel();
        middleNameTextBox = new TextBox();
        lastNameLabel = new Label();
        suffixLabel = new Label();
        lastNameInputWrapper = new Panel();
        lastNameTextBox = new TextBox();
        suffixInputWrapper = new Panel();
        suffixTextBox = new TextBox();
        footerPanel = new Panel();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        errorProvider = new ErrorProvider(components);
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        metadataBannerPanel.SuspendLayout();
        formCardPanel.SuspendLayout();
        scrollPanel.SuspendLayout();
        fieldsPanel.SuspendLayout();
        badgeInputWrapper.SuspendLayout();
        firstNameInputWrapper.SuspendLayout();
        middleNameInputWrapper.SuspendLayout();
        lastNameInputWrapper.SuspendLayout();
        suffixInputWrapper.SuspendLayout();
        footerPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(metadataBannerPanel, 0, 1);
        rootLayout.Controls.Add(formCardPanel, 0, 2);
        rootLayout.Controls.Add(footerPanel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 20, 26, 16);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.Size = new Size(760, 580);
        rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.Transparent;
        headerPanel.Controls.Add(headerAccentBar);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(breadcrumbLabel);
        headerPanel.Controls.Add(cancelButton);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(26, 20);
        headerPanel.Margin = new Padding(0, 0, 0, 6);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(708, 52);
        headerPanel.TabIndex = 0;
        // 
        // headerAccentBar
        // 
        headerAccentBar.BackColor = Color.FromArgb(15, 39, 68);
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
        titleLabel.Size = new Size(283, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Traffic Enforcer Details";
        // 
        // breadcrumbLabel
        // 
        breadcrumbLabel.AutoEllipsis = true;
        breadcrumbLabel.Font = new Font("Segoe UI", 9F);
        breadcrumbLabel.ForeColor = Color.FromArgb(82, 102, 122);
        breadcrumbLabel.Location = new Point(15, 33);
        breadcrumbLabel.Name = "breadcrumbLabel";
        breadcrumbLabel.Size = new Size(570, 17);
        breadcrumbLabel.TabIndex = 2;
        breadcrumbLabel.Text = "MANILA-TMO  •  Enforcer Registry  Officer Record";
        breadcrumbLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cancelButton
        // 
        cancelButton.AccessibleName = "Back";
        cancelButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cancelButton.BackColor = Color.FromArgb(244, 247, 250);
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        cancelButton.ForeColor = Color.FromArgb(51, 65, 85);
        cancelButton.Location = new Point(600, 4);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(108, 40);
        cancelButton.TabIndex = 3;
        cancelButton.Text = "← &Back";
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.Click += cancelButton_Click;
        cancelButton.Paint += roundedButton_Paint;
        // 
        // metadataBannerPanel
        // 
        metadataBannerPanel.BackColor = Color.White;
        metadataBannerPanel.Controls.Add(metadataLabel);
        metadataBannerPanel.Dock = DockStyle.Fill;
        metadataBannerPanel.Location = new Point(26, 78);
        metadataBannerPanel.Margin = new Padding(0, 0, 0, 10);
        metadataBannerPanel.Name = "metadataBannerPanel";
        metadataBannerPanel.Padding = new Padding(16, 4, 14, 4);
        metadataBannerPanel.Size = new Size(708, 36);
        metadataBannerPanel.TabIndex = 1;
        metadataBannerPanel.Paint += metadataBannerPanel_Paint;
        // 
        // metadataLabel
        // 
        metadataLabel.AutoEllipsis = true;
        metadataLabel.BackColor = Color.Transparent;
        metadataLabel.Dock = DockStyle.Fill;
        metadataLabel.Font = new Font("Segoe UI", 9F);
        metadataLabel.ForeColor = Color.FromArgb(82, 102, 122);
        metadataLabel.Location = new Point(16, 4);
        metadataLabel.Name = "metadataLabel";
        metadataLabel.Size = new Size(678, 28);
        metadataLabel.TabIndex = 0;
        metadataLabel.Text = "Required fields are marked *";
        metadataLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // formCardPanel
        // 
        formCardPanel.BackColor = Color.White;
        formCardPanel.Controls.Add(scrollPanel);
        formCardPanel.Dock = DockStyle.Fill;
        formCardPanel.Location = new Point(26, 124);
        formCardPanel.Margin = new Padding(0, 0, 0, 8);
        formCardPanel.Name = "formCardPanel";
        formCardPanel.Padding = new Padding(1);
        formCardPanel.Size = new Size(708, 380);
        formCardPanel.TabIndex = 2;
        formCardPanel.Paint += cardPanel_Paint;
        // 
        // scrollPanel
        // 
        scrollPanel.AutoScroll = true;
        scrollPanel.BackColor = Color.White;
        scrollPanel.Controls.Add(fieldsPanel);
        scrollPanel.Dock = DockStyle.Fill;
        scrollPanel.Location = new Point(1, 1);
        scrollPanel.Name = "scrollPanel";
        scrollPanel.Size = new Size(706, 378);
        scrollPanel.TabIndex = 0;
        // 
        // fieldsPanel
        // 
        fieldsPanel.AutoSize = true;
        fieldsPanel.BackColor = Color.White;
        fieldsPanel.ColumnCount = 2;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fieldsPanel.Controls.Add(identityHeading, 0, 0);
        fieldsPanel.Controls.Add(badgeLabel, 0, 1);
        fieldsPanel.Controls.Add(badgeInputWrapper, 0, 2);
        fieldsPanel.Controls.Add(firstNameLabel, 0, 3);
        fieldsPanel.Controls.Add(middleNameLabel, 1, 3);
        fieldsPanel.Controls.Add(firstNameInputWrapper, 0, 4);
        fieldsPanel.Controls.Add(middleNameInputWrapper, 1, 4);
        fieldsPanel.Controls.Add(lastNameLabel, 0, 5);
        fieldsPanel.Controls.Add(suffixLabel, 1, 5);
        fieldsPanel.Controls.Add(lastNameInputWrapper, 0, 6);
        fieldsPanel.Controls.Add(suffixInputWrapper, 1, 6);
        fieldsPanel.Dock = DockStyle.Top;
        fieldsPanel.Location = new Point(0, 0);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(22, 16, 22, 20);
        fieldsPanel.RowCount = 7;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.Size = new Size(706, 254);
        fieldsPanel.TabIndex = 0;
        // 
        // identityHeading
        // 
        fieldsPanel.SetColumnSpan(identityHeading, 2);
        identityHeading.Dock = DockStyle.Fill;
        identityHeading.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        identityHeading.ForeColor = Color.FromArgb(15, 39, 68);
        identityHeading.Location = new Point(22, 16);
        identityHeading.Margin = new Padding(0, 0, 0, 4);
        identityHeading.Name = "identityHeading";
        identityHeading.Size = new Size(662, 24);
        identityHeading.TabIndex = 0;
        identityHeading.Text = "ENFORCER IDENTITY DETAILS";
        identityHeading.TextAlign = ContentAlignment.MiddleLeft;
        identityHeading.Paint += sectionHeader_Paint;
        // 
        // badgeLabel
        // 
        fieldsPanel.SetColumnSpan(badgeLabel, 2);
        badgeLabel.Dock = DockStyle.Fill;
        badgeLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        badgeLabel.ForeColor = Color.FromArgb(82, 102, 122);
        badgeLabel.Location = new Point(22, 46);
        badgeLabel.Margin = new Padding(0, 2, 0, 0);
        badgeLabel.Name = "badgeLabel";
        badgeLabel.Size = new Size(662, 20);
        badgeLabel.TabIndex = 1;
        badgeLabel.Text = "BADGE NUMBER *";
        badgeLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // badgeInputWrapper
        // 
        badgeInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        fieldsPanel.SetColumnSpan(badgeInputWrapper, 2);
        badgeInputWrapper.Controls.Add(badgeTextBox);
        badgeInputWrapper.Dock = DockStyle.Fill;
        badgeInputWrapper.Location = new Point(22, 69);
        badgeInputWrapper.Margin = new Padding(0, 3, 0, 3);
        badgeInputWrapper.Name = "badgeInputWrapper";
        badgeInputWrapper.Padding = new Padding(10, 8, 24, 6);
        badgeInputWrapper.Size = new Size(662, 34);
        badgeInputWrapper.TabIndex = 2;
        badgeInputWrapper.Paint += inputWrapper_Paint;
        // 
        // badgeTextBox
        // 
        badgeTextBox.BackColor = Color.FromArgb(248, 250, 252);
        badgeTextBox.BorderStyle = BorderStyle.None;
        badgeTextBox.Dock = DockStyle.Fill;
        badgeTextBox.Font = new Font("Segoe UI", 9.5F);
        badgeTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        badgeTextBox.Location = new Point(10, 8);
        badgeTextBox.MaxLength = 30;
        badgeTextBox.Name = "badgeTextBox";
        badgeTextBox.Size = new Size(628, 17);
        badgeTextBox.TabIndex = 0;
        badgeTextBox.TextChanged += edited;
        badgeTextBox.Enter += inputControl_FocusChanged;
        badgeTextBox.Leave += inputControl_FocusChanged;
        // 
        // firstNameLabel
        // 
        firstNameLabel.Dock = DockStyle.Fill;
        firstNameLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        firstNameLabel.ForeColor = Color.FromArgb(82, 102, 122);
        firstNameLabel.Location = new Point(22, 108);
        firstNameLabel.Margin = new Padding(0, 2, 10, 0);
        firstNameLabel.Name = "firstNameLabel";
        firstNameLabel.Size = new Size(321, 22);
        firstNameLabel.TabIndex = 3;
        firstNameLabel.Text = "FIRST NAME *";
        firstNameLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // middleNameLabel
        // 
        middleNameLabel.Dock = DockStyle.Fill;
        middleNameLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        middleNameLabel.ForeColor = Color.FromArgb(82, 102, 122);
        middleNameLabel.Location = new Point(363, 108);
        middleNameLabel.Margin = new Padding(10, 2, 0, 0);
        middleNameLabel.Name = "middleNameLabel";
        middleNameLabel.Size = new Size(321, 22);
        middleNameLabel.TabIndex = 5;
        middleNameLabel.Text = "MIDDLE NAME (OPTIONAL)";
        middleNameLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // firstNameInputWrapper
        // 
        firstNameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        firstNameInputWrapper.Controls.Add(firstNameTextBox);
        firstNameInputWrapper.Dock = DockStyle.Fill;
        firstNameInputWrapper.Location = new Point(22, 133);
        firstNameInputWrapper.Margin = new Padding(0, 3, 10, 3);
        firstNameInputWrapper.Name = "firstNameInputWrapper";
        firstNameInputWrapper.Padding = new Padding(10, 8, 24, 6);
        firstNameInputWrapper.Size = new Size(321, 34);
        firstNameInputWrapper.TabIndex = 4;
        firstNameInputWrapper.Paint += inputWrapper_Paint;
        // 
        // firstNameTextBox
        // 
        firstNameTextBox.BackColor = Color.FromArgb(248, 250, 252);
        firstNameTextBox.BorderStyle = BorderStyle.None;
        firstNameTextBox.Dock = DockStyle.Fill;
        firstNameTextBox.Font = new Font("Segoe UI", 9.5F);
        firstNameTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        firstNameTextBox.Location = new Point(10, 8);
        firstNameTextBox.MaxLength = 60;
        firstNameTextBox.Name = "firstNameTextBox";
        firstNameTextBox.Size = new Size(287, 17);
        firstNameTextBox.TabIndex = 1;
        firstNameTextBox.TextChanged += edited;
        firstNameTextBox.Enter += inputControl_FocusChanged;
        firstNameTextBox.Leave += inputControl_FocusChanged;
        // 
        // middleNameInputWrapper
        // 
        middleNameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        middleNameInputWrapper.Controls.Add(middleNameTextBox);
        middleNameInputWrapper.Dock = DockStyle.Fill;
        middleNameInputWrapper.Location = new Point(363, 133);
        middleNameInputWrapper.Margin = new Padding(10, 3, 0, 3);
        middleNameInputWrapper.Name = "middleNameInputWrapper";
        middleNameInputWrapper.Padding = new Padding(10, 8, 24, 6);
        middleNameInputWrapper.Size = new Size(321, 34);
        middleNameInputWrapper.TabIndex = 6;
        middleNameInputWrapper.Paint += inputWrapper_Paint;
        // 
        // middleNameTextBox
        // 
        middleNameTextBox.BackColor = Color.FromArgb(248, 250, 252);
        middleNameTextBox.BorderStyle = BorderStyle.None;
        middleNameTextBox.Dock = DockStyle.Fill;
        middleNameTextBox.Font = new Font("Segoe UI", 9.5F);
        middleNameTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        middleNameTextBox.Location = new Point(10, 8);
        middleNameTextBox.MaxLength = 60;
        middleNameTextBox.Name = "middleNameTextBox";
        middleNameTextBox.Size = new Size(287, 17);
        middleNameTextBox.TabIndex = 2;
        middleNameTextBox.TextChanged += edited;
        middleNameTextBox.Enter += inputControl_FocusChanged;
        middleNameTextBox.Leave += inputControl_FocusChanged;
        // 
        // lastNameLabel
        // 
        lastNameLabel.Dock = DockStyle.Fill;
        lastNameLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        lastNameLabel.ForeColor = Color.FromArgb(82, 102, 122);
        lastNameLabel.Location = new Point(22, 172);
        lastNameLabel.Margin = new Padding(0, 2, 10, 0);
        lastNameLabel.Name = "lastNameLabel";
        lastNameLabel.Size = new Size(321, 22);
        lastNameLabel.TabIndex = 7;
        lastNameLabel.Text = "LAST NAME *";
        lastNameLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // suffixLabel
        // 
        suffixLabel.Dock = DockStyle.Fill;
        suffixLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        suffixLabel.ForeColor = Color.FromArgb(82, 102, 122);
        suffixLabel.Location = new Point(363, 172);
        suffixLabel.Margin = new Padding(10, 2, 0, 0);
        suffixLabel.Name = "suffixLabel";
        suffixLabel.Size = new Size(321, 22);
        suffixLabel.TabIndex = 9;
        suffixLabel.Text = "SUFFIX (OPTIONAL)";
        suffixLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // lastNameInputWrapper
        // 
        lastNameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        lastNameInputWrapper.Controls.Add(lastNameTextBox);
        lastNameInputWrapper.Dock = DockStyle.Fill;
        lastNameInputWrapper.Location = new Point(22, 197);
        lastNameInputWrapper.Margin = new Padding(0, 3, 10, 3);
        lastNameInputWrapper.Name = "lastNameInputWrapper";
        lastNameInputWrapper.Padding = new Padding(10, 8, 24, 6);
        lastNameInputWrapper.Size = new Size(321, 34);
        lastNameInputWrapper.TabIndex = 8;
        lastNameInputWrapper.Paint += inputWrapper_Paint;
        // 
        // lastNameTextBox
        // 
        lastNameTextBox.BackColor = Color.FromArgb(248, 250, 252);
        lastNameTextBox.BorderStyle = BorderStyle.None;
        lastNameTextBox.Dock = DockStyle.Fill;
        lastNameTextBox.Font = new Font("Segoe UI", 9.5F);
        lastNameTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        lastNameTextBox.Location = new Point(10, 8);
        lastNameTextBox.MaxLength = 60;
        lastNameTextBox.Name = "lastNameTextBox";
        lastNameTextBox.Size = new Size(287, 17);
        lastNameTextBox.TabIndex = 3;
        lastNameTextBox.TextChanged += edited;
        lastNameTextBox.Enter += inputControl_FocusChanged;
        lastNameTextBox.Leave += inputControl_FocusChanged;
        // 
        // suffixInputWrapper
        // 
        suffixInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        suffixInputWrapper.Controls.Add(suffixTextBox);
        suffixInputWrapper.Dock = DockStyle.Fill;
        suffixInputWrapper.Location = new Point(363, 197);
        suffixInputWrapper.Margin = new Padding(10, 3, 0, 3);
        suffixInputWrapper.Name = "suffixInputWrapper";
        suffixInputWrapper.Padding = new Padding(10, 8, 24, 6);
        suffixInputWrapper.Size = new Size(321, 34);
        suffixInputWrapper.TabIndex = 10;
        suffixInputWrapper.Paint += inputWrapper_Paint;
        // 
        // suffixTextBox
        // 
        suffixTextBox.BackColor = Color.FromArgb(248, 250, 252);
        suffixTextBox.BorderStyle = BorderStyle.None;
        suffixTextBox.Dock = DockStyle.Fill;
        suffixTextBox.Font = new Font("Segoe UI", 9.5F);
        suffixTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        suffixTextBox.Location = new Point(10, 8);
        suffixTextBox.MaxLength = 15;
        suffixTextBox.Name = "suffixTextBox";
        suffixTextBox.Size = new Size(287, 17);
        suffixTextBox.TabIndex = 4;
        suffixTextBox.TextChanged += edited;
        suffixTextBox.Enter += inputControl_FocusChanged;
        suffixTextBox.Leave += inputControl_FocusChanged;
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Controls.Add(actionsPanel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(26, 512);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(708, 52);
        footerPanel.TabIndex = 3;
        // 
        // statusLabel
        // 
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(15, 0, 8, 0);
        statusLabel.Size = new Size(468, 52);
        statusLabel.TabIndex = 0;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // actionsPanel
        // 
        actionsPanel.BackColor = Color.Transparent;
        actionsPanel.Controls.Add(saveButton);
        actionsPanel.Controls.Add(reloadButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.Location = new Point(468, 0);
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 5, 0, 5);
        actionsPanel.Size = new Size(240, 52);
        actionsPanel.TabIndex = 1;
        actionsPanel.WrapContents = false;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(15, 39, 68);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(4, 5);
        saveButton.Margin = new Padding(4, 0, 6, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(112, 34);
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
        reloadButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        reloadButton.ForeColor = Color.FromArgb(15, 39, 68);
        reloadButton.Location = new Point(128, 5);
        reloadButton.Margin = new Padding(6, 0, 0, 0);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(112, 34);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "Reload";
        reloadButton.UseVisualStyleBackColor = false;
        reloadButton.EnabledChanged += actionButton_EnabledChanged;
        reloadButton.Click += reloadButton_Click;
        reloadButton.Paint += roundedButton_Paint;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // TrafficEnforcerEditForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = cancelButton;
        ClientSize = new Size(760, 580);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(650, 540);
        Name = "TrafficEnforcerEditForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Traffic Enforcer Details — Manila-TMO";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        metadataBannerPanel.ResumeLayout(false);
        formCardPanel.ResumeLayout(false);
        scrollPanel.ResumeLayout(false);
        scrollPanel.PerformLayout();
        fieldsPanel.ResumeLayout(false);
        badgeInputWrapper.ResumeLayout(false);
        badgeInputWrapper.PerformLayout();
        firstNameInputWrapper.ResumeLayout(false);
        firstNameInputWrapper.PerformLayout();
        middleNameInputWrapper.ResumeLayout(false);
        middleNameInputWrapper.PerformLayout();
        lastNameInputWrapper.ResumeLayout(false);
        lastNameInputWrapper.PerformLayout();
        suffixInputWrapper.ResumeLayout(false);
        suffixInputWrapper.PerformLayout();
        footerPanel.ResumeLayout(false);
        actionsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Rendering Helpers (PersonnelDirectoryForm Design Parity)
    // -------------------------------------------------------------------------

    private void cardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
        using var borderPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
        e.Graphics.DrawRectangle(borderPen, bounds);
    }

    private void metadataBannerPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

        using var path = CreateRoundedRect(bounds, 6);
        using (var bgBrush = new SolidBrush(Color.White))
        {
            e.Graphics.FillPath(bgBrush, path);
        }

        var prevClip = e.Graphics.Clip;
        e.Graphics.SetClip(path);
        using (var accentBrush = new SolidBrush(Color.FromArgb(15, 39, 68)))
        {
            e.Graphics.FillRectangle(accentBrush, 0, 0, 4, panel.Height);
        }
        e.Graphics.Clip = prevClip;

        using var borderPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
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

    private void statusLabel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int dotY = (statusLabel.Height - 7) / 2;
        using var dotBrush = new SolidBrush(Color.FromArgb(15, 39, 68));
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
