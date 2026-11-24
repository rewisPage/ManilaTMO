#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class DriverEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Label titleLabel = null!;
    private Label metadataLabel = null!;
    private Panel scrollPanel = null!;
    private TableLayoutPanel fieldsPanel = null!;
    private Label identityHeading = null!;
    private Label licenseTextBoxLabel = null!;
    private TextBox licenseTextBox = null!;
    private Label licenseTypeComboBoxLabel = null!;
    private ComboBox licenseTypeComboBox = null!;
    private Label firstNameTextBoxLabel = null!;
    private TextBox firstNameTextBox = null!;
    private Label middleNameTextBoxLabel = null!;
    private TextBox middleNameTextBox = null!;
    private Label lastNameTextBoxLabel = null!;
    private TextBox lastNameTextBox = null!;
    private Label suffixTextBoxLabel = null!;
    private TextBox suffixTextBox = null!;
    private Label birthDatePickerLabel = null!;
    private DateTimePicker birthDatePicker = null!;
    private Label ageValueLabelLabel = null!;
    private Label ageValueLabel = null!;
    private Label genderComboBoxLabel = null!;
    private ComboBox genderComboBox = null!;
    private Label civilStatusComboBoxLabel = null!;
    private ComboBox civilStatusComboBox = null!;
    private Label addressHeading = null!;
    private Label houseTextBoxLabel = null!;
    private TextBox houseTextBox = null!;
    private Label streetTextBoxLabel = null!;
    private TextBox streetTextBox = null!;
    private Label regionComboBoxLabel = null!;
    private ComboBox regionComboBox = null!;
    private Label provinceComboBoxLabel = null!;
    private ComboBox provinceComboBox = null!;
    private Label cityComboBoxLabel = null!;
    private ComboBox cityComboBox = null!;
    private Label barangayComboBoxLabel = null!;
    private ComboBox barangayComboBox = null!;
    private Label zipTextBoxLabel = null!;
    private TextBox zipTextBox = null!;
    private Label contactHeading = null!;
    private Label mobileTextBoxLabel = null!;
    private TextBox mobileTextBox = null!;
    private Label landlineTextBoxLabel = null!;
    private TextBox landlineTextBox = null!;
    private Label emailTextBoxLabel = null!;
    private TextBox emailTextBox = null!;
    private Label licenseHintLabel = null!;
    private Label statusLabel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button saveButton = null!;
    private Button reloadButton = null!;
    private Button cancelButton = null!;
    private ErrorProvider errorProvider = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        titleLabel = new Label();
        metadataLabel = new Label();
        scrollPanel = new Panel();
        fieldsPanel = new TableLayoutPanel();
        identityHeading = new Label();
        licenseTextBoxLabel = new Label();
        licenseTextBox = new TextBox();
        licenseTypeComboBoxLabel = new Label();
        licenseTypeComboBox = new ComboBox();
        firstNameTextBoxLabel = new Label();
        firstNameTextBox = new TextBox();
        middleNameTextBoxLabel = new Label();
        middleNameTextBox = new TextBox();
        lastNameTextBoxLabel = new Label();
        lastNameTextBox = new TextBox();
        suffixTextBoxLabel = new Label();
        suffixTextBox = new TextBox();
        birthDatePickerLabel = new Label();
        birthDatePicker = new DateTimePicker();
        ageValueLabelLabel = new Label();
        ageValueLabel = new Label();
        genderComboBoxLabel = new Label();
        genderComboBox = new ComboBox();
        civilStatusComboBoxLabel = new Label();
        civilStatusComboBox = new ComboBox();
        addressHeading = new Label();
        houseTextBoxLabel = new Label();
        houseTextBox = new TextBox();
        streetTextBoxLabel = new Label();
        streetTextBox = new TextBox();
        regionComboBoxLabel = new Label();
        regionComboBox = new ComboBox();
        provinceComboBoxLabel = new Label();
        provinceComboBox = new ComboBox();
        cityComboBoxLabel = new Label();
        cityComboBox = new ComboBox();
        barangayComboBoxLabel = new Label();
        barangayComboBox = new ComboBox();
        zipTextBoxLabel = new Label();
        zipTextBox = new TextBox();
        contactHeading = new Label();
        mobileTextBoxLabel = new Label();
        mobileTextBox = new TextBox();
        landlineTextBoxLabel = new Label();
        landlineTextBox = new TextBox();
        emailTextBoxLabel = new Label();
        emailTextBox = new TextBox();
        licenseHintLabel = new Label();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        rootLayout.SuspendLayout();
        scrollPanel.SuspendLayout();
        fieldsPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(titleLabel, 0, 0);
        rootLayout.Controls.Add(metadataLabel, 0, 1);
        rootLayout.Controls.Add(scrollPanel, 0, 2);
        rootLayout.Controls.Add(licenseHintLabel, 0, 3);
        rootLayout.Controls.Add(statusLabel, 0, 4);
        rootLayout.Controls.Add(actionsPanel, 0, 5);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(20);
        rootLayout.RowCount = 6;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        rootLayout.Size = new Size(1020, 861);
        rootLayout.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 53, 80);
        titleLabel.Location = new Point(23, 20);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(974, 42);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Driver Details";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // metadataLabel
        //
        metadataLabel.Dock = DockStyle.Fill;
        metadataLabel.Location = new Point(23, 62);
        metadataLabel.Name = "metadataLabel";
        metadataLabel.Size = new Size(974, 36);
        metadataLabel.TabIndex = 1;
        metadataLabel.Text = "Required fields are marked *";
        metadataLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // scrollPanel
        //
        scrollPanel.AutoScroll = true;
        scrollPanel.Controls.Add(fieldsPanel);
        scrollPanel.Dock = DockStyle.Fill;
        scrollPanel.Location = new Point(23, 101);
        scrollPanel.Name = "scrollPanel";
        scrollPanel.Size = new Size(974, 595);
        scrollPanel.TabIndex = 2;
        //
        // fieldsPanel
        //
        fieldsPanel.AutoSize = true;
        fieldsPanel.ColumnCount = 4;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        fieldsPanel.Controls.Add(identityHeading, 0, 0);
        fieldsPanel.Controls.Add(licenseTextBoxLabel, 0, 1);
        fieldsPanel.Controls.Add(licenseTextBox, 1, 1);
        fieldsPanel.Controls.Add(licenseTypeComboBoxLabel, 2, 1);
        fieldsPanel.Controls.Add(licenseTypeComboBox, 3, 1);
        fieldsPanel.Controls.Add(firstNameTextBoxLabel, 0, 2);
        fieldsPanel.Controls.Add(firstNameTextBox, 1, 2);
        fieldsPanel.Controls.Add(middleNameTextBoxLabel, 2, 2);
        fieldsPanel.Controls.Add(middleNameTextBox, 3, 2);
        fieldsPanel.Controls.Add(lastNameTextBoxLabel, 0, 3);
        fieldsPanel.Controls.Add(lastNameTextBox, 1, 3);
        fieldsPanel.Controls.Add(suffixTextBoxLabel, 2, 3);
        fieldsPanel.Controls.Add(suffixTextBox, 3, 3);
        fieldsPanel.Controls.Add(birthDatePickerLabel, 0, 4);
        fieldsPanel.Controls.Add(birthDatePicker, 1, 4);
        fieldsPanel.Controls.Add(ageValueLabelLabel, 2, 4);
        fieldsPanel.Controls.Add(ageValueLabel, 3, 4);
        fieldsPanel.Controls.Add(genderComboBoxLabel, 0, 5);
        fieldsPanel.Controls.Add(genderComboBox, 1, 5);
        fieldsPanel.Controls.Add(civilStatusComboBoxLabel, 2, 5);
        fieldsPanel.Controls.Add(civilStatusComboBox, 3, 5);
        fieldsPanel.Controls.Add(addressHeading, 0, 6);
        fieldsPanel.Controls.Add(houseTextBoxLabel, 0, 7);
        fieldsPanel.Controls.Add(houseTextBox, 1, 7);
        fieldsPanel.Controls.Add(streetTextBoxLabel, 2, 7);
        fieldsPanel.Controls.Add(streetTextBox, 3, 7);
        fieldsPanel.Controls.Add(regionComboBoxLabel, 0, 8);
        fieldsPanel.Controls.Add(regionComboBox, 1, 8);
        fieldsPanel.Controls.Add(provinceComboBoxLabel, 2, 8);
        fieldsPanel.Controls.Add(provinceComboBox, 3, 8);
        fieldsPanel.Controls.Add(cityComboBoxLabel, 0, 9);
        fieldsPanel.Controls.Add(cityComboBox, 1, 9);
        fieldsPanel.Controls.Add(barangayComboBoxLabel, 2, 9);
        fieldsPanel.Controls.Add(barangayComboBox, 3, 9);
        fieldsPanel.Controls.Add(zipTextBoxLabel, 0, 10);
        fieldsPanel.Controls.Add(zipTextBox, 1, 10);
        fieldsPanel.Controls.Add(contactHeading, 0, 11);
        fieldsPanel.Controls.Add(mobileTextBoxLabel, 0, 12);
        fieldsPanel.Controls.Add(mobileTextBox, 1, 12);
        fieldsPanel.Controls.Add(landlineTextBoxLabel, 2, 12);
        fieldsPanel.Controls.Add(landlineTextBox, 3, 12);
        fieldsPanel.Controls.Add(emailTextBoxLabel, 0, 13);
        fieldsPanel.Controls.Add(emailTextBox, 1, 13);
        fieldsPanel.Dock = DockStyle.Top;
        fieldsPanel.Location = new Point(0, 0);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(0, 0, 24, 12);
        fieldsPanel.RowCount = 14;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        fieldsPanel.Size = new Size(974, 576);
        fieldsPanel.TabIndex = 0;
        //
        // identityHeading
        //
        fieldsPanel.SetColumnSpan(identityHeading, 4);
        identityHeading.Dock = DockStyle.Fill;
        identityHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        identityHeading.ForeColor = Color.FromArgb(24, 53, 80);
        identityHeading.Location = new Point(3, 0);
        identityHeading.Name = "identityHeading";
        identityHeading.Size = new Size(944, 34);
        identityHeading.TabIndex = 0;
        identityHeading.Text = "Identity and personal details";
        identityHeading.TextAlign = ContentAlignment.MiddleLeft;
        //
        // licenseTextBoxLabel
        //
        licenseTextBoxLabel.Dock = DockStyle.Fill;
        licenseTextBoxLabel.Location = new Point(3, 34);
        licenseTextBoxLabel.Name = "licenseTextBoxLabel";
        licenseTextBoxLabel.Size = new Size(154, 42);
        licenseTextBoxLabel.TabIndex = 1;
        licenseTextBoxLabel.Text = "License number *";
        licenseTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // licenseTextBox
        //
        licenseTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        licenseTextBox.Location = new Point(163, 42);
        licenseTextBox.MaxLength = 25;
        licenseTextBox.Name = "licenseTextBox";
        licenseTextBox.Size = new Size(306, 25);
        licenseTextBox.TabIndex = 0;
        licenseTextBox.TextChanged += edited;
        //
        // licenseTypeComboBoxLabel
        //
        licenseTypeComboBoxLabel.Dock = DockStyle.Fill;
        licenseTypeComboBoxLabel.Location = new Point(475, 34);
        licenseTypeComboBoxLabel.Name = "licenseTypeComboBoxLabel";
        licenseTypeComboBoxLabel.Size = new Size(159, 42);
        licenseTypeComboBoxLabel.TabIndex = 2;
        licenseTypeComboBoxLabel.Text = "License / permit type *";
        licenseTypeComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // licenseTypeComboBox
        //
        licenseTypeComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        licenseTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        licenseTypeComboBox.Location = new Point(640, 43);
        licenseTypeComboBox.Name = "licenseTypeComboBox";
        licenseTypeComboBox.Size = new Size(307, 25);
        licenseTypeComboBox.TabIndex = 1;
        licenseTypeComboBox.SelectedIndexChanged += licenseTypeComboBox_SelectedIndexChanged;
        //
        // firstNameTextBoxLabel
        //
        firstNameTextBoxLabel.Dock = DockStyle.Fill;
        firstNameTextBoxLabel.Location = new Point(3, 76);
        firstNameTextBoxLabel.Name = "firstNameTextBoxLabel";
        firstNameTextBoxLabel.Size = new Size(154, 42);
        firstNameTextBoxLabel.TabIndex = 3;
        firstNameTextBoxLabel.Text = "First name *";
        firstNameTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // firstNameTextBox
        //
        firstNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        firstNameTextBox.Location = new Point(163, 84);
        firstNameTextBox.MaxLength = 60;
        firstNameTextBox.Name = "firstNameTextBox";
        firstNameTextBox.Size = new Size(306, 25);
        firstNameTextBox.TabIndex = 2;
        firstNameTextBox.TextChanged += edited;
        //
        // middleNameTextBoxLabel
        //
        middleNameTextBoxLabel.Dock = DockStyle.Fill;
        middleNameTextBoxLabel.Location = new Point(475, 76);
        middleNameTextBoxLabel.Name = "middleNameTextBoxLabel";
        middleNameTextBoxLabel.Size = new Size(159, 42);
        middleNameTextBoxLabel.TabIndex = 4;
        middleNameTextBoxLabel.Text = "Middle name";
        middleNameTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // middleNameTextBox
        //
        middleNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        middleNameTextBox.Location = new Point(640, 84);
        middleNameTextBox.MaxLength = 60;
        middleNameTextBox.Name = "middleNameTextBox";
        middleNameTextBox.Size = new Size(307, 25);
        middleNameTextBox.TabIndex = 3;
        middleNameTextBox.TextChanged += edited;
        //
        // lastNameTextBoxLabel
        //
        lastNameTextBoxLabel.Dock = DockStyle.Fill;
        lastNameTextBoxLabel.Location = new Point(3, 118);
        lastNameTextBoxLabel.Name = "lastNameTextBoxLabel";
        lastNameTextBoxLabel.Size = new Size(154, 42);
        lastNameTextBoxLabel.TabIndex = 5;
        lastNameTextBoxLabel.Text = "Last name *";
        lastNameTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lastNameTextBox
        //
        lastNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lastNameTextBox.Location = new Point(163, 126);
        lastNameTextBox.MaxLength = 60;
        lastNameTextBox.Name = "lastNameTextBox";
        lastNameTextBox.Size = new Size(306, 25);
        lastNameTextBox.TabIndex = 4;
        lastNameTextBox.TextChanged += edited;
        //
        // suffixTextBoxLabel
        //
        suffixTextBoxLabel.Dock = DockStyle.Fill;
        suffixTextBoxLabel.Location = new Point(475, 118);
        suffixTextBoxLabel.Name = "suffixTextBoxLabel";
        suffixTextBoxLabel.Size = new Size(159, 42);
        suffixTextBoxLabel.TabIndex = 6;
        suffixTextBoxLabel.Text = "Suffix";
        suffixTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // suffixTextBox
        //
        suffixTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        suffixTextBox.Location = new Point(640, 126);
        suffixTextBox.MaxLength = 15;
        suffixTextBox.Name = "suffixTextBox";
        suffixTextBox.Size = new Size(307, 25);
        suffixTextBox.TabIndex = 5;
        suffixTextBox.TextChanged += edited;
        //
        // birthDatePickerLabel
        //
        birthDatePickerLabel.Dock = DockStyle.Fill;
        birthDatePickerLabel.Location = new Point(3, 160);
        birthDatePickerLabel.Name = "birthDatePickerLabel";
        birthDatePickerLabel.Size = new Size(154, 42);
        birthDatePickerLabel.TabIndex = 7;
        birthDatePickerLabel.Text = "Date of birth *";
        birthDatePickerLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // birthDatePicker
        //
        birthDatePicker.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        birthDatePicker.Checked = false;
        birthDatePicker.Format = DateTimePickerFormat.Short;
        birthDatePicker.Location = new Point(163, 168);
        birthDatePicker.Name = "birthDatePicker";
        birthDatePicker.ShowCheckBox = true;
        birthDatePicker.Size = new Size(306, 25);
        birthDatePicker.TabIndex = 6;
        birthDatePicker.ValueChanged += birthDatePicker_ValueChanged;
        //
        // ageValueLabelLabel
        //
        ageValueLabelLabel.Dock = DockStyle.Fill;
        ageValueLabelLabel.Location = new Point(475, 160);
        ageValueLabelLabel.Name = "ageValueLabelLabel";
        ageValueLabelLabel.Size = new Size(159, 42);
        ageValueLabelLabel.TabIndex = 8;
        ageValueLabelLabel.Text = "Calculated age";
        ageValueLabelLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // ageValueLabel
        //
        ageValueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        ageValueLabel.AutoSize = true;
        ageValueLabel.Location = new Point(640, 171);
        ageValueLabel.Name = "ageValueLabel";
        ageValueLabel.Size = new Size(307, 19);
        ageValueLabel.TabIndex = 7;
        ageValueLabel.Text = "—";
        //
        // genderComboBoxLabel
        //
        genderComboBoxLabel.Dock = DockStyle.Fill;
        genderComboBoxLabel.Location = new Point(3, 202);
        genderComboBoxLabel.Name = "genderComboBoxLabel";
        genderComboBoxLabel.Size = new Size(154, 42);
        genderComboBoxLabel.TabIndex = 9;
        genderComboBoxLabel.Text = "Gender *";
        genderComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // genderComboBox
        //
        genderComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        genderComboBox.Location = new Point(163, 211);
        genderComboBox.MaxLength = 30;
        genderComboBox.Name = "genderComboBox";
        genderComboBox.Size = new Size(306, 25);
        genderComboBox.TabIndex = 8;
        genderComboBox.SelectedIndexChanged += edited;
        genderComboBox.TextChanged += edited;
        //
        // civilStatusComboBoxLabel
        //
        civilStatusComboBoxLabel.Dock = DockStyle.Fill;
        civilStatusComboBoxLabel.Location = new Point(475, 202);
        civilStatusComboBoxLabel.Name = "civilStatusComboBoxLabel";
        civilStatusComboBoxLabel.Size = new Size(159, 42);
        civilStatusComboBoxLabel.TabIndex = 10;
        civilStatusComboBoxLabel.Text = "Civil status *";
        civilStatusComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // civilStatusComboBox
        //
        civilStatusComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        civilStatusComboBox.Location = new Point(640, 211);
        civilStatusComboBox.MaxLength = 30;
        civilStatusComboBox.Name = "civilStatusComboBox";
        civilStatusComboBox.Size = new Size(307, 25);
        civilStatusComboBox.TabIndex = 9;
        civilStatusComboBox.SelectedIndexChanged += edited;
        civilStatusComboBox.TextChanged += edited;
        //
        // addressHeading
        //
        fieldsPanel.SetColumnSpan(addressHeading, 4);
        addressHeading.Dock = DockStyle.Fill;
        addressHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        addressHeading.ForeColor = Color.FromArgb(24, 53, 80);
        addressHeading.Location = new Point(3, 244);
        addressHeading.Name = "addressHeading";
        addressHeading.Size = new Size(944, 34);
        addressHeading.TabIndex = 11;
        addressHeading.Text = "Residential address — nationwide";
        addressHeading.TextAlign = ContentAlignment.MiddleLeft;
        //
        // houseTextBoxLabel
        //
        houseTextBoxLabel.Dock = DockStyle.Fill;
        houseTextBoxLabel.Location = new Point(3, 278);
        houseTextBoxLabel.Name = "houseTextBoxLabel";
        houseTextBoxLabel.Size = new Size(154, 42);
        houseTextBoxLabel.TabIndex = 12;
        houseTextBoxLabel.Text = "House number";
        houseTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // houseTextBox
        //
        houseTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        houseTextBox.Location = new Point(163, 286);
        houseTextBox.MaxLength = 30;
        houseTextBox.Name = "houseTextBox";
        houseTextBox.Size = new Size(306, 25);
        houseTextBox.TabIndex = 10;
        houseTextBox.TextChanged += edited;
        //
        // streetTextBoxLabel
        //
        streetTextBoxLabel.Dock = DockStyle.Fill;
        streetTextBoxLabel.Location = new Point(475, 278);
        streetTextBoxLabel.Name = "streetTextBoxLabel";
        streetTextBoxLabel.Size = new Size(159, 42);
        streetTextBoxLabel.TabIndex = 13;
        streetTextBoxLabel.Text = "Street / subdivision *";
        streetTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // streetTextBox
        //
        streetTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        streetTextBox.Location = new Point(640, 286);
        streetTextBox.MaxLength = 150;
        streetTextBox.Name = "streetTextBox";
        streetTextBox.Size = new Size(307, 25);
        streetTextBox.TabIndex = 11;
        streetTextBox.TextChanged += edited;
        //
        // regionComboBoxLabel
        //
        regionComboBoxLabel.Dock = DockStyle.Fill;
        regionComboBoxLabel.Location = new Point(3, 320);
        regionComboBoxLabel.Name = "regionComboBoxLabel";
        regionComboBoxLabel.Size = new Size(154, 42);
        regionComboBoxLabel.TabIndex = 14;
        regionComboBoxLabel.Text = "Region *";
        regionComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // regionComboBox
        //
        regionComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        regionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        regionComboBox.Location = new Point(163, 329);
        regionComboBox.Name = "regionComboBox";
        regionComboBox.Size = new Size(306, 25);
        regionComboBox.TabIndex = 12;
        regionComboBox.SelectedIndexChanged += geographyChanged;
        //
        // provinceComboBoxLabel
        //
        provinceComboBoxLabel.Dock = DockStyle.Fill;
        provinceComboBoxLabel.Location = new Point(475, 320);
        provinceComboBoxLabel.Name = "provinceComboBoxLabel";
        provinceComboBoxLabel.Size = new Size(159, 42);
        provinceComboBoxLabel.TabIndex = 15;
        provinceComboBoxLabel.Text = "Province (if applicable)";
        provinceComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // provinceComboBox
        //
        provinceComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        provinceComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        provinceComboBox.Location = new Point(640, 329);
        provinceComboBox.Name = "provinceComboBox";
        provinceComboBox.Size = new Size(307, 25);
        provinceComboBox.TabIndex = 13;
        provinceComboBox.SelectedIndexChanged += geographyChanged;
        //
        // cityComboBoxLabel
        //
        cityComboBoxLabel.Dock = DockStyle.Fill;
        cityComboBoxLabel.Location = new Point(3, 362);
        cityComboBoxLabel.Name = "cityComboBoxLabel";
        cityComboBoxLabel.Size = new Size(154, 42);
        cityComboBoxLabel.TabIndex = 16;
        cityComboBoxLabel.Text = "City / municipality *";
        cityComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cityComboBox
        //
        cityComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cityComboBox.Location = new Point(163, 371);
        cityComboBox.Name = "cityComboBox";
        cityComboBox.Size = new Size(306, 25);
        cityComboBox.TabIndex = 14;
        cityComboBox.SelectedIndexChanged += geographyChanged;
        //
        // barangayComboBoxLabel
        //
        barangayComboBoxLabel.Dock = DockStyle.Fill;
        barangayComboBoxLabel.Location = new Point(475, 362);
        barangayComboBoxLabel.Name = "barangayComboBoxLabel";
        barangayComboBoxLabel.Size = new Size(159, 42);
        barangayComboBoxLabel.TabIndex = 17;
        barangayComboBoxLabel.Text = "Barangay *";
        barangayComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // barangayComboBox
        //
        barangayComboBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        barangayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        barangayComboBox.Location = new Point(640, 371);
        barangayComboBox.Name = "barangayComboBox";
        barangayComboBox.Size = new Size(307, 25);
        barangayComboBox.TabIndex = 15;
        barangayComboBox.SelectedIndexChanged += edited;
        //
        // zipTextBoxLabel
        //
        zipTextBoxLabel.Dock = DockStyle.Fill;
        zipTextBoxLabel.Location = new Point(3, 404);
        zipTextBoxLabel.Name = "zipTextBoxLabel";
        zipTextBoxLabel.Size = new Size(154, 42);
        zipTextBoxLabel.TabIndex = 18;
        zipTextBoxLabel.Text = "ZIP code *";
        zipTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // zipTextBox
        //
        zipTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        zipTextBox.Location = new Point(163, 412);
        zipTextBox.MaxLength = 4;
        zipTextBox.Name = "zipTextBox";
        zipTextBox.Size = new Size(306, 25);
        zipTextBox.TabIndex = 16;
        zipTextBox.TextChanged += edited;
        //
        // contactHeading
        //
        fieldsPanel.SetColumnSpan(contactHeading, 4);
        contactHeading.Dock = DockStyle.Fill;
        contactHeading.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        contactHeading.ForeColor = Color.FromArgb(24, 53, 80);
        contactHeading.Location = new Point(3, 446);
        contactHeading.Name = "contactHeading";
        contactHeading.Size = new Size(944, 34);
        contactHeading.TabIndex = 19;
        contactHeading.Text = "Optional contact details";
        contactHeading.TextAlign = ContentAlignment.MiddleLeft;
        //
        // mobileTextBoxLabel
        //
        mobileTextBoxLabel.Dock = DockStyle.Fill;
        mobileTextBoxLabel.Location = new Point(3, 480);
        mobileTextBoxLabel.Name = "mobileTextBoxLabel";
        mobileTextBoxLabel.Size = new Size(154, 42);
        mobileTextBoxLabel.TabIndex = 20;
        mobileTextBoxLabel.Text = "Mobile number";
        mobileTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // mobileTextBox
        //
        mobileTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        mobileTextBox.Location = new Point(163, 488);
        mobileTextBox.MaxLength = 25;
        mobileTextBox.Name = "mobileTextBox";
        mobileTextBox.Size = new Size(306, 25);
        mobileTextBox.TabIndex = 17;
        mobileTextBox.TextChanged += edited;
        //
        // landlineTextBoxLabel
        //
        landlineTextBoxLabel.Dock = DockStyle.Fill;
        landlineTextBoxLabel.Location = new Point(475, 480);
        landlineTextBoxLabel.Name = "landlineTextBoxLabel";
        landlineTextBoxLabel.Size = new Size(159, 42);
        landlineTextBoxLabel.TabIndex = 21;
        landlineTextBoxLabel.Text = "Landline number";
        landlineTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // landlineTextBox
        //
        landlineTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        landlineTextBox.Location = new Point(640, 488);
        landlineTextBox.MaxLength = 25;
        landlineTextBox.Name = "landlineTextBox";
        landlineTextBox.Size = new Size(307, 25);
        landlineTextBox.TabIndex = 18;
        landlineTextBox.TextChanged += edited;
        //
        // emailTextBoxLabel
        //
        emailTextBoxLabel.Dock = DockStyle.Fill;
        emailTextBoxLabel.Location = new Point(3, 522);
        emailTextBoxLabel.Name = "emailTextBoxLabel";
        emailTextBoxLabel.Size = new Size(154, 42);
        emailTextBoxLabel.TabIndex = 22;
        emailTextBoxLabel.Text = "Email address";
        emailTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // emailTextBox
        //
        emailTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldsPanel.SetColumnSpan(emailTextBox, 3);
        emailTextBox.Location = new Point(163, 530);
        emailTextBox.MaxLength = 254;
        emailTextBox.Name = "emailTextBox";
        emailTextBox.Size = new Size(784, 25);
        emailTextBox.TabIndex = 19;
        emailTextBox.TextChanged += edited;
        //
        // licenseHintLabel
        //
        licenseHintLabel.Dock = DockStyle.Fill;
        licenseHintLabel.Location = new Point(23, 699);
        licenseHintLabel.Name = "licenseHintLabel";
        licenseHintLabel.Size = new Size(974, 46);
        licenseHintLabel.TabIndex = 3;
        licenseHintLabel.Text = "Select a license / permit type.";
        licenseHintLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // statusLabel
        //
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(23, 745);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(974, 52);
        statusLabel.TabIndex = 4;
        statusLabel.Text = "Loading…";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // actionsPanel
        //
        actionsPanel.Controls.Add(saveButton);
        actionsPanel.Controls.Add(reloadButton);
        actionsPanel.Controls.Add(cancelButton);
        actionsPanel.Dock = DockStyle.Fill;
        actionsPanel.Location = new Point(23, 800);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Size = new Size(974, 38);
        actionsPanel.TabIndex = 5;
        actionsPanel.WrapContents = false;
        //
        // saveButton
        //
        saveButton.Location = new Point(3, 3);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(125, 34);
        saveButton.TabIndex = 0;
        saveButton.Text = "&Save";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        //
        // reloadButton
        //
        reloadButton.Location = new Point(134, 3);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(125, 34);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "&Reload";
        reloadButton.UseVisualStyleBackColor = true;
        reloadButton.Click += reloadButton_Click;
        //
        // cancelButton
        //
        cancelButton.Location = new Point(265, 3);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(125, 34);
        cancelButton.TabIndex = 2;
        cancelButton.Text = "&Cancel";
        cancelButton.UseVisualStyleBackColor = true;
        cancelButton.Click += cancelButton_Click;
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
        BackColor = Color.White;
        CancelButton = cancelButton;
        ClientSize = new Size(1020, 861);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(880, 620);
        Name = "DriverEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Driver Details — Manila-TMO";
        rootLayout.ResumeLayout(false);
        scrollPanel.ResumeLayout(false);
        scrollPanel.PerformLayout();
        fieldsPanel.ResumeLayout(false);
        fieldsPanel.PerformLayout();
        actionsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }
}
