#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class TicketEditForm
{
    private System.ComponentModel.IContainer? components;
    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Panel headerTitlePanel = null!;
    private Panel headerAccentBar = null!;
    private Label headingLabel = null!;
    private Label subtitleLabel = null!;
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
    private Panel peopleCardPanel = null!;
    private Label peopleHeaderLabel = null!;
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
    private Panel placeCardPanel = null!;
    private Label placeHeaderLabel = null!;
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
    private Panel chargesCardPanel = null!;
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
    private Panel reviewCardPanel = null!;
    private Label reviewHeaderLabel = null!;
    private TableLayoutPanel reviewLayout = null!;
    private TextBox reviewTextBox = null!;
    private TableLayoutPanel saveLayout = null!;
    private Button checkSavedButton = null!;
    private Button saveButton = null!;
    private BindingSource catalogBindingSource = null!, chargesBindingSource = null!;
    private ErrorProvider errorProvider = null!;
    private TabPage photoTab = null!;
    private Panel photoCardPanel = null!;
    private Label photoHeaderLabel = null!;
    private TableLayoutPanel photoLayout = null!, photoActionsLayout = null!;
    private Label photoHelpLabel = null!, photoDetailsLabel = null!, photoStatusLabel = null!;
    private PictureBox photoPictureBox = null!, reviewPhotoPictureBox = null!;
    private Button choosePhotoButton = null!, removePhotoButton = null!, checkPhotoButton = null!;
    private OpenFileDialog photoDialog = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        photoDialog = new OpenFileDialog();
        catalogBindingSource = new BindingSource(components);
        chargesBindingSource = new BindingSource(components);
        errorProvider = new ErrorProvider(components);
        rootLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        headerTitlePanel = new Panel();
        headerAccentBar = new Panel();
        headingLabel = new Label();
        subtitleLabel = new Label();
        tabs = new TabControl();
        peopleTab = new TabPage();
        peopleCardPanel = new Panel();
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
        peopleHeaderLabel = new Label();
        placeTab = new TabPage();
        placeCardPanel = new Panel();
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
        placeHeaderLabel = new Label();
        chargesTab = new TabPage();
        chargesCardPanel = new Panel();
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
        photoTab = new TabPage();
        photoCardPanel = new Panel();
        photoLayout = new TableLayoutPanel();
        photoHelpLabel = new Label();
        photoActionsLayout = new TableLayoutPanel();
        choosePhotoButton = new Button();
        removePhotoButton = new Button();
        checkPhotoButton = new Button();
        photoDetailsLabel = new Label();
        photoPictureBox = new PictureBox();
        photoStatusLabel = new Label();
        photoHeaderLabel = new Label();
        reviewTab = new TabPage();
        reviewCardPanel = new Panel();
        reviewLayout = new TableLayoutPanel();
        reviewTextBox = new TextBox();
        reviewPhotoPictureBox = new PictureBox();
        saveLayout = new TableLayoutPanel();
        checkSavedButton = new Button();
        saveButton = new Button();
        reviewHeaderLabel = new Label();
        statusLabel = new Label();
        footerLayout = new TableLayoutPanel();
        backButton = new Button();
        nextButton = new Button();
        cancelButton = new Button();
        ((System.ComponentModel.ISupportInitialize)catalogBindingSource).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chargesBindingSource).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitlePanel.SuspendLayout();
        tabs.SuspendLayout();
        peopleTab.SuspendLayout();
        peopleCardPanel.SuspendLayout();
        peopleLayout.SuspendLayout();
        placeTab.SuspendLayout();
        placeCardPanel.SuspendLayout();
        placeLayout.SuspendLayout();
        flagsLayout.SuspendLayout();
        chargesTab.SuspendLayout();
        chargesCardPanel.SuspendLayout();
        chargesLayout.SuspendLayout();
        catalogSearchLayout.SuspendLayout();
        catalogPageLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)catalogGrid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)chargesGrid).BeginInit();
        chargeActionsLayout.SuspendLayout();
        photoTab.SuspendLayout();
        photoCardPanel.SuspendLayout();
        photoLayout.SuspendLayout();
        photoActionsLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).BeginInit();
        reviewTab.SuspendLayout();
        reviewCardPanel.SuspendLayout();
        reviewLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)reviewPhotoPictureBox).BeginInit();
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
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(tabs, 0, 1);
        rootLayout.Controls.Add(statusLabel, 0, 2);
        rootLayout.Controls.Add(footerLayout, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 18, 26, 14);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        rootLayout.Size = new Size(1120, 820);
        rootLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.BackColor = Color.FromArgb(244, 247, 250);
        headerLayout.ColumnCount = 1;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(headerTitlePanel, 0, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(26, 18);
        headerLayout.Margin = new Padding(0, 0, 0, 8);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Size = new Size(1068, 54);
        headerLayout.TabIndex = 0;
        // 
        // headerTitlePanel
        // 
        headerTitlePanel.BackColor = Color.Transparent;
        headerTitlePanel.Controls.Add(headerAccentBar);
        headerTitlePanel.Controls.Add(headingLabel);
        headerTitlePanel.Controls.Add(subtitleLabel);
        headerTitlePanel.Dock = DockStyle.Fill;
        headerTitlePanel.Location = new Point(0, 0);
        headerTitlePanel.Margin = new Padding(0);
        headerTitlePanel.Name = "headerTitlePanel";
        headerTitlePanel.Size = new Size(1068, 54);
        headerTitlePanel.TabIndex = 0;
        // 
        // headerAccentBar
        // 
        headerAccentBar.BackColor = Color.FromArgb(15, 39, 68);
        headerAccentBar.Location = new Point(0, 6);
        headerAccentBar.Name = "headerAccentBar";
        headerAccentBar.Size = new Size(4, 42);
        headerAccentBar.TabIndex = 0;
        // 
        // headingLabel
        // 
        headingLabel.AutoSize = true;
        headingLabel.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
        headingLabel.ForeColor = Color.FromArgb(15, 39, 68);
        headingLabel.Location = new Point(14, 1);
        headingLabel.Name = "headingLabel";
        headingLabel.Size = new Size(156, 35);
        headingLabel.TabIndex = 1;
        headingLabel.Text = "Ticket Entry";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoEllipsis = true;
        subtitleLabel.Font = new Font("Segoe UI", 9F);
        subtitleLabel.ForeColor = Color.FromArgb(82, 102, 122);
        subtitleLabel.Location = new Point(15, 32);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(920, 18);
        subtitleLabel.TabIndex = 2;
        subtitleLabel.Text = "MANILA-TMO  •  Encode, Validate && Confirm a Physical Traffic Citation";
        subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tabs
        // 
        tabs.Controls.Add(peopleTab);
        tabs.Controls.Add(placeTab);
        tabs.Controls.Add(chargesTab);
        tabs.Controls.Add(photoTab);
        tabs.Controls.Add(reviewTab);
        tabs.Dock = DockStyle.Fill;
        tabs.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        tabs.Location = new Point(26, 80);
        tabs.Margin = new Padding(0);
        tabs.Name = "tabs";
        tabs.Padding = new Point(12, 8);
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(1068, 648);
        tabs.TabIndex = 1;
        tabs.SelectedIndexChanged += tabs_SelectedIndexChanged;
        // 
        // peopleTab
        // 
        peopleTab.BackColor = Color.FromArgb(244, 247, 250);
        peopleTab.Controls.Add(peopleCardPanel);
        peopleTab.Location = new Point(4, 36);
        peopleTab.Name = "peopleTab";
        peopleTab.Padding = new Padding(10, 12, 10, 12);
        peopleTab.Size = new Size(1060, 608);
        peopleTab.TabIndex = 0;
        peopleTab.Text = "1 · Ticket & persons";
        // 
        // peopleCardPanel
        // 
        peopleCardPanel.BackColor = Color.White;
        peopleCardPanel.Controls.Add(peopleLayout);
        peopleCardPanel.Controls.Add(peopleHeaderLabel);
        peopleCardPanel.Dock = DockStyle.Fill;
        peopleCardPanel.Location = new Point(10, 12);
        peopleCardPanel.Name = "peopleCardPanel";
        peopleCardPanel.Padding = new Padding(18, 12, 18, 14);
        peopleCardPanel.Size = new Size(1040, 584);
        peopleCardPanel.TabIndex = 0;
        // 
        // peopleLayout
        // 
        peopleLayout.AutoScroll = true;
        peopleLayout.BackColor = Color.White;
        peopleLayout.ColumnCount = 3;
        peopleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 175F));
        peopleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        peopleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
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
        peopleLayout.Location = new Point(18, 36);
        peopleLayout.Name = "peopleLayout";
        peopleLayout.Padding = new Padding(0, 4, 0, 0);
        peopleLayout.RowCount = 13;
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        peopleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        peopleLayout.Size = new Size(1004, 534);
        peopleLayout.TabIndex = 0;
        // 
        // ticketNumberLabel
        // 
        ticketNumberLabel.Dock = DockStyle.Fill;
        ticketNumberLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        ticketNumberLabel.ForeColor = Color.FromArgb(51, 65, 85);
        ticketNumberLabel.Location = new Point(0, 7);
        ticketNumberLabel.Margin = new Padding(0, 3, 8, 3);
        ticketNumberLabel.Name = "ticketNumberLabel";
        ticketNumberLabel.Size = new Size(167, 30);
        ticketNumberLabel.TabIndex = 0;
        ticketNumberLabel.Text = "Physical ticket no. *";
        ticketNumberLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // ticketNumberTextBox
        // 
        peopleLayout.SetColumnSpan(ticketNumberTextBox, 2);
        ticketNumberTextBox.Dock = DockStyle.Fill;
        ticketNumberTextBox.Font = new Font("Segoe UI", 9.5F);
        ticketNumberTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        ticketNumberTextBox.Location = new Point(175, 8);
        ticketNumberTextBox.Margin = new Padding(0, 4, 22, 4);
        ticketNumberTextBox.MaxLength = 40;
        ticketNumberTextBox.Name = "ticketNumberTextBox";
        ticketNumberTextBox.Size = new Size(807, 24);
        ticketNumberTextBox.TabIndex = 0;
        ticketNumberTextBox.TextChanged += Changed;
        // 
        // encoderLabel
        // 
        encoderLabel.BackColor = Color.FromArgb(248, 250, 252);
        peopleLayout.SetColumnSpan(encoderLabel, 3);
        encoderLabel.Dock = DockStyle.Fill;
        encoderLabel.Font = new Font("Segoe UI", 8.75F);
        encoderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        encoderLabel.Location = new Point(0, 42);
        encoderLabel.Margin = new Padding(0, 2, 22, 4);
        encoderLabel.Name = "encoderLabel";
        encoderLabel.Padding = new Padding(10, 0, 10, 0);
        encoderLabel.Size = new Size(982, 26);
        encoderLabel.TabIndex = 1;
        encoderLabel.Text = "Encoding personnel";
        encoderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // licenseLabel
        // 
        licenseLabel.Dock = DockStyle.Fill;
        licenseLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        licenseLabel.ForeColor = Color.FromArgb(51, 65, 85);
        licenseLabel.Location = new Point(0, 75);
        licenseLabel.Margin = new Padding(0, 3, 8, 3);
        licenseLabel.Name = "licenseLabel";
        licenseLabel.Size = new Size(167, 32);
        licenseLabel.TabIndex = 2;
        licenseLabel.Text = "Driver license search";
        licenseLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // licenseTextBox
        // 
        licenseTextBox.Dock = DockStyle.Fill;
        licenseTextBox.Font = new Font("Segoe UI", 9.5F);
        licenseTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        licenseTextBox.Location = new Point(175, 77);
        licenseTextBox.Margin = new Padding(0, 5, 8, 5);
        licenseTextBox.MaxLength = 40;
        licenseTextBox.Name = "licenseTextBox";
        licenseTextBox.Size = new Size(689, 24);
        licenseTextBox.TabIndex = 1;
        licenseTextBox.TextChanged += personQueryChanged;
        licenseTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // driverSearchButton
        // 
        driverSearchButton.BackColor = Color.White;
        driverSearchButton.Cursor = Cursors.Hand;
        driverSearchButton.Dock = DockStyle.Fill;
        driverSearchButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        driverSearchButton.FlatStyle = FlatStyle.Flat;
        driverSearchButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        driverSearchButton.ForeColor = Color.FromArgb(15, 39, 68);
        driverSearchButton.Location = new Point(872, 75);
        driverSearchButton.Margin = new Padding(0, 3, 22, 3);
        driverSearchButton.Name = "driverSearchButton";
        driverSearchButton.Size = new Size(110, 32);
        driverSearchButton.TabIndex = 2;
        driverSearchButton.Text = "&Find driver";
        driverSearchButton.UseVisualStyleBackColor = false;
        driverSearchButton.Click += driverSearchButton_Click;
        // 
        // driverLabel
        // 
        driverLabel.Dock = DockStyle.Fill;
        driverLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        driverLabel.ForeColor = Color.FromArgb(51, 65, 85);
        driverLabel.Location = new Point(0, 113);
        driverLabel.Margin = new Padding(0, 3, 8, 3);
        driverLabel.Name = "driverLabel";
        driverLabel.Size = new Size(167, 30);
        driverLabel.TabIndex = 3;
        driverLabel.Text = "Violating driver *";
        driverLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // driverComboBox
        // 
        peopleLayout.SetColumnSpan(driverComboBox, 2);
        driverComboBox.Dock = DockStyle.Fill;
        driverComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        driverComboBox.DropDownWidth = 650;
        driverComboBox.Font = new Font("Segoe UI", 9.5F);
        driverComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        driverComboBox.IntegralHeight = false;
        driverComboBox.Location = new Point(175, 114);
        driverComboBox.Margin = new Padding(0, 4, 22, 4);
        driverComboBox.MaxDropDownItems = 12;
        driverComboBox.Name = "driverComboBox";
        driverComboBox.Size = new Size(807, 25);
        driverComboBox.TabIndex = 3;
        driverComboBox.SelectedIndexChanged += personSelected;
        // 
        // driverDetailsLabel
        // 
        driverDetailsLabel.BackColor = Color.FromArgb(248, 250, 252);
        peopleLayout.SetColumnSpan(driverDetailsLabel, 3);
        driverDetailsLabel.Dock = DockStyle.Fill;
        driverDetailsLabel.Font = new Font("Segoe UI", 8.75F);
        driverDetailsLabel.ForeColor = Color.FromArgb(51, 65, 85);
        driverDetailsLabel.Location = new Point(0, 148);
        driverDetailsLabel.Margin = new Padding(0, 2, 22, 4);
        driverDetailsLabel.Name = "driverDetailsLabel";
        driverDetailsLabel.Padding = new Padding(10, 0, 10, 0);
        driverDetailsLabel.Size = new Size(982, 28);
        driverDetailsLabel.TabIndex = 4;
        driverDetailsLabel.Text = "No driver selected.";
        driverDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // plateLabel
        // 
        plateLabel.Dock = DockStyle.Fill;
        plateLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        plateLabel.ForeColor = Color.FromArgb(51, 65, 85);
        plateLabel.Location = new Point(0, 183);
        plateLabel.Margin = new Padding(0, 3, 8, 3);
        plateLabel.Name = "plateLabel";
        plateLabel.Size = new Size(167, 32);
        plateLabel.TabIndex = 5;
        plateLabel.Text = "Vehicle plate search";
        plateLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // plateTextBox
        // 
        plateTextBox.Dock = DockStyle.Fill;
        plateTextBox.Font = new Font("Segoe UI", 9.5F);
        plateTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        plateTextBox.Location = new Point(175, 185);
        plateTextBox.Margin = new Padding(0, 5, 8, 5);
        plateTextBox.MaxLength = 40;
        plateTextBox.Name = "plateTextBox";
        plateTextBox.Size = new Size(689, 24);
        plateTextBox.TabIndex = 4;
        plateTextBox.TextChanged += personQueryChanged;
        plateTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // vehicleSearchButton
        // 
        vehicleSearchButton.BackColor = Color.White;
        vehicleSearchButton.Cursor = Cursors.Hand;
        vehicleSearchButton.Dock = DockStyle.Fill;
        vehicleSearchButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        vehicleSearchButton.FlatStyle = FlatStyle.Flat;
        vehicleSearchButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        vehicleSearchButton.ForeColor = Color.FromArgb(15, 39, 68);
        vehicleSearchButton.Location = new Point(872, 183);
        vehicleSearchButton.Margin = new Padding(0, 3, 22, 3);
        vehicleSearchButton.Name = "vehicleSearchButton";
        vehicleSearchButton.Size = new Size(110, 32);
        vehicleSearchButton.TabIndex = 5;
        vehicleSearchButton.Text = "Find &vehicle";
        vehicleSearchButton.UseVisualStyleBackColor = false;
        vehicleSearchButton.Click += vehicleSearchButton_Click;
        // 
        // vehicleLabel
        // 
        vehicleLabel.Dock = DockStyle.Fill;
        vehicleLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        vehicleLabel.ForeColor = Color.FromArgb(51, 65, 85);
        vehicleLabel.Location = new Point(0, 221);
        vehicleLabel.Margin = new Padding(0, 3, 8, 3);
        vehicleLabel.Name = "vehicleLabel";
        vehicleLabel.Size = new Size(167, 30);
        vehicleLabel.TabIndex = 6;
        vehicleLabel.Text = "Vehicle *";
        vehicleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // vehicleComboBox
        // 
        peopleLayout.SetColumnSpan(vehicleComboBox, 2);
        vehicleComboBox.Dock = DockStyle.Fill;
        vehicleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        vehicleComboBox.DropDownWidth = 650;
        vehicleComboBox.Font = new Font("Segoe UI", 9.5F);
        vehicleComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        vehicleComboBox.IntegralHeight = false;
        vehicleComboBox.Location = new Point(175, 222);
        vehicleComboBox.Margin = new Padding(0, 4, 22, 4);
        vehicleComboBox.MaxDropDownItems = 12;
        vehicleComboBox.Name = "vehicleComboBox";
        vehicleComboBox.Size = new Size(807, 25);
        vehicleComboBox.TabIndex = 6;
        vehicleComboBox.SelectedIndexChanged += personSelected;
        // 
        // vehicleDetailsLabel
        // 
        vehicleDetailsLabel.BackColor = Color.FromArgb(248, 250, 252);
        peopleLayout.SetColumnSpan(vehicleDetailsLabel, 3);
        vehicleDetailsLabel.Dock = DockStyle.Fill;
        vehicleDetailsLabel.Font = new Font("Segoe UI", 8.75F);
        vehicleDetailsLabel.ForeColor = Color.FromArgb(51, 65, 85);
        vehicleDetailsLabel.Location = new Point(0, 256);
        vehicleDetailsLabel.Margin = new Padding(0, 2, 22, 4);
        vehicleDetailsLabel.Name = "vehicleDetailsLabel";
        vehicleDetailsLabel.Padding = new Padding(10, 4, 10, 4);
        vehicleDetailsLabel.Size = new Size(982, 42);
        vehicleDetailsLabel.TabIndex = 7;
        vehicleDetailsLabel.Text = "No vehicle selected. Driver and registered owner may be different people.";
        vehicleDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // badgeLabel
        // 
        badgeLabel.Dock = DockStyle.Fill;
        badgeLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        badgeLabel.ForeColor = Color.FromArgb(51, 65, 85);
        badgeLabel.Location = new Point(0, 305);
        badgeLabel.Margin = new Padding(0, 3, 8, 3);
        badgeLabel.Name = "badgeLabel";
        badgeLabel.Size = new Size(167, 32);
        badgeLabel.TabIndex = 8;
        badgeLabel.Text = "Enforcer badge search";
        badgeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // badgeTextBox
        // 
        badgeTextBox.Dock = DockStyle.Fill;
        badgeTextBox.Font = new Font("Segoe UI", 9.5F);
        badgeTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        badgeTextBox.Location = new Point(175, 307);
        badgeTextBox.Margin = new Padding(0, 5, 8, 5);
        badgeTextBox.MaxLength = 40;
        badgeTextBox.Name = "badgeTextBox";
        badgeTextBox.Size = new Size(689, 24);
        badgeTextBox.TabIndex = 7;
        badgeTextBox.TextChanged += personQueryChanged;
        badgeTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // enforcerSearchButton
        // 
        enforcerSearchButton.BackColor = Color.White;
        enforcerSearchButton.Cursor = Cursors.Hand;
        enforcerSearchButton.Dock = DockStyle.Fill;
        enforcerSearchButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        enforcerSearchButton.FlatStyle = FlatStyle.Flat;
        enforcerSearchButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        enforcerSearchButton.ForeColor = Color.FromArgb(15, 39, 68);
        enforcerSearchButton.Location = new Point(872, 305);
        enforcerSearchButton.Margin = new Padding(0, 3, 22, 3);
        enforcerSearchButton.Name = "enforcerSearchButton";
        enforcerSearchButton.Size = new Size(110, 32);
        enforcerSearchButton.TabIndex = 8;
        enforcerSearchButton.Text = "Find &enforcer";
        enforcerSearchButton.UseVisualStyleBackColor = false;
        enforcerSearchButton.Click += enforcerSearchButton_Click;
        // 
        // enforcerNameLabel
        // 
        enforcerNameLabel.Dock = DockStyle.Fill;
        enforcerNameLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        enforcerNameLabel.ForeColor = Color.FromArgb(51, 65, 85);
        enforcerNameLabel.Location = new Point(0, 343);
        enforcerNameLabel.Margin = new Padding(0, 3, 8, 3);
        enforcerNameLabel.Name = "enforcerNameLabel";
        enforcerNameLabel.Size = new Size(167, 30);
        enforcerNameLabel.TabIndex = 9;
        enforcerNameLabel.Text = "Or enforcer name";
        enforcerNameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // enforcerNameTextBox
        // 
        peopleLayout.SetColumnSpan(enforcerNameTextBox, 2);
        enforcerNameTextBox.Dock = DockStyle.Fill;
        enforcerNameTextBox.Font = new Font("Segoe UI", 9.5F);
        enforcerNameTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        enforcerNameTextBox.Location = new Point(175, 344);
        enforcerNameTextBox.Margin = new Padding(0, 4, 22, 4);
        enforcerNameTextBox.MaxLength = 150;
        enforcerNameTextBox.Name = "enforcerNameTextBox";
        enforcerNameTextBox.Size = new Size(807, 24);
        enforcerNameTextBox.TabIndex = 9;
        enforcerNameTextBox.TextChanged += personQueryChanged;
        enforcerNameTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // enforcerLabel
        // 
        enforcerLabel.Dock = DockStyle.Fill;
        enforcerLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        enforcerLabel.ForeColor = Color.FromArgb(51, 65, 85);
        enforcerLabel.Location = new Point(0, 379);
        enforcerLabel.Margin = new Padding(0, 3, 8, 3);
        enforcerLabel.Name = "enforcerLabel";
        enforcerLabel.Size = new Size(167, 30);
        enforcerLabel.TabIndex = 10;
        enforcerLabel.Text = "Issuing enforcer *";
        enforcerLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // enforcerComboBox
        // 
        peopleLayout.SetColumnSpan(enforcerComboBox, 2);
        enforcerComboBox.Dock = DockStyle.Fill;
        enforcerComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        enforcerComboBox.DropDownWidth = 650;
        enforcerComboBox.Font = new Font("Segoe UI", 9.5F);
        enforcerComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        enforcerComboBox.IntegralHeight = false;
        enforcerComboBox.Location = new Point(175, 380);
        enforcerComboBox.Margin = new Padding(0, 4, 22, 4);
        enforcerComboBox.MaxDropDownItems = 12;
        enforcerComboBox.Name = "enforcerComboBox";
        enforcerComboBox.Size = new Size(807, 25);
        enforcerComboBox.TabIndex = 10;
        enforcerComboBox.SelectedIndexChanged += personSelected;
        // 
        // enforcerDetailsLabel
        // 
        enforcerDetailsLabel.BackColor = Color.FromArgb(248, 250, 252);
        peopleLayout.SetColumnSpan(enforcerDetailsLabel, 3);
        enforcerDetailsLabel.Dock = DockStyle.Fill;
        enforcerDetailsLabel.Font = new Font("Segoe UI", 8.75F);
        enforcerDetailsLabel.ForeColor = Color.FromArgb(51, 65, 85);
        enforcerDetailsLabel.Location = new Point(0, 414);
        enforcerDetailsLabel.Margin = new Padding(0, 2, 22, 4);
        enforcerDetailsLabel.Name = "enforcerDetailsLabel";
        enforcerDetailsLabel.Padding = new Padding(10, 0, 10, 0);
        enforcerDetailsLabel.Size = new Size(982, 28);
        enforcerDetailsLabel.TabIndex = 11;
        enforcerDetailsLabel.Text = "No enforcer selected.";
        enforcerDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // registrationLabel
        // 
        peopleLayout.SetColumnSpan(registrationLabel, 3);
        registrationLabel.Dock = DockStyle.Fill;
        registrationLabel.Font = new Font("Segoe UI", 8.5F);
        registrationLabel.ForeColor = Color.FromArgb(82, 102, 122);
        registrationLabel.Location = new Point(0, 450);
        registrationLabel.Margin = new Padding(0, 4, 22, 0);
        registrationLabel.Name = "registrationLabel";
        registrationLabel.Size = new Size(982, 84);
        registrationLabel.TabIndex = 12;
        registrationLabel.Text = "Missing a record? Register or correct it in the Drivers, Vehicles, or Traffic Enforcers module, then search again.";
        registrationLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // peopleHeaderLabel
        // 
        peopleHeaderLabel.Dock = DockStyle.Top;
        peopleHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        peopleHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        peopleHeaderLabel.Location = new Point(18, 12);
        peopleHeaderLabel.Name = "peopleHeaderLabel";
        peopleHeaderLabel.Size = new Size(1004, 24);
        peopleHeaderLabel.TabIndex = 1;
        peopleHeaderLabel.Text = "CITATION NUMBER, DRIVER, VEHICLE && ENFORCER LOOKUP";
        peopleHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // placeTab
        // 
        placeTab.BackColor = Color.FromArgb(244, 247, 250);
        placeTab.Controls.Add(placeCardPanel);
        placeTab.Location = new Point(4, 36);
        placeTab.Name = "placeTab";
        placeTab.Padding = new Padding(10, 12, 10, 12);
        placeTab.Size = new Size(1060, 608);
        placeTab.TabIndex = 1;
        placeTab.Text = "2 · Place & time";
        // 
        // placeCardPanel
        // 
        placeCardPanel.BackColor = Color.White;
        placeCardPanel.Controls.Add(placeLayout);
        placeCardPanel.Controls.Add(placeHeaderLabel);
        placeCardPanel.Dock = DockStyle.Fill;
        placeCardPanel.Location = new Point(10, 12);
        placeCardPanel.Name = "placeCardPanel";
        placeCardPanel.Padding = new Padding(18, 12, 18, 14);
        placeCardPanel.Size = new Size(1040, 584);
        placeCardPanel.TabIndex = 0;
        // 
        // placeLayout
        // 
        placeLayout.AutoScroll = true;
        placeLayout.BackColor = Color.White;
        placeLayout.ColumnCount = 3;
        placeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
        placeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        placeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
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
        placeLayout.Location = new Point(18, 36);
        placeLayout.Name = "placeLayout";
        placeLayout.Padding = new Padding(0, 6, 0, 0);
        placeLayout.RowCount = 9;
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        placeLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        placeLayout.Size = new Size(1004, 534);
        placeLayout.TabIndex = 0;
        // 
        // dateLabel
        // 
        dateLabel.Dock = DockStyle.Fill;
        dateLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        dateLabel.ForeColor = Color.FromArgb(51, 65, 85);
        dateLabel.Location = new Point(0, 9);
        dateLabel.Margin = new Padding(0, 3, 8, 3);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(187, 32);
        dateLabel.TabIndex = 0;
        dateLabel.Text = "Incident date *";
        dateLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // datePicker
        // 
        placeLayout.SetColumnSpan(datePicker, 2);
        datePicker.CustomFormat = "dd MMM yyyy";
        datePicker.Dock = DockStyle.Fill;
        datePicker.Font = new Font("Segoe UI", 9.5F);
        datePicker.Format = DateTimePickerFormat.Custom;
        datePicker.Location = new Point(195, 11);
        datePicker.Margin = new Padding(0, 5, 22, 5);
        datePicker.Name = "datePicker";
        datePicker.Size = new Size(787, 24);
        datePicker.TabIndex = 0;
        datePicker.ValueChanged += Changed;
        // 
        // timeLabel
        // 
        timeLabel.Dock = DockStyle.Fill;
        timeLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        timeLabel.ForeColor = Color.FromArgb(51, 65, 85);
        timeLabel.Location = new Point(0, 47);
        timeLabel.Margin = new Padding(0, 3, 8, 3);
        timeLabel.Name = "timeLabel";
        timeLabel.Size = new Size(187, 32);
        timeLabel.TabIndex = 1;
        timeLabel.Text = "Incident time (Manila) *";
        timeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // timePicker
        // 
        placeLayout.SetColumnSpan(timePicker, 2);
        timePicker.CustomFormat = "HH:mm:ss";
        timePicker.Dock = DockStyle.Fill;
        timePicker.Font = new Font("Segoe UI", 9.5F);
        timePicker.Format = DateTimePickerFormat.Custom;
        timePicker.Location = new Point(195, 49);
        timePicker.Margin = new Padding(0, 5, 22, 5);
        timePicker.Name = "timePicker";
        timePicker.ShowUpDown = true;
        timePicker.Size = new Size(787, 24);
        timePicker.TabIndex = 1;
        timePicker.ValueChanged += Changed;
        // 
        // regionTitleLabel
        // 
        regionTitleLabel.Dock = DockStyle.Fill;
        regionTitleLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        regionTitleLabel.ForeColor = Color.FromArgb(51, 65, 85);
        regionTitleLabel.Location = new Point(0, 84);
        regionTitleLabel.Margin = new Padding(0, 2, 8, 2);
        regionTitleLabel.Name = "regionTitleLabel";
        regionTitleLabel.Size = new Size(187, 30);
        regionTitleLabel.TabIndex = 2;
        regionTitleLabel.Text = "Region";
        regionTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // regionLabel
        // 
        regionLabel.BackColor = Color.FromArgb(248, 250, 252);
        placeLayout.SetColumnSpan(regionLabel, 2);
        regionLabel.Dock = DockStyle.Fill;
        regionLabel.Font = new Font("Segoe UI", 9F);
        regionLabel.ForeColor = Color.FromArgb(15, 39, 68);
        regionLabel.Location = new Point(195, 84);
        regionLabel.Margin = new Padding(0, 2, 22, 2);
        regionLabel.Name = "regionLabel";
        regionLabel.Padding = new Padding(10, 0, 10, 0);
        regionLabel.Size = new Size(787, 30);
        regionLabel.TabIndex = 3;
        regionLabel.Text = "National Capital Region (NCR)";
        regionLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cityTitleLabel
        // 
        cityTitleLabel.Dock = DockStyle.Fill;
        cityTitleLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        cityTitleLabel.ForeColor = Color.FromArgb(51, 65, 85);
        cityTitleLabel.Location = new Point(0, 118);
        cityTitleLabel.Margin = new Padding(0, 2, 8, 2);
        cityTitleLabel.Name = "cityTitleLabel";
        cityTitleLabel.Size = new Size(187, 30);
        cityTitleLabel.TabIndex = 4;
        cityTitleLabel.Text = "City";
        cityTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // cityLabel
        // 
        cityLabel.BackColor = Color.FromArgb(248, 250, 252);
        placeLayout.SetColumnSpan(cityLabel, 2);
        cityLabel.Dock = DockStyle.Fill;
        cityLabel.Font = new Font("Segoe UI", 9F);
        cityLabel.ForeColor = Color.FromArgb(15, 39, 68);
        cityLabel.Location = new Point(195, 118);
        cityLabel.Margin = new Padding(0, 2, 22, 2);
        cityLabel.Name = "cityLabel";
        cityLabel.Padding = new Padding(10, 0, 10, 0);
        cityLabel.Size = new Size(787, 30);
        cityLabel.TabIndex = 5;
        cityLabel.Text = "City of Manila";
        cityLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // barangayFilterLabel
        // 
        barangayFilterLabel.Dock = DockStyle.Fill;
        barangayFilterLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        barangayFilterLabel.ForeColor = Color.FromArgb(51, 65, 85);
        barangayFilterLabel.Location = new Point(0, 153);
        barangayFilterLabel.Margin = new Padding(0, 3, 8, 3);
        barangayFilterLabel.Name = "barangayFilterLabel";
        barangayFilterLabel.Size = new Size(187, 32);
        barangayFilterLabel.TabIndex = 6;
        barangayFilterLabel.Text = "Find Manila barangay";
        barangayFilterLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // barangayFilterTextBox
        // 
        barangayFilterTextBox.Dock = DockStyle.Fill;
        barangayFilterTextBox.Font = new Font("Segoe UI", 9.5F);
        barangayFilterTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        barangayFilterTextBox.Location = new Point(195, 155);
        barangayFilterTextBox.Margin = new Padding(0, 5, 8, 5);
        barangayFilterTextBox.MaxLength = 100;
        barangayFilterTextBox.Name = "barangayFilterTextBox";
        barangayFilterTextBox.Size = new Size(657, 24);
        barangayFilterTextBox.TabIndex = 2;
        barangayFilterTextBox.TextChanged += barangayFilterTextBox_TextChanged;
        // 
        // geographyRetryButton
        // 
        geographyRetryButton.BackColor = Color.White;
        geographyRetryButton.Cursor = Cursors.Hand;
        geographyRetryButton.Dock = DockStyle.Fill;
        geographyRetryButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        geographyRetryButton.FlatStyle = FlatStyle.Flat;
        geographyRetryButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        geographyRetryButton.ForeColor = Color.FromArgb(15, 39, 68);
        geographyRetryButton.Location = new Point(860, 153);
        geographyRetryButton.Margin = new Padding(0, 3, 22, 3);
        geographyRetryButton.Name = "geographyRetryButton";
        geographyRetryButton.Size = new Size(122, 32);
        geographyRetryButton.TabIndex = 3;
        geographyRetryButton.Text = "&Reload choices";
        geographyRetryButton.UseVisualStyleBackColor = false;
        geographyRetryButton.Click += geographyRetryButton_Click;
        // 
        // barangayLabel
        // 
        barangayLabel.Dock = DockStyle.Fill;
        barangayLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        barangayLabel.ForeColor = Color.FromArgb(51, 65, 85);
        barangayLabel.Location = new Point(0, 191);
        barangayLabel.Margin = new Padding(0, 3, 8, 3);
        barangayLabel.Name = "barangayLabel";
        barangayLabel.Size = new Size(187, 32);
        barangayLabel.TabIndex = 7;
        barangayLabel.Text = "Barangay *";
        barangayLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // barangayComboBox
        // 
        placeLayout.SetColumnSpan(barangayComboBox, 2);
        barangayComboBox.Dock = DockStyle.Fill;
        barangayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        barangayComboBox.DropDownWidth = 650;
        barangayComboBox.Font = new Font("Segoe UI", 9.5F);
        barangayComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        barangayComboBox.IntegralHeight = false;
        barangayComboBox.Location = new Point(195, 192);
        barangayComboBox.Margin = new Padding(0, 4, 22, 4);
        barangayComboBox.MaxDropDownItems = 12;
        barangayComboBox.Name = "barangayComboBox";
        barangayComboBox.Size = new Size(787, 25);
        barangayComboBox.TabIndex = 4;
        barangayComboBox.SelectedIndexChanged += Changed;
        // 
        // streetLabel
        // 
        streetLabel.Dock = DockStyle.Fill;
        streetLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        streetLabel.ForeColor = Color.FromArgb(51, 65, 85);
        streetLabel.Location = new Point(0, 229);
        streetLabel.Margin = new Padding(0, 3, 8, 3);
        streetLabel.Name = "streetLabel";
        streetLabel.Size = new Size(187, 32);
        streetLabel.TabIndex = 8;
        streetLabel.Text = "Street / road / landmark *";
        streetLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // streetTextBox
        // 
        placeLayout.SetColumnSpan(streetTextBox, 2);
        streetTextBox.Dock = DockStyle.Fill;
        streetTextBox.Font = new Font("Segoe UI", 9.5F);
        streetTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        streetTextBox.Location = new Point(195, 231);
        streetTextBox.Margin = new Padding(0, 5, 22, 5);
        streetTextBox.MaxLength = 200;
        streetTextBox.Name = "streetTextBox";
        streetTextBox.Size = new Size(787, 24);
        streetTextBox.TabIndex = 5;
        streetTextBox.TextChanged += Changed;
        // 
        // flagsLayout
        // 
        flagsLayout.BackColor = Color.FromArgb(248, 250, 252);
        flagsLayout.ColumnCount = 3;
        placeLayout.SetColumnSpan(flagsLayout, 3);
        flagsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        flagsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        flagsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        flagsLayout.Controls.Add(plateConfiscatedCheckBox, 0, 0);
        flagsLayout.Controls.Add(towedCheckBox, 1, 0);
        flagsLayout.Controls.Add(impoundedCheckBox, 2, 0);
        flagsLayout.Dock = DockStyle.Fill;
        flagsLayout.Location = new Point(0, 268);
        flagsLayout.Margin = new Padding(0, 4, 22, 4);
        flagsLayout.Name = "flagsLayout";
        flagsLayout.Padding = new Padding(10, 0, 10, 0);
        flagsLayout.RowCount = 1;
        flagsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        flagsLayout.Size = new Size(982, 34);
        flagsLayout.TabIndex = 9;
        // 
        // plateConfiscatedCheckBox
        // 
        plateConfiscatedCheckBox.AutoSize = true;
        plateConfiscatedCheckBox.Dock = DockStyle.Fill;
        plateConfiscatedCheckBox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        plateConfiscatedCheckBox.ForeColor = Color.FromArgb(15, 39, 68);
        plateConfiscatedCheckBox.Location = new Point(13, 3);
        plateConfiscatedCheckBox.Name = "plateConfiscatedCheckBox";
        plateConfiscatedCheckBox.Size = new Size(340, 28);
        plateConfiscatedCheckBox.TabIndex = 6;
        plateConfiscatedCheckBox.Text = "Plate &confiscated";
        plateConfiscatedCheckBox.CheckedChanged += Changed;
        // 
        // towedCheckBox
        // 
        towedCheckBox.AutoSize = true;
        towedCheckBox.Dock = DockStyle.Fill;
        towedCheckBox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        towedCheckBox.ForeColor = Color.FromArgb(15, 39, 68);
        towedCheckBox.Location = new Point(359, 3);
        towedCheckBox.Name = "towedCheckBox";
        towedCheckBox.Size = new Size(301, 28);
        towedCheckBox.TabIndex = 7;
        towedCheckBox.Text = "&Towed";
        towedCheckBox.CheckedChanged += Changed;
        // 
        // impoundedCheckBox
        // 
        impoundedCheckBox.AutoSize = true;
        impoundedCheckBox.Dock = DockStyle.Fill;
        impoundedCheckBox.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        impoundedCheckBox.ForeColor = Color.FromArgb(15, 39, 68);
        impoundedCheckBox.Location = new Point(666, 3);
        impoundedCheckBox.Name = "impoundedCheckBox";
        impoundedCheckBox.Size = new Size(303, 28);
        impoundedCheckBox.TabIndex = 8;
        impoundedCheckBox.Text = "&Impounded";
        impoundedCheckBox.CheckedChanged += Changed;
        // 
        // remarksLabel
        // 
        remarksLabel.Dock = DockStyle.Fill;
        remarksLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        remarksLabel.ForeColor = Color.FromArgb(51, 65, 85);
        remarksLabel.Location = new Point(0, 312);
        remarksLabel.Margin = new Padding(0, 6, 8, 4);
        remarksLabel.Name = "remarksLabel";
        remarksLabel.Size = new Size(187, 218);
        remarksLabel.TabIndex = 10;
        remarksLabel.Text = "Remarks (optional)";
        // 
        // remarksTextBox
        // 
        placeLayout.SetColumnSpan(remarksTextBox, 2);
        remarksTextBox.Dock = DockStyle.Fill;
        remarksTextBox.Font = new Font("Segoe UI", 9.5F);
        remarksTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        remarksTextBox.Location = new Point(195, 310);
        remarksTextBox.Margin = new Padding(0, 4, 22, 4);
        remarksTextBox.MaxLength = 500;
        remarksTextBox.Multiline = true;
        remarksTextBox.Name = "remarksTextBox";
        remarksTextBox.ScrollBars = ScrollBars.Vertical;
        remarksTextBox.Size = new Size(787, 220);
        remarksTextBox.TabIndex = 9;
        remarksTextBox.TextChanged += Changed;
        // 
        // placeHeaderLabel
        // 
        placeHeaderLabel.Dock = DockStyle.Top;
        placeHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        placeHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        placeHeaderLabel.Location = new Point(18, 12);
        placeHeaderLabel.Name = "placeHeaderLabel";
        placeHeaderLabel.Size = new Size(1004, 24);
        placeHeaderLabel.TabIndex = 1;
        placeHeaderLabel.Text = "INCIDENT TIMESTAMP, MANILA LOCATION && ENFORCEMENT ACTIONS";
        placeHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chargesTab
        // 
        chargesTab.BackColor = Color.FromArgb(244, 247, 250);
        chargesTab.Controls.Add(chargesCardPanel);
        chargesTab.Location = new Point(4, 36);
        chargesTab.Name = "chargesTab";
        chargesTab.Padding = new Padding(10, 12, 10, 12);
        chargesTab.Size = new Size(1060, 608);
        chargesTab.TabIndex = 2;
        chargesTab.Text = "3 · Charges";
        // 
        // chargesCardPanel
        // 
        chargesCardPanel.BackColor = Color.White;
        chargesCardPanel.Controls.Add(chargesLayout);
        chargesCardPanel.Dock = DockStyle.Fill;
        chargesCardPanel.Location = new Point(10, 12);
        chargesCardPanel.Name = "chargesCardPanel";
        chargesCardPanel.Padding = new Padding(16, 12, 16, 12);
        chargesCardPanel.Size = new Size(1040, 584);
        chargesCardPanel.TabIndex = 0;
        // 
        // chargesLayout
        // 
        chargesLayout.BackColor = Color.White;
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
        chargesLayout.Location = new Point(16, 12);
        chargesLayout.Name = "chargesLayout";
        chargesLayout.RowCount = 8;
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        chargesLayout.Size = new Size(1008, 560);
        chargesLayout.TabIndex = 0;
        // 
        // catalogSearchLayout
        // 
        catalogSearchLayout.ColumnCount = 3;
        catalogSearchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogSearchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
        catalogSearchLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        catalogSearchLayout.Controls.Add(catalogTextBox, 0, 0);
        catalogSearchLayout.Controls.Add(catalogSearchButton, 1, 0);
        catalogSearchLayout.Controls.Add(catalogClearButton, 2, 0);
        catalogSearchLayout.Dock = DockStyle.Fill;
        catalogSearchLayout.Location = new Point(0, 0);
        catalogSearchLayout.Margin = new Padding(0);
        catalogSearchLayout.Name = "catalogSearchLayout";
        catalogSearchLayout.RowCount = 1;
        catalogSearchLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogSearchLayout.Size = new Size(1008, 38);
        catalogSearchLayout.TabIndex = 0;
        // 
        // catalogTextBox
        // 
        catalogTextBox.Dock = DockStyle.Fill;
        catalogTextBox.Font = new Font("Segoe UI", 9.5F);
        catalogTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        catalogTextBox.Location = new Point(0, 4);
        catalogTextBox.Margin = new Padding(0, 4, 8, 4);
        catalogTextBox.MaxLength = 150;
        catalogTextBox.Name = "catalogTextBox";
        catalogTextBox.PlaceholderText = "Search active violations by code or name";
        catalogTextBox.Size = new Size(786, 24);
        catalogTextBox.TabIndex = 0;
        catalogTextBox.TextChanged += catalogTextBox_TextChanged;
        catalogTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // catalogSearchButton
        // 
        catalogSearchButton.BackColor = Color.FromArgb(15, 39, 68);
        catalogSearchButton.Cursor = Cursors.Hand;
        catalogSearchButton.Dock = DockStyle.Fill;
        catalogSearchButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        catalogSearchButton.FlatStyle = FlatStyle.Flat;
        catalogSearchButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        catalogSearchButton.ForeColor = Color.White;
        catalogSearchButton.Location = new Point(794, 2);
        catalogSearchButton.Margin = new Padding(0, 2, 8, 2);
        catalogSearchButton.Name = "catalogSearchButton";
        catalogSearchButton.Size = new Size(102, 34);
        catalogSearchButton.TabIndex = 1;
        catalogSearchButton.Text = "&Search";
        catalogSearchButton.UseVisualStyleBackColor = false;
        catalogSearchButton.Click += catalogSearchButton_Click;
        // 
        // catalogClearButton
        // 
        catalogClearButton.BackColor = Color.White;
        catalogClearButton.Cursor = Cursors.Hand;
        catalogClearButton.Dock = DockStyle.Fill;
        catalogClearButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        catalogClearButton.FlatStyle = FlatStyle.Flat;
        catalogClearButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        catalogClearButton.ForeColor = Color.FromArgb(15, 39, 68);
        catalogClearButton.Location = new Point(904, 2);
        catalogClearButton.Margin = new Padding(0, 2, 0, 2);
        catalogClearButton.Name = "catalogClearButton";
        catalogClearButton.Size = new Size(104, 34);
        catalogClearButton.TabIndex = 2;
        catalogClearButton.Text = "Show &all";
        catalogClearButton.UseVisualStyleBackColor = false;
        catalogClearButton.Click += catalogClearButton_Click;
        // 
        // catalogPageLayout
        // 
        catalogPageLayout.ColumnCount = 3;
        catalogPageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        catalogPageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogPageLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        catalogPageLayout.Controls.Add(previousPageButton, 0, 0);
        catalogPageLayout.Controls.Add(pageLabel, 1, 0);
        catalogPageLayout.Controls.Add(nextPageButton, 2, 0);
        catalogPageLayout.Dock = DockStyle.Fill;
        catalogPageLayout.Location = new Point(0, 40);
        catalogPageLayout.Margin = new Padding(0, 2, 0, 2);
        catalogPageLayout.Name = "catalogPageLayout";
        catalogPageLayout.RowCount = 1;
        catalogPageLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogPageLayout.Size = new Size(1008, 30);
        catalogPageLayout.TabIndex = 1;
        // 
        // previousPageButton
        // 
        previousPageButton.BackColor = Color.White;
        previousPageButton.Cursor = Cursors.Hand;
        previousPageButton.Dock = DockStyle.Fill;
        previousPageButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        previousPageButton.FlatStyle = FlatStyle.Flat;
        previousPageButton.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        previousPageButton.ForeColor = Color.FromArgb(51, 65, 85);
        previousPageButton.Location = new Point(0, 1);
        previousPageButton.Margin = new Padding(0, 1, 8, 1);
        previousPageButton.Name = "previousPageButton";
        previousPageButton.Size = new Size(106, 28);
        previousPageButton.TabIndex = 3;
        previousPageButton.Text = "Previous page";
        previousPageButton.UseVisualStyleBackColor = false;
        previousPageButton.Click += previousPageButton_Click;
        // 
        // pageLabel
        // 
        pageLabel.Dock = DockStyle.Fill;
        pageLabel.Font = new Font("Segoe UI", 8.75F);
        pageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        pageLabel.Location = new Point(118, 0);
        pageLabel.Margin = new Padding(4, 0, 4, 0);
        pageLabel.Name = "pageLabel";
        pageLabel.Size = new Size(782, 30);
        pageLabel.TabIndex = 4;
        pageLabel.Text = "Page 1 of 1";
        pageLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nextPageButton
        // 
        nextPageButton.BackColor = Color.White;
        nextPageButton.Cursor = Cursors.Hand;
        nextPageButton.Dock = DockStyle.Fill;
        nextPageButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        nextPageButton.FlatStyle = FlatStyle.Flat;
        nextPageButton.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        nextPageButton.ForeColor = Color.FromArgb(51, 65, 85);
        nextPageButton.Location = new Point(904, 1);
        nextPageButton.Margin = new Padding(0, 1, 0, 1);
        nextPageButton.Name = "nextPageButton";
        nextPageButton.Size = new Size(104, 28);
        nextPageButton.TabIndex = 4;
        nextPageButton.Text = "Next page";
        nextPageButton.UseVisualStyleBackColor = false;
        nextPageButton.Click += nextPageButton_Click;
        // 
        // catalogGrid
        // 
        catalogGrid.AllowUserToAddRows = false;
        catalogGrid.AllowUserToDeleteRows = false;
        catalogGrid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(251, 253, 255);
        catalogGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        catalogGrid.AutoGenerateColumns = false;
        catalogGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        catalogGrid.BackgroundColor = Color.White;
        catalogGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        catalogGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.Padding = new Padding(10, 7, 10, 7);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        catalogGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        catalogGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        catalogGrid.Columns.AddRange(new DataGridViewColumn[] { catalogViolationCodeColumn, catalogViolationNameColumn, catalogFineAmountColumn });
        catalogGrid.DataSource = catalogBindingSource;
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = SystemColors.Window;
        dataGridViewCellStyle4.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle4.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle4.Padding = new Padding(10, 5, 10, 5);
        dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
        catalogGrid.DefaultCellStyle = dataGridViewCellStyle4;
        catalogGrid.Dock = DockStyle.Fill;
        catalogGrid.EnableHeadersVisualStyles = false;
        catalogGrid.GridColor = Color.FromArgb(237, 242, 247);
        catalogGrid.Location = new Point(0, 76);
        catalogGrid.Margin = new Padding(0, 4, 0, 4);
        catalogGrid.MultiSelect = false;
        catalogGrid.Name = "catalogGrid";
        catalogGrid.ReadOnly = true;
        catalogGrid.RowHeadersVisible = false;
        catalogGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        catalogGrid.Size = new Size(1008, 135);
        catalogGrid.TabIndex = 5;
        catalogGrid.CurrentCellChanged += catalogGrid_SelectionChanged;
        catalogGrid.SelectionChanged += catalogGrid_SelectionChanged;
        // 
        // catalogViolationCodeColumn
        // 
        catalogViolationCodeColumn.DataPropertyName = "ViolationCode";
        catalogViolationCodeColumn.FillWeight = 20F;
        catalogViolationCodeColumn.HeaderText = "Code";
        catalogViolationCodeColumn.Name = "catalogViolationCodeColumn";
        catalogViolationCodeColumn.ReadOnly = true;
        catalogViolationCodeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // catalogViolationNameColumn
        // 
        catalogViolationNameColumn.DataPropertyName = "ViolationName";
        catalogViolationNameColumn.FillWeight = 62F;
        catalogViolationNameColumn.HeaderText = "Full violation / offense tier";
        catalogViolationNameColumn.Name = "catalogViolationNameColumn";
        catalogViolationNameColumn.ReadOnly = true;
        catalogViolationNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // catalogFineAmountColumn
        // 
        catalogFineAmountColumn.DataPropertyName = "FineAmount";
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle3.Format = "N2";
        catalogFineAmountColumn.DefaultCellStyle = dataGridViewCellStyle3;
        catalogFineAmountColumn.FillWeight = 18F;
        catalogFineAmountColumn.HeaderText = "Fine (PHP)";
        catalogFineAmountColumn.Name = "catalogFineAmountColumn";
        catalogFineAmountColumn.ReadOnly = true;
        catalogFineAmountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // catalogDetailsTextBox
        // 
        catalogDetailsTextBox.BackColor = Color.FromArgb(248, 250, 252);
        catalogDetailsTextBox.BorderStyle = BorderStyle.FixedSingle;
        catalogDetailsTextBox.Dock = DockStyle.Fill;
        catalogDetailsTextBox.Font = new Font("Segoe UI", 8.75F);
        catalogDetailsTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        catalogDetailsTextBox.Location = new Point(0, 217);
        catalogDetailsTextBox.Margin = new Padding(0, 2, 0, 4);
        catalogDetailsTextBox.Multiline = true;
        catalogDetailsTextBox.Name = "catalogDetailsTextBox";
        catalogDetailsTextBox.ReadOnly = true;
        catalogDetailsTextBox.ScrollBars = ScrollBars.Vertical;
        catalogDetailsTextBox.Size = new Size(1008, 66);
        catalogDetailsTextBox.TabIndex = 6;
        // 
        // addChargeButton
        // 
        addChargeButton.BackColor = Color.FromArgb(15, 39, 68);
        addChargeButton.Cursor = Cursors.Hand;
        addChargeButton.Dock = DockStyle.Fill;
        addChargeButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        addChargeButton.FlatStyle = FlatStyle.Flat;
        addChargeButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        addChargeButton.ForeColor = Color.White;
        addChargeButton.Location = new Point(0, 289);
        addChargeButton.Margin = new Padding(0, 2, 0, 4);
        addChargeButton.Name = "addChargeButton";
        addChargeButton.Size = new Size(1008, 32);
        addChargeButton.TabIndex = 7;
        addChargeButton.Text = "+ &Add selected violation";
        addChargeButton.UseVisualStyleBackColor = false;
        addChargeButton.Click += addChargeButton_Click;
        // 
        // chargesGrid
        // 
        chargesGrid.AllowUserToAddRows = false;
        chargesGrid.AllowUserToDeleteRows = false;
        chargesGrid.AllowUserToResizeRows = false;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(251, 253, 255);
        chargesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
        chargesGrid.AutoGenerateColumns = false;
        chargesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        chargesGrid.BackgroundColor = Color.White;
        chargesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        chargesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle6.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle6.Padding = new Padding(10, 7, 10, 7);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        chargesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
        chargesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        chargesGrid.Columns.AddRange(new DataGridViewColumn[] { chargeViolationCodeColumn, chargeViolationNameColumn, chargeFineAmountColumn });
        chargesGrid.DataSource = chargesBindingSource;
        dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle8.BackColor = SystemColors.Window;
        dataGridViewCellStyle8.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle8.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle8.Padding = new Padding(10, 5, 10, 5);
        dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
        chargesGrid.DefaultCellStyle = dataGridViewCellStyle8;
        chargesGrid.Dock = DockStyle.Fill;
        chargesGrid.EnableHeadersVisualStyles = false;
        chargesGrid.GridColor = Color.FromArgb(237, 242, 247);
        chargesGrid.Location = new Point(0, 329);
        chargesGrid.Margin = new Padding(0, 4, 0, 0);
        chargesGrid.MultiSelect = false;
        chargesGrid.Name = "chargesGrid";
        chargesGrid.ReadOnly = true;
        chargesGrid.RowHeadersVisible = false;
        chargesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        chargesGrid.Size = new Size(1008, 164);
        chargesGrid.TabIndex = 8;
        // 
        // chargeViolationCodeColumn
        // 
        chargeViolationCodeColumn.DataPropertyName = "ViolationCode";
        chargeViolationCodeColumn.FillWeight = 20F;
        chargeViolationCodeColumn.HeaderText = "Code";
        chargeViolationCodeColumn.Name = "chargeViolationCodeColumn";
        chargeViolationCodeColumn.ReadOnly = true;
        chargeViolationCodeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // chargeViolationNameColumn
        // 
        chargeViolationNameColumn.DataPropertyName = "ViolationName";
        chargeViolationNameColumn.FillWeight = 62F;
        chargeViolationNameColumn.HeaderText = "Selected charge / offense tier";
        chargeViolationNameColumn.Name = "chargeViolationNameColumn";
        chargeViolationNameColumn.ReadOnly = true;
        chargeViolationNameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // chargeFineAmountColumn
        // 
        chargeFineAmountColumn.DataPropertyName = "FineAmount";
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle7.Format = "N2";
        chargeFineAmountColumn.DefaultCellStyle = dataGridViewCellStyle7;
        chargeFineAmountColumn.FillWeight = 18F;
        chargeFineAmountColumn.HeaderText = "Fine (PHP)";
        chargeFineAmountColumn.Name = "chargeFineAmountColumn";
        chargeFineAmountColumn.ReadOnly = true;
        chargeFineAmountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // chargeActionsLayout
        // 
        chargeActionsLayout.BackColor = Color.FromArgb(248, 250, 252);
        chargeActionsLayout.ColumnCount = 2;
        chargeActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chargeActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
        chargeActionsLayout.Controls.Add(totalLabel, 0, 0);
        chargeActionsLayout.Controls.Add(removeChargeButton, 1, 0);
        chargeActionsLayout.Dock = DockStyle.Fill;
        chargeActionsLayout.Location = new Point(0, 493);
        chargeActionsLayout.Margin = new Padding(0);
        chargeActionsLayout.Name = "chargeActionsLayout";
        chargeActionsLayout.Padding = new Padding(12, 4, 8, 4);
        chargeActionsLayout.RowCount = 1;
        chargeActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chargeActionsLayout.Size = new Size(1008, 42);
        chargeActionsLayout.TabIndex = 9;
        // 
        // totalLabel
        // 
        totalLabel.Dock = DockStyle.Fill;
        totalLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        totalLabel.ForeColor = Color.FromArgb(15, 39, 68);
        totalLabel.Location = new Point(12, 4);
        totalLabel.Margin = new Padding(0);
        totalLabel.Name = "totalLabel";
        totalLabel.Size = new Size(778, 34);
        totalLabel.TabIndex = 0;
        totalLabel.Text = "Total fine: PHP 0.00 (0 charges)";
        totalLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // removeChargeButton
        // 
        removeChargeButton.BackColor = Color.White;
        removeChargeButton.Cursor = Cursors.Hand;
        removeChargeButton.Dock = DockStyle.Fill;
        removeChargeButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        removeChargeButton.FlatStyle = FlatStyle.Flat;
        removeChargeButton.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        removeChargeButton.ForeColor = Color.FromArgb(185, 28, 28);
        removeChargeButton.Location = new Point(798, 5);
        removeChargeButton.Margin = new Padding(8, 1, 0, 1);
        removeChargeButton.Name = "removeChargeButton";
        removeChargeButton.Size = new Size(202, 32);
        removeChargeButton.TabIndex = 9;
        removeChargeButton.Text = "&Remove selected charge";
        removeChargeButton.UseVisualStyleBackColor = false;
        removeChargeButton.Click += removeChargeButton_Click;
        // 
        // catalogNoticeLabel
        // 
        catalogNoticeLabel.Dock = DockStyle.Fill;
        catalogNoticeLabel.Font = new Font("Segoe UI", 8.25F);
        catalogNoticeLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogNoticeLabel.Location = new Point(0, 539);
        catalogNoticeLabel.Margin = new Padding(0, 4, 0, 0);
        catalogNoticeLabel.Name = "catalogNoticeLabel";
        catalogNoticeLabel.Size = new Size(1008, 21);
        catalogNoticeLabel.TabIndex = 10;
        catalogNoticeLabel.Text = "Search by code/name. Select offense tiers manually. Catalog amounts are coursework references, not verified official penalties.";
        catalogNoticeLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // photoTab
        // 
        photoTab.BackColor = Color.FromArgb(244, 247, 250);
        photoTab.Controls.Add(photoCardPanel);
        photoTab.Location = new Point(4, 36);
        photoTab.Name = "photoTab";
        photoTab.Padding = new Padding(10, 12, 10, 12);
        photoTab.Size = new Size(1060, 608);
        photoTab.TabIndex = 3;
        photoTab.Text = "4 · Photo (optional)";
        // 
        // photoCardPanel
        // 
        photoCardPanel.BackColor = Color.White;
        photoCardPanel.Controls.Add(photoLayout);
        photoCardPanel.Controls.Add(photoHeaderLabel);
        photoCardPanel.Dock = DockStyle.Fill;
        photoCardPanel.Location = new Point(10, 12);
        photoCardPanel.Name = "photoCardPanel";
        photoCardPanel.Padding = new Padding(18, 12, 18, 14);
        photoCardPanel.Size = new Size(1040, 584);
        photoCardPanel.TabIndex = 0;
        // 
        // photoLayout
        // 
        photoLayout.BackColor = Color.White;
        photoLayout.ColumnCount = 1;
        photoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        photoLayout.Controls.Add(photoHelpLabel, 0, 0);
        photoLayout.Controls.Add(photoActionsLayout, 0, 1);
        photoLayout.Controls.Add(photoDetailsLabel, 0, 2);
        photoLayout.Controls.Add(photoPictureBox, 0, 3);
        photoLayout.Controls.Add(photoStatusLabel, 0, 4);
        photoLayout.Dock = DockStyle.Fill;
        photoLayout.Location = new Point(18, 36);
        photoLayout.Name = "photoLayout";
        photoLayout.RowCount = 5;
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        photoLayout.Size = new Size(1004, 534);
        photoLayout.TabIndex = 0;
        // 
        // photoHelpLabel
        // 
        photoHelpLabel.Dock = DockStyle.Fill;
        photoHelpLabel.Font = new Font("Segoe UI", 8.75F);
        photoHelpLabel.ForeColor = Color.FromArgb(82, 102, 122);
        photoHelpLabel.Location = new Point(3, 0);
        photoHelpLabel.Name = "photoHelpLabel";
        photoHelpLabel.Size = new Size(998, 32);
        photoHelpLabel.TabIndex = 0;
        photoHelpLabel.Text = "Optional: one JPEG or PNG, up to 5 MiB (5,242,880 bytes), 25 million pixels and 10,000 pixels per dimension.";
        photoHelpLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // photoActionsLayout
        // 
        photoActionsLayout.ColumnCount = 4;
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 184F));
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
        photoActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        photoActionsLayout.Controls.Add(choosePhotoButton, 0, 0);
        photoActionsLayout.Controls.Add(removePhotoButton, 1, 0);
        photoActionsLayout.Controls.Add(checkPhotoButton, 2, 0);
        photoActionsLayout.Dock = DockStyle.Fill;
        photoActionsLayout.Location = new Point(0, 34);
        photoActionsLayout.Margin = new Padding(0, 2, 0, 2);
        photoActionsLayout.Name = "photoActionsLayout";
        photoActionsLayout.RowCount = 1;
        photoActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        photoActionsLayout.Size = new Size(1004, 38);
        photoActionsLayout.TabIndex = 1;
        // 
        // choosePhotoButton
        // 
        choosePhotoButton.BackColor = Color.FromArgb(15, 39, 68);
        choosePhotoButton.Cursor = Cursors.Hand;
        choosePhotoButton.Dock = DockStyle.Fill;
        choosePhotoButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        choosePhotoButton.FlatStyle = FlatStyle.Flat;
        choosePhotoButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        choosePhotoButton.ForeColor = Color.White;
        choosePhotoButton.Location = new Point(0, 2);
        choosePhotoButton.Margin = new Padding(0, 2, 8, 2);
        choosePhotoButton.Name = "choosePhotoButton";
        choosePhotoButton.Size = new Size(176, 34);
        choosePhotoButton.TabIndex = 0;
        choosePhotoButton.Text = "Choose / &replace photo";
        choosePhotoButton.UseVisualStyleBackColor = false;
        choosePhotoButton.Click += choosePhotoButton_Click;
        // 
        // removePhotoButton
        // 
        removePhotoButton.BackColor = Color.White;
        removePhotoButton.Cursor = Cursors.Hand;
        removePhotoButton.Dock = DockStyle.Fill;
        removePhotoButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        removePhotoButton.FlatStyle = FlatStyle.Flat;
        removePhotoButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        removePhotoButton.ForeColor = Color.FromArgb(51, 65, 85);
        removePhotoButton.Location = new Point(184, 2);
        removePhotoButton.Margin = new Padding(0, 2, 8, 2);
        removePhotoButton.Name = "removePhotoButton";
        removePhotoButton.Size = new Size(136, 34);
        removePhotoButton.TabIndex = 1;
        removePhotoButton.Text = "Re&move photo";
        removePhotoButton.UseVisualStyleBackColor = false;
        removePhotoButton.Click += removePhotoButton_Click;
        // 
        // checkPhotoButton
        // 
        checkPhotoButton.BackColor = Color.White;
        checkPhotoButton.Cursor = Cursors.Hand;
        checkPhotoButton.Dock = DockStyle.Fill;
        checkPhotoButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        checkPhotoButton.FlatStyle = FlatStyle.Flat;
        checkPhotoButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        checkPhotoButton.ForeColor = Color.FromArgb(15, 39, 68);
        checkPhotoButton.Location = new Point(328, 2);
        checkPhotoButton.Margin = new Padding(0, 2, 0, 2);
        checkPhotoButton.Name = "checkPhotoButton";
        checkPhotoButton.Size = new Size(144, 34);
        checkPhotoButton.TabIndex = 2;
        checkPhotoButton.Text = "Check &photo";
        checkPhotoButton.UseVisualStyleBackColor = false;
        checkPhotoButton.Click += checkPhotoButton_Click;
        // 
        // photoDetailsLabel
        // 
        photoDetailsLabel.BackColor = Color.FromArgb(248, 250, 252);
        photoDetailsLabel.Dock = DockStyle.Fill;
        photoDetailsLabel.Font = new Font("Segoe UI", 8.75F);
        photoDetailsLabel.ForeColor = Color.FromArgb(51, 65, 85);
        photoDetailsLabel.Location = new Point(0, 78);
        photoDetailsLabel.Margin = new Padding(0, 4, 0, 4);
        photoDetailsLabel.Name = "photoDetailsLabel";
        photoDetailsLabel.Padding = new Padding(10, 2, 10, 2);
        photoDetailsLabel.Size = new Size(1004, 36);
        photoDetailsLabel.TabIndex = 2;
        photoDetailsLabel.Text = "No photograph selected.";
        photoDetailsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // photoPictureBox
        // 
        photoPictureBox.BackColor = Color.FromArgb(248, 250, 252);
        photoPictureBox.Dock = DockStyle.Fill;
        photoPictureBox.Location = new Point(0, 122);
        photoPictureBox.Margin = new Padding(0, 4, 0, 4);
        photoPictureBox.Name = "photoPictureBox";
        photoPictureBox.Size = new Size(1004, 374);
        photoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        photoPictureBox.TabIndex = 3;
        photoPictureBox.TabStop = false;
        // 
        // photoStatusLabel
        // 
        photoStatusLabel.Dock = DockStyle.Fill;
        photoStatusLabel.Font = new Font("Segoe UI", 8.75F);
        photoStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        photoStatusLabel.Location = new Point(3, 500);
        photoStatusLabel.Name = "photoStatusLabel";
        photoStatusLabel.Size = new Size(998, 34);
        photoStatusLabel.TabIndex = 4;
        photoStatusLabel.Text = "A ticket can be saved without a photograph.";
        photoStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // photoHeaderLabel
        // 
        photoHeaderLabel.Dock = DockStyle.Top;
        photoHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        photoHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        photoHeaderLabel.Location = new Point(18, 12);
        photoHeaderLabel.Name = "photoHeaderLabel";
        photoHeaderLabel.Size = new Size(1004, 24);
        photoHeaderLabel.TabIndex = 1;
        photoHeaderLabel.Text = "EVIDENCE PHOTOGRAPH UPLOAD && VERIFICATION";
        photoHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // reviewTab
        // 
        reviewTab.BackColor = Color.FromArgb(244, 247, 250);
        reviewTab.Controls.Add(reviewCardPanel);
        reviewTab.Location = new Point(4, 36);
        reviewTab.Name = "reviewTab";
        reviewTab.Padding = new Padding(10, 12, 10, 12);
        reviewTab.Size = new Size(1060, 608);
        reviewTab.TabIndex = 4;
        reviewTab.Text = "5 · Review & Save";
        // 
        // reviewCardPanel
        // 
        reviewCardPanel.BackColor = Color.White;
        reviewCardPanel.Controls.Add(reviewLayout);
        reviewCardPanel.Controls.Add(reviewHeaderLabel);
        reviewCardPanel.Dock = DockStyle.Fill;
        reviewCardPanel.Location = new Point(10, 12);
        reviewCardPanel.Name = "reviewCardPanel";
        reviewCardPanel.Padding = new Padding(18, 12, 18, 14);
        reviewCardPanel.Size = new Size(1040, 584);
        reviewCardPanel.TabIndex = 0;
        // 
        // reviewLayout
        // 
        reviewLayout.BackColor = Color.White;
        reviewLayout.ColumnCount = 1;
        reviewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        reviewLayout.Controls.Add(reviewTextBox, 0, 0);
        reviewLayout.Controls.Add(reviewPhotoPictureBox, 0, 1);
        reviewLayout.Controls.Add(saveLayout, 0, 2);
        reviewLayout.Dock = DockStyle.Fill;
        reviewLayout.Location = new Point(18, 36);
        reviewLayout.Name = "reviewLayout";
        reviewLayout.RowCount = 3;
        reviewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        reviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
        reviewLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        reviewLayout.Size = new Size(1004, 534);
        reviewLayout.TabIndex = 0;
        // 
        // reviewTextBox
        // 
        reviewTextBox.BackColor = Color.White;
        reviewTextBox.BorderStyle = BorderStyle.None;
        reviewTextBox.Dock = DockStyle.Fill;
        reviewTextBox.Font = new Font("Segoe UI", 9.5F);
        reviewTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        reviewTextBox.Location = new Point(0, 4);
        reviewTextBox.Margin = new Padding(0, 4, 20, 4);
        reviewTextBox.Multiline = true;
        reviewTextBox.Name = "reviewTextBox";
        reviewTextBox.ReadOnly = true;
        reviewTextBox.ScrollBars = ScrollBars.Vertical;
        reviewTextBox.Size = new Size(984, 480);
        reviewTextBox.TabIndex = 0;
        // 
        // reviewPhotoPictureBox
        // 
        reviewPhotoPictureBox.BackColor = Color.FromArgb(248, 250, 252);
        reviewPhotoPictureBox.Dock = DockStyle.Fill;
        reviewPhotoPictureBox.Location = new Point(0, 492);
        reviewPhotoPictureBox.Margin = new Padding(0, 4, 0, 4);
        reviewPhotoPictureBox.Name = "reviewPhotoPictureBox";
        reviewPhotoPictureBox.Size = new Size(1004, 1);
        reviewPhotoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        reviewPhotoPictureBox.TabIndex = 1;
        reviewPhotoPictureBox.TabStop = false;
        reviewPhotoPictureBox.Visible = false;
        // 
        // saveLayout
        // 
        saveLayout.ColumnCount = 3;
        saveLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        saveLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 184F));
        saveLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
        saveLayout.Controls.Add(checkSavedButton, 1, 0);
        saveLayout.Controls.Add(saveButton, 2, 0);
        saveLayout.Dock = DockStyle.Fill;
        saveLayout.Location = new Point(0, 494);
        saveLayout.Margin = new Padding(0, 6, 0, 0);
        saveLayout.Name = "saveLayout";
        saveLayout.RowCount = 1;
        saveLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        saveLayout.Size = new Size(1004, 40);
        saveLayout.TabIndex = 2;
        // 
        // checkSavedButton
        // 
        checkSavedButton.BackColor = Color.White;
        checkSavedButton.Cursor = Cursors.Hand;
        checkSavedButton.Dock = DockStyle.Fill;
        checkSavedButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        checkSavedButton.FlatStyle = FlatStyle.Flat;
        checkSavedButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        checkSavedButton.ForeColor = Color.FromArgb(15, 39, 68);
        checkSavedButton.Location = new Point(680, 2);
        checkSavedButton.Margin = new Padding(0, 2, 8, 2);
        checkSavedButton.Name = "checkSavedButton";
        checkSavedButton.Size = new Size(176, 36);
        checkSavedButton.TabIndex = 1;
        checkSavedButton.Text = "Check saved &ticket";
        checkSavedButton.UseVisualStyleBackColor = false;
        checkSavedButton.Click += checkSavedButton_Click;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(15, 39, 68);
        saveButton.Cursor = Cursors.Hand;
        saveButton.Dock = DockStyle.Fill;
        saveButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(864, 2);
        saveButton.Margin = new Padding(0, 2, 0, 2);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(140, 36);
        saveButton.TabIndex = 2;
        saveButton.Text = "&Save ticket";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += saveButton_Click;
        // 
        // reviewHeaderLabel
        // 
        reviewHeaderLabel.Dock = DockStyle.Top;
        reviewHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        reviewHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        reviewHeaderLabel.Location = new Point(18, 12);
        reviewHeaderLabel.Name = "reviewHeaderLabel";
        reviewHeaderLabel.Size = new Size(1004, 24);
        reviewHeaderLabel.TabIndex = 1;
        reviewHeaderLabel.Text = "CITATION SUMMARY, VALIDATION && SUBMISSION";
        reviewHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // statusLabel
        // 
        statusLabel.AutoEllipsis = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 8.75F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(26, 732);
        statusLabel.Margin = new Padding(0, 4, 0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1068, 28);
        statusLabel.TabIndex = 2;
        statusLabel.Text = "Choose existing records and review the ticket before saving.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // footerLayout
        // 
        footerLayout.BackColor = Color.FromArgb(244, 247, 250);
        footerLayout.ColumnCount = 4;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 134F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        footerLayout.Controls.Add(backButton, 1, 0);
        footerLayout.Controls.Add(nextButton, 2, 0);
        footerLayout.Controls.Add(cancelButton, 3, 0);
        footerLayout.Dock = DockStyle.Fill;
        footerLayout.Location = new Point(26, 760);
        footerLayout.Margin = new Padding(0);
        footerLayout.Name = "footerLayout";
        footerLayout.Padding = new Padding(0, 6, 0, 2);
        footerLayout.RowCount = 1;
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        footerLayout.Size = new Size(1068, 46);
        footerLayout.TabIndex = 3;
        // 
        // backButton
        // 
        backButton.BackColor = Color.White;
        backButton.Cursor = Cursors.Hand;
        backButton.Dock = DockStyle.Fill;
        backButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        backButton.FlatStyle = FlatStyle.Flat;
        backButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        backButton.ForeColor = Color.FromArgb(15, 39, 68);
        backButton.Location = new Point(706, 6);
        backButton.Margin = new Padding(0, 0, 8, 0);
        backButton.Name = "backButton";
        backButton.Size = new Size(106, 38);
        backButton.TabIndex = 0;
        backButton.Text = "&Previous";
        backButton.UseVisualStyleBackColor = false;
        backButton.Click += backButton_Click;
        // 
        // nextButton
        // 
        nextButton.BackColor = Color.FromArgb(15, 39, 68);
        nextButton.Cursor = Cursors.Hand;
        nextButton.Dock = DockStyle.Fill;
        nextButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        nextButton.FlatStyle = FlatStyle.Flat;
        nextButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        nextButton.ForeColor = Color.White;
        nextButton.Location = new Point(820, 6);
        nextButton.Margin = new Padding(0, 0, 8, 0);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(126, 38);
        nextButton.TabIndex = 1;
        nextButton.Text = "&Next";
        nextButton.UseVisualStyleBackColor = false;
        nextButton.Click += nextButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = Color.White;
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.Dock = DockStyle.Fill;
        cancelButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        cancelButton.ForeColor = Color.FromArgb(51, 65, 85);
        cancelButton.Location = new Point(954, 6);
        cancelButton.Margin = new Padding(0);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(114, 38);
        cancelButton.TabIndex = 2;
        cancelButton.Text = "&Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.Click += cancelButton_Click;
        // 
        // TicketEditForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        ClientSize = new Size(1120, 820);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 39, 68);
        MinimumSize = new Size(980, 760);
        Name = "TicketEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Manila-TMO — Ticket Entry";
        ((System.ComponentModel.ISupportInitialize)catalogBindingSource).EndInit();
        ((System.ComponentModel.ISupportInitialize)chargesBindingSource).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        rootLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerTitlePanel.ResumeLayout(false);
        headerTitlePanel.PerformLayout();
        tabs.ResumeLayout(false);
        peopleTab.ResumeLayout(false);
        peopleCardPanel.ResumeLayout(false);
        peopleLayout.ResumeLayout(false);
        peopleLayout.PerformLayout();
        placeTab.ResumeLayout(false);
        placeCardPanel.ResumeLayout(false);
        placeLayout.ResumeLayout(false);
        placeLayout.PerformLayout();
        flagsLayout.ResumeLayout(false);
        flagsLayout.PerformLayout();
        chargesTab.ResumeLayout(false);
        chargesCardPanel.ResumeLayout(false);
        chargesLayout.ResumeLayout(false);
        chargesLayout.PerformLayout();
        catalogSearchLayout.ResumeLayout(false);
        catalogSearchLayout.PerformLayout();
        catalogPageLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)catalogGrid).EndInit();
        ((System.ComponentModel.ISupportInitialize)chargesGrid).EndInit();
        chargeActionsLayout.ResumeLayout(false);
        photoTab.ResumeLayout(false);
        photoCardPanel.ResumeLayout(false);
        photoLayout.ResumeLayout(false);
        photoActionsLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).EndInit();
        reviewTab.ResumeLayout(false);
        reviewCardPanel.ResumeLayout(false);
        reviewLayout.ResumeLayout(false);
        reviewLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)reviewPhotoPictureBox).EndInit();
        saveLayout.ResumeLayout(false);
        footerLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
