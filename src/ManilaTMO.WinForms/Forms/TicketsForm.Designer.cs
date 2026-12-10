#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class TicketsForm
{
    private System.ComponentModel.IContainer? components;
    private BindingSource ticketsBindingSource = null!;
    private ErrorProvider errors = null!;
    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Panel headerTitlePanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Panel filterCardPanel = null!;
    private Label filterHeaderLabel = null!;
    private TableLayoutPanel filterLayout = null!;
    private Label numberLabel = null!;
    private Label violationLabel = null!;
    private Label dateLabel = null!;
    private Label locationLabel = null!;
    private TextBox ticketNumberTextBox = null!;
    private TextBox violationTextBox = null!;
    private TextBox locationTextBox = null!;
    private DateTimePicker incidentDatePicker = null!;
    private TableLayoutPanel toolbarLayout = null!;
    private FlowLayoutPanel actionsLayout = null!;
    private FlowLayoutPanel recordActionsLayout = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;
    private Button refreshButton = null!;
    private Button viewButton = null!;
    private Button newButton = null!;
    private Button editButton = null!;
    private Button deleteButton = null!;
    private Button closeButton = null!;
    private Button previousButton = null!;
    private Button nextButton = null!;
    private DataGridView grid = null!;
    private TableLayoutPanel footerLayout = null!;
    private FlowLayoutPanel pagingLayout = null!;
    private Label pageLabel = null!;
    private Label statusLabel = null!;
    private DataGridViewTextBoxColumn ticketColumn = null!;
    private DataGridViewTextBoxColumn dateColumn = null!;
    private DataGridViewTextBoxColumn driverColumn = null!;
    private DataGridViewTextBoxColumn licenseColumn = null!;
    private DataGridViewTextBoxColumn plateColumn = null!;
    private DataGridViewTextBoxColumn enforcerColumn = null!;
    private DataGridViewTextBoxColumn locationColumn = null!;
    private DataGridViewTextBoxColumn countColumn = null!;
    private DataGridViewTextBoxColumn fineColumn = null!;
    private DataGridViewTextBoxColumn encoderColumn = null!;
    private DataGridViewTextBoxColumn encodedColumn = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        ticketsBindingSource = new BindingSource(components);
        errors = new ErrorProvider(components);
        rootLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        headerTitlePanel = new Panel();
        headerAccentBar = new Panel();
        closeButton = new Button();
        titleLabel = new Label();
        subtitleLabel = new Label();
        filterCardPanel = new Panel();
        filterLayout = new TableLayoutPanel();
        numberLabel = new Label();
        ticketNumberTextBox = new TextBox();
        violationLabel = new Label();
        violationTextBox = new TextBox();
        dateLabel = new Label();
        incidentDatePicker = new DateTimePicker();
        locationLabel = new Label();
        locationTextBox = new TextBox();
        filterHeaderLabel = new Label();
        toolbarLayout = new TableLayoutPanel();
        actionsLayout = new FlowLayoutPanel();
        searchButton = new Button();
        clearButton = new Button();
        refreshButton = new Button();
        recordActionsLayout = new FlowLayoutPanel();
        newButton = new Button();
        deleteButton = new Button();
        editButton = new Button();
        viewButton = new Button();
        grid = new DataGridView();
        ticketColumn = new DataGridViewTextBoxColumn();
        dateColumn = new DataGridViewTextBoxColumn();
        driverColumn = new DataGridViewTextBoxColumn();
        licenseColumn = new DataGridViewTextBoxColumn();
        plateColumn = new DataGridViewTextBoxColumn();
        enforcerColumn = new DataGridViewTextBoxColumn();
        locationColumn = new DataGridViewTextBoxColumn();
        countColumn = new DataGridViewTextBoxColumn();
        fineColumn = new DataGridViewTextBoxColumn();
        encoderColumn = new DataGridViewTextBoxColumn();
        encodedColumn = new DataGridViewTextBoxColumn();
        footerLayout = new TableLayoutPanel();
        pagingLayout = new FlowLayoutPanel();
        previousButton = new Button();
        nextButton = new Button();
        pageLabel = new Label();
        statusLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)ticketsBindingSource).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errors).BeginInit();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitlePanel.SuspendLayout();
        filterCardPanel.SuspendLayout();
        filterLayout.SuspendLayout();
        toolbarLayout.SuspendLayout();
        actionsLayout.SuspendLayout();
        recordActionsLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        footerLayout.SuspendLayout();
        pagingLayout.SuspendLayout();
        SuspendLayout();
        // 
        // ticketsBindingSource
        // 
        ticketsBindingSource.DataSource = typeof(Models.TicketListRow);
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(filterCardPanel, 0, 1);
        rootLayout.Controls.Add(toolbarLayout, 0, 2);
        rootLayout.Controls.Add(grid, 0, 3);
        rootLayout.Controls.Add(footerLayout, 0, 4);
        rootLayout.Controls.Add(statusLabel, 0, 5);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 18, 26, 14);
        rootLayout.RowCount = 6;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        rootLayout.Size = new Size(1180, 720);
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
        headerLayout.Size = new Size(1128, 54);
        headerLayout.TabIndex = 0;
        // 
        // headerTitlePanel
        // 
        headerTitlePanel.BackColor = Color.Transparent;
        headerTitlePanel.Controls.Add(headerAccentBar);
        headerTitlePanel.Controls.Add(closeButton);
        headerTitlePanel.Controls.Add(titleLabel);
        headerTitlePanel.Controls.Add(subtitleLabel);
        headerTitlePanel.Dock = DockStyle.Fill;
        headerTitlePanel.Location = new Point(0, 0);
        headerTitlePanel.Margin = new Padding(0);
        headerTitlePanel.Name = "headerTitlePanel";
        headerTitlePanel.Size = new Size(1128, 54);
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
        // closeButton
        // 
        closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        closeButton.BackColor = Color.White;
        closeButton.Cursor = Cursors.Hand;
        closeButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        closeButton.ForeColor = Color.FromArgb(51, 65, 85);
        closeButton.Location = new Point(1006, 6);
        closeButton.Margin = new Padding(0);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(114, 38);
        closeButton.TabIndex = 1;
        closeButton.Text = "&Close";
        closeButton.UseVisualStyleBackColor = false;
        closeButton.Click += closeButton_Click;
        // 
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        titleLabel.Location = new Point(14, 1);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(330, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Driver Violations & Tickets";
        titleLabel.UseMnemonic = false;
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
        subtitleLabel.Text = "MANILA-TMO  •  Citation Registry, Violation Lookup & Audit Records";
        subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        subtitleLabel.UseMnemonic = false;
        // 
        // filterCardPanel
        // 
        filterCardPanel.BackColor = Color.White;
        filterCardPanel.Controls.Add(filterLayout);
        filterCardPanel.Controls.Add(filterHeaderLabel);
        filterCardPanel.Dock = DockStyle.Fill;
        filterCardPanel.Location = new Point(26, 80);
        filterCardPanel.Margin = new Padding(0, 0, 0, 8);
        filterCardPanel.Name = "filterCardPanel";
        filterCardPanel.Padding = new Padding(16, 10, 16, 10);
        filterCardPanel.Size = new Size(1128, 110);
        filterCardPanel.TabIndex = 1;
        // 
        // filterLayout
        // 
        filterLayout.BackColor = Color.White;
        filterLayout.ColumnCount = 4;
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        filterLayout.Controls.Add(numberLabel, 0, 0);
        filterLayout.Controls.Add(ticketNumberTextBox, 1, 0);
        filterLayout.Controls.Add(violationLabel, 2, 0);
        filterLayout.Controls.Add(violationTextBox, 3, 0);
        filterLayout.Controls.Add(dateLabel, 0, 1);
        filterLayout.Controls.Add(incidentDatePicker, 1, 1);
        filterLayout.Controls.Add(locationLabel, 2, 1);
        filterLayout.Controls.Add(locationTextBox, 3, 1);
        filterLayout.Dock = DockStyle.Fill;
        filterLayout.Location = new Point(16, 30);
        filterLayout.Name = "filterLayout";
        filterLayout.Padding = new Padding(0, 4, 0, 0);
        filterLayout.RowCount = 2;
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        filterLayout.Size = new Size(1096, 70);
        filterLayout.TabIndex = 0;
        // 
        // numberLabel
        // 
        numberLabel.Dock = DockStyle.Fill;
        numberLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        numberLabel.ForeColor = Color.FromArgb(51, 65, 85);
        numberLabel.Location = new Point(0, 6);
        numberLabel.Margin = new Padding(0, 2, 8, 2);
        numberLabel.Name = "numberLabel";
        numberLabel.Size = new Size(152, 29);
        numberLabel.TabIndex = 0;
        numberLabel.Text = "Ticket number (exact)";
        numberLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // ticketNumberTextBox
        // 
        ticketNumberTextBox.Dock = DockStyle.Fill;
        ticketNumberTextBox.Font = new Font("Segoe UI", 9.5F);
        ticketNumberTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        ticketNumberTextBox.Location = new Point(160, 8);
        ticketNumberTextBox.Margin = new Padding(0, 4, 24, 4);
        ticketNumberTextBox.MaxLength = 40;
        ticketNumberTextBox.Name = "ticketNumberTextBox";
        ticketNumberTextBox.Size = new Size(316, 24);
        ticketNumberTextBox.TabIndex = 0;
        ticketNumberTextBox.TextChanged += FilterChanged;
        // 
        // violationLabel
        // 
        violationLabel.Dock = DockStyle.Fill;
        violationLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        violationLabel.ForeColor = Color.FromArgb(51, 65, 85);
        violationLabel.Location = new Point(500, 6);
        violationLabel.Margin = new Padding(0, 2, 8, 2);
        violationLabel.Name = "violationLabel";
        violationLabel.Size = new Size(187, 29);
        violationLabel.TabIndex = 1;
        violationLabel.Text = "Charged Violation ID";
        violationLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // violationTextBox
        // 
        violationTextBox.Dock = DockStyle.Fill;
        violationTextBox.Font = new Font("Segoe UI", 9.5F);
        violationTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        violationTextBox.Location = new Point(695, 8);
        violationTextBox.Margin = new Padding(0, 4, 22, 4);
        violationTextBox.MaxLength = 10;
        violationTextBox.Name = "violationTextBox";
        violationTextBox.Size = new Size(379, 24);
        violationTextBox.TabIndex = 1;
        violationTextBox.TextChanged += FilterChanged;
        // 
        // dateLabel
        // 
        dateLabel.Dock = DockStyle.Fill;
        dateLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        dateLabel.ForeColor = Color.FromArgb(51, 65, 85);
        dateLabel.Location = new Point(0, 39);
        dateLabel.Margin = new Padding(0, 2, 8, 2);
        dateLabel.Name = "dateLabel";
        dateLabel.Size = new Size(152, 29);
        dateLabel.TabIndex = 2;
        dateLabel.Text = "Incident date (optional)";
        dateLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // incidentDatePicker
        // 
        incidentDatePicker.Checked = false;
        incidentDatePicker.CustomFormat = "dd MMM yyyy";
        incidentDatePicker.Dock = DockStyle.Fill;
        incidentDatePicker.Font = new Font("Segoe UI", 9.5F);
        incidentDatePicker.Format = DateTimePickerFormat.Custom;
        incidentDatePicker.Location = new Point(160, 41);
        incidentDatePicker.Margin = new Padding(0, 4, 24, 4);
        incidentDatePicker.Name = "incidentDatePicker";
        incidentDatePicker.ShowCheckBox = true;
        incidentDatePicker.Size = new Size(316, 24);
        incidentDatePicker.TabIndex = 2;
        incidentDatePicker.ValueChanged += FilterChanged;
        // 
        // locationLabel
        // 
        locationLabel.Dock = DockStyle.Fill;
        locationLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        locationLabel.ForeColor = Color.FromArgb(51, 65, 85);
        locationLabel.Location = new Point(500, 39);
        locationLabel.Margin = new Padding(0, 2, 8, 2);
        locationLabel.Name = "locationLabel";
        locationLabel.Size = new Size(187, 29);
        locationLabel.TabIndex = 3;
        locationLabel.Text = "Barangay / street / landmark";
        locationLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // locationTextBox
        // 
        locationTextBox.Dock = DockStyle.Fill;
        locationTextBox.Font = new Font("Segoe UI", 9.5F);
        locationTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        locationTextBox.Location = new Point(695, 41);
        locationTextBox.Margin = new Padding(0, 4, 22, 4);
        locationTextBox.MaxLength = 200;
        locationTextBox.Name = "locationTextBox";
        locationTextBox.Size = new Size(379, 24);
        locationTextBox.TabIndex = 3;
        locationTextBox.TextChanged += FilterChanged;
        // 
        // filterHeaderLabel
        // 
        filterHeaderLabel.Dock = DockStyle.Top;
        filterHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        filterHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        filterHeaderLabel.Location = new Point(16, 10);
        filterHeaderLabel.Name = "filterHeaderLabel";
        filterHeaderLabel.Size = new Size(1096, 20);
        filterHeaderLabel.TabIndex = 1;
        filterHeaderLabel.Text = "SEARCH & FILTER CITATION RECORDS";
        filterHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
        filterHeaderLabel.UseMnemonic = false;
        // 
        // toolbarLayout
        // 
        toolbarLayout.ColumnCount = 2;
        toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        toolbarLayout.Controls.Add(actionsLayout, 0, 0);
        toolbarLayout.Controls.Add(recordActionsLayout, 1, 0);
        toolbarLayout.Dock = DockStyle.Fill;
        toolbarLayout.Location = new Point(26, 198);
        toolbarLayout.Margin = new Padding(0, 0, 0, 8);
        toolbarLayout.Name = "toolbarLayout";
        toolbarLayout.RowCount = 1;
        toolbarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        toolbarLayout.Size = new Size(1128, 40);
        toolbarLayout.TabIndex = 1;
        // 
        // actionsLayout
        // 
        actionsLayout.Controls.Add(searchButton);
        actionsLayout.Controls.Add(clearButton);
        actionsLayout.Controls.Add(refreshButton);
        actionsLayout.Dock = DockStyle.Fill;
        actionsLayout.Location = new Point(0, 0);
        actionsLayout.Margin = new Padding(0);
        actionsLayout.Name = "actionsLayout";
        actionsLayout.Size = new Size(507, 40);
        actionsLayout.TabIndex = 0;
        actionsLayout.WrapContents = false;
        // 
        // searchButton
        // 
        searchButton.BackColor = Color.FromArgb(15, 39, 68);
        searchButton.Cursor = Cursors.Hand;
        searchButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        searchButton.FlatStyle = FlatStyle.Flat;
        searchButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        searchButton.ForeColor = Color.White;
        searchButton.Location = new Point(0, 2);
        searchButton.Margin = new Padding(0, 2, 8, 2);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(102, 34);
        searchButton.TabIndex = 0;
        searchButton.Text = "&Search";
        searchButton.UseVisualStyleBackColor = false;
        searchButton.Click += searchButton_Click;
        // 
        // clearButton
        // 
        clearButton.BackColor = Color.White;
        clearButton.Cursor = Cursors.Hand;
        clearButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        clearButton.ForeColor = Color.FromArgb(51, 65, 85);
        clearButton.Location = new Point(110, 2);
        clearButton.Margin = new Padding(0, 2, 8, 2);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(92, 34);
        clearButton.TabIndex = 1;
        clearButton.Text = "C&lear";
        clearButton.UseVisualStyleBackColor = false;
        clearButton.Click += clearButton_Click;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.White;
        refreshButton.Cursor = Cursors.Hand;
        refreshButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        refreshButton.ForeColor = Color.FromArgb(51, 65, 85);
        refreshButton.Location = new Point(210, 2);
        refreshButton.Margin = new Padding(0, 2, 0, 2);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(96, 34);
        refreshButton.TabIndex = 2;
        refreshButton.Text = "&Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += refreshButton_Click;
        // 
        // recordActionsLayout
        // 
        recordActionsLayout.Controls.Add(newButton);
        recordActionsLayout.Controls.Add(deleteButton);
        recordActionsLayout.Controls.Add(editButton);
        recordActionsLayout.Controls.Add(viewButton);
        recordActionsLayout.Dock = DockStyle.Fill;
        recordActionsLayout.FlowDirection = FlowDirection.RightToLeft;
        recordActionsLayout.Location = new Point(507, 0);
        recordActionsLayout.Margin = new Padding(0);
        recordActionsLayout.Name = "recordActionsLayout";
        recordActionsLayout.Size = new Size(621, 40);
        recordActionsLayout.TabIndex = 1;
        recordActionsLayout.WrapContents = false;
        // 
        // newButton
        // 
        newButton.BackColor = Color.FromArgb(15, 39, 68);
        newButton.Cursor = Cursors.Hand;
        newButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        newButton.FlatStyle = FlatStyle.Flat;
        newButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        newButton.ForeColor = Color.White;
        newButton.Location = new Point(499, 2);
        newButton.Margin = new Padding(8, 2, 0, 2);
        newButton.Name = "newButton";
        newButton.Size = new Size(122, 34);
        newButton.TabIndex = 3;
        newButton.Text = "+ &New Ticket";
        newButton.UseVisualStyleBackColor = false;
        newButton.Click += newButton_Click;
        // 
        // deleteButton
        // 
        deleteButton.BackColor = Color.White;
        deleteButton.Cursor = Cursors.Hand;
        deleteButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        deleteButton.FlatStyle = FlatStyle.Flat;
        deleteButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        deleteButton.ForeColor = Color.FromArgb(185, 28, 28);
        deleteButton.Location = new Point(363, 2);
        deleteButton.Margin = new Padding(8, 2, 0, 2);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(128, 34);
        deleteButton.TabIndex = 2;
        deleteButton.Text = "&Delete Selected";
        deleteButton.UseVisualStyleBackColor = false;
        deleteButton.Click += deleteButton_Click;
        // 
        // editButton
        // 
        editButton.BackColor = Color.White;
        editButton.Cursor = Cursors.Hand;
        editButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        editButton.ForeColor = Color.FromArgb(15, 39, 68);
        editButton.Location = new Point(239, 2);
        editButton.Margin = new Padding(8, 2, 0, 2);
        editButton.Name = "editButton";
        editButton.Size = new Size(116, 34);
        editButton.TabIndex = 1;
        editButton.Text = "&Edit Selected";
        editButton.UseVisualStyleBackColor = false;
        editButton.Click += editButton_Click;
        // 
        // viewButton
        // 
        viewButton.BackColor = Color.White;
        viewButton.Cursor = Cursors.Hand;
        viewButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        viewButton.FlatStyle = FlatStyle.Flat;
        viewButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        viewButton.ForeColor = Color.FromArgb(15, 39, 68);
        viewButton.Location = new Point(117, 2);
        viewButton.Margin = new Padding(0, 2, 0, 2);
        viewButton.Name = "viewButton";
        viewButton.Size = new Size(114, 34);
        viewButton.TabIndex = 0;
        viewButton.Text = "View &Details";
        viewButton.UseVisualStyleBackColor = false;
        viewButton.Click += viewButton_Click;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(251, 253, 255);
        grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.BackgroundColor = Color.White;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.Padding = new Padding(10, 8, 10, 8);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        grid.ColumnHeadersHeight = 38;
        grid.Columns.AddRange(new DataGridViewColumn[] { ticketColumn, dateColumn, driverColumn, licenseColumn, plateColumn, enforcerColumn, locationColumn, countColumn, fineColumn, encoderColumn, encodedColumn });
        grid.DataSource = ticketsBindingSource;
        dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle7.BackColor = SystemColors.Window;
        dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
        dataGridViewCellStyle7.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle7.Padding = new Padding(10, 6, 10, 6);
        dataGridViewCellStyle7.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle7.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle7.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle = dataGridViewCellStyle7;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Color.FromArgb(237, 242, 247);
        grid.Location = new Point(26, 246);
        grid.Margin = new Padding(0, 0, 0, 8);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1128, 376);
        grid.TabIndex = 2;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.CurrentCellChanged += SelectionChanged;
        grid.SelectionChanged += SelectionChanged;
        // 
        // ticketColumn
        // 
        ticketColumn.DataPropertyName = "TicketNumber";
        ticketColumn.HeaderText = "Ticket number";
        ticketColumn.Name = "ticketColumn";
        ticketColumn.ReadOnly = true;
        ticketColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // dateColumn
        // 
        dateColumn.DataPropertyName = "ViolationDateTime";
        dataGridViewCellStyle3.Format = "dd MMM yyyy HH:mm:ss";
        dateColumn.DefaultCellStyle = dataGridViewCellStyle3;
        dateColumn.HeaderText = "Incident (Manila)";
        dateColumn.Name = "dateColumn";
        dateColumn.ReadOnly = true;
        dateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // driverColumn
        // 
        driverColumn.DataPropertyName = "DriverName";
        driverColumn.HeaderText = "Violating driver";
        driverColumn.Name = "driverColumn";
        driverColumn.ReadOnly = true;
        driverColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // licenseColumn
        // 
        licenseColumn.DataPropertyName = "LicenseNumber";
        licenseColumn.HeaderText = "Driver license";
        licenseColumn.Name = "licenseColumn";
        licenseColumn.ReadOnly = true;
        licenseColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // plateColumn
        // 
        plateColumn.DataPropertyName = "PlateNumber";
        plateColumn.HeaderText = "Vehicle plate";
        plateColumn.Name = "plateColumn";
        plateColumn.ReadOnly = true;
        plateColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // enforcerColumn
        // 
        enforcerColumn.DataPropertyName = "EnforcerName";
        enforcerColumn.HeaderText = "Traffic enforcer";
        enforcerColumn.Name = "enforcerColumn";
        enforcerColumn.ReadOnly = true;
        enforcerColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // locationColumn
        // 
        locationColumn.DataPropertyName = "Location";
        locationColumn.HeaderText = "Manila location";
        locationColumn.Name = "locationColumn";
        locationColumn.ReadOnly = true;
        locationColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // countColumn
        // 
        countColumn.DataPropertyName = "ChargeCount";
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
        countColumn.DefaultCellStyle = dataGridViewCellStyle4;
        countColumn.HeaderText = "Charges";
        countColumn.Name = "countColumn";
        countColumn.ReadOnly = true;
        countColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // fineColumn
        // 
        fineColumn.DataPropertyName = "TotalRecordedFine";
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle5.Format = "N2";
        fineColumn.DefaultCellStyle = dataGridViewCellStyle5;
        fineColumn.HeaderText = "Recorded fine (PHP)";
        fineColumn.Name = "fineColumn";
        fineColumn.ReadOnly = true;
        fineColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // encoderColumn
        // 
        encoderColumn.DataPropertyName = "EncoderName";
        encoderColumn.HeaderText = "Original encoder";
        encoderColumn.Name = "encoderColumn";
        encoderColumn.ReadOnly = true;
        encoderColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // encodedColumn
        // 
        encodedColumn.DataPropertyName = "EncodedAt";
        dataGridViewCellStyle6.Format = "dd MMM yyyy HH:mm:ss";
        encodedColumn.DefaultCellStyle = dataGridViewCellStyle6;
        encodedColumn.HeaderText = "Encoded (Manila)";
        encodedColumn.Name = "encodedColumn";
        encodedColumn.ReadOnly = true;
        encodedColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // footerLayout
        // 
        footerLayout.BackColor = Color.FromArgb(244, 247, 250);
        footerLayout.ColumnCount = 2;
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        footerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        footerLayout.Controls.Add(pagingLayout, 0, 0);
        footerLayout.Dock = DockStyle.Fill;
        footerLayout.Location = new Point(26, 630);
        footerLayout.Margin = new Padding(0);
        footerLayout.Name = "footerLayout";
        footerLayout.Padding = new Padding(0, 4, 0, 2);
        footerLayout.RowCount = 1;
        footerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        footerLayout.Size = new Size(1128, 48);
        footerLayout.TabIndex = 3;
        // 
        // pagingLayout
        // 
        pagingLayout.Controls.Add(previousButton);
        pagingLayout.Controls.Add(nextButton);
        pagingLayout.Controls.Add(pageLabel);
        pagingLayout.Dock = DockStyle.Fill;
        pagingLayout.Location = new Point(0, 4);
        pagingLayout.Margin = new Padding(0);
        pagingLayout.Name = "pagingLayout";
        pagingLayout.Size = new Size(1014, 42);
        pagingLayout.TabIndex = 0;
        pagingLayout.WrapContents = false;
        // 
        // previousButton
        // 
        previousButton.BackColor = Color.White;
        previousButton.Cursor = Cursors.Hand;
        previousButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        previousButton.FlatStyle = FlatStyle.Flat;
        previousButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        previousButton.ForeColor = Color.FromArgb(15, 39, 68);
        previousButton.Location = new Point(0, 2);
        previousButton.Margin = new Padding(0, 2, 8, 2);
        previousButton.Name = "previousButton";
        previousButton.Size = new Size(102, 34);
        previousButton.TabIndex = 0;
        previousButton.Text = "&Previous";
        previousButton.UseVisualStyleBackColor = false;
        previousButton.Click += previousButton_Click;
        // 
        // nextButton
        // 
        nextButton.BackColor = Color.White;
        nextButton.Cursor = Cursors.Hand;
        nextButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        nextButton.FlatStyle = FlatStyle.Flat;
        nextButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        nextButton.ForeColor = Color.FromArgb(15, 39, 68);
        nextButton.Location = new Point(110, 2);
        nextButton.Margin = new Padding(0, 2, 12, 2);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(102, 34);
        nextButton.TabIndex = 1;
        nextButton.Text = "Ne&xt";
        nextButton.UseVisualStyleBackColor = false;
        nextButton.Click += nextButton_Click;
        // 
        // pageLabel
        // 
        pageLabel.AutoSize = true;
        pageLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        pageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        pageLabel.Location = new Point(227, 0);
        pageLabel.Name = "pageLabel";
        pageLabel.Padding = new Padding(4, 10, 0, 0);
        pageLabel.Size = new Size(4, 25);
        pageLabel.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.AutoEllipsis = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 8.75F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(26, 680);
        statusLabel.Margin = new Padding(0, 2, 0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1128, 26);
        statusLabel.TabIndex = 4;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // TicketsForm
        // 
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = closeButton;
        ClientSize = new Size(1180, 720);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(1000, 620);
        Name = "TicketsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Manila-TMO — Driver Violations & Tickets";
        WindowState = FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)ticketsBindingSource).EndInit();
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        rootLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerTitlePanel.ResumeLayout(false);
        headerTitlePanel.PerformLayout();
        filterCardPanel.ResumeLayout(false);
        filterLayout.ResumeLayout(false);
        filterLayout.PerformLayout();
        toolbarLayout.ResumeLayout(false);
        actionsLayout.ResumeLayout(false);
        recordActionsLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        footerLayout.ResumeLayout(false);
        pagingLayout.ResumeLayout(false);
        pagingLayout.PerformLayout();
        ResumeLayout(false);
    }
}
