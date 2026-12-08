#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class TicketEditForm
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel rootLayout = null!;
    private Label headingLabel = null!;
    private TabControl tabs = null!;
    private TabPage peopleTab = null!;
    private TabPage placeTab = null!;
    private TabPage chargesTab = null!;
    private TabPage reviewTab = null!;
    private Label statusLabel = null!;
    private TableLayoutPanel footerLayout = null!;
    private Button backButton = null!;
    private Button nextButton = null!;
    private Button cancelButton = null!;
    private TableLayoutPanel peopleLayout = null!;
    private Label ticketNumberLabel = null!;
    private TextBox ticketNumberTextBox = null!;
    private Label encoderLabel = null!;
    private Label licenseLabel = null!;
    private TextBox licenseTextBox = null!;
    private Button driverSearchButton = null!;
    private Label driverLabel = null!;
    private ComboBox driverComboBox = null!;
    private Label driverDetailsLabel = null!;
    private Label plateLabel = null!;
    private TextBox plateTextBox = null!;
    private Button vehicleSearchButton = null!;
    private Label vehicleLabel = null!;
    private ComboBox vehicleComboBox = null!;
    private Label vehicleDetailsLabel = null!;
    private Label badgeLabel = null!;
    private TextBox badgeTextBox = null!;
    private Button enforcerSearchButton = null!;
    private Label enforcerNameLabel = null!;
    private TextBox enforcerNameTextBox = null!;
    private Label enforcerLabel = null!;
    private ComboBox enforcerComboBox = null!;
    private Label enforcerDetailsLabel = null!;
    private Label registrationLabel = null!;
    private TableLayoutPanel placeLayout = null!;
    private Label dateLabel = null!;
    private DateTimePicker datePicker = null!;
    private Label timeLabel = null!;
    private DateTimePicker timePicker = null!;
    private Label regionTitleLabel = null!;
    private Label regionLabel = null!;
    private Label cityTitleLabel = null!;
    private Label cityLabel = null!;
    private Label barangayFilterLabel = null!;
    private TextBox barangayFilterTextBox = null!;
    private Button geographyRetryButton = null!;
    private Label barangayLabel = null!;
    private ComboBox barangayComboBox = null!;
    private Label streetLabel = null!;
    private TextBox streetTextBox = null!;
    private TableLayoutPanel flagsLayout = null!;
    private CheckBox plateConfiscatedCheckBox = null!;
    private CheckBox towedCheckBox = null!;
    private CheckBox impoundedCheckBox = null!;
    private Label remarksLabel = null!;
    private TextBox remarksTextBox = null!;
    private TableLayoutPanel chargesLayout = null!;
    private TableLayoutPanel catalogSearchLayout = null!;
    private TextBox catalogTextBox = null!;
    private Button catalogSearchButton = null!;
    private Button catalogClearButton = null!;
    private TableLayoutPanel catalogPageLayout = null!;
    private Button previousPageButton = null!;
    private Label pageLabel = null!;
    private Button nextPageButton = null!;
    private DataGridView catalogGrid = null!;
    private DataGridViewTextBoxColumn catalogViolationCodeColumn = null!;
    private DataGridViewTextBoxColumn catalogViolationNameColumn = null!;
    private DataGridViewTextBoxColumn catalogFineAmountColumn = null!;
    private DataGridView chargesGrid = null!;
    private DataGridViewTextBoxColumn chargeViolationCodeColumn = null!;
    private DataGridViewTextBoxColumn chargeViolationNameColumn = null!;
    private DataGridViewTextBoxColumn chargeFineAmountColumn = null!;
    private TextBox catalogDetailsTextBox = null!;
    private Button addChargeButton = null!;
    private TableLayoutPanel chargeActionsLayout = null!;
    private Label totalLabel = null!;
    private Button removeChargeButton = null!;
    private Label catalogNoticeLabel = null!;
    private TableLayoutPanel reviewLayout = null!;
    private TextBox reviewTextBox = null!;
    private TableLayoutPanel saveLayout = null!;
    private Button checkSavedButton = null!;
    private Button saveButton = null!;
    private BindingSource catalogBindingSource = null!, chargesBindingSource = null!;
    private ErrorProvider errorProvider = null!;
    private TabPage photoTab = null!;
    private TableLayoutPanel photoLayout = null!, photoActionsLayout = null!;
    private Label photoHelpLabel = null!, photoDetailsLabel = null!, photoStatusLabel = null!;
    private PictureBox photoPictureBox = null!, reviewPhotoPictureBox = null!;
    private Button choosePhotoButton = null!, removePhotoButton = null!, checkPhotoButton = null!;
    private OpenFileDialog photoDialog = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        photoDialog = new OpenFileDialog();
        catalogBindingSource = new BindingSource(components);
        chargesBindingSource = new BindingSource(components);
        errorProvider = new ErrorProvider(components);
        photoTab = new TabPage();
        photoLayout = new TableLayoutPanel();
        photoHelpLabel = new Label();
        photoActionsLayout = new TableLayoutPanel();
        choosePhotoButton = new Button();
        removePhotoButton = new Button();
        checkPhotoButton = new Button();
        photoDetailsLabel = new Label();
        photoPictureBox = new PictureBox();
        photoStatusLabel = new Label();
        reviewPhotoPictureBox = new PictureBox();
        rootLayout = new TableLayoutPanel();
        headingLabel = new Label();
        tabs = new TabControl();
        peopleTab = new TabPage();
        peopleLayout = new TableLayoutPanel();
        ticketNumberLabel = new Label();
        ticketNumberTextBox = new TextBox();
        encoderLabel = new Label();
        licenseLabel = new Label();
        licenseTextBox = new TextBox();
        driverSearchButton = new Button();
        driverLabel = new Label();
        driverComboBox = new ComboBox();
        driverDetailsLabel = new Label();
        plateLabel = new Label();
        plateTextBox = new TextBox();
        vehicleSearchButton = new Button();
        vehicleLabel = new Label();
        vehicleComboBox = new ComboBox();
        vehicleDetailsLabel = new Label();
        badgeLabel = new Label();
        badgeTextBox = new TextBox();
        enforcerSearchButton = new Button();
        enforcerNameLabel = new Label();
        enforcerNameTextBox = new TextBox();
        enforcerLabel = new Label();
        enforcerComboBox = new ComboBox();
        enforcerDetailsLabel = new Label();
        registrationLabel = new Label();
        placeTab = new TabPage();
        placeLayout = new TableLayoutPanel();
        dateLabel = new Label();
        datePicker = new DateTimePicker();
        timeLabel = new Label();
        timePicker = new DateTimePicker();
        regionTitleLabel = new Label();
        regionLabel = new Label();
        cityTitleLabel = new Label();
        cityLabel = new Label();
        barangayFilterLabel = new Label();
        barangayFilterTextBox = new TextBox();
        geographyRetryButton = new Button();
        barangayLabel = new Label();
        barangayComboBox = new ComboBox();
        streetLabel = new Label();
        streetTextBox = new TextBox();
        flagsLayout = new TableLayoutPanel();
        plateConfiscatedCheckBox = new CheckBox();
        towedCheckBox = new CheckBox();
        impoundedCheckBox = new CheckBox();
        remarksLabel = new Label();
        remarksTextBox = new TextBox();
        chargesTab = new TabPage();
        chargesLayout = new TableLayoutPanel();
        catalogSearchLayout = new TableLayoutPanel();
        catalogTextBox = new TextBox();
        catalogSearchButton = new Button();
        catalogClearButton = new Button();
        catalogPageLayout = new TableLayoutPanel();
        previousPageButton = new Button();
        pageLabel = new Label();
        nextPageButton = new Button();
        catalogGrid = new DataGridView();
        catalogViolationCodeColumn = new DataGridViewTextBoxColumn();
        catalogViolationNameColumn = new DataGridViewTextBoxColumn();
        catalogFineAmountColumn = new DataGridViewTextBoxColumn();
        catalogDetailsTextBox = new TextBox();
        addChargeButton = new Button();
        chargesGrid = new DataGridView();
        chargeViolationCodeColumn = new DataGridViewTextBoxColumn();
        chargeViolationNameColumn = new DataGridViewTextBoxColumn();
        chargeFineAmountColumn = new DataGridViewTextBoxColumn();
        chargeActionsLayout = new TableLayoutPanel();
        totalLabel = new Label();
        removeChargeButton = new Button();
        catalogNoticeLabel = new Label();
        reviewTab = new TabPage();
        reviewLayout = new TableLayoutPanel();
        reviewTextBox = new TextBox();
        saveLayout = new TableLayoutPanel();
        checkSavedButton = new Button();
        saveButton = new Button();
        statusLabel = new Label();
        footerLayout = new TableLayoutPanel();
        backButton = new Button();
        nextButton = new Button();
        cancelButton = new Button();
        ((System.ComponentModel.ISupportInitialize)catalogBindingSource).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chargesBindingSource).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        photoTab.SuspendLayout();
        photoLayout.SuspendLayout();
        photoActionsLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).BeginInit();
        ((System.ComponentModel.ISupportInitialize)reviewPhotoPictureBox).BeginInit();
        rootLayout.SuspendLayout();
        tabs.SuspendLayout();
        peopleTab.SuspendLayout();
        peopleLayout.SuspendLayout();
        placeTab.SuspendLayout();
        placeLayout.SuspendLayout();
        flagsLayout.SuspendLayout();
        chargesTab.SuspendLayout();
        chargesLayout.SuspendLayout();
        catalogSearchLayout.SuspendLayout();
        catalogPageLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)catalogGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chargesGrid).BeginInit();
        chargeActionsLayout.SuspendLayout();
        reviewTab.SuspendLayout();
        reviewLayout.SuspendLayout();
        saveLayout.SuspendLayout();
        footerLayout.SuspendLayout();
        SuspendLayout();
        // 
        // photoDialog
        // 
        photoDialog.Filter = "JPEG or PNG (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
        photoDialog.RestoreDirectory = true;
        photoDialog.Title = "Select an optional ticket photograph";
        // 
        // catalogBindingSource
        // 
        catalogBindingSource.DataSource = typeof(Models.ViolationRecord);
        // 
        // chargesBindingSource
        // 
        chargesBindingSource.DataSource = typeof(Models.TicketChargeRow);
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // photoTab
        // 
        photoTab.AutoScroll = true;
        photoTab.Controls.Add(photoLayout);
        photoTab.Location = new Point(4, 24);
        photoTab.Name = "photoTab";
        photoTab.Padding = new Padding(6);
        photoTab.Size = new Size(172, 0);
        photoTab.TabIndex = 3;
        photoTab.Text = "4 · Photo (optional)";
        photoTab.UseVisualStyleBackColor = true;
        // 
        // photoLayout
        // 
        photoLayout.ColumnCount = 1;
        photoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        photoLayout.Controls.Add(photoHelpLabel, 0, 0);
        photoLayout.Controls.Add(photoActionsLayout, 0, 1);
        photoLayout.Controls.Add(photoDetailsLabel, 0, 2);
        photoLayout.Controls.Add(photoPictureBox, 0, 3);
        photoLayout.Controls.Add(photoStatusLabel, 0, 4);
        photoLayout.Dock = DockStyle.Fill;
        photoLayout.Location = new Point(6, 6);
        photoLayout.Name = "photoLayout";
        photoLayout.RowCount = 5;
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        photoLayout.Size = new Size(160, 0);
        photoLayout.TabIndex = 0;
        // 
        // photoHelpLabel
        // 
        photoHelpLabel.Dock = DockStyle.Fill;
        photoHelpLabel.Location = new Point(3, 0);
        photoHelpLabel.Name = "photoHelpLabel";
        photoHelpLabel.Size = new Size(154, 46);
        photoHelpLabel.TabIndex = 0;
        photoHelpLabel.Text = "Optional: one JPEG or PNG, up to 5 MiB (5,242,880 bytes), 25 million pixels and 10,000 pixels per dimension.";
        photoHelpLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // photoActionsLayout
        // 
        photoActionsLayout.ColumnCount = 4;
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        photoActionsLayout.Controls.Add(choosePhotoButton, 0, 0);
        photoActionsLayout.Controls.Add(removePhotoButton, 1, 0);
        photoActionsLayout.Controls.Add(checkPhotoButton, 2, 0);
        photoActionsLayout.Dock = DockStyle.Fill;
        photoActionsLayout.Location = new Point(3, 49);
        photoActionsLayout.Name = "photoActionsLayout";
        photoActionsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        photoActionsLayout.Size = new Size(154, 38);
        photoActionsLayout.TabIndex = 1;
        // 
        // choosePhotoButton
        // 
        choosePhotoButton.Dock = DockStyle.Fill;
        choosePhotoButton.Location = new Point(3, 3);
        choosePhotoButton.Name = "choosePhotoButton";
        choosePhotoButton.Size = new Size(174, 32);
        choosePhotoButton.TabIndex = 0;
        choosePhotoButton.Text = "Choose / &replace photo";
        choosePhotoButton.Click += choosePhotoButton_Click;
        // 
        // removePhotoButton
        // 
        removePhotoButton.Dock = DockStyle.Fill;
        removePhotoButton.Location = new Point(183, 3);
        removePhotoButton.Name = "removePhotoButton";
        removePhotoButton.Size = new Size(134, 32);
        removePhotoButton.TabIndex = 1;
        removePhotoButton.Text = "Re&move photo";
        removePhotoButton.Click += removePhotoButton_Click;
        // 
        // checkPhotoButton
        // 
        checkPhotoButton.Dock = DockStyle.Fill;
        checkPhotoButton.Location = new Point(323, 3);
        checkPhotoButton.Name = "checkPhotoButton";
        checkPhotoButton.Size = new Size(174, 32);
        checkPhotoButton.TabIndex = 2;
        checkPhotoButton.Text = "Check &photo";
        checkPhotoButton.Click += checkPhotoButton_Click;
        // 
        // photoDetailsLabel
        // 
        photoDetailsLabel.Dock = DockStyle.Fill;
        photoDetailsLabel.Location = new Point(3, 90);
        photoDetailsLabel.Name = "photoDetailsLabel";
        photoDetailsLabel.Size = new Size(154, 56);
        photoDetailsLabel.TabIndex = 2;
        photoDetailsLabel.Text = "No photograph selected.";
        photoDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // photoPictureBox
        // 
        photoPictureBox.BackColor = Color.WhiteSmoke;
        photoPictureBox.Dock = DockStyle.Fill;
        photoPictureBox.Location = new Point(3, 149);
        photoPictureBox.Name = "photoPictureBox";
        photoPictureBox.Size = new Size(154, 1);
        photoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        photoPictureBox.TabIndex = 3;
        photoPictureBox.TabStop = false;
        // 
        // photoStatusLabel
        // 
        photoStatusLabel.Dock = DockStyle.Fill;
        photoStatusLabel.Location = new Point(3, -63);
        photoStatusLabel.Name = "photoStatusLabel";
        photoStatusLabel.Size = new Size(154, 64);
        photoStatusLabel.TabIndex = 4;
        photoStatusLabel.Text = "A ticket can be saved without a photograph.";
        photoStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // reviewPhotoPictureBox
        // 
        reviewPhotoPictureBox.Dock = DockStyle.Fill;
        reviewPhotoPictureBox.Location = new Point(9, -36);
        reviewPhotoPictureBox.Name = "reviewPhotoPictureBox";
        reviewPhotoPictureBox.Size = new Size(130, 1);
        reviewPhotoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        reviewPhotoPictureBox.TabIndex = 1;
        reviewPhotoPictureBox.TabStop = false;
        reviewPhotoPictureBox.Visible = false;
        // 
        // rootLayout
        // 
        rootLayout.AutoScroll = true;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headingLabel, 0, 0);
        rootLayout.Controls.Add(tabs, 0, 1);
        rootLayout.Controls.Add(statusLabel, 0, 2);
        rootLayout.Controls.Add(footerLayout, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(4);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(6);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        rootLayout.Size = new Size(1120, 820);
        rootLayout.TabIndex = 0;
        // 
        // headingLabel
        // 
        headingLabel.Dock = DockStyle.Fill;
        headingLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        headingLabel.ForeColor = Color.FromArgb(25, 55, 90);
        headingLabel.Location = new Point(10, 10);
        headingLabel.Margin = new Padding(4);
        headingLabel.Name = "headingLabel";
        headingLabel.Size = new Size(1100, 36);
        headingLabel.TabIndex = 0;
        headingLabel.Text = "TICKET ENTRY  ·  Encode a physical Manila-TMO ticket";
        headingLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tabs
        // 
        tabs.Controls.Add(peopleTab);
        tabs.Controls.Add(placeTab);
        tabs.Controls.Add(chargesTab);
        tabs.Controls.Add(photoTab);
        tabs.Controls.Add(reviewTab);
        tabs.Dock = DockStyle.Fill;
        tabs.Location = new Point(10, 54);
        tabs.Margin = new Padding(4);
        tabs.Name = "tabs";
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(1100, 662);
        tabs.TabIndex = 4;
        tabs.SelectedIndexChanged += tabs_SelectedIndexChanged;
        // 
        // peopleTab
        // 
        peopleTab.AutoScroll = true;
        peopleTab.Controls.Add(peopleLayout);
        peopleTab.Location = new Point(4, 24);
        peopleTab.Name = "peopleTab";
        peopleTab.Padding = new Padding(6);
        peopleTab.Size = new Size(1092, 634);
        peopleTab.TabIndex = 0;
        peopleTab.Text = "1 · Ticket & persons";
        peopleTab.UseVisualStyleBackColor = true;
        // 
        // peopleLayout
        // 
        peopleLayout.AutoScroll = true;
        peopleLayout.ColumnCount = 3;
        peopleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        peopleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        peopleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        peopleLayout.Controls.Add(ticketNumberLabel, 0, 0);
        peopleLayout.Controls.Add(ticketNumberTextBox, 1, 0);
        peopleLayout.Controls.Add(encoderLabel, 0, 1);
        peopleLayout.Controls.Add(licenseLabel, 0, 2);
        peopleLayout.Controls.Add(licenseTextBox, 1, 2);
        peopleLayout.Controls.Add(driverSearchButton, 2, 2);
        peopleLayout.Controls.Add(driverLabel, 0, 3);
        peopleLayout.Controls.Add(driverComboBox, 1, 3);
        peopleLayout.Controls.Add(driverDetailsLabel, 0, 4);
        peopleLayout.Controls.Add(plateLabel, 0, 5);
        peopleLayout.Controls.Add(plateTextBox, 1, 5);
        peopleLayout.Controls.Add(vehicleSearchButton, 2, 5);
        peopleLayout.Controls.Add(vehicleLabel, 0, 6);
        peopleLayout.Controls.Add(vehicleComboBox, 1, 6);
        peopleLayout.Controls.Add(vehicleDetailsLabel, 0, 7);
        peopleLayout.Controls.Add(badgeLabel, 0, 8);
        peopleLayout.Controls.Add(badgeTextBox, 1, 8);
        peopleLayout.Controls.Add(enforcerSearchButton, 2, 8);
        peopleLayout.Controls.Add(enforcerNameLabel, 0, 9);
        peopleLayout.Controls.Add(enforcerNameTextBox, 1, 9);
        peopleLayout.Controls.Add(enforcerLabel, 0, 10);
        peopleLayout.Controls.Add(enforcerComboBox, 1, 10);
        peopleLayout.Controls.Add(enforcerDetailsLabel, 0, 11);
        peopleLayout.Controls.Add(registrationLabel, 0, 12);
        peopleLayout.Dock = DockStyle.Fill;
        peopleLayout.Location = new Point(6, 6);
        peopleLayout.Margin = new Padding(4);
        peopleLayout.Name = "peopleLayout";
        peopleLayout.Padding = new Padding(6);
        peopleLayout.RowCount = 13;
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        peopleLayout.Size = new Size(1080, 622);
        peopleLayout.TabIndex = 0;
        // 
        // ticketNumberLabel
        // 
        ticketNumberLabel.Dock = DockStyle.Fill;
        ticketNumberLabel.Location = new Point(10, 10);
        ticketNumberLabel.Margin = new Padding(4);
        ticketNumberLabel.Name = "ticketNumberLabel";
        ticketNumberLabel.Size = new Size(162, 28);
        ticketNumberLabel.TabIndex = 0;
        ticketNumberLabel.Text = "Physical ticket no. *";
        ticketNumberLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // ticketNumberTextBox
        // 
        peopleLayout.SetColumnSpan(ticketNumberTextBox, 2);
        ticketNumberTextBox.Dock = DockStyle.Fill;
        ticketNumberTextBox.Location = new Point(180, 10);
        ticketNumberTextBox.Margin = new Padding(4);
        ticketNumberTextBox.MaxLength = 40;
        ticketNumberTextBox.Name = "ticketNumberTextBox";
        ticketNumberTextBox.Size = new Size(890, 23);
        ticketNumberTextBox.TabIndex = 1;
        ticketNumberTextBox.TextChanged += Changed;
        // 
        // encoderLabel
        // 
        peopleLayout.SetColumnSpan(encoderLabel, 3);
        encoderLabel.Dock = DockStyle.Fill;
        encoderLabel.Location = new Point(10, 46);
        encoderLabel.Margin = new Padding(4);
        encoderLabel.Name = "encoderLabel";
        encoderLabel.Size = new Size(1060, 30);
        encoderLabel.TabIndex = 4;
        encoderLabel.Text = "Encoding personnel";
        encoderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // licenseLabel
        // 
        licenseLabel.Dock = DockStyle.Fill;
        licenseLabel.Location = new Point(10, 84);
        licenseLabel.Margin = new Padding(4);
        licenseLabel.Name = "licenseLabel";
        licenseLabel.Size = new Size(162, 28);
        licenseLabel.TabIndex = 8;
        licenseLabel.Text = "Driver license search";
        licenseLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // licenseTextBox
        // 
        licenseTextBox.Dock = DockStyle.Fill;
        licenseTextBox.Location = new Point(180, 84);
        licenseTextBox.Margin = new Padding(4);
        licenseTextBox.MaxLength = 40;
        licenseTextBox.Name = "licenseTextBox";
        licenseTextBox.Size = new Size(770, 23);
        licenseTextBox.TabIndex = 9;
        licenseTextBox.TextChanged += personQueryChanged;
        licenseTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // driverSearchButton
        // 
        driverSearchButton.AutoSize = true;
        driverSearchButton.Dock = DockStyle.Fill;
        driverSearchButton.Location = new Point(958, 84);
        driverSearchButton.Margin = new Padding(4);
        driverSearchButton.MinimumSize = new Size(85, 30);
        driverSearchButton.Name = "driverSearchButton";
        driverSearchButton.Size = new Size(112, 30);
        driverSearchButton.TabIndex = 10;
        driverSearchButton.Text = "&Find driver";
        driverSearchButton.UseVisualStyleBackColor = true;
        driverSearchButton.Click += driverSearchButton_Click;
        // 
        // driverLabel
        // 
        driverLabel.Dock = DockStyle.Fill;
        driverLabel.Location = new Point(10, 120);
        driverLabel.Margin = new Padding(4);
        driverLabel.Name = "driverLabel";
        driverLabel.Size = new Size(162, 26);
        driverLabel.TabIndex = 12;
        driverLabel.Text = "Violating driver *";
        driverLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // driverComboBox
        // 
        peopleLayout.SetColumnSpan(driverComboBox, 2);
        driverComboBox.Dock = DockStyle.Fill;
        driverComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        driverComboBox.DropDownWidth = 650;
        driverComboBox.IntegralHeight = false;
        driverComboBox.Location = new Point(180, 120);
        driverComboBox.Margin = new Padding(4);
        driverComboBox.MaxDropDownItems = 12;
        driverComboBox.Name = "driverComboBox";
        driverComboBox.Size = new Size(890, 23);
        driverComboBox.TabIndex = 13;
        driverComboBox.SelectedIndexChanged += personSelected;
        // 
        // driverDetailsLabel
        // 
        peopleLayout.SetColumnSpan(driverDetailsLabel, 3);
        driverDetailsLabel.Dock = DockStyle.Fill;
        driverDetailsLabel.Location = new Point(10, 154);
        driverDetailsLabel.Margin = new Padding(4);
        driverDetailsLabel.Name = "driverDetailsLabel";
        driverDetailsLabel.Size = new Size(1060, 34);
        driverDetailsLabel.TabIndex = 16;
        driverDetailsLabel.Text = "No driver selected.";
        driverDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // plateLabel
        // 
        plateLabel.Dock = DockStyle.Fill;
        plateLabel.Location = new Point(10, 196);
        plateLabel.Margin = new Padding(4);
        plateLabel.Name = "plateLabel";
        plateLabel.Size = new Size(162, 28);
        plateLabel.TabIndex = 20;
        plateLabel.Text = "Vehicle plate search";
        plateLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // plateTextBox
        // 
        plateTextBox.Dock = DockStyle.Fill;
        plateTextBox.Location = new Point(180, 196);
        plateTextBox.Margin = new Padding(4);
        plateTextBox.MaxLength = 40;
        plateTextBox.Name = "plateTextBox";
        plateTextBox.Size = new Size(770, 23);
        plateTextBox.TabIndex = 21;
        plateTextBox.TextChanged += personQueryChanged;
        plateTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // vehicleSearchButton
        // 
        vehicleSearchButton.AutoSize = true;
        vehicleSearchButton.Dock = DockStyle.Fill;
        vehicleSearchButton.Location = new Point(958, 196);
        vehicleSearchButton.Margin = new Padding(4);
        vehicleSearchButton.MinimumSize = new Size(85, 30);
        vehicleSearchButton.Name = "vehicleSearchButton";
        vehicleSearchButton.Size = new Size(112, 30);
        vehicleSearchButton.TabIndex = 22;
        vehicleSearchButton.Text = "Find &vehicle";
        vehicleSearchButton.UseVisualStyleBackColor = true;
        vehicleSearchButton.Click += vehicleSearchButton_Click;
        // 
        // vehicleLabel
        // 
        vehicleLabel.Dock = DockStyle.Fill;
        vehicleLabel.Location = new Point(10, 232);
        vehicleLabel.Margin = new Padding(4);
        vehicleLabel.Name = "vehicleLabel";
        vehicleLabel.Size = new Size(162, 26);
        vehicleLabel.TabIndex = 24;
        vehicleLabel.Text = "Vehicle *";
        vehicleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // vehicleComboBox
        // 
        peopleLayout.SetColumnSpan(vehicleComboBox, 2);
        vehicleComboBox.Dock = DockStyle.Fill;
        vehicleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        vehicleComboBox.DropDownWidth = 650;
        vehicleComboBox.IntegralHeight = false;
        vehicleComboBox.Location = new Point(180, 232);
        vehicleComboBox.Margin = new Padding(4);
        vehicleComboBox.MaxDropDownItems = 12;
        vehicleComboBox.Name = "vehicleComboBox";
        vehicleComboBox.Size = new Size(890, 23);
        vehicleComboBox.TabIndex = 25;
        vehicleComboBox.SelectedIndexChanged += personSelected;
        // 
        // vehicleDetailsLabel
        // 
        peopleLayout.SetColumnSpan(vehicleDetailsLabel, 3);
        vehicleDetailsLabel.Dock = DockStyle.Fill;
        vehicleDetailsLabel.Location = new Point(10, 266);
        vehicleDetailsLabel.Margin = new Padding(4);
        vehicleDetailsLabel.Name = "vehicleDetailsLabel";
        vehicleDetailsLabel.Size = new Size(1060, 54);
        vehicleDetailsLabel.TabIndex = 28;
        vehicleDetailsLabel.Text = "No vehicle selected. Driver and registered owner may be different people.";
        vehicleDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // badgeLabel
        // 
        badgeLabel.Dock = DockStyle.Fill;
        badgeLabel.Location = new Point(10, 328);
        badgeLabel.Margin = new Padding(4);
        badgeLabel.Name = "badgeLabel";
        badgeLabel.Size = new Size(162, 28);
        badgeLabel.TabIndex = 32;
        badgeLabel.Text = "Enforcer badge search";
        badgeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // badgeTextBox
        // 
        badgeTextBox.Dock = DockStyle.Fill;
        badgeTextBox.Location = new Point(180, 328);
        badgeTextBox.Margin = new Padding(4);
        badgeTextBox.MaxLength = 40;
        badgeTextBox.Name = "badgeTextBox";
        badgeTextBox.Size = new Size(770, 23);
        badgeTextBox.TabIndex = 33;
        badgeTextBox.TextChanged += personQueryChanged;
        badgeTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // enforcerSearchButton
        // 
        enforcerSearchButton.AutoSize = true;
        enforcerSearchButton.Dock = DockStyle.Fill;
        enforcerSearchButton.Location = new Point(958, 328);
        enforcerSearchButton.Margin = new Padding(4);
        enforcerSearchButton.MinimumSize = new Size(85, 30);
        enforcerSearchButton.Name = "enforcerSearchButton";
        enforcerSearchButton.Size = new Size(112, 30);
        enforcerSearchButton.TabIndex = 34;
        enforcerSearchButton.Text = "Find &enforcer";
        enforcerSearchButton.UseVisualStyleBackColor = true;
        enforcerSearchButton.Click += enforcerSearchButton_Click;
        // 
        // enforcerNameLabel
        // 
        enforcerNameLabel.Dock = DockStyle.Fill;
        enforcerNameLabel.Location = new Point(10, 364);
        enforcerNameLabel.Margin = new Padding(4);
        enforcerNameLabel.Name = "enforcerNameLabel";
        enforcerNameLabel.Size = new Size(162, 28);
        enforcerNameLabel.TabIndex = 36;
        enforcerNameLabel.Text = "Or enforcer name";
        enforcerNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // enforcerNameTextBox
        // 
        peopleLayout.SetColumnSpan(enforcerNameTextBox, 2);
        enforcerNameTextBox.Dock = DockStyle.Fill;
        enforcerNameTextBox.Location = new Point(180, 364);
        enforcerNameTextBox.Margin = new Padding(4);
        enforcerNameTextBox.MaxLength = 150;
        enforcerNameTextBox.Name = "enforcerNameTextBox";
        enforcerNameTextBox.Size = new Size(890, 23);
        enforcerNameTextBox.TabIndex = 37;
        enforcerNameTextBox.TextChanged += personQueryChanged;
        enforcerNameTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // enforcerLabel
        // 
        enforcerLabel.Dock = DockStyle.Fill;
        enforcerLabel.Location = new Point(10, 400);
        enforcerLabel.Margin = new Padding(4);
        enforcerLabel.Name = "enforcerLabel";
        enforcerLabel.Size = new Size(162, 26);
        enforcerLabel.TabIndex = 40;
        enforcerLabel.Text = "Issuing enforcer *";
        enforcerLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // enforcerComboBox
        // 
        peopleLayout.SetColumnSpan(enforcerComboBox, 2);
        enforcerComboBox.Dock = DockStyle.Fill;
        enforcerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        enforcerComboBox.DropDownWidth = 650;
        enforcerComboBox.IntegralHeight = false;
        enforcerComboBox.Location = new Point(180, 400);
        enforcerComboBox.Margin = new Padding(4);
        enforcerComboBox.MaxDropDownItems = 12;
        enforcerComboBox.Name = "enforcerComboBox";
        enforcerComboBox.Size = new Size(890, 23);
        enforcerComboBox.TabIndex = 41;
        enforcerComboBox.SelectedIndexChanged += personSelected;
        // 
        // enforcerDetailsLabel
        // 
        peopleLayout.SetColumnSpan(enforcerDetailsLabel, 3);
        enforcerDetailsLabel.Dock = DockStyle.Fill;
        enforcerDetailsLabel.Location = new Point(10, 434);
        enforcerDetailsLabel.Margin = new Padding(4);
        enforcerDetailsLabel.Name = "enforcerDetailsLabel";
        enforcerDetailsLabel.Size = new Size(1060, 34);
        enforcerDetailsLabel.TabIndex = 44;
        enforcerDetailsLabel.Text = "No enforcer selected.";
        enforcerDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // registrationLabel
        // 
        peopleLayout.SetColumnSpan(registrationLabel, 3);
        registrationLabel.Dock = DockStyle.Fill;
        registrationLabel.Location = new Point(10, 476);
        registrationLabel.Margin = new Padding(4);
        registrationLabel.Name = "registrationLabel";
        registrationLabel.Size = new Size(1060, 136);
        registrationLabel.TabIndex = 48;
        registrationLabel.Text = "Missing a record? Register/correct it in the existing Drivers, Vehicles or Traffic Enforcers module, then search again.";
        registrationLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // placeTab
        // 
        placeTab.AutoScroll = true;
        placeTab.Controls.Add(placeLayout);
        placeTab.Location = new Point(4, 24);
        placeTab.Name = "placeTab";
        placeTab.Padding = new Padding(6);
        placeTab.Size = new Size(172, 0);
        placeTab.TabIndex = 1;
        placeTab.Text = "2 · Place & time";
        placeTab.UseVisualStyleBackColor = true;
        // 
        // placeLayout
        // 
        placeLayout.AutoScroll = true;
        placeLayout.ColumnCount = 3;
        placeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 185F));
        placeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        placeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        placeLayout.Controls.Add(dateLabel, 0, 0);
        placeLayout.Controls.Add(datePicker, 1, 0);
        placeLayout.Controls.Add(timeLabel, 0, 1);
        placeLayout.Controls.Add(timePicker, 1, 1);
        placeLayout.Controls.Add(regionTitleLabel, 0, 2);
        placeLayout.Controls.Add(regionLabel, 1, 2);
        placeLayout.Controls.Add(cityTitleLabel, 0, 3);
        placeLayout.Controls.Add(cityLabel, 1, 3);
        placeLayout.Controls.Add(barangayFilterLabel, 0, 4);
        placeLayout.Controls.Add(barangayFilterTextBox, 1, 4);
        placeLayout.Controls.Add(geographyRetryButton, 2, 4);
        placeLayout.Controls.Add(barangayLabel, 0, 5);
        placeLayout.Controls.Add(barangayComboBox, 1, 5);
        placeLayout.Controls.Add(streetLabel, 0, 6);
        placeLayout.Controls.Add(streetTextBox, 1, 6);
        placeLayout.Controls.Add(flagsLayout, 0, 7);
        placeLayout.Controls.Add(remarksLabel, 0, 8);
        placeLayout.Controls.Add(remarksTextBox, 1, 8);
        placeLayout.Dock = DockStyle.Fill;
        placeLayout.Location = new Point(6, 6);
        placeLayout.Margin = new Padding(4);
        placeLayout.Name = "placeLayout";
        placeLayout.Padding = new Padding(6);
        placeLayout.RowCount = 9;
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
        placeLayout.Size = new Size(160, 0);
        placeLayout.TabIndex = 0;
        // 
        // dateLabel
        // 
        dateLabel.Dock = DockStyle.Fill;
        dateLabel.Location = new Point(10, 10);
        dateLabel.Margin = new Padding(4);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(177, 30);
        dateLabel.TabIndex = 0;
        dateLabel.Text = "Incident date *";
        dateLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // datePicker
        // 
        placeLayout.SetColumnSpan(datePicker, 2);
        datePicker.CustomFormat = "dd MMM yyyy";
        datePicker.Dock = DockStyle.Fill;
        datePicker.Format = DateTimePickerFormat.Custom;
        datePicker.Location = new Point(195, 10);
        datePicker.Margin = new Padding(4);
        datePicker.Name = "datePicker";
        datePicker.Size = new Size(1, 23);
        datePicker.TabIndex = 1;
        datePicker.ValueChanged += Changed;
        // 
        // timeLabel
        // 
        timeLabel.Dock = DockStyle.Fill;
        timeLabel.Location = new Point(10, 48);
        timeLabel.Margin = new Padding(4);
        timeLabel.Name = "timeLabel";
        timeLabel.Size = new Size(177, 30);
        timeLabel.TabIndex = 4;
        timeLabel.Text = "Incident time (Manila) *";
        timeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // timePicker
        // 
        placeLayout.SetColumnSpan(timePicker, 2);
        timePicker.CustomFormat = "HH:mm:ss";
        timePicker.Dock = DockStyle.Fill;
        timePicker.Format = DateTimePickerFormat.Custom;
        timePicker.Location = new Point(195, 48);
        timePicker.Margin = new Padding(4);
        timePicker.Name = "timePicker";
        timePicker.ShowUpDown = true;
        timePicker.Size = new Size(1, 23);
        timePicker.TabIndex = 5;
        timePicker.ValueChanged += Changed;
        // 
        // regionTitleLabel
        // 
        regionTitleLabel.Dock = DockStyle.Fill;
        regionTitleLabel.Location = new Point(10, 86);
        regionTitleLabel.Margin = new Padding(4);
        regionTitleLabel.Name = "regionTitleLabel";
        regionTitleLabel.Size = new Size(177, 30);
        regionTitleLabel.TabIndex = 8;
        regionTitleLabel.Text = "Region";
        regionTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // regionLabel
        // 
        placeLayout.SetColumnSpan(regionLabel, 2);
        regionLabel.Dock = DockStyle.Fill;
        regionLabel.Location = new Point(195, 86);
        regionLabel.Margin = new Padding(4);
        regionLabel.Name = "regionLabel";
        regionLabel.Size = new Size(1, 30);
        regionLabel.TabIndex = 9;
        regionLabel.Text = "National Capital Region (NCR)";
        regionLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cityTitleLabel
        // 
        cityTitleLabel.Dock = DockStyle.Fill;
        cityTitleLabel.Location = new Point(10, 124);
        cityTitleLabel.Margin = new Padding(4);
        cityTitleLabel.Name = "cityTitleLabel";
        cityTitleLabel.Size = new Size(177, 30);
        cityTitleLabel.TabIndex = 12;
        cityTitleLabel.Text = "City";
        cityTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cityLabel
        // 
        placeLayout.SetColumnSpan(cityLabel, 2);
        cityLabel.Dock = DockStyle.Fill;
        cityLabel.Location = new Point(195, 124);
        cityLabel.Margin = new Padding(4);
        cityLabel.Name = "cityLabel";
        cityLabel.Size = new Size(1, 30);
        cityLabel.TabIndex = 13;
        cityLabel.Text = "City of Manila";
        cityLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // barangayFilterLabel
        // 
        barangayFilterLabel.Dock = DockStyle.Fill;
        barangayFilterLabel.Location = new Point(10, 162);
        barangayFilterLabel.Margin = new Padding(4);
        barangayFilterLabel.Name = "barangayFilterLabel";
        barangayFilterLabel.Size = new Size(177, 30);
        barangayFilterLabel.TabIndex = 16;
        barangayFilterLabel.Text = "Find Manila barangay";
        barangayFilterLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // barangayFilterTextBox
        // 
        barangayFilterTextBox.Dock = DockStyle.Fill;
        barangayFilterTextBox.Location = new Point(195, 162);
        barangayFilterTextBox.Margin = new Padding(4);
        barangayFilterTextBox.MaxLength = 100;
        barangayFilterTextBox.Name = "barangayFilterTextBox";
        barangayFilterTextBox.Size = new Size(1, 23);
        barangayFilterTextBox.TabIndex = 17;
        barangayFilterTextBox.TextChanged += barangayFilterTextBox_TextChanged;
        // 
        // geographyRetryButton
        // 
        geographyRetryButton.AutoSize = true;
        geographyRetryButton.Dock = DockStyle.Fill;
        geographyRetryButton.Location = new Point(28, 162);
        geographyRetryButton.Margin = new Padding(4);
        geographyRetryButton.MinimumSize = new Size(85, 30);
        geographyRetryButton.Name = "geographyRetryButton";
        geographyRetryButton.Size = new Size(122, 30);
        geographyRetryButton.TabIndex = 18;
        geographyRetryButton.Text = "&Reload choices";
        geographyRetryButton.UseVisualStyleBackColor = true;
        geographyRetryButton.Click += geographyRetryButton_Click;
        // 
        // barangayLabel
        // 
        barangayLabel.Dock = DockStyle.Fill;
        barangayLabel.Location = new Point(10, 200);
        barangayLabel.Margin = new Padding(4);
        barangayLabel.Name = "barangayLabel";
        barangayLabel.Size = new Size(177, 30);
        barangayLabel.TabIndex = 20;
        barangayLabel.Text = "Barangay *";
        barangayLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // barangayComboBox
        // 
        placeLayout.SetColumnSpan(barangayComboBox, 2);
        barangayComboBox.Dock = DockStyle.Fill;
        barangayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        barangayComboBox.DropDownWidth = 650;
        barangayComboBox.IntegralHeight = false;
        barangayComboBox.Location = new Point(195, 200);
        barangayComboBox.Margin = new Padding(4);
        barangayComboBox.MaxDropDownItems = 12;
        barangayComboBox.Name = "barangayComboBox";
        barangayComboBox.Size = new Size(1, 23);
        barangayComboBox.TabIndex = 21;
        barangayComboBox.SelectedIndexChanged += Changed;
        // 
        // streetLabel
        // 
        streetLabel.Dock = DockStyle.Fill;
        streetLabel.Location = new Point(10, 238);
        streetLabel.Margin = new Padding(4);
        streetLabel.Name = "streetLabel";
        streetLabel.Size = new Size(177, 30);
        streetLabel.TabIndex = 24;
        streetLabel.Text = "Street / road / landmark *";
        streetLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // streetTextBox
        // 
        placeLayout.SetColumnSpan(streetTextBox, 2);
        streetTextBox.Dock = DockStyle.Fill;
        streetTextBox.Location = new Point(195, 238);
        streetTextBox.Margin = new Padding(4);
        streetTextBox.MaxLength = 200;
        streetTextBox.Name = "streetTextBox";
        streetTextBox.Size = new Size(1, 23);
        streetTextBox.TabIndex = 25;
        streetTextBox.TextChanged += Changed;
        // 
        // flagsLayout
        // 
        flagsLayout.AutoScroll = true;
        flagsLayout.ColumnCount = 3;
        placeLayout.SetColumnSpan(flagsLayout, 3);
        flagsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        flagsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        flagsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        flagsLayout.Controls.Add(plateConfiscatedCheckBox, 0, 0);
        flagsLayout.Controls.Add(towedCheckBox, 1, 0);
        flagsLayout.Controls.Add(impoundedCheckBox, 2, 0);
        flagsLayout.Dock = DockStyle.Fill;
        flagsLayout.Location = new Point(6, 272);
        flagsLayout.Margin = new Padding(0);
        flagsLayout.Name = "flagsLayout";
        flagsLayout.RowCount = 1;
        flagsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        flagsLayout.Size = new Size(148, 42);
        flagsLayout.TabIndex = 28;
        // 
        // plateConfiscatedCheckBox
        // 
        plateConfiscatedCheckBox.AutoSize = true;
        plateConfiscatedCheckBox.Dock = DockStyle.Fill;
        plateConfiscatedCheckBox.Location = new Point(4, 4);
        plateConfiscatedCheckBox.Margin = new Padding(4);
        plateConfiscatedCheckBox.Name = "plateConfiscatedCheckBox";
        plateConfiscatedCheckBox.Size = new Size(51, 34);
        plateConfiscatedCheckBox.TabIndex = 0;
        plateConfiscatedCheckBox.Text = "Plate &confiscated";
        plateConfiscatedCheckBox.CheckedChanged += Changed;
        // 
        // towedCheckBox
        // 
        towedCheckBox.AutoSize = true;
        towedCheckBox.Dock = DockStyle.Fill;
        towedCheckBox.Location = new Point(63, 4);
        towedCheckBox.Margin = new Padding(4);
        towedCheckBox.Name = "towedCheckBox";
        towedCheckBox.Size = new Size(36, 34);
        towedCheckBox.TabIndex = 1;
        towedCheckBox.Text = "&Towed";
        towedCheckBox.CheckedChanged += Changed;
        // 
        // impoundedCheckBox
        // 
        impoundedCheckBox.AutoSize = true;
        impoundedCheckBox.Dock = DockStyle.Fill;
        impoundedCheckBox.Location = new Point(107, 4);
        impoundedCheckBox.Margin = new Padding(4);
        impoundedCheckBox.Name = "impoundedCheckBox";
        impoundedCheckBox.Size = new Size(37, 34);
        impoundedCheckBox.TabIndex = 2;
        impoundedCheckBox.Text = "&Impounded";
        impoundedCheckBox.CheckedChanged += Changed;
        // 
        // remarksLabel
        // 
        remarksLabel.Dock = DockStyle.Fill;
        remarksLabel.Location = new Point(10, 318);
        remarksLabel.Margin = new Padding(4);
        remarksLabel.Name = "remarksLabel";
        remarksLabel.Size = new Size(177, 122);
        remarksLabel.TabIndex = 32;
        remarksLabel.Text = "Remarks (optional)";
        remarksLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // remarksTextBox
        // 
        placeLayout.SetColumnSpan(remarksTextBox, 2);
        remarksTextBox.Dock = DockStyle.Fill;
        remarksTextBox.Location = new Point(195, 318);
        remarksTextBox.Margin = new Padding(4);
        remarksTextBox.MaxLength = 500;
        remarksTextBox.Multiline = true;
        remarksTextBox.Name = "remarksTextBox";
        remarksTextBox.ScrollBars = ScrollBars.Vertical;
        remarksTextBox.Size = new Size(1, 122);
        remarksTextBox.TabIndex = 33;
        remarksTextBox.TextChanged += Changed;
        // 
        // chargesTab
        // 
        chargesTab.AutoScroll = true;
        chargesTab.Controls.Add(chargesLayout);
        chargesTab.Location = new Point(4, 24);
        chargesTab.Name = "chargesTab";
        chargesTab.Padding = new Padding(6);
        chargesTab.Size = new Size(172, 0);
        chargesTab.TabIndex = 2;
        chargesTab.Text = "3 · Charges";
        chargesTab.UseVisualStyleBackColor = true;
        // 
        // chargesLayout
        // 
        chargesLayout.AutoScroll = true;
        chargesLayout.ColumnCount = 1;
        chargesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chargesLayout.Controls.Add(catalogSearchLayout, 0, 0);
        chargesLayout.Controls.Add(catalogPageLayout, 0, 1);
        chargesLayout.Controls.Add(catalogGrid, 0, 2);
        chargesLayout.Controls.Add(catalogDetailsTextBox, 0, 3);
        chargesLayout.Controls.Add(addChargeButton, 0, 4);
        chargesLayout.Controls.Add(chargesGrid, 0, 5);
        chargesLayout.Controls.Add(chargeActionsLayout, 0, 6);
        chargesLayout.Controls.Add(catalogNoticeLabel, 0, 7);
        chargesLayout.Dock = DockStyle.Fill;
        chargesLayout.Location = new Point(6, 6);
        chargesLayout.Margin = new Padding(4);
        chargesLayout.Name = "chargesLayout";
        chargesLayout.Padding = new Padding(6);
        chargesLayout.RowCount = 8;
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        chargesLayout.Size = new Size(160, 0);
        chargesLayout.TabIndex = 0;
        // 
        // catalogSearchLayout
        // 
        catalogSearchLayout.AutoScroll = true;
        catalogSearchLayout.ColumnCount = 3;
        catalogSearchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogSearchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        catalogSearchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        catalogSearchLayout.Controls.Add(catalogTextBox, 0, 0);
        catalogSearchLayout.Controls.Add(catalogSearchButton, 1, 0);
        catalogSearchLayout.Controls.Add(catalogClearButton, 2, 0);
        catalogSearchLayout.Dock = DockStyle.Fill;
        catalogSearchLayout.Location = new Point(6, 6);
        catalogSearchLayout.Margin = new Padding(0);
        catalogSearchLayout.Name = "catalogSearchLayout";
        catalogSearchLayout.RowCount = 1;
        catalogSearchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogSearchLayout.Size = new Size(148, 40);
        catalogSearchLayout.TabIndex = 0;
        // 
        // catalogTextBox
        // 
        catalogTextBox.Dock = DockStyle.Fill;
        catalogTextBox.Location = new Point(4, 4);
        catalogTextBox.Margin = new Padding(4);
        catalogTextBox.MaxLength = 150;
        catalogTextBox.Name = "catalogTextBox";
        catalogTextBox.PlaceholderText = "Search active violations by code or name";
        catalogTextBox.Size = new Size(1, 23);
        catalogTextBox.TabIndex = 0;
        catalogTextBox.TextChanged += catalogTextBox_TextChanged;
        catalogTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // catalogSearchButton
        // 
        catalogSearchButton.AutoSize = true;
        catalogSearchButton.Dock = DockStyle.Fill;
        catalogSearchButton.Location = new Point(-58, 4);
        catalogSearchButton.Margin = new Padding(4);
        catalogSearchButton.MinimumSize = new Size(85, 30);
        catalogSearchButton.Name = "catalogSearchButton";
        catalogSearchButton.Size = new Size(102, 32);
        catalogSearchButton.TabIndex = 1;
        catalogSearchButton.Text = "&Search";
        catalogSearchButton.UseVisualStyleBackColor = true;
        catalogSearchButton.Click += catalogSearchButton_Click;
        // 
        // catalogClearButton
        // 
        catalogClearButton.AutoSize = true;
        catalogClearButton.Dock = DockStyle.Fill;
        catalogClearButton.Location = new Point(52, 4);
        catalogClearButton.Margin = new Padding(4);
        catalogClearButton.MinimumSize = new Size(85, 30);
        catalogClearButton.Name = "catalogClearButton";
        catalogClearButton.Size = new Size(92, 32);
        catalogClearButton.TabIndex = 2;
        catalogClearButton.Text = "Show &all";
        catalogClearButton.UseVisualStyleBackColor = true;
        catalogClearButton.Click += catalogClearButton_Click;
        // 
        // catalogPageLayout
        // 
        catalogPageLayout.AutoScroll = true;
        catalogPageLayout.ColumnCount = 3;
        catalogPageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        catalogPageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogPageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        catalogPageLayout.Controls.Add(previousPageButton, 0, 0);
        catalogPageLayout.Controls.Add(pageLabel, 1, 0);
        catalogPageLayout.Controls.Add(nextPageButton, 2, 0);
        catalogPageLayout.Dock = DockStyle.Fill;
        catalogPageLayout.Location = new Point(6, 46);
        catalogPageLayout.Margin = new Padding(0);
        catalogPageLayout.Name = "catalogPageLayout";
        catalogPageLayout.RowCount = 1;
        catalogPageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogPageLayout.Size = new Size(148, 36);
        catalogPageLayout.TabIndex = 4;
        // 
        // previousPageButton
        // 
        previousPageButton.AutoSize = true;
        previousPageButton.Dock = DockStyle.Fill;
        previousPageButton.Location = new Point(3, 3);
        previousPageButton.MinimumSize = new Size(85, 30);
        previousPageButton.Name = "previousPageButton";
        previousPageButton.Size = new Size(104, 30);
        previousPageButton.TabIndex = 0;
        previousPageButton.Text = "Previous page";
        previousPageButton.UseVisualStyleBackColor = true;
        previousPageButton.Click += previousPageButton_Click;
        // 
        // pageLabel
        // 
        pageLabel.Dock = DockStyle.Fill;
        pageLabel.Location = new Point(114, 4);
        pageLabel.Margin = new Padding(4);
        pageLabel.Name = "pageLabel";
        pageLabel.Size = new Size(1, 28);
        pageLabel.TabIndex = 1;
        pageLabel.Text = "Page 1 of 1";
        pageLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nextPageButton
        // 
        nextPageButton.AutoSize = true;
        nextPageButton.Dock = DockStyle.Fill;
        nextPageButton.Location = new Point(41, 3);
        nextPageButton.MinimumSize = new Size(85, 30);
        nextPageButton.Name = "nextPageButton";
        nextPageButton.Size = new Size(104, 30);
        nextPageButton.TabIndex = 2;
        nextPageButton.Text = "Next page";
        nextPageButton.UseVisualStyleBackColor = true;
        nextPageButton.Click += nextPageButton_Click;
        // 
        // catalogGrid
        // 
        catalogGrid.AllowUserToAddRows = false;
        catalogGrid.AllowUserToDeleteRows = false;
        catalogGrid.AllowUserToResizeRows = false;
        catalogGrid.AutoGenerateColumns = false;
        catalogGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        catalogGrid.BackgroundColor = Color.White;
        catalogGrid.Columns.AddRange(new DataGridViewColumn[] { catalogViolationCodeColumn, catalogViolationNameColumn, catalogFineAmountColumn });
        catalogGrid.DataSource = catalogBindingSource;
        catalogGrid.Dock = DockStyle.Fill;
        catalogGrid.Location = new Point(10, 86);
        catalogGrid.Margin = new Padding(4);
        catalogGrid.MultiSelect = false;
        catalogGrid.Name = "catalogGrid";
        catalogGrid.ReadOnly = true;
        catalogGrid.RowHeadersVisible = false;
        catalogGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        catalogGrid.Size = new Size(140, 1);
        catalogGrid.TabIndex = 8;
        catalogGrid.CurrentCellChanged += catalogGrid_SelectionChanged;
        catalogGrid.SelectionChanged += catalogGrid_SelectionChanged;
        // 
        // catalogViolationCodeColumn
        // 
        catalogViolationCodeColumn.DataPropertyName = "ViolationCode";
        catalogViolationCodeColumn.FillWeight = 22F;
        catalogViolationCodeColumn.HeaderText = "Code";
        catalogViolationCodeColumn.Name = "catalogViolationCodeColumn";
        catalogViolationCodeColumn.ReadOnly = true;
        catalogViolationCodeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // catalogViolationNameColumn
        // 
        catalogViolationNameColumn.DataPropertyName = "ViolationName";
        catalogViolationNameColumn.FillWeight = 60F;
        catalogViolationNameColumn.HeaderText = "Full violation / offense tier";
        catalogViolationNameColumn.Name = "catalogViolationNameColumn";
        catalogViolationNameColumn.ReadOnly = true;
        catalogViolationNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // catalogFineAmountColumn
        // 
        catalogFineAmountColumn.DataPropertyName = "FineAmount";
        dataGridViewCellStyle1.Format = "N2";
        catalogFineAmountColumn.DefaultCellStyle = dataGridViewCellStyle1;
        catalogFineAmountColumn.FillWeight = 18F;
        catalogFineAmountColumn.HeaderText = "Fine (PHP)";
        catalogFineAmountColumn.Name = "catalogFineAmountColumn";
        catalogFineAmountColumn.ReadOnly = true;
        catalogFineAmountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // catalogDetailsTextBox
        // 
        catalogDetailsTextBox.Dock = DockStyle.Fill;
        catalogDetailsTextBox.Location = new Point(10, -35);
        catalogDetailsTextBox.Margin = new Padding(4);
        catalogDetailsTextBox.Multiline = true;
        catalogDetailsTextBox.Name = "catalogDetailsTextBox";
        catalogDetailsTextBox.ReadOnly = true;
        catalogDetailsTextBox.ScrollBars = ScrollBars.Vertical;
        catalogDetailsTextBox.Size = new Size(140, 76);
        catalogDetailsTextBox.TabIndex = 12;
        // 
        // addChargeButton
        // 
        addChargeButton.AutoSize = true;
        addChargeButton.Dock = DockStyle.Fill;
        addChargeButton.Location = new Point(10, 49);
        addChargeButton.Margin = new Padding(4);
        addChargeButton.MinimumSize = new Size(85, 30);
        addChargeButton.Name = "addChargeButton";
        addChargeButton.Size = new Size(140, 30);
        addChargeButton.TabIndex = 16;
        addChargeButton.Text = "&Add selected violation";
        addChargeButton.UseVisualStyleBackColor = true;
        addChargeButton.Click += addChargeButton_Click;
        // 
        // chargesGrid
        // 
        chargesGrid.AllowUserToAddRows = false;
        chargesGrid.AllowUserToDeleteRows = false;
        chargesGrid.AllowUserToResizeRows = false;
        chargesGrid.AutoGenerateColumns = false;
        chargesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        chargesGrid.BackgroundColor = Color.White;
        chargesGrid.Columns.AddRange(new DataGridViewColumn[] { chargeViolationCodeColumn, chargeViolationNameColumn, chargeFineAmountColumn });
        chargesGrid.DataSource = chargesBindingSource;
        chargesGrid.Dock = DockStyle.Fill;
        chargesGrid.Location = new Point(10, 87);
        chargesGrid.Margin = new Padding(4);
        chargesGrid.MultiSelect = false;
        chargesGrid.Name = "chargesGrid";
        chargesGrid.ReadOnly = true;
        chargesGrid.RowHeadersVisible = false;
        chargesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        chargesGrid.Size = new Size(140, 1);
        chargesGrid.TabIndex = 20;
        // 
        // chargeViolationCodeColumn
        // 
        chargeViolationCodeColumn.DataPropertyName = "ViolationCode";
        chargeViolationCodeColumn.FillWeight = 22F;
        chargeViolationCodeColumn.HeaderText = "Code";
        chargeViolationCodeColumn.Name = "chargeViolationCodeColumn";
        chargeViolationCodeColumn.ReadOnly = true;
        chargeViolationCodeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // chargeViolationNameColumn
        // 
        chargeViolationNameColumn.DataPropertyName = "ViolationName";
        chargeViolationNameColumn.FillWeight = 60F;
        chargeViolationNameColumn.HeaderText = "Full violation / offense tier";
        chargeViolationNameColumn.Name = "chargeViolationNameColumn";
        chargeViolationNameColumn.ReadOnly = true;
        chargeViolationNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // chargeFineAmountColumn
        // 
        chargeFineAmountColumn.DataPropertyName = "FineAmount";
        dataGridViewCellStyle2.Format = "N2";
        chargeFineAmountColumn.DefaultCellStyle = dataGridViewCellStyle2;
        chargeFineAmountColumn.FillWeight = 18F;
        chargeFineAmountColumn.HeaderText = "Fine (PHP)";
        chargeFineAmountColumn.Name = "chargeFineAmountColumn";
        chargeFineAmountColumn.ReadOnly = true;
        chargeFineAmountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // chargeActionsLayout
        // 
        chargeActionsLayout.AutoScroll = true;
        chargeActionsLayout.ColumnCount = 2;
        chargeActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chargeActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
        chargeActionsLayout.Controls.Add(totalLabel, 0, 0);
        chargeActionsLayout.Controls.Add(removeChargeButton, 1, 0);
        chargeActionsLayout.Dock = DockStyle.Fill;
        chargeActionsLayout.Location = new Point(6, -64);
        chargeActionsLayout.Margin = new Padding(0);
        chargeActionsLayout.Name = "chargeActionsLayout";
        chargeActionsLayout.RowCount = 1;
        chargeActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chargeActionsLayout.Size = new Size(148, 38);
        chargeActionsLayout.TabIndex = 24;
        // 
        // totalLabel
        // 
        totalLabel.Dock = DockStyle.Fill;
        totalLabel.Location = new Point(4, 4);
        totalLabel.Margin = new Padding(4);
        totalLabel.Name = "totalLabel";
        totalLabel.Size = new Size(1, 30);
        totalLabel.TabIndex = 0;
        totalLabel.Text = "Total fine: PHP 0.00 (0 charges)";
        totalLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // removeChargeButton
        // 
        removeChargeButton.AutoSize = true;
        removeChargeButton.Dock = DockStyle.Fill;
        removeChargeButton.Location = new Point(-68, 4);
        removeChargeButton.Margin = new Padding(4);
        removeChargeButton.MinimumSize = new Size(85, 30);
        removeChargeButton.Name = "removeChargeButton";
        removeChargeButton.Size = new Size(212, 30);
        removeChargeButton.TabIndex = 1;
        removeChargeButton.Text = "&Remove selected charge";
        removeChargeButton.UseVisualStyleBackColor = true;
        removeChargeButton.Click += removeChargeButton_Click;
        // 
        // catalogNoticeLabel
        // 
        catalogNoticeLabel.Dock = DockStyle.Fill;
        catalogNoticeLabel.Location = new Point(10, -22);
        catalogNoticeLabel.Margin = new Padding(4);
        catalogNoticeLabel.Name = "catalogNoticeLabel";
        catalogNoticeLabel.Size = new Size(140, 26);
        catalogNoticeLabel.TabIndex = 28;
        catalogNoticeLabel.Text = "Search by code/name. Select offense tiers manually. Catalog amounts are coursework references, not verified official penalties.";
        catalogNoticeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // reviewTab
        // 
        reviewTab.AutoScroll = true;
        reviewTab.Controls.Add(reviewLayout);
        reviewTab.Location = new Point(4, 24);
        reviewTab.Name = "reviewTab";
        reviewTab.Padding = new Padding(6);
        reviewTab.Size = new Size(172, 0);
        reviewTab.TabIndex = 4;
        reviewTab.Text = "5 · Review & Save";
        reviewTab.UseVisualStyleBackColor = true;
        // 
        // reviewLayout
        // 
        reviewLayout.AutoScroll = true;
        reviewLayout.ColumnCount = 1;
        reviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        reviewLayout.Controls.Add(reviewTextBox, 0, 0);
        reviewLayout.Controls.Add(reviewPhotoPictureBox, 0, 1);
        reviewLayout.Controls.Add(saveLayout, 0, 2);
        reviewLayout.Dock = DockStyle.Fill;
        reviewLayout.Location = new Point(6, 6);
        reviewLayout.Margin = new Padding(4);
        reviewLayout.Name = "reviewLayout";
        reviewLayout.Padding = new Padding(6);
        reviewLayout.RowCount = 3;
        reviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        reviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
        reviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        reviewLayout.Size = new Size(160, 0);
        reviewLayout.TabIndex = 0;
        // 
        // reviewTextBox
        // 
        reviewTextBox.BackColor = Color.White;
        reviewTextBox.Dock = DockStyle.Fill;
        reviewTextBox.Location = new Point(10, 10);
        reviewTextBox.Margin = new Padding(4);
        reviewTextBox.Multiline = true;
        reviewTextBox.Name = "reviewTextBox";
        reviewTextBox.ReadOnly = true;
        reviewTextBox.ScrollBars = ScrollBars.Vertical;
        reviewTextBox.Size = new Size(128, 1);
        reviewTextBox.TabIndex = 0;
        // 
        // saveLayout
        // 
        saveLayout.AutoScroll = true;
        saveLayout.ColumnCount = 3;
        saveLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        saveLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
        saveLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        saveLayout.Controls.Add(checkSavedButton, 1, 0);
        saveLayout.Controls.Add(saveButton, 2, 0);
        saveLayout.Dock = DockStyle.Fill;
        saveLayout.Location = new Point(6, -39);
        saveLayout.Margin = new Padding(0);
        saveLayout.Name = "saveLayout";
        saveLayout.RowCount = 1;
        saveLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        saveLayout.Size = new Size(136, 46);
        saveLayout.TabIndex = 4;
        // 
        // checkSavedButton
        // 
        checkSavedButton.AutoSize = true;
        checkSavedButton.Dock = DockStyle.Fill;
        checkSavedButton.Location = new Point(-200, 4);
        checkSavedButton.Margin = new Padding(4);
        checkSavedButton.MinimumSize = new Size(85, 30);
        checkSavedButton.Name = "checkSavedButton";
        checkSavedButton.Size = new Size(192, 38);
        checkSavedButton.TabIndex = 1;
        checkSavedButton.Text = "Check saved &ticket";
        checkSavedButton.UseVisualStyleBackColor = true;
        checkSavedButton.Click += checkSavedButton_Click;
        // 
        // saveButton
        // 
        saveButton.AutoSize = true;
        saveButton.Dock = DockStyle.Fill;
        saveButton.Location = new Point(0, 4);
        saveButton.Margin = new Padding(4);
        saveButton.MinimumSize = new Size(85, 30);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(132, 38);
        saveButton.TabIndex = 2;
        saveButton.Text = "&Save ticket";
        saveButton.UseVisualStyleBackColor = true;
        saveButton.Click += saveButton_Click;
        // 
        // statusLabel
        // 
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(10, 724);
        statusLabel.Margin = new Padding(4);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1100, 42);
        statusLabel.TabIndex = 8;
        statusLabel.Text = "Choose existing records and review the ticket before saving.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // footerLayout
        // 
        footerLayout.AutoScroll = true;
        footerLayout.ColumnCount = 4;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        footerLayout.Controls.Add(backButton, 1, 0);
        footerLayout.Controls.Add(nextButton, 2, 0);
        footerLayout.Controls.Add(cancelButton, 3, 0);
        footerLayout.Dock = DockStyle.Fill;
        footerLayout.Location = new Point(6, 770);
        footerLayout.Margin = new Padding(0);
        footerLayout.Name = "footerLayout";
        footerLayout.RowCount = 1;
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        footerLayout.Size = new Size(1108, 44);
        footerLayout.TabIndex = 12;
        // 
        // backButton
        // 
        backButton.AutoSize = true;
        backButton.Dock = DockStyle.Fill;
        backButton.Location = new Point(762, 4);
        backButton.Margin = new Padding(4);
        backButton.MinimumSize = new Size(85, 30);
        backButton.Name = "backButton";
        backButton.Size = new Size(102, 36);
        backButton.TabIndex = 1;
        backButton.Text = "&Previous";
        backButton.UseVisualStyleBackColor = true;
        backButton.Click += backButton_Click;
        // 
        // nextButton
        // 
        nextButton.AutoSize = true;
        nextButton.Dock = DockStyle.Fill;
        nextButton.Location = new Point(872, 4);
        nextButton.Margin = new Padding(4);
        nextButton.MinimumSize = new Size(85, 30);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(102, 36);
        nextButton.TabIndex = 2;
        nextButton.Text = "&Next";
        nextButton.UseVisualStyleBackColor = true;
        nextButton.Click += nextButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.AutoSize = true;
        cancelButton.Dock = DockStyle.Fill;
        cancelButton.Location = new Point(982, 4);
        cancelButton.Margin = new Padding(4);
        cancelButton.MinimumSize = new Size(85, 30);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(122, 36);
        cancelButton.TabIndex = 3;
        cancelButton.Text = "&Cancel";
        cancelButton.UseVisualStyleBackColor = true;
        cancelButton.Click += cancelButton_Click;
        // 
        // TicketEditForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1120, 820);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(980, 760);
        Name = "TicketEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ticket Entry";
        ((System.ComponentModel.ISupportInitialize)catalogBindingSource).EndInit();
        ((System.ComponentModel.ISupportInitialize)chargesBindingSource).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        photoTab.ResumeLayout(false);
        photoLayout.ResumeLayout(false);
        photoActionsLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).EndInit();
        ((System.ComponentModel.ISupportInitialize)reviewPhotoPictureBox).EndInit();
        rootLayout.ResumeLayout(false);
        tabs.ResumeLayout(false);
        peopleTab.ResumeLayout(false);
        peopleLayout.ResumeLayout(false);
        peopleLayout.PerformLayout();
        placeTab.ResumeLayout(false);
        placeLayout.ResumeLayout(false);
        placeLayout.PerformLayout();
        flagsLayout.ResumeLayout(false);
        flagsLayout.PerformLayout();
        chargesTab.ResumeLayout(false);
        chargesLayout.ResumeLayout(false);
        chargesLayout.PerformLayout();
        catalogSearchLayout.ResumeLayout(false);
        catalogSearchLayout.PerformLayout();
        catalogPageLayout.ResumeLayout(false);
        catalogPageLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)catalogGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)chargesGrid).EndInit();
        chargeActionsLayout.ResumeLayout(false);
        chargeActionsLayout.PerformLayout();
        reviewTab.ResumeLayout(false);
        reviewLayout.ResumeLayout(false);
        reviewLayout.PerformLayout();
        saveLayout.ResumeLayout(false);
        saveLayout.PerformLayout();
        footerLayout.ResumeLayout(false);
        footerLayout.PerformLayout();
        ResumeLayout(false);
    }
}
