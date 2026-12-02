#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class DriverEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label metadataLabel = null!;
    private Panel formCardPanel = null!;
    private Panel scrollPanel = null!;
    private TableLayoutPanel fieldsPanel = null!;

    private Label identityHeading = null!;
    private Label licenseTextBoxLabel = null!;
    private Panel licenseInputWrapper = null!;
    private TextBox licenseTextBox = null!;
    private Label licenseTypeComboBoxLabel = null!;
    private Panel licenseTypeComboWrapper = null!;
    private ComboBox licenseTypeComboBox = null!;

    private Label firstNameTextBoxLabel = null!;
    private Panel firstNameInputWrapper = null!;
    private TextBox firstNameTextBox = null!;
    private Label middleNameTextBoxLabel = null!;
    private Panel middleNameInputWrapper = null!;
    private TextBox middleNameTextBox = null!;

    private Label lastNameTextBoxLabel = null!;
    private Panel lastNameInputWrapper = null!;
    private TextBox lastNameTextBox = null!;
    private Label suffixTextBoxLabel = null!;
    private Panel suffixInputWrapper = null!;
    private TextBox suffixTextBox = null!;

    private Label birthDatePickerLabel = null!;
    private Panel birthDateInputWrapper = null!;
    private DateTimePicker birthDatePicker = null!;
    private Label ageValueLabelLabel = null!;
    private Panel ageValueWrapper = null!;
    private Label ageValueLabel = null!;

    private Label genderComboBoxLabel = null!;
    private Panel genderComboWrapper = null!;
    private ComboBox genderComboBox = null!;
    private Label civilStatusComboBoxLabel = null!;
    private Panel civilStatusComboWrapper = null!;
    private ComboBox civilStatusComboBox = null!;

    private Label addressHeading = null!;
    private Label houseTextBoxLabel = null!;
    private Panel houseInputWrapper = null!;
    private TextBox houseTextBox = null!;
    private Label streetTextBoxLabel = null!;
    private Panel streetInputWrapper = null!;
    private TextBox streetTextBox = null!;

    private Label regionComboBoxLabel = null!;
    private Panel regionComboWrapper = null!;
    private ComboBox regionComboBox = null!;
    private Label provinceComboBoxLabel = null!;
    private Panel provinceComboWrapper = null!;
    private ComboBox provinceComboBox = null!;

    private Label cityComboBoxLabel = null!;
    private Panel cityComboWrapper = null!;
    private ComboBox cityComboBox = null!;
    private Label barangayComboBoxLabel = null!;
    private Panel barangayComboWrapper = null!;
    private ComboBox barangayComboBox = null!;

    private Label zipTextBoxLabel = null!;
    private Panel zipInputWrapper = null!;
    private TextBox zipTextBox = null!;

    private Label contactHeading = null!;
    private Label mobileTextBoxLabel = null!;
    private Panel mobileInputWrapper = null!;
    private TextBox mobileTextBox = null!;
    private Label landlineTextBoxLabel = null!;
    private Panel landlineInputWrapper = null!;
    private TextBox landlineTextBox = null!;

    private Label emailTextBoxLabel = null!;
    private Panel emailInputWrapper = null!;
    private TextBox emailTextBox = null!;

    private Panel hintBannerPanel = null!;
    private Label licenseHintLabel = null!;
    private Panel footerPanel = null!;
    private Label statusLabel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button saveButton = null!;
    private Button reloadButton = null!;
    private Button cancelButton = null!;
    private ErrorProvider errorProvider = null!;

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
        metadataLabel = new Label();
        formCardPanel = new Panel();
        scrollPanel = new Panel();
        fieldsPanel = new TableLayoutPanel();
        identityHeading = new Label();
        licenseTextBoxLabel = new Label();
        licenseTypeComboBoxLabel = new Label();
        licenseInputWrapper = new Panel();
        licenseTextBox = new TextBox();
        licenseTypeComboWrapper = new Panel();
        licenseTypeComboBox = new ComboBox();
        firstNameTextBoxLabel = new Label();
        middleNameTextBoxLabel = new Label();
        firstNameInputWrapper = new Panel();
        firstNameTextBox = new TextBox();
        middleNameInputWrapper = new Panel();
        middleNameTextBox = new TextBox();
        lastNameTextBoxLabel = new Label();
        suffixTextBoxLabel = new Label();
        lastNameInputWrapper = new Panel();
        lastNameTextBox = new TextBox();
        suffixInputWrapper = new Panel();
        suffixTextBox = new TextBox();
        birthDatePickerLabel = new Label();
        ageValueLabelLabel = new Label();
        birthDateInputWrapper = new Panel();
        birthDatePicker = new DateTimePicker();
        ageValueWrapper = new Panel();
        ageValueLabel = new Label();
        genderComboBoxLabel = new Label();
        civilStatusComboBoxLabel = new Label();
        genderComboWrapper = new Panel();
        genderComboBox = new ComboBox();
        civilStatusComboWrapper = new Panel();
        civilStatusComboBox = new ComboBox();
        addressHeading = new Label();
        houseTextBoxLabel = new Label();
        streetTextBoxLabel = new Label();
        houseInputWrapper = new Panel();
        houseTextBox = new TextBox();
        streetInputWrapper = new Panel();
        streetTextBox = new TextBox();
        regionComboBoxLabel = new Label();
        provinceComboBoxLabel = new Label();
        regionComboWrapper = new Panel();
        regionComboBox = new ComboBox();
        provinceComboWrapper = new Panel();
        provinceComboBox = new ComboBox();
        cityComboBoxLabel = new Label();
        barangayComboBoxLabel = new Label();
        cityComboWrapper = new Panel();
        cityComboBox = new ComboBox();
        barangayComboWrapper = new Panel();
        barangayComboBox = new ComboBox();
        zipTextBoxLabel = new Label();
        zipInputWrapper = new Panel();
        zipTextBox = new TextBox();
        contactHeading = new Label();
        mobileTextBoxLabel = new Label();
        landlineTextBoxLabel = new Label();
        mobileInputWrapper = new Panel();
        mobileTextBox = new TextBox();
        landlineInputWrapper = new Panel();
        landlineTextBox = new TextBox();
        emailTextBoxLabel = new Label();
        emailInputWrapper = new Panel();
        emailTextBox = new TextBox();
        hintBannerPanel = new Panel();
        licenseHintLabel = new Label();
        footerPanel = new Panel();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        formCardPanel.SuspendLayout();
        scrollPanel.SuspendLayout();
        fieldsPanel.SuspendLayout();
        licenseInputWrapper.SuspendLayout();
        licenseTypeComboWrapper.SuspendLayout();
        firstNameInputWrapper.SuspendLayout();
        middleNameInputWrapper.SuspendLayout();
        lastNameInputWrapper.SuspendLayout();
        suffixInputWrapper.SuspendLayout();
        birthDateInputWrapper.SuspendLayout();
        ageValueWrapper.SuspendLayout();
        genderComboWrapper.SuspendLayout();
        civilStatusComboWrapper.SuspendLayout();
        houseInputWrapper.SuspendLayout();
        streetInputWrapper.SuspendLayout();
        regionComboWrapper.SuspendLayout();
        provinceComboWrapper.SuspendLayout();
        cityComboWrapper.SuspendLayout();
        barangayComboWrapper.SuspendLayout();
        zipInputWrapper.SuspendLayout();
        mobileInputWrapper.SuspendLayout();
        landlineInputWrapper.SuspendLayout();
        emailInputWrapper.SuspendLayout();
        hintBannerPanel.SuspendLayout();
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
        rootLayout.Controls.Add(formCardPanel, 0, 1);
        rootLayout.Controls.Add(hintBannerPanel, 0, 2);
        rootLayout.Controls.Add(footerPanel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(28, 22, 28, 20);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        rootLayout.Size = new Size(1020, 861);
        rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.Transparent;
        headerPanel.Controls.Add(headerAccentBar);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(metadataLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(28, 22);
        headerPanel.Margin = new Padding(0, 0, 0, 8);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(964, 50);
        headerPanel.TabIndex = 0;
        // 
        // headerAccentBar
        // 
        headerAccentBar.BackColor = Color.FromArgb(15, 39, 68);
        headerAccentBar.Location = new Point(0, 6);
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
        titleLabel.Size = new Size(175, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Driver Details";
        // 
        // metadataLabel
        // 
        metadataLabel.AutoEllipsis = true;
        metadataLabel.Font = new Font("Segoe UI", 9.25F);
        metadataLabel.ForeColor = Color.FromArgb(82, 102, 122);
        metadataLabel.Location = new Point(16, 33);
        metadataLabel.Name = "metadataLabel";
        metadataLabel.Size = new Size(944, 18);
        metadataLabel.TabIndex = 2;
        metadataLabel.Text = "Required fields are marked *";
        metadataLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // formCardPanel
        // 
        formCardPanel.BackColor = Color.White;
        formCardPanel.Controls.Add(scrollPanel);
        formCardPanel.Dock = DockStyle.Fill;
        formCardPanel.Location = new Point(28, 84);
        formCardPanel.Margin = new Padding(0, 4, 0, 10);
        formCardPanel.Name = "formCardPanel";
        formCardPanel.Padding = new Padding(1);
        formCardPanel.Size = new Size(964, 645);
        formCardPanel.TabIndex = 1;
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
        scrollPanel.Size = new Size(962, 643);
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
        fieldsPanel.Controls.Add(licenseTextBoxLabel, 0, 1);
        fieldsPanel.Controls.Add(licenseTypeComboBoxLabel, 1, 1);
        fieldsPanel.Controls.Add(licenseInputWrapper, 0, 2);
        fieldsPanel.Controls.Add(licenseTypeComboWrapper, 1, 2);
        fieldsPanel.Controls.Add(firstNameTextBoxLabel, 0, 3);
        fieldsPanel.Controls.Add(middleNameTextBoxLabel, 1, 3);
        fieldsPanel.Controls.Add(firstNameInputWrapper, 0, 4);
        fieldsPanel.Controls.Add(middleNameInputWrapper, 1, 4);
        fieldsPanel.Controls.Add(lastNameTextBoxLabel, 0, 5);
        fieldsPanel.Controls.Add(suffixTextBoxLabel, 1, 5);
        fieldsPanel.Controls.Add(lastNameInputWrapper, 0, 6);
        fieldsPanel.Controls.Add(suffixInputWrapper, 1, 6);
        fieldsPanel.Controls.Add(birthDatePickerLabel, 0, 7);
        fieldsPanel.Controls.Add(ageValueLabelLabel, 1, 7);
        fieldsPanel.Controls.Add(birthDateInputWrapper, 0, 8);
        fieldsPanel.Controls.Add(ageValueWrapper, 1, 8);
        fieldsPanel.Controls.Add(genderComboBoxLabel, 0, 9);
        fieldsPanel.Controls.Add(civilStatusComboBoxLabel, 1, 9);
        fieldsPanel.Controls.Add(genderComboWrapper, 0, 10);
        fieldsPanel.Controls.Add(civilStatusComboWrapper, 1, 10);
        fieldsPanel.Controls.Add(addressHeading, 0, 11);
        fieldsPanel.Controls.Add(houseTextBoxLabel, 0, 12);
        fieldsPanel.Controls.Add(streetTextBoxLabel, 1, 12);
        fieldsPanel.Controls.Add(houseInputWrapper, 0, 13);
        fieldsPanel.Controls.Add(streetInputWrapper, 1, 13);
        fieldsPanel.Controls.Add(regionComboBoxLabel, 0, 14);
        fieldsPanel.Controls.Add(provinceComboBoxLabel, 1, 14);
        fieldsPanel.Controls.Add(regionComboWrapper, 0, 15);
        fieldsPanel.Controls.Add(provinceComboWrapper, 1, 15);
        fieldsPanel.Controls.Add(cityComboBoxLabel, 0, 16);
        fieldsPanel.Controls.Add(barangayComboBoxLabel, 1, 16);
        fieldsPanel.Controls.Add(cityComboWrapper, 0, 17);
        fieldsPanel.Controls.Add(barangayComboWrapper, 1, 17);
        fieldsPanel.Controls.Add(zipTextBoxLabel, 0, 18);
        fieldsPanel.Controls.Add(zipInputWrapper, 0, 19);
        fieldsPanel.Controls.Add(contactHeading, 0, 20);
        fieldsPanel.Controls.Add(mobileTextBoxLabel, 0, 21);
        fieldsPanel.Controls.Add(landlineTextBoxLabel, 1, 21);
        fieldsPanel.Controls.Add(mobileInputWrapper, 0, 22);
        fieldsPanel.Controls.Add(landlineInputWrapper, 1, 22);
        fieldsPanel.Controls.Add(emailTextBoxLabel, 0, 23);
        fieldsPanel.Controls.Add(emailInputWrapper, 0, 24);
        fieldsPanel.Dock = DockStyle.Top;
        fieldsPanel.Location = new Point(0, 0);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(24, 18, 24, 20);
        fieldsPanel.RowCount = 25;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.Size = new Size(945, 840);
        fieldsPanel.TabIndex = 0;
        // 
        // identityHeading
        // 
        fieldsPanel.SetColumnSpan(identityHeading, 2);
        identityHeading.Dock = DockStyle.Fill;
        identityHeading.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        identityHeading.ForeColor = Color.FromArgb(15, 39, 68);
        identityHeading.Location = new Point(24, 18);
        identityHeading.Margin = new Padding(0, 0, 0, 4);
        identityHeading.Name = "identityHeading";
        identityHeading.Size = new Size(897, 24);
        identityHeading.TabIndex = 0;
        identityHeading.Text = "IDENTITY AND PERSONAL DETAILS";
        identityHeading.TextAlign = ContentAlignment.MiddleLeft;
        identityHeading.Paint += sectionHeader_Paint;
        // 
        // licenseTextBoxLabel
        // 
        licenseTextBoxLabel.Dock = DockStyle.Fill;
        licenseTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        licenseTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        licenseTextBoxLabel.Location = new Point(24, 48);
        licenseTextBoxLabel.Margin = new Padding(0, 2, 12, 0);
        licenseTextBoxLabel.Name = "licenseTextBoxLabel";
        licenseTextBoxLabel.Size = new Size(436, 20);
        licenseTextBoxLabel.TabIndex = 1;
        licenseTextBoxLabel.Text = "LICENSE NUMBER *";
        licenseTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // licenseTypeComboBoxLabel
        // 
        licenseTypeComboBoxLabel.Dock = DockStyle.Fill;
        licenseTypeComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        licenseTypeComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        licenseTypeComboBoxLabel.Location = new Point(484, 48);
        licenseTypeComboBoxLabel.Margin = new Padding(12, 2, 0, 0);
        licenseTypeComboBoxLabel.Name = "licenseTypeComboBoxLabel";
        licenseTypeComboBoxLabel.Size = new Size(437, 20);
        licenseTypeComboBoxLabel.TabIndex = 3;
        licenseTypeComboBoxLabel.Text = "LICENSE / PERMIT TYPE *";
        licenseTypeComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // licenseInputWrapper
        // 
        licenseInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        licenseInputWrapper.Controls.Add(licenseTextBox);
        licenseInputWrapper.Dock = DockStyle.Fill;
        licenseInputWrapper.Location = new Point(24, 71);
        licenseInputWrapper.Margin = new Padding(0, 3, 12, 3);
        licenseInputWrapper.Name = "licenseInputWrapper";
        licenseInputWrapper.Padding = new Padding(10, 8, 24, 6);
        licenseInputWrapper.Size = new Size(436, 34);
        licenseInputWrapper.TabIndex = 2;
        licenseInputWrapper.Paint += inputWrapper_Paint;
        // 
        // licenseTextBox
        // 
        licenseTextBox.BackColor = Color.FromArgb(248, 250, 252);
        licenseTextBox.BorderStyle = BorderStyle.None;
        licenseTextBox.Dock = DockStyle.Fill;
        licenseTextBox.Font = new Font("Segoe UI", 9.5F);
        licenseTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        licenseTextBox.Location = new Point(10, 8);
        licenseTextBox.MaxLength = 25;
        licenseTextBox.Name = "licenseTextBox";
        licenseTextBox.Size = new Size(402, 17);
        licenseTextBox.TabIndex = 0;
        licenseTextBox.TextChanged += edited;
        licenseTextBox.Enter += inputControl_FocusChanged;
        licenseTextBox.Leave += inputControl_FocusChanged;
        // 
        // licenseTypeComboWrapper
        // 
        licenseTypeComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        licenseTypeComboWrapper.Controls.Add(licenseTypeComboBox);
        licenseTypeComboWrapper.Dock = DockStyle.Fill;
        licenseTypeComboWrapper.Location = new Point(484, 71);
        licenseTypeComboWrapper.Margin = new Padding(12, 3, 0, 3);
        licenseTypeComboWrapper.Name = "licenseTypeComboWrapper";
        licenseTypeComboWrapper.Padding = new Padding(6, 5, 24, 4);
        licenseTypeComboWrapper.Size = new Size(437, 34);
        licenseTypeComboWrapper.TabIndex = 4;
        licenseTypeComboWrapper.Paint += inputWrapper_Paint;
        // 
        // licenseTypeComboBox
        // 
        licenseTypeComboBox.BackColor = Color.FromArgb(248, 250, 252);
        licenseTypeComboBox.Dock = DockStyle.Fill;
        licenseTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        licenseTypeComboBox.FlatStyle = FlatStyle.Flat;
        licenseTypeComboBox.Font = new Font("Segoe UI", 9.5F);
        licenseTypeComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        licenseTypeComboBox.Location = new Point(6, 5);
        licenseTypeComboBox.Name = "licenseTypeComboBox";
        licenseTypeComboBox.Size = new Size(407, 25);
        licenseTypeComboBox.TabIndex = 1;
        licenseTypeComboBox.SelectedIndexChanged += licenseTypeComboBox_SelectedIndexChanged;
        licenseTypeComboBox.Enter += inputControl_FocusChanged;
        licenseTypeComboBox.Leave += inputControl_FocusChanged;
        // 
        // firstNameTextBoxLabel
        // 
        firstNameTextBoxLabel.Dock = DockStyle.Fill;
        firstNameTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        firstNameTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        firstNameTextBoxLabel.Location = new Point(24, 110);
        firstNameTextBoxLabel.Margin = new Padding(0, 2, 12, 0);
        firstNameTextBoxLabel.Name = "firstNameTextBoxLabel";
        firstNameTextBoxLabel.Size = new Size(436, 22);
        firstNameTextBoxLabel.TabIndex = 5;
        firstNameTextBoxLabel.Text = "FIRST NAME *";
        firstNameTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // middleNameTextBoxLabel
        // 
        middleNameTextBoxLabel.Dock = DockStyle.Fill;
        middleNameTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        middleNameTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        middleNameTextBoxLabel.Location = new Point(484, 110);
        middleNameTextBoxLabel.Margin = new Padding(12, 2, 0, 0);
        middleNameTextBoxLabel.Name = "middleNameTextBoxLabel";
        middleNameTextBoxLabel.Size = new Size(437, 22);
        middleNameTextBoxLabel.TabIndex = 7;
        middleNameTextBoxLabel.Text = "MIDDLE NAME";
        middleNameTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // firstNameInputWrapper
        // 
        firstNameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        firstNameInputWrapper.Controls.Add(firstNameTextBox);
        firstNameInputWrapper.Dock = DockStyle.Fill;
        firstNameInputWrapper.Location = new Point(24, 135);
        firstNameInputWrapper.Margin = new Padding(0, 3, 12, 3);
        firstNameInputWrapper.Name = "firstNameInputWrapper";
        firstNameInputWrapper.Padding = new Padding(10, 8, 24, 6);
        firstNameInputWrapper.Size = new Size(436, 34);
        firstNameInputWrapper.TabIndex = 6;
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
        firstNameTextBox.Size = new Size(402, 17);
        firstNameTextBox.TabIndex = 2;
        firstNameTextBox.TextChanged += edited;
        firstNameTextBox.Enter += inputControl_FocusChanged;
        firstNameTextBox.Leave += inputControl_FocusChanged;
        // 
        // middleNameInputWrapper
        // 
        middleNameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        middleNameInputWrapper.Controls.Add(middleNameTextBox);
        middleNameInputWrapper.Dock = DockStyle.Fill;
        middleNameInputWrapper.Location = new Point(484, 135);
        middleNameInputWrapper.Margin = new Padding(12, 3, 0, 3);
        middleNameInputWrapper.Name = "middleNameInputWrapper";
        middleNameInputWrapper.Padding = new Padding(10, 8, 24, 6);
        middleNameInputWrapper.Size = new Size(437, 34);
        middleNameInputWrapper.TabIndex = 8;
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
        middleNameTextBox.Size = new Size(403, 17);
        middleNameTextBox.TabIndex = 3;
        middleNameTextBox.TextChanged += edited;
        middleNameTextBox.Enter += inputControl_FocusChanged;
        middleNameTextBox.Leave += inputControl_FocusChanged;
        // 
        // lastNameTextBoxLabel
        // 
        lastNameTextBoxLabel.Dock = DockStyle.Fill;
        lastNameTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        lastNameTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        lastNameTextBoxLabel.Location = new Point(24, 174);
        lastNameTextBoxLabel.Margin = new Padding(0, 2, 12, 0);
        lastNameTextBoxLabel.Name = "lastNameTextBoxLabel";
        lastNameTextBoxLabel.Size = new Size(436, 22);
        lastNameTextBoxLabel.TabIndex = 9;
        lastNameTextBoxLabel.Text = "LAST NAME *";
        lastNameTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // suffixTextBoxLabel
        // 
        suffixTextBoxLabel.Dock = DockStyle.Fill;
        suffixTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        suffixTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        suffixTextBoxLabel.Location = new Point(484, 174);
        suffixTextBoxLabel.Margin = new Padding(12, 2, 0, 0);
        suffixTextBoxLabel.Name = "suffixTextBoxLabel";
        suffixTextBoxLabel.Size = new Size(437, 22);
        suffixTextBoxLabel.TabIndex = 11;
        suffixTextBoxLabel.Text = "SUFFIX";
        suffixTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // lastNameInputWrapper
        // 
        lastNameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        lastNameInputWrapper.Controls.Add(lastNameTextBox);
        lastNameInputWrapper.Dock = DockStyle.Fill;
        lastNameInputWrapper.Location = new Point(24, 199);
        lastNameInputWrapper.Margin = new Padding(0, 3, 12, 3);
        lastNameInputWrapper.Name = "lastNameInputWrapper";
        lastNameInputWrapper.Padding = new Padding(10, 8, 24, 6);
        lastNameInputWrapper.Size = new Size(436, 34);
        lastNameInputWrapper.TabIndex = 10;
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
        lastNameTextBox.Size = new Size(402, 17);
        lastNameTextBox.TabIndex = 4;
        lastNameTextBox.TextChanged += edited;
        lastNameTextBox.Enter += inputControl_FocusChanged;
        lastNameTextBox.Leave += inputControl_FocusChanged;
        // 
        // suffixInputWrapper
        // 
        suffixInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        suffixInputWrapper.Controls.Add(suffixTextBox);
        suffixInputWrapper.Dock = DockStyle.Fill;
        suffixInputWrapper.Location = new Point(484, 199);
        suffixInputWrapper.Margin = new Padding(12, 3, 0, 3);
        suffixInputWrapper.Name = "suffixInputWrapper";
        suffixInputWrapper.Padding = new Padding(10, 8, 24, 6);
        suffixInputWrapper.Size = new Size(437, 34);
        suffixInputWrapper.TabIndex = 12;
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
        suffixTextBox.Size = new Size(403, 17);
        suffixTextBox.TabIndex = 5;
        suffixTextBox.TextChanged += edited;
        suffixTextBox.Enter += inputControl_FocusChanged;
        suffixTextBox.Leave += inputControl_FocusChanged;
        // 
        // birthDatePickerLabel
        // 
        birthDatePickerLabel.Dock = DockStyle.Fill;
        birthDatePickerLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        birthDatePickerLabel.ForeColor = Color.FromArgb(82, 102, 122);
        birthDatePickerLabel.Location = new Point(24, 238);
        birthDatePickerLabel.Margin = new Padding(0, 2, 12, 0);
        birthDatePickerLabel.Name = "birthDatePickerLabel";
        birthDatePickerLabel.Size = new Size(436, 22);
        birthDatePickerLabel.TabIndex = 13;
        birthDatePickerLabel.Text = "DATE OF BIRTH *";
        birthDatePickerLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // ageValueLabelLabel
        // 
        ageValueLabelLabel.Dock = DockStyle.Fill;
        ageValueLabelLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        ageValueLabelLabel.ForeColor = Color.FromArgb(82, 102, 122);
        ageValueLabelLabel.Location = new Point(484, 238);
        ageValueLabelLabel.Margin = new Padding(12, 2, 0, 0);
        ageValueLabelLabel.Name = "ageValueLabelLabel";
        ageValueLabelLabel.Size = new Size(437, 22);
        ageValueLabelLabel.TabIndex = 15;
        ageValueLabelLabel.Text = "CALCULATED AGE";
        ageValueLabelLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // birthDateInputWrapper
        // 
        birthDateInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        birthDateInputWrapper.Controls.Add(birthDatePicker);
        birthDateInputWrapper.Dock = DockStyle.Fill;
        birthDateInputWrapper.Location = new Point(24, 263);
        birthDateInputWrapper.Margin = new Padding(0, 3, 12, 3);
        birthDateInputWrapper.Name = "birthDateInputWrapper";
        birthDateInputWrapper.Padding = new Padding(8, 5, 24, 4);
        birthDateInputWrapper.Size = new Size(436, 34);
        birthDateInputWrapper.TabIndex = 14;
        birthDateInputWrapper.Paint += inputWrapper_Paint;
        // 
        // birthDatePicker
        // 
        birthDatePicker.CalendarForeColor = Color.FromArgb(15, 39, 68);
        birthDatePicker.CalendarMonthBackground = Color.White;
        birthDatePicker.CalendarTitleBackColor = Color.FromArgb(15, 39, 68);
        birthDatePicker.CalendarTitleForeColor = Color.White;
        birthDatePicker.Checked = false;
        birthDatePicker.Dock = DockStyle.Fill;
        birthDatePicker.Font = new Font("Segoe UI", 9.5F);
        birthDatePicker.Format = DateTimePickerFormat.Short;
        birthDatePicker.Location = new Point(8, 5);
        birthDatePicker.Name = "birthDatePicker";
        birthDatePicker.ShowCheckBox = true;
        birthDatePicker.Size = new Size(404, 24);
        birthDatePicker.TabIndex = 6;
        birthDatePicker.ValueChanged += birthDatePicker_ValueChanged;
        birthDatePicker.Enter += inputControl_FocusChanged;
        birthDatePicker.Leave += inputControl_FocusChanged;
        // 
        // ageValueWrapper
        // 
        ageValueWrapper.BackColor = Color.FromArgb(241, 245, 249);
        ageValueWrapper.Controls.Add(ageValueLabel);
        ageValueWrapper.Dock = DockStyle.Fill;
        ageValueWrapper.Location = new Point(484, 263);
        ageValueWrapper.Margin = new Padding(12, 3, 0, 3);
        ageValueWrapper.Name = "ageValueWrapper";
        ageValueWrapper.Padding = new Padding(12, 0, 12, 0);
        ageValueWrapper.Size = new Size(437, 34);
        ageValueWrapper.TabIndex = 16;
        ageValueWrapper.Paint += readOnlyWrapper_Paint;
        // 
        // ageValueLabel
        // 
        ageValueLabel.BackColor = Color.Transparent;
        ageValueLabel.Dock = DockStyle.Fill;
        ageValueLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        ageValueLabel.ForeColor = Color.FromArgb(45, 86, 121);
        ageValueLabel.Location = new Point(12, 0);
        ageValueLabel.Name = "ageValueLabel";
        ageValueLabel.Size = new Size(413, 34);
        ageValueLabel.TabIndex = 7;
        ageValueLabel.Text = "—";
        ageValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // genderComboBoxLabel
        // 
        genderComboBoxLabel.Dock = DockStyle.Fill;
        genderComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        genderComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        genderComboBoxLabel.Location = new Point(24, 302);
        genderComboBoxLabel.Margin = new Padding(0, 2, 12, 0);
        genderComboBoxLabel.Name = "genderComboBoxLabel";
        genderComboBoxLabel.Size = new Size(436, 22);
        genderComboBoxLabel.TabIndex = 17;
        genderComboBoxLabel.Text = "GENDER *";
        genderComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // civilStatusComboBoxLabel
        // 
        civilStatusComboBoxLabel.Dock = DockStyle.Fill;
        civilStatusComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        civilStatusComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        civilStatusComboBoxLabel.Location = new Point(484, 302);
        civilStatusComboBoxLabel.Margin = new Padding(12, 2, 0, 0);
        civilStatusComboBoxLabel.Name = "civilStatusComboBoxLabel";
        civilStatusComboBoxLabel.Size = new Size(437, 22);
        civilStatusComboBoxLabel.TabIndex = 19;
        civilStatusComboBoxLabel.Text = "CIVIL STATUS *";
        civilStatusComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // genderComboWrapper
        // 
        genderComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        genderComboWrapper.Controls.Add(genderComboBox);
        genderComboWrapper.Dock = DockStyle.Fill;
        genderComboWrapper.Location = new Point(24, 327);
        genderComboWrapper.Margin = new Padding(0, 3, 12, 3);
        genderComboWrapper.Name = "genderComboWrapper";
        genderComboWrapper.Padding = new Padding(6, 5, 24, 4);
        genderComboWrapper.Size = new Size(436, 34);
        genderComboWrapper.TabIndex = 18;
        genderComboWrapper.Paint += inputWrapper_Paint;
        // 
        // genderComboBox
        // 
        genderComboBox.BackColor = Color.FromArgb(248, 250, 252);
        genderComboBox.Dock = DockStyle.Fill;
        genderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        genderComboBox.FlatStyle = FlatStyle.Flat;
        genderComboBox.Font = new Font("Segoe UI", 9.5F);
        genderComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        genderComboBox.Items.AddRange(new object[] { "Male", "Female" });
        genderComboBox.Location = new Point(6, 5);
        genderComboBox.MaxLength = 30;
        genderComboBox.Name = "genderComboBox";
        genderComboBox.Size = new Size(406, 25);
        genderComboBox.TabIndex = 8;
        genderComboBox.SelectedIndexChanged += edited;
        genderComboBox.TextChanged += edited;
        genderComboBox.Enter += inputControl_FocusChanged;
        genderComboBox.Leave += inputControl_FocusChanged;
        // 
        // civilStatusComboWrapper
        // 
        civilStatusComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        civilStatusComboWrapper.Controls.Add(civilStatusComboBox);
        civilStatusComboWrapper.Dock = DockStyle.Fill;
        civilStatusComboWrapper.Location = new Point(484, 327);
        civilStatusComboWrapper.Margin = new Padding(12, 3, 0, 3);
        civilStatusComboWrapper.Name = "civilStatusComboWrapper";
        civilStatusComboWrapper.Padding = new Padding(6, 5, 24, 4);
        civilStatusComboWrapper.Size = new Size(437, 34);
        civilStatusComboWrapper.TabIndex = 20;
        civilStatusComboWrapper.Paint += inputWrapper_Paint;
        // 
        // civilStatusComboBox
        // 
        civilStatusComboBox.BackColor = Color.FromArgb(248, 250, 252);
        civilStatusComboBox.Dock = DockStyle.Fill;
        civilStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        civilStatusComboBox.FlatStyle = FlatStyle.Flat;
        civilStatusComboBox.Font = new Font("Segoe UI", 9.5F);
        civilStatusComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        civilStatusComboBox.Items.AddRange(new object[] { "Single", "Married", "Widowed", "Divorced", "Separated" });
        civilStatusComboBox.Location = new Point(6, 5);
        civilStatusComboBox.MaxLength = 30;
        civilStatusComboBox.Name = "civilStatusComboBox";
        civilStatusComboBox.Size = new Size(407, 25);
        civilStatusComboBox.TabIndex = 9;
        civilStatusComboBox.SelectedIndexChanged += edited;
        civilStatusComboBox.TextChanged += edited;
        civilStatusComboBox.Enter += inputControl_FocusChanged;
        civilStatusComboBox.Leave += inputControl_FocusChanged;
        // 
        // addressHeading
        // 
        fieldsPanel.SetColumnSpan(addressHeading, 2);
        addressHeading.Dock = DockStyle.Fill;
        addressHeading.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        addressHeading.ForeColor = Color.FromArgb(15, 39, 68);
        addressHeading.Location = new Point(24, 376);
        addressHeading.Margin = new Padding(0, 12, 0, 4);
        addressHeading.Name = "addressHeading";
        addressHeading.Size = new Size(897, 22);
        addressHeading.TabIndex = 21;
        addressHeading.Text = "RESIDENTIAL ADDRESS — NATIONWIDE";
        addressHeading.TextAlign = ContentAlignment.MiddleLeft;
        addressHeading.Paint += sectionHeader_Paint;
        // 
        // houseTextBoxLabel
        // 
        houseTextBoxLabel.Dock = DockStyle.Fill;
        houseTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        houseTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        houseTextBoxLabel.Location = new Point(24, 404);
        houseTextBoxLabel.Margin = new Padding(0, 2, 12, 0);
        houseTextBoxLabel.Name = "houseTextBoxLabel";
        houseTextBoxLabel.Size = new Size(436, 20);
        houseTextBoxLabel.TabIndex = 22;
        houseTextBoxLabel.Text = "HOUSE NUMBER";
        houseTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // streetTextBoxLabel
        // 
        streetTextBoxLabel.Dock = DockStyle.Fill;
        streetTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        streetTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        streetTextBoxLabel.Location = new Point(484, 404);
        streetTextBoxLabel.Margin = new Padding(12, 2, 0, 0);
        streetTextBoxLabel.Name = "streetTextBoxLabel";
        streetTextBoxLabel.Size = new Size(437, 20);
        streetTextBoxLabel.TabIndex = 24;
        streetTextBoxLabel.Text = "STREET / SUBDIVISION *";
        streetTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // houseInputWrapper
        // 
        houseInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        houseInputWrapper.Controls.Add(houseTextBox);
        houseInputWrapper.Dock = DockStyle.Fill;
        houseInputWrapper.Location = new Point(24, 427);
        houseInputWrapper.Margin = new Padding(0, 3, 12, 3);
        houseInputWrapper.Name = "houseInputWrapper";
        houseInputWrapper.Padding = new Padding(10, 8, 24, 6);
        houseInputWrapper.Size = new Size(436, 34);
        houseInputWrapper.TabIndex = 23;
        houseInputWrapper.Paint += inputWrapper_Paint;
        // 
        // houseTextBox
        // 
        houseTextBox.BackColor = Color.FromArgb(248, 250, 252);
        houseTextBox.BorderStyle = BorderStyle.None;
        houseTextBox.Dock = DockStyle.Fill;
        houseTextBox.Font = new Font("Segoe UI", 9.5F);
        houseTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        houseTextBox.Location = new Point(10, 8);
        houseTextBox.MaxLength = 30;
        houseTextBox.Name = "houseTextBox";
        houseTextBox.Size = new Size(402, 17);
        houseTextBox.TabIndex = 10;
        houseTextBox.TextChanged += edited;
        houseTextBox.Enter += inputControl_FocusChanged;
        houseTextBox.Leave += inputControl_FocusChanged;
        // 
        // streetInputWrapper
        // 
        streetInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        streetInputWrapper.Controls.Add(streetTextBox);
        streetInputWrapper.Dock = DockStyle.Fill;
        streetInputWrapper.Location = new Point(484, 427);
        streetInputWrapper.Margin = new Padding(12, 3, 0, 3);
        streetInputWrapper.Name = "streetInputWrapper";
        streetInputWrapper.Padding = new Padding(10, 8, 24, 6);
        streetInputWrapper.Size = new Size(437, 34);
        streetInputWrapper.TabIndex = 25;
        streetInputWrapper.Paint += inputWrapper_Paint;
        // 
        // streetTextBox
        // 
        streetTextBox.BackColor = Color.FromArgb(248, 250, 252);
        streetTextBox.BorderStyle = BorderStyle.None;
        streetTextBox.Dock = DockStyle.Fill;
        streetTextBox.Font = new Font("Segoe UI", 9.5F);
        streetTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        streetTextBox.Location = new Point(10, 8);
        streetTextBox.MaxLength = 150;
        streetTextBox.Name = "streetTextBox";
        streetTextBox.Size = new Size(403, 17);
        streetTextBox.TabIndex = 11;
        streetTextBox.TextChanged += edited;
        streetTextBox.Enter += inputControl_FocusChanged;
        streetTextBox.Leave += inputControl_FocusChanged;
        // 
        // regionComboBoxLabel
        // 
        regionComboBoxLabel.Dock = DockStyle.Fill;
        regionComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        regionComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        regionComboBoxLabel.Location = new Point(24, 466);
        regionComboBoxLabel.Margin = new Padding(0, 2, 12, 0);
        regionComboBoxLabel.Name = "regionComboBoxLabel";
        regionComboBoxLabel.Size = new Size(436, 22);
        regionComboBoxLabel.TabIndex = 26;
        regionComboBoxLabel.Text = "REGION *";
        regionComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // provinceComboBoxLabel
        // 
        provinceComboBoxLabel.Dock = DockStyle.Fill;
        provinceComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        provinceComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        provinceComboBoxLabel.Location = new Point(484, 466);
        provinceComboBoxLabel.Margin = new Padding(12, 2, 0, 0);
        provinceComboBoxLabel.Name = "provinceComboBoxLabel";
        provinceComboBoxLabel.Size = new Size(437, 22);
        provinceComboBoxLabel.TabIndex = 28;
        provinceComboBoxLabel.Text = "PROVINCE (IF APPLICABLE)";
        provinceComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // regionComboWrapper
        // 
        regionComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        regionComboWrapper.Controls.Add(regionComboBox);
        regionComboWrapper.Dock = DockStyle.Fill;
        regionComboWrapper.Location = new Point(24, 491);
        regionComboWrapper.Margin = new Padding(0, 3, 12, 3);
        regionComboWrapper.Name = "regionComboWrapper";
        regionComboWrapper.Padding = new Padding(6, 5, 24, 4);
        regionComboWrapper.Size = new Size(436, 34);
        regionComboWrapper.TabIndex = 27;
        regionComboWrapper.Paint += inputWrapper_Paint;
        // 
        // regionComboBox
        // 
        regionComboBox.BackColor = Color.FromArgb(248, 250, 252);
        regionComboBox.Dock = DockStyle.Fill;
        regionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        regionComboBox.FlatStyle = FlatStyle.Flat;
        regionComboBox.Font = new Font("Segoe UI", 9.5F);
        regionComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        regionComboBox.Location = new Point(6, 5);
        regionComboBox.Name = "regionComboBox";
        regionComboBox.Size = new Size(406, 25);
        regionComboBox.TabIndex = 12;
        regionComboBox.SelectedIndexChanged += geographyChanged;
        regionComboBox.Enter += inputControl_FocusChanged;
        regionComboBox.Leave += inputControl_FocusChanged;
        // 
        // provinceComboWrapper
        // 
        provinceComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        provinceComboWrapper.Controls.Add(provinceComboBox);
        provinceComboWrapper.Dock = DockStyle.Fill;
        provinceComboWrapper.Location = new Point(484, 491);
        provinceComboWrapper.Margin = new Padding(12, 3, 0, 3);
        provinceComboWrapper.Name = "provinceComboWrapper";
        provinceComboWrapper.Padding = new Padding(6, 5, 24, 4);
        provinceComboWrapper.Size = new Size(437, 34);
        provinceComboWrapper.TabIndex = 29;
        provinceComboWrapper.Paint += inputWrapper_Paint;
        // 
        // provinceComboBox
        // 
        provinceComboBox.BackColor = Color.FromArgb(248, 250, 252);
        provinceComboBox.Dock = DockStyle.Fill;
        provinceComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        provinceComboBox.FlatStyle = FlatStyle.Flat;
        provinceComboBox.Font = new Font("Segoe UI", 9.5F);
        provinceComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        provinceComboBox.Location = new Point(6, 5);
        provinceComboBox.Name = "provinceComboBox";
        provinceComboBox.Size = new Size(407, 25);
        provinceComboBox.TabIndex = 13;
        provinceComboBox.SelectedIndexChanged += geographyChanged;
        provinceComboBox.Enter += inputControl_FocusChanged;
        provinceComboBox.Leave += inputControl_FocusChanged;
        // 
        // cityComboBoxLabel
        // 
        cityComboBoxLabel.Dock = DockStyle.Fill;
        cityComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        cityComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        cityComboBoxLabel.Location = new Point(24, 530);
        cityComboBoxLabel.Margin = new Padding(0, 2, 12, 0);
        cityComboBoxLabel.Name = "cityComboBoxLabel";
        cityComboBoxLabel.Size = new Size(436, 22);
        cityComboBoxLabel.TabIndex = 30;
        cityComboBoxLabel.Text = "CITY / MUNICIPALITY *";
        cityComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // barangayComboBoxLabel
        // 
        barangayComboBoxLabel.Dock = DockStyle.Fill;
        barangayComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        barangayComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        barangayComboBoxLabel.Location = new Point(484, 530);
        barangayComboBoxLabel.Margin = new Padding(12, 2, 0, 0);
        barangayComboBoxLabel.Name = "barangayComboBoxLabel";
        barangayComboBoxLabel.Size = new Size(437, 22);
        barangayComboBoxLabel.TabIndex = 32;
        barangayComboBoxLabel.Text = "BARANGAY *";
        barangayComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // cityComboWrapper
        // 
        cityComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        cityComboWrapper.Controls.Add(cityComboBox);
        cityComboWrapper.Dock = DockStyle.Fill;
        cityComboWrapper.Location = new Point(24, 555);
        cityComboWrapper.Margin = new Padding(0, 3, 12, 3);
        cityComboWrapper.Name = "cityComboWrapper";
        cityComboWrapper.Padding = new Padding(6, 5, 24, 4);
        cityComboWrapper.Size = new Size(436, 34);
        cityComboWrapper.TabIndex = 31;
        cityComboWrapper.Paint += inputWrapper_Paint;
        // 
        // cityComboBox
        // 
        cityComboBox.BackColor = Color.FromArgb(248, 250, 252);
        cityComboBox.Dock = DockStyle.Fill;
        cityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cityComboBox.FlatStyle = FlatStyle.Flat;
        cityComboBox.Font = new Font("Segoe UI", 9.5F);
        cityComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        cityComboBox.Location = new Point(6, 5);
        cityComboBox.Name = "cityComboBox";
        cityComboBox.Size = new Size(406, 25);
        cityComboBox.TabIndex = 14;
        cityComboBox.SelectedIndexChanged += geographyChanged;
        cityComboBox.Enter += inputControl_FocusChanged;
        cityComboBox.Leave += inputControl_FocusChanged;
        // 
        // barangayComboWrapper
        // 
        barangayComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        barangayComboWrapper.Controls.Add(barangayComboBox);
        barangayComboWrapper.Dock = DockStyle.Fill;
        barangayComboWrapper.Location = new Point(484, 555);
        barangayComboWrapper.Margin = new Padding(12, 3, 0, 3);
        barangayComboWrapper.Name = "barangayComboWrapper";
        barangayComboWrapper.Padding = new Padding(6, 5, 24, 4);
        barangayComboWrapper.Size = new Size(437, 34);
        barangayComboWrapper.TabIndex = 33;
        barangayComboWrapper.Paint += inputWrapper_Paint;
        // 
        // barangayComboBox
        // 
        barangayComboBox.BackColor = Color.FromArgb(248, 250, 252);
        barangayComboBox.Dock = DockStyle.Fill;
        barangayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        barangayComboBox.FlatStyle = FlatStyle.Flat;
        barangayComboBox.Font = new Font("Segoe UI", 9.5F);
        barangayComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        barangayComboBox.Location = new Point(6, 5);
        barangayComboBox.Name = "barangayComboBox";
        barangayComboBox.Size = new Size(407, 25);
        barangayComboBox.TabIndex = 15;
        barangayComboBox.SelectedIndexChanged += edited;
        barangayComboBox.Enter += inputControl_FocusChanged;
        barangayComboBox.Leave += inputControl_FocusChanged;
        // 
        // zipTextBoxLabel
        // 
        zipTextBoxLabel.Dock = DockStyle.Fill;
        zipTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        zipTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        zipTextBoxLabel.Location = new Point(24, 594);
        zipTextBoxLabel.Margin = new Padding(0, 2, 12, 0);
        zipTextBoxLabel.Name = "zipTextBoxLabel";
        zipTextBoxLabel.Size = new Size(436, 22);
        zipTextBoxLabel.TabIndex = 34;
        zipTextBoxLabel.Text = "ZIP CODE *";
        zipTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // zipInputWrapper
        // 
        zipInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        zipInputWrapper.Controls.Add(zipTextBox);
        zipInputWrapper.Dock = DockStyle.Fill;
        zipInputWrapper.Location = new Point(24, 619);
        zipInputWrapper.Margin = new Padding(0, 3, 12, 3);
        zipInputWrapper.Name = "zipInputWrapper";
        zipInputWrapper.Padding = new Padding(10, 8, 24, 6);
        zipInputWrapper.Size = new Size(436, 34);
        zipInputWrapper.TabIndex = 35;
        zipInputWrapper.Paint += inputWrapper_Paint;
        // 
        // zipTextBox
        // 
        zipTextBox.BackColor = Color.FromArgb(248, 250, 252);
        zipTextBox.BorderStyle = BorderStyle.None;
        zipTextBox.Dock = DockStyle.Fill;
        zipTextBox.Font = new Font("Segoe UI", 9.5F);
        zipTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        zipTextBox.Location = new Point(10, 8);
        zipTextBox.MaxLength = 4;
        zipTextBox.Name = "zipTextBox";
        zipTextBox.Size = new Size(402, 17);
        zipTextBox.TabIndex = 16;
        zipTextBox.TextChanged += edited;
        zipTextBox.Enter += inputControl_FocusChanged;
        zipTextBox.Leave += inputControl_FocusChanged;
        // 
        // contactHeading
        // 
        fieldsPanel.SetColumnSpan(contactHeading, 2);
        contactHeading.Dock = DockStyle.Fill;
        contactHeading.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        contactHeading.ForeColor = Color.FromArgb(15, 39, 68);
        contactHeading.Location = new Point(24, 668);
        contactHeading.Margin = new Padding(0, 12, 0, 4);
        contactHeading.Name = "contactHeading";
        contactHeading.Size = new Size(897, 22);
        contactHeading.TabIndex = 36;
        contactHeading.Text = "OPTIONAL CONTACT DETAILS";
        contactHeading.TextAlign = ContentAlignment.MiddleLeft;
        contactHeading.Paint += sectionHeader_Paint;
        // 
        // mobileTextBoxLabel
        // 
        mobileTextBoxLabel.Dock = DockStyle.Fill;
        mobileTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        mobileTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        mobileTextBoxLabel.Location = new Point(24, 696);
        mobileTextBoxLabel.Margin = new Padding(0, 2, 12, 0);
        mobileTextBoxLabel.Name = "mobileTextBoxLabel";
        mobileTextBoxLabel.Size = new Size(436, 20);
        mobileTextBoxLabel.TabIndex = 37;
        mobileTextBoxLabel.Text = "MOBILE NUMBER";
        mobileTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // landlineTextBoxLabel
        // 
        landlineTextBoxLabel.Dock = DockStyle.Fill;
        landlineTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        landlineTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        landlineTextBoxLabel.Location = new Point(484, 696);
        landlineTextBoxLabel.Margin = new Padding(12, 2, 0, 0);
        landlineTextBoxLabel.Name = "landlineTextBoxLabel";
        landlineTextBoxLabel.Size = new Size(437, 20);
        landlineTextBoxLabel.TabIndex = 39;
        landlineTextBoxLabel.Text = "LANDLINE NUMBER";
        landlineTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // mobileInputWrapper
        // 
        mobileInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        mobileInputWrapper.Controls.Add(mobileTextBox);
        mobileInputWrapper.Dock = DockStyle.Fill;
        mobileInputWrapper.Location = new Point(24, 719);
        mobileInputWrapper.Margin = new Padding(0, 3, 12, 3);
        mobileInputWrapper.Name = "mobileInputWrapper";
        mobileInputWrapper.Padding = new Padding(10, 8, 24, 6);
        mobileInputWrapper.Size = new Size(436, 34);
        mobileInputWrapper.TabIndex = 38;
        mobileInputWrapper.Paint += inputWrapper_Paint;
        // 
        // mobileTextBox
        // 
        mobileTextBox.BackColor = Color.FromArgb(248, 250, 252);
        mobileTextBox.BorderStyle = BorderStyle.None;
        mobileTextBox.Dock = DockStyle.Fill;
        mobileTextBox.Font = new Font("Segoe UI", 9.5F);
        mobileTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        mobileTextBox.Location = new Point(10, 8);
        mobileTextBox.MaxLength = 25;
        mobileTextBox.Name = "mobileTextBox";
        mobileTextBox.Size = new Size(402, 17);
        mobileTextBox.TabIndex = 17;
        mobileTextBox.TextChanged += edited;
        mobileTextBox.Enter += inputControl_FocusChanged;
        mobileTextBox.Leave += inputControl_FocusChanged;
        // 
        // landlineInputWrapper
        // 
        landlineInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        landlineInputWrapper.Controls.Add(landlineTextBox);
        landlineInputWrapper.Dock = DockStyle.Fill;
        landlineInputWrapper.Location = new Point(484, 719);
        landlineInputWrapper.Margin = new Padding(12, 3, 0, 3);
        landlineInputWrapper.Name = "landlineInputWrapper";
        landlineInputWrapper.Padding = new Padding(10, 8, 24, 6);
        landlineInputWrapper.Size = new Size(437, 34);
        landlineInputWrapper.TabIndex = 40;
        landlineInputWrapper.Paint += inputWrapper_Paint;
        // 
        // landlineTextBox
        // 
        landlineTextBox.BackColor = Color.FromArgb(248, 250, 252);
        landlineTextBox.BorderStyle = BorderStyle.None;
        landlineTextBox.Dock = DockStyle.Fill;
        landlineTextBox.Font = new Font("Segoe UI", 9.5F);
        landlineTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        landlineTextBox.Location = new Point(10, 8);
        landlineTextBox.MaxLength = 25;
        landlineTextBox.Name = "landlineTextBox";
        landlineTextBox.Size = new Size(403, 17);
        landlineTextBox.TabIndex = 18;
        landlineTextBox.TextChanged += edited;
        landlineTextBox.Enter += inputControl_FocusChanged;
        landlineTextBox.Leave += inputControl_FocusChanged;
        // 
        // emailTextBoxLabel
        // 
        fieldsPanel.SetColumnSpan(emailTextBoxLabel, 2);
        emailTextBoxLabel.Dock = DockStyle.Fill;
        emailTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        emailTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        emailTextBoxLabel.Location = new Point(24, 758);
        emailTextBoxLabel.Margin = new Padding(0, 2, 0, 0);
        emailTextBoxLabel.Name = "emailTextBoxLabel";
        emailTextBoxLabel.Size = new Size(897, 22);
        emailTextBoxLabel.TabIndex = 41;
        emailTextBoxLabel.Text = "EMAIL ADDRESS";
        emailTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // emailInputWrapper
        // 
        emailInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        fieldsPanel.SetColumnSpan(emailInputWrapper, 2);
        emailInputWrapper.Controls.Add(emailTextBox);
        emailInputWrapper.Dock = DockStyle.Fill;
        emailInputWrapper.Location = new Point(24, 783);
        emailInputWrapper.Margin = new Padding(0, 3, 0, 3);
        emailInputWrapper.Name = "emailInputWrapper";
        emailInputWrapper.Padding = new Padding(10, 8, 24, 6);
        emailInputWrapper.Size = new Size(897, 34);
        emailInputWrapper.TabIndex = 42;
        emailInputWrapper.Paint += inputWrapper_Paint;
        // 
        // emailTextBox
        // 
        emailTextBox.BackColor = Color.FromArgb(248, 250, 252);
        emailTextBox.BorderStyle = BorderStyle.None;
        emailTextBox.Dock = DockStyle.Fill;
        emailTextBox.Font = new Font("Segoe UI", 9.5F);
        emailTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        emailTextBox.Location = new Point(10, 8);
        emailTextBox.MaxLength = 254;
        emailTextBox.Name = "emailTextBox";
        emailTextBox.Size = new Size(863, 17);
        emailTextBox.TabIndex = 19;
        emailTextBox.TextChanged += edited;
        emailTextBox.Enter += inputControl_FocusChanged;
        emailTextBox.Leave += inputControl_FocusChanged;
        // 
        // hintBannerPanel
        // 
        hintBannerPanel.BackColor = Color.FromArgb(248, 250, 252);
        hintBannerPanel.Controls.Add(licenseHintLabel);
        hintBannerPanel.Dock = DockStyle.Fill;
        hintBannerPanel.Location = new Point(28, 739);
        hintBannerPanel.Margin = new Padding(0, 0, 0, 6);
        hintBannerPanel.Name = "hintBannerPanel";
        hintBannerPanel.Padding = new Padding(16, 4, 14, 4);
        hintBannerPanel.Size = new Size(964, 42);
        hintBannerPanel.TabIndex = 2;
        hintBannerPanel.Paint += hintBannerPanel_Paint;
        // 
        // licenseHintLabel
        // 
        licenseHintLabel.BackColor = Color.Transparent;
        licenseHintLabel.Dock = DockStyle.Fill;
        licenseHintLabel.Font = new Font("Segoe UI", 9F);
        licenseHintLabel.ForeColor = Color.FromArgb(45, 86, 121);
        licenseHintLabel.Location = new Point(16, 4);
        licenseHintLabel.Name = "licenseHintLabel";
        licenseHintLabel.Size = new Size(934, 34);
        licenseHintLabel.TabIndex = 0;
        licenseHintLabel.Text = "Select a license / permit type.";
        licenseHintLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Controls.Add(actionsPanel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(28, 787);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(964, 54);
        footerPanel.TabIndex = 3;
        // 
        // statusLabel
        // 
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9.25F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(16, 0, 8, 0);
        statusLabel.Size = new Size(572, 54);
        statusLabel.TabIndex = 0;
        statusLabel.Text = "Loading…";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // actionsPanel
        // 
        actionsPanel.BackColor = Color.Transparent;
        actionsPanel.Controls.Add(saveButton);
        actionsPanel.Controls.Add(reloadButton);
        actionsPanel.Controls.Add(cancelButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.Location = new Point(572, 0);
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 8, 0, 8);
        actionsPanel.Size = new Size(392, 54);
        actionsPanel.TabIndex = 1;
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
        saveButton.Location = new Point(4, 8);
        saveButton.Margin = new Padding(4, 0, 6, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(124, 38);
        saveButton.TabIndex = 0;
        saveButton.Text = "&Save";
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
        reloadButton.Location = new Point(140, 8);
        reloadButton.Margin = new Padding(6, 0, 6, 0);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(122, 38);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "&Reload";
        reloadButton.UseVisualStyleBackColor = false;
        reloadButton.EnabledChanged += actionButton_EnabledChanged;
        reloadButton.Click += reloadButton_Click;
        reloadButton.Paint += roundedButton_Paint;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = Color.FromArgb(244, 247, 250);
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        cancelButton.ForeColor = Color.FromArgb(82, 102, 122);
        cancelButton.Location = new Point(274, 8);
        cancelButton.Margin = new Padding(6, 0, 0, 0);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(114, 38);
        cancelButton.TabIndex = 2;
        cancelButton.Text = "&Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.Click += cancelButton_Click;
        cancelButton.Paint += roundedButton_Paint;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // DriverEditForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = cancelButton;
        ClientSize = new Size(1020, 861);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(880, 620);
        Name = "DriverEditForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Driver Details — Manila-TMO";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        formCardPanel.ResumeLayout(false);
        scrollPanel.ResumeLayout(false);
        scrollPanel.PerformLayout();
        fieldsPanel.ResumeLayout(false);
        licenseInputWrapper.ResumeLayout(false);
        licenseInputWrapper.PerformLayout();
        licenseTypeComboWrapper.ResumeLayout(false);
        firstNameInputWrapper.ResumeLayout(false);
        firstNameInputWrapper.PerformLayout();
        middleNameInputWrapper.ResumeLayout(false);
        middleNameInputWrapper.PerformLayout();
        lastNameInputWrapper.ResumeLayout(false);
        lastNameInputWrapper.PerformLayout();
        suffixInputWrapper.ResumeLayout(false);
        suffixInputWrapper.PerformLayout();
        birthDateInputWrapper.ResumeLayout(false);
        ageValueWrapper.ResumeLayout(false);
        genderComboWrapper.ResumeLayout(false);
        civilStatusComboWrapper.ResumeLayout(false);
        houseInputWrapper.ResumeLayout(false);
        houseInputWrapper.PerformLayout();
        streetInputWrapper.ResumeLayout(false);
        streetInputWrapper.PerformLayout();
        regionComboWrapper.ResumeLayout(false);
        provinceComboWrapper.ResumeLayout(false);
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
        hintBannerPanel.ResumeLayout(false);
        footerPanel.ResumeLayout(false);
        actionsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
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

    private void hintBannerPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

        using var path = CreateRoundedRect(bounds, 6);
        using (var bgBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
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

    private void readOnlyWrapper_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel wrapper) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = new Rectangle(0, 0, wrapper.Width - 1, wrapper.Height - 1);
        using var path = CreateRoundedRect(bounds, 6);
        using var borderPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
        e.Graphics.DrawPath(borderPen, path);
    }

    private void inputControl_FocusChanged(object? sender, EventArgs e)
    {
        if (sender is Control ctrl && ctrl.Parent is Panel wrapper)
        {
            Color bg = ctrl.Focused ? Color.White : Color.FromArgb(248, 250, 252);
            wrapper.BackColor = bg;
            if (ctrl is not DateTimePicker)
            {
                ctrl.BackColor = bg;
            }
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

    private void statusLabel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int dotY = (statusLabel.Height - 8) / 2;
        using var dotBrush = new SolidBrush(Color.FromArgb(15, 39, 68));
        e.Graphics.FillEllipse(dotBrush, 2, dotY, 8, 8);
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
