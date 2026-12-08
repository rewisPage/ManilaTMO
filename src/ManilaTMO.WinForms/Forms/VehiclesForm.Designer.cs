#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class VehiclesForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label breadcrumbLabel = null!;
    private Button closeButton = null!;

    private Panel filterCardPanel = null!;
    private TableLayoutPanel searchPanel = null!;
    private Label plateSearchTextBoxLabel = null!;
    private Panel plateInputWrapper = null!;
    private TextBox plateSearchTextBox = null!;
    private Label ownerSearchTextBoxLabel = null!;
    private Panel ownerInputWrapper = null!;
    private TextBox ownerSearchTextBox = null!;
    private Label statusComboBoxLabel = null!;
    private Panel statusComboWrapper = null!;
    private ComboBox statusComboBox = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;

    private Panel gridCardPanel = null!;
    private DataGridView grid = null!;
    private BindingSource vehiclesBindingSource = null!;
    private DataGridViewTextBoxColumn plateColumn = null!;
    private DataGridViewTextBoxColumn typeColumn = null!;
    private DataGridViewTextBoxColumn colorColumn = null!;
    private DataGridViewTextBoxColumn makeColumn = null!;
    private DataGridViewTextBoxColumn ownerLicenseColumn = null!;
    private DataGridViewTextBoxColumn ownerNameColumn = null!;
    private DataGridViewTextBoxColumn ownerStatusColumn = null!;
    private DataGridViewTextBoxColumn statusColumn = null!;

    private Panel footerPanel = null!;
    private Label statusLabel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button addButton = null!;
    private Button editButton = null!;
    private Button deactivateButton = null!;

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
        vehiclesBindingSource = new BindingSource(components);
        plateColumn = new DataGridViewTextBoxColumn();
        typeColumn = new DataGridViewTextBoxColumn();
        colorColumn = new DataGridViewTextBoxColumn();
        makeColumn = new DataGridViewTextBoxColumn();
        ownerLicenseColumn = new DataGridViewTextBoxColumn();
        ownerNameColumn = new DataGridViewTextBoxColumn();
        ownerStatusColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        breadcrumbLabel = new Label();
        closeButton = new Button();
        filterCardPanel = new Panel();
        searchPanel = new TableLayoutPanel();
        plateSearchTextBoxLabel = new Label();
        ownerSearchTextBoxLabel = new Label();
        statusComboBoxLabel = new Label();
        plateInputWrapper = new Panel();
        plateSearchTextBox = new TextBox();
        ownerInputWrapper = new Panel();
        ownerSearchTextBox = new TextBox();
        statusComboWrapper = new Panel();
        statusComboBox = new ComboBox();
        searchButton = new Button();
        clearButton = new Button();
        gridCardPanel = new Panel();
        grid = new DataGridView();
        footerPanel = new Panel();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        addButton = new Button();
        editButton = new Button();
        deactivateButton = new Button();
        ((System.ComponentModel.ISupportInitialize)vehiclesBindingSource).BeginInit();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        filterCardPanel.SuspendLayout();
        searchPanel.SuspendLayout();
        plateInputWrapper.SuspendLayout();
        ownerInputWrapper.SuspendLayout();
        statusComboWrapper.SuspendLayout();
        gridCardPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        footerPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // vehiclesBindingSource
        // 
        vehiclesBindingSource.DataSource = typeof(Models.VehicleRecord);
        // 
        // plateColumn
        // 
        plateColumn.DataPropertyName = "PlateNumber";
        plateColumn.FillWeight = 110F;
        plateColumn.HeaderText = "PLATE";
        plateColumn.MinimumWidth = 110;
        plateColumn.Name = "plateColumn";
        plateColumn.ReadOnly = true;
        // 
        // typeColumn
        // 
        typeColumn.DataPropertyName = "VehicleType";
        typeColumn.FillWeight = 85F;
        typeColumn.HeaderText = "TYPE";
        typeColumn.MinimumWidth = 85;
        typeColumn.Name = "typeColumn";
        typeColumn.ReadOnly = true;
        // 
        // colorColumn
        // 
        colorColumn.DataPropertyName = "VehicleColor";
        colorColumn.FillWeight = 85F;
        colorColumn.HeaderText = "COLOR";
        colorColumn.MinimumWidth = 85;
        colorColumn.Name = "colorColumn";
        colorColumn.ReadOnly = true;
        // 
        // makeColumn
        // 
        makeColumn.DataPropertyName = "VehicleMake";
        makeColumn.HeaderText = "MAKE";
        makeColumn.MinimumWidth = 100;
        makeColumn.Name = "makeColumn";
        makeColumn.ReadOnly = true;
        // 
        // ownerLicenseColumn
        // 
        ownerLicenseColumn.DataPropertyName = "OwnerLicenseNumber";
        ownerLicenseColumn.FillWeight = 150F;
        ownerLicenseColumn.HeaderText = "OWNER LICENSE / PERMIT";
        ownerLicenseColumn.MinimumWidth = 150;
        ownerLicenseColumn.Name = "ownerLicenseColumn";
        ownerLicenseColumn.ReadOnly = true;
        // 
        // ownerNameColumn
        // 
        ownerNameColumn.DataPropertyName = "OwnerName";
        ownerNameColumn.FillWeight = 175F;
        ownerNameColumn.HeaderText = "REGISTERED OWNER";
        ownerNameColumn.MinimumWidth = 175;
        ownerNameColumn.Name = "ownerNameColumn";
        ownerNameColumn.ReadOnly = true;
        // 
        // ownerStatusColumn
        // 
        ownerStatusColumn.DataPropertyName = "OwnerStatus";
        ownerStatusColumn.FillWeight = 95F;
        ownerStatusColumn.HeaderText = "OWNER STATUS";
        ownerStatusColumn.MinimumWidth = 95;
        ownerStatusColumn.Name = "ownerStatusColumn";
        ownerStatusColumn.ReadOnly = true;
        // 
        // statusColumn
        // 
        statusColumn.DataPropertyName = "Status";
        statusColumn.FillWeight = 95F;
        statusColumn.HeaderText = "VEHICLE STATUS";
        statusColumn.MinimumWidth = 95;
        statusColumn.Name = "statusColumn";
        statusColumn.ReadOnly = true;
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(filterCardPanel, 0, 1);
        rootLayout.Controls.Add(gridCardPanel, 0, 2);
        rootLayout.Controls.Add(footerPanel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 20, 26, 14);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.Size = new Size(1140, 680);
        rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.Transparent;
        headerPanel.Controls.Add(headerAccentBar);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(breadcrumbLabel);
        headerPanel.Controls.Add(closeButton);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(26, 20);
        headerPanel.Margin = new Padding(0, 0, 0, 6);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1088, 52);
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
        titleLabel.Size = new Size(248, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Vehicle Registration";
        // 
        // breadcrumbLabel
        // 
        breadcrumbLabel.AutoEllipsis = true;
        breadcrumbLabel.Font = new Font("Segoe UI", 9F);
        breadcrumbLabel.ForeColor = Color.FromArgb(82, 102, 122);
        breadcrumbLabel.Location = new Point(15, 33);
        breadcrumbLabel.Name = "breadcrumbLabel";
        breadcrumbLabel.Size = new Size(920, 17);
        breadcrumbLabel.TabIndex = 2;
        breadcrumbLabel.Text = "MANILA-TMO  •  Vehicle Registry  Plate & Owner Records";
        breadcrumbLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // closeButton
        // 
        closeButton.AccessibleName = "Close";
        closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        closeButton.BackColor = Color.FromArgb(244, 247, 250);
        closeButton.Cursor = Cursors.Hand;
        closeButton.FlatAppearance.BorderSize = 0;
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        closeButton.ForeColor = Color.FromArgb(51, 65, 85);
        closeButton.Location = new Point(980, 4);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(108, 40);
        closeButton.TabIndex = 5;
        closeButton.Text = "← &Close";
        closeButton.UseVisualStyleBackColor = false;
        closeButton.Click += closeButton_Click;
        closeButton.Paint += roundedButton_Paint;
        // 
        // filterCardPanel
        // 
        filterCardPanel.BackColor = Color.White;
        filterCardPanel.Controls.Add(searchPanel);
        filterCardPanel.Dock = DockStyle.Fill;
        filterCardPanel.Location = new Point(26, 78);
        filterCardPanel.Margin = new Padding(0, 0, 0, 10);
        filterCardPanel.Name = "filterCardPanel";
        filterCardPanel.Padding = new Padding(16, 10, 16, 12);
        filterCardPanel.Size = new Size(1088, 74);
        filterCardPanel.TabIndex = 1;
        filterCardPanel.Paint += cardPanel_Paint;
        // 
        // searchPanel
        // 
        searchPanel.BackColor = Color.White;
        searchPanel.ColumnCount = 5;
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        searchPanel.Controls.Add(plateSearchTextBoxLabel, 0, 0);
        searchPanel.Controls.Add(ownerSearchTextBoxLabel, 1, 0);
        searchPanel.Controls.Add(statusComboBoxLabel, 2, 0);
        searchPanel.Controls.Add(plateInputWrapper, 0, 1);
        searchPanel.Controls.Add(ownerInputWrapper, 1, 1);
        searchPanel.Controls.Add(statusComboWrapper, 2, 1);
        searchPanel.Controls.Add(searchButton, 3, 1);
        searchPanel.Controls.Add(clearButton, 4, 1);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(16, 10);
        searchPanel.Margin = new Padding(0);
        searchPanel.Name = "searchPanel";
        searchPanel.RowCount = 2;
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        searchPanel.Size = new Size(1056, 52);
        searchPanel.TabIndex = 0;
        // 
        // plateSearchTextBoxLabel
        // 
        plateSearchTextBoxLabel.Dock = DockStyle.Fill;
        plateSearchTextBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        plateSearchTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        plateSearchTextBoxLabel.Location = new Point(0, 0);
        plateSearchTextBoxLabel.Margin = new Padding(0, 0, 12, 0);
        plateSearchTextBoxLabel.Name = "plateSearchTextBoxLabel";
        plateSearchTextBoxLabel.Size = new Size(226, 18);
        plateSearchTextBoxLabel.TabIndex = 0;
        plateSearchTextBoxLabel.Text = "EXACT PLATE NUMBER";
        plateSearchTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // ownerSearchTextBoxLabel
        // 
        ownerSearchTextBoxLabel.Dock = DockStyle.Fill;
        ownerSearchTextBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        ownerSearchTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        ownerSearchTextBoxLabel.Location = new Point(238, 0);
        ownerSearchTextBoxLabel.Margin = new Padding(0, 0, 12, 0);
        ownerSearchTextBoxLabel.Name = "ownerSearchTextBoxLabel";
        ownerSearchTextBoxLabel.Size = new Size(294, 18);
        ownerSearchTextBoxLabel.TabIndex = 1;
        ownerSearchTextBoxLabel.Text = "EXACT OWNER LICENSE / PERMIT NUMBER";
        ownerSearchTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // statusComboBoxLabel
        // 
        statusComboBoxLabel.Dock = DockStyle.Fill;
        statusComboBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        statusComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusComboBoxLabel.Location = new Point(544, 0);
        statusComboBoxLabel.Margin = new Padding(0, 0, 12, 0);
        statusComboBoxLabel.Name = "statusComboBoxLabel";
        statusComboBoxLabel.Size = new Size(294, 18);
        statusComboBoxLabel.TabIndex = 2;
        statusComboBoxLabel.Text = "RECORD STATUS";
        statusComboBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // plateInputWrapper
        // 
        plateInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        plateInputWrapper.Controls.Add(plateSearchTextBox);
        plateInputWrapper.Dock = DockStyle.Fill;
        plateInputWrapper.Location = new Point(0, 20);
        plateInputWrapper.Margin = new Padding(0, 2, 12, 0);
        plateInputWrapper.Name = "plateInputWrapper";
        plateInputWrapper.Padding = new Padding(10, 7, 10, 5);
        plateInputWrapper.Size = new Size(226, 32);
        plateInputWrapper.TabIndex = 3;
        plateInputWrapper.Paint += inputWrapper_Paint;
        // 
        // plateSearchTextBox
        // 
        plateSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        plateSearchTextBox.BorderStyle = BorderStyle.None;
        plateSearchTextBox.Dock = DockStyle.Fill;
        plateSearchTextBox.Font = new Font("Segoe UI", 9.5F);
        plateSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        plateSearchTextBox.Location = new Point(10, 7);
        plateSearchTextBox.MaxLength = 20;
        plateSearchTextBox.Name = "plateSearchTextBox";
        plateSearchTextBox.Size = new Size(206, 17);
        plateSearchTextBox.TabIndex = 0;
        plateSearchTextBox.Enter += inputControl_FocusChanged;
        plateSearchTextBox.Leave += inputControl_FocusChanged;
        // 
        // ownerInputWrapper
        // 
        ownerInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        ownerInputWrapper.Controls.Add(ownerSearchTextBox);
        ownerInputWrapper.Dock = DockStyle.Fill;
        ownerInputWrapper.Location = new Point(238, 20);
        ownerInputWrapper.Margin = new Padding(0, 2, 12, 0);
        ownerInputWrapper.Name = "ownerInputWrapper";
        ownerInputWrapper.Padding = new Padding(10, 7, 10, 5);
        ownerInputWrapper.Size = new Size(294, 32);
        ownerInputWrapper.TabIndex = 4;
        ownerInputWrapper.Paint += inputWrapper_Paint;
        // 
        // ownerSearchTextBox
        // 
        ownerSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        ownerSearchTextBox.BorderStyle = BorderStyle.None;
        ownerSearchTextBox.Dock = DockStyle.Fill;
        ownerSearchTextBox.Font = new Font("Segoe UI", 9.5F);
        ownerSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        ownerSearchTextBox.Location = new Point(10, 7);
        ownerSearchTextBox.MaxLength = 25;
        ownerSearchTextBox.Name = "ownerSearchTextBox";
        ownerSearchTextBox.Size = new Size(274, 17);
        ownerSearchTextBox.TabIndex = 1;
        ownerSearchTextBox.Enter += inputControl_FocusChanged;
        ownerSearchTextBox.Leave += inputControl_FocusChanged;
        // 
        // statusComboWrapper
        // 
        statusComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        statusComboWrapper.Controls.Add(statusComboBox);
        statusComboWrapper.Dock = DockStyle.Fill;
        statusComboWrapper.Location = new Point(544, 20);
        statusComboWrapper.Margin = new Padding(0, 2, 12, 0);
        statusComboWrapper.Name = "statusComboWrapper";
        statusComboWrapper.Padding = new Padding(6, 4, 6, 3);
        statusComboWrapper.Size = new Size(294, 32);
        statusComboWrapper.TabIndex = 5;
        statusComboWrapper.Paint += inputWrapper_Paint;
        // 
        // statusComboBox
        // 
        statusComboBox.BackColor = Color.FromArgb(248, 250, 252);
        statusComboBox.Dock = DockStyle.Fill;
        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.FlatStyle = FlatStyle.Flat;
        statusComboBox.Font = new Font("Segoe UI", 9.5F);
        statusComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        statusComboBox.Items.AddRange(new object[] { "Active", "Inactive", "All" });
        statusComboBox.Location = new Point(6, 4);
        statusComboBox.Name = "statusComboBox";
        statusComboBox.Size = new Size(282, 25);
        statusComboBox.TabIndex = 2;
        statusComboBox.Enter += inputControl_FocusChanged;
        statusComboBox.Leave += inputControl_FocusChanged;
        // 
        // searchButton
        // 
        searchButton.BackColor = Color.FromArgb(15, 39, 68);
        searchButton.Cursor = Cursors.Hand;
        searchButton.Dock = DockStyle.Fill;
        searchButton.FlatAppearance.BorderSize = 0;
        searchButton.FlatStyle = FlatStyle.Flat;
        searchButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        searchButton.ForeColor = Color.White;
        searchButton.Location = new Point(850, 20);
        searchButton.Margin = new Padding(0, 2, 8, 0);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(96, 32);
        searchButton.TabIndex = 0;
        searchButton.Text = "&Search";
        searchButton.UseVisualStyleBackColor = false;
        searchButton.EnabledChanged += actionButton_EnabledChanged;
        searchButton.Click += searchButton_Click;
        searchButton.Paint += roundedButton_Paint;
        // 
        // clearButton
        // 
        clearButton.BackColor = Color.White;
        clearButton.Cursor = Cursors.Hand;
        clearButton.Dock = DockStyle.Fill;
        clearButton.FlatAppearance.BorderSize = 0;
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        clearButton.ForeColor = Color.FromArgb(15, 39, 68);
        clearButton.Location = new Point(954, 20);
        clearButton.Margin = new Padding(0, 2, 0, 0);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(102, 32);
        clearButton.TabIndex = 1;
        clearButton.Text = "C&lear";
        clearButton.UseVisualStyleBackColor = false;
        clearButton.EnabledChanged += actionButton_EnabledChanged;
        clearButton.Click += clearButton_Click;
        clearButton.Paint += roundedButton_Paint;
        // 
        // gridCardPanel
        // 
        gridCardPanel.BackColor = Color.White;
        gridCardPanel.Controls.Add(grid);
        gridCardPanel.Dock = DockStyle.Fill;
        gridCardPanel.Location = new Point(26, 162);
        gridCardPanel.Margin = new Padding(0, 0, 0, 8);
        gridCardPanel.Name = "gridCardPanel";
        gridCardPanel.Padding = new Padding(1);
        gridCardPanel.Size = new Size(1088, 448);
        gridCardPanel.TabIndex = 2;
        gridCardPanel.Paint += cardPanel_Paint;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle1.Padding = new Padding(14, 11, 14, 11);
        dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.Columns.AddRange(new DataGridViewColumn[] { plateColumn, typeColumn, colorColumn, makeColumn, ownerLicenseColumn, ownerNameColumn, ownerStatusColumn, statusColumn });
        grid.DataSource = vehiclesBindingSource;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.White;
        dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle2.Padding = new Padding(14, 9, 14, 9);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        grid.DefaultCellStyle = dataGridViewCellStyle2;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Color.FromArgb(237, 242, 247);
        grid.Location = new Point(1, 1);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 40;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1086, 446);
        grid.TabIndex = 1;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.CellPainting += grid_CellPainting;
        grid.SelectionChanged += grid_SelectionChanged;
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Controls.Add(actionsPanel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(26, 618);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(1088, 48);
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
        statusLabel.Size = new Size(700, 48);
        statusLabel.TabIndex = 3;
        statusLabel.Text = "Ready.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // actionsPanel
        // 
        actionsPanel.BackColor = Color.Transparent;
        actionsPanel.Controls.Add(addButton);
        actionsPanel.Controls.Add(editButton);
        actionsPanel.Controls.Add(deactivateButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.Location = new Point(700, 0);
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 6, 0, 6);
        actionsPanel.Size = new Size(388, 48);
        actionsPanel.TabIndex = 2;
        actionsPanel.WrapContents = false;
        // 
        // addButton
        // 
        addButton.BackColor = Color.FromArgb(15, 39, 68);
        addButton.Cursor = Cursors.Hand;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(4, 6);
        addButton.Margin = new Padding(4, 0, 6, 0);
        addButton.Name = "addButton";
        addButton.Size = new Size(118, 36);
        addButton.TabIndex = 2;
        addButton.Text = "+ &Register";
        addButton.UseVisualStyleBackColor = false;
        addButton.EnabledChanged += actionButton_EnabledChanged;
        addButton.Click += addButton_Click;
        addButton.Paint += roundedButton_Paint;
        // 
        // editButton
        // 
        editButton.BackColor = Color.White;
        editButton.Cursor = Cursors.Hand;
        editButton.FlatAppearance.BorderSize = 0;
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        editButton.ForeColor = Color.FromArgb(15, 39, 68);
        editButton.Location = new Point(134, 6);
        editButton.Margin = new Padding(6, 0, 6, 0);
        editButton.Name = "editButton";
        editButton.Size = new Size(118, 36);
        editButton.TabIndex = 3;
        editButton.Text = "&View / Edit";
        editButton.UseVisualStyleBackColor = false;
        editButton.EnabledChanged += actionButton_EnabledChanged;
        editButton.Click += editButton_Click;
        editButton.Paint += roundedButton_Paint;
        // 
        // deactivateButton
        // 
        deactivateButton.BackColor = Color.White;
        deactivateButton.Cursor = Cursors.Hand;
        deactivateButton.FlatAppearance.BorderSize = 0;
        deactivateButton.FlatStyle = FlatStyle.Flat;
        deactivateButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        deactivateButton.ForeColor = Color.FromArgb(15, 39, 68);
        deactivateButton.Location = new Point(264, 6);
        deactivateButton.Margin = new Padding(6, 0, 0, 0);
        deactivateButton.Name = "deactivateButton";
        deactivateButton.Size = new Size(120, 36);
        deactivateButton.TabIndex = 4;
        deactivateButton.Text = "&Deactivate";
        deactivateButton.UseVisualStyleBackColor = false;
        deactivateButton.EnabledChanged += actionButton_EnabledChanged;
        deactivateButton.Click += deactivateButton_Click;
        deactivateButton.Paint += roundedButton_Paint;
        // 
        // VehiclesForm
        // 
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = closeButton;
        ClientSize = new Size(1140, 680);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(960, 540);
        Name = "VehiclesForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Vehicles — Manila-TMO";
        WindowState = FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)vehiclesBindingSource).EndInit();
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        filterCardPanel.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        plateInputWrapper.ResumeLayout(false);
        plateInputWrapper.PerformLayout();
        ownerInputWrapper.ResumeLayout(false);
        ownerInputWrapper.PerformLayout();
        statusComboWrapper.ResumeLayout(false);
        gridCardPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        footerPanel.ResumeLayout(false);
        actionsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Rendering Helpers (Manila-TMO Workspace Parity)
    // -------------------------------------------------------------------------

    private void cardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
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

        bool isPrimary = btn == searchButton || btn == addButton;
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

    private void grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        DataGridViewColumn col = grid.Columns[e.ColumnIndex];
        if (col != ownerStatusColumn && col != statusColumn) return;

        e.PaintBackground(e.CellBounds, true);

        using (var gridPen = new Pen(grid.GridColor, 1f))
        {
            e.Graphics.DrawLine(
                gridPen,
                e.CellBounds.Left,
                e.CellBounds.Bottom - 1,
                e.CellBounds.Right,
                e.CellBounds.Bottom - 1);
        }

        string statusText = Convert.ToString(e.Value) ?? string.Empty;
        bool isActive = string.Equals(statusText, "Active", StringComparison.OrdinalIgnoreCase);
        string badgeText = string.IsNullOrWhiteSpace(statusText) ? "Inactive" : statusText;

        Color pillFill = isActive
            ? Color.FromArgb(220, 252, 231)
            : Color.FromArgb(241, 245, 249);
        Color pillText = isActive
            ? Color.FromArgb(21, 128, 61)
            : Color.FromArgb(100, 116, 139);

        int pillWidth = 74;
        int pillHeight = 22;
        int pillX = e.CellBounds.X + (e.CellBounds.Width - pillWidth) / 2;
        int pillY = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;
        Rectangle pillBounds = new Rectangle(pillX, pillY, pillWidth, pillHeight);

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using var pillPath = CreateRoundedRect(pillBounds, 11);
        using (var pillBrush = new SolidBrush(pillFill))
        {
            e.Graphics.FillPath(pillBrush, pillPath);
        }

        using var badgeFont = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
        TextRenderer.DrawText(
            e.Graphics,
            badgeText,
            badgeFont,
            pillBounds,
            pillText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        e.Handled = true;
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
