#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class DriversForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Panel searchCardPanel = null!;
    private TableLayoutPanel searchPanel = null!;
    private Label licenseSearchTextBoxLabel = null!;
    private Panel licenseInputWrapper = null!;
    private TextBox licenseSearchTextBox = null!;
    private Label lastNameSearchTextBoxLabel = null!;
    private Panel lastNameInputWrapper = null!;
    private TextBox lastNameSearchTextBox = null!;
    private Label ageTextBoxLabel = null!;
    private Panel ageInputWrapper = null!;
    private TextBox ageTextBox = null!;
    private Label statusComboBoxLabel = null!;
    private Panel statusComboWrapper = null!;
    private ComboBox statusComboBox = null!;
    private Panel filterButtonsPanel = null!;
    private Panel gridCardPanel = null!;
    private DataGridView grid = null!;
    private BindingSource driversBindingSource = null!;
    private DataGridViewTextBoxColumn licenseColumn = null!;
    private DataGridViewTextBoxColumn typeColumn = null!;
    private DataGridViewTextBoxColumn nameColumn = null!;
    private DataGridViewTextBoxColumn ageColumn = null!;
    private DataGridViewTextBoxColumn genderColumn = null!;
    private DataGridViewTextBoxColumn cityColumn = null!;
    private DataGridViewTextBoxColumn provinceColumn = null!;
    private DataGridViewTextBoxColumn statusColumn = null!;
    private Panel footerPanel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;
    private Button addButton = null!;
    private Button editButton = null!;
    private Button deactivateButton = null!;
    private Button closeButton = null!;
    private Label statusLabel = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        driversBindingSource = new BindingSource(components);
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        closeButton = new Button();
        searchCardPanel = new Panel();
        searchPanel = new TableLayoutPanel();
        licenseSearchTextBoxLabel = new Label();
        licenseInputWrapper = new Panel();
        licenseSearchTextBox = new TextBox();
        lastNameSearchTextBoxLabel = new Label();
        lastNameInputWrapper = new Panel();
        lastNameSearchTextBox = new TextBox();
        ageTextBoxLabel = new Label();
        ageInputWrapper = new Panel();
        ageTextBox = new TextBox();
        statusComboBoxLabel = new Label();
        statusComboWrapper = new Panel();
        statusComboBox = new ComboBox();
        filterButtonsPanel = new Panel();
        searchButton = new Button();
        clearButton = new Button();
        gridCardPanel = new Panel();
        grid = new DataGridView();
        licenseColumn = new DataGridViewTextBoxColumn();
        typeColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        ageColumn = new DataGridViewTextBoxColumn();
        genderColumn = new DataGridViewTextBoxColumn();
        cityColumn = new DataGridViewTextBoxColumn();
        provinceColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
        footerPanel = new Panel();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        deactivateButton = new Button();
        addButton = new Button();
        editButton = new Button();
        ((System.ComponentModel.ISupportInitialize)driversBindingSource).BeginInit();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        searchCardPanel.SuspendLayout();
        searchPanel.SuspendLayout();
        licenseInputWrapper.SuspendLayout();
        lastNameInputWrapper.SuspendLayout();
        ageInputWrapper.SuspendLayout();
        statusComboWrapper.SuspendLayout();
        filterButtonsPanel.SuspendLayout();
        gridCardPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        footerPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        SuspendLayout();
        // 
        // driversBindingSource
        // 
        driversBindingSource.DataSource = typeof(Models.DriverRecord);
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(searchCardPanel, 0, 1);
        rootLayout.Controls.Add(gridCardPanel, 0, 2);
        rootLayout.Controls.Add(footerPanel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(28, 22, 28, 20);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        rootLayout.Size = new Size(1180, 720);
        rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.Transparent;
        headerPanel.Controls.Add(headerAccentBar);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Controls.Add(closeButton);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(28, 22);
        headerPanel.Margin = new Padding(0, 0, 0, 8);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1124, 50);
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
        titleLabel.Size = new Size(251, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Driver Management";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoSize = true;
        subtitleLabel.Font = new Font("Segoe UI", 9.25F);
        subtitleLabel.ForeColor = Color.FromArgb(82, 102, 122);
        subtitleLabel.Location = new Point(16, 33);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(298, 17);
        subtitleLabel.TabIndex = 2;
        subtitleLabel.Text = "MANILA-TMO  •  Driver Registry & License Records";
        // 
        // closeButton
        // 
        closeButton.BackColor = Color.FromArgb(244, 247, 250);
        closeButton.Cursor = Cursors.Hand;
        closeButton.Dock = DockStyle.Right;
        closeButton.FlatAppearance.BorderSize = 0;
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
        closeButton.ForeColor = Color.FromArgb(82, 102, 122);
        closeButton.Location = new Point(1012, 0);
        closeButton.Margin = new Padding(6, 0, 0, 0);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(112, 50);
        closeButton.TabIndex = 3;
        closeButton.Text = "← &Back";
        closeButton.UseVisualStyleBackColor = false;
        closeButton.Click += closeButton_Click;
        closeButton.Paint += roundedButton_Paint;
        // 
        // searchCardPanel
        // 
        searchCardPanel.BackColor = Color.White;
        searchCardPanel.Controls.Add(searchPanel);
        searchCardPanel.Dock = DockStyle.Fill;
        searchCardPanel.Location = new Point(28, 84);
        searchCardPanel.Margin = new Padding(0, 4, 0, 12);
        searchCardPanel.Name = "searchCardPanel";
        searchCardPanel.Padding = new Padding(16, 12, 16, 12);
        searchCardPanel.Size = new Size(1124, 80);
        searchCardPanel.TabIndex = 1;
        searchCardPanel.Paint += cardPanel_Paint;
        // 
        // searchPanel
        // 
        searchPanel.BackColor = Color.White;
        searchPanel.ColumnCount = 5;
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        searchPanel.Controls.Add(licenseSearchTextBoxLabel, 0, 0);
        searchPanel.Controls.Add(licenseInputWrapper, 0, 1);
        searchPanel.Controls.Add(lastNameSearchTextBoxLabel, 1, 0);
        searchPanel.Controls.Add(lastNameInputWrapper, 1, 1);
        searchPanel.Controls.Add(ageTextBoxLabel, 2, 0);
        searchPanel.Controls.Add(ageInputWrapper, 2, 1);
        searchPanel.Controls.Add(statusComboBoxLabel, 3, 0);
        searchPanel.Controls.Add(statusComboWrapper, 3, 1);
        searchPanel.Controls.Add(filterButtonsPanel, 4, 1);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(16, 12);
        searchPanel.Name = "searchPanel";
        searchPanel.RowCount = 2;
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        searchPanel.Size = new Size(1092, 56);
        searchPanel.TabIndex = 0;
        // 
        // licenseSearchTextBoxLabel
        // 
        licenseSearchTextBoxLabel.Dock = DockStyle.Fill;
        licenseSearchTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        licenseSearchTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        licenseSearchTextBoxLabel.Location = new Point(0, 0);
        licenseSearchTextBoxLabel.Margin = new Padding(0, 0, 10, 0);
        licenseSearchTextBoxLabel.Name = "licenseSearchTextBoxLabel";
        licenseSearchTextBoxLabel.Size = new Size(263, 20);
        licenseSearchTextBoxLabel.TabIndex = 0;
        licenseSearchTextBoxLabel.Text = "LICENSE / PERMIT NUMBER";
        licenseSearchTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // licenseInputWrapper
        // 
        licenseInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        licenseInputWrapper.Controls.Add(licenseSearchTextBox);
        licenseInputWrapper.Dock = DockStyle.Fill;
        licenseInputWrapper.Location = new Point(0, 23);
        licenseInputWrapper.Margin = new Padding(0, 3, 10, 0);
        licenseInputWrapper.Name = "licenseInputWrapper";
        licenseInputWrapper.Padding = new Padding(10, 7, 10, 5);
        licenseInputWrapper.Size = new Size(263, 33);
        licenseInputWrapper.TabIndex = 1;
        licenseInputWrapper.Paint += inputWrapper_Paint;
        // 
        // licenseSearchTextBox
        // 
        licenseSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        licenseSearchTextBox.BorderStyle = BorderStyle.None;
        licenseSearchTextBox.Dock = DockStyle.Fill;
        licenseSearchTextBox.Font = new Font("Segoe UI", 9.5F);
        licenseSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        licenseSearchTextBox.Location = new Point(10, 7);
        licenseSearchTextBox.MaxLength = 25;
        licenseSearchTextBox.Name = "licenseSearchTextBox";
        licenseSearchTextBox.Size = new Size(243, 17);
        licenseSearchTextBox.TabIndex = 0;
        licenseSearchTextBox.Enter += inputControl_FocusChanged;
        licenseSearchTextBox.Leave += inputControl_FocusChanged;
        // 
        // lastNameSearchTextBoxLabel
        // 
        lastNameSearchTextBoxLabel.Dock = DockStyle.Fill;
        lastNameSearchTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        lastNameSearchTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        lastNameSearchTextBoxLabel.Location = new Point(273, 0);
        lastNameSearchTextBoxLabel.Margin = new Padding(0, 0, 10, 0);
        lastNameSearchTextBoxLabel.Name = "lastNameSearchTextBoxLabel";
        lastNameSearchTextBoxLabel.Size = new Size(273, 20);
        lastNameSearchTextBoxLabel.TabIndex = 2;
        lastNameSearchTextBoxLabel.Text = "LAST NAME CONTAINS";
        lastNameSearchTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lastNameInputWrapper
        // 
        lastNameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        lastNameInputWrapper.Controls.Add(lastNameSearchTextBox);
        lastNameInputWrapper.Dock = DockStyle.Fill;
        lastNameInputWrapper.Location = new Point(273, 23);
        lastNameInputWrapper.Margin = new Padding(0, 3, 10, 0);
        lastNameInputWrapper.Name = "lastNameInputWrapper";
        lastNameInputWrapper.Padding = new Padding(10, 7, 10, 5);
        lastNameInputWrapper.Size = new Size(273, 33);
        lastNameInputWrapper.TabIndex = 3;
        lastNameInputWrapper.Paint += inputWrapper_Paint;
        // 
        // lastNameSearchTextBox
        // 
        lastNameSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        lastNameSearchTextBox.BorderStyle = BorderStyle.None;
        lastNameSearchTextBox.Dock = DockStyle.Fill;
        lastNameSearchTextBox.Font = new Font("Segoe UI", 9.5F);
        lastNameSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        lastNameSearchTextBox.Location = new Point(10, 7);
        lastNameSearchTextBox.MaxLength = 60;
        lastNameSearchTextBox.Name = "lastNameSearchTextBox";
        lastNameSearchTextBox.Size = new Size(253, 17);
        lastNameSearchTextBox.TabIndex = 1;
        lastNameSearchTextBox.Enter += inputControl_FocusChanged;
        lastNameSearchTextBox.Leave += inputControl_FocusChanged;
        // 
        // ageTextBoxLabel
        // 
        ageTextBoxLabel.Dock = DockStyle.Fill;
        ageTextBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        ageTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        ageTextBoxLabel.Location = new Point(556, 0);
        ageTextBoxLabel.Margin = new Padding(0, 0, 10, 0);
        ageTextBoxLabel.Name = "ageTextBoxLabel";
        ageTextBoxLabel.Size = new Size(131, 20);
        ageTextBoxLabel.TabIndex = 4;
        ageTextBoxLabel.Text = "CURRENT AGE";
        ageTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // ageInputWrapper
        // 
        ageInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        ageInputWrapper.Controls.Add(ageTextBox);
        ageInputWrapper.Dock = DockStyle.Fill;
        ageInputWrapper.Location = new Point(556, 23);
        ageInputWrapper.Margin = new Padding(0, 3, 10, 0);
        ageInputWrapper.Name = "ageInputWrapper";
        ageInputWrapper.Padding = new Padding(10, 7, 10, 5);
        ageInputWrapper.Size = new Size(131, 33);
        ageInputWrapper.TabIndex = 5;
        ageInputWrapper.Paint += inputWrapper_Paint;
        // 
        // ageTextBox
        // 
        ageTextBox.BackColor = Color.FromArgb(248, 250, 252);
        ageTextBox.BorderStyle = BorderStyle.None;
        ageTextBox.Dock = DockStyle.Fill;
        ageTextBox.Font = new Font("Segoe UI", 9.5F);
        ageTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        ageTextBox.Location = new Point(10, 7);
        ageTextBox.MaxLength = 4;
        ageTextBox.Name = "ageTextBox";
        ageTextBox.Size = new Size(111, 17);
        ageTextBox.TabIndex = 2;
        ageTextBox.Enter += inputControl_FocusChanged;
        ageTextBox.Leave += inputControl_FocusChanged;
        // 
        // statusComboBoxLabel
        // 
        statusComboBoxLabel.Dock = DockStyle.Fill;
        statusComboBoxLabel.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        statusComboBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusComboBoxLabel.Location = new Point(697, 0);
        statusComboBoxLabel.Margin = new Padding(0, 0, 12, 0);
        statusComboBoxLabel.Name = "statusComboBoxLabel";
        statusComboBoxLabel.Size = new Size(173, 20);
        statusComboBoxLabel.TabIndex = 6;
        statusComboBoxLabel.Text = "RECORD STATUS";
        statusComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // statusComboWrapper
        // 
        statusComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        statusComboWrapper.Controls.Add(statusComboBox);
        statusComboWrapper.Dock = DockStyle.Fill;
        statusComboWrapper.Location = new Point(697, 23);
        statusComboWrapper.Margin = new Padding(0, 3, 12, 0);
        statusComboWrapper.Name = "statusComboWrapper";
        statusComboWrapper.Padding = new Padding(6, 4, 6, 3);
        statusComboWrapper.Size = new Size(173, 33);
        statusComboWrapper.TabIndex = 7;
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
        statusComboBox.Size = new Size(161, 25);
        statusComboBox.TabIndex = 3;
        statusComboBox.Enter += inputControl_FocusChanged;
        statusComboBox.Leave += inputControl_FocusChanged;
        // 
        // filterButtonsPanel
        // 
        filterButtonsPanel.BackColor = Color.White;
        filterButtonsPanel.Controls.Add(searchButton);
        filterButtonsPanel.Controls.Add(clearButton);
        filterButtonsPanel.Dock = DockStyle.Fill;
        filterButtonsPanel.Location = new Point(882, 23);
        filterButtonsPanel.Margin = new Padding(0, 3, 0, 0);
        filterButtonsPanel.Name = "filterButtonsPanel";
        filterButtonsPanel.Size = new Size(210, 33);
        filterButtonsPanel.TabIndex = 8;
        // 
        // searchButton
        // 
        searchButton.BackColor = Color.FromArgb(15, 39, 68);
        searchButton.Cursor = Cursors.Hand;
        searchButton.FlatAppearance.BorderSize = 0;
        searchButton.FlatStyle = FlatStyle.Flat;
        searchButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        searchButton.ForeColor = Color.White;
        searchButton.Location = new Point(0, 0);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(106, 33);
        searchButton.TabIndex = 0;
        searchButton.Text = "&Search";
        searchButton.UseVisualStyleBackColor = false;
        searchButton.Click += searchButton_Click;
        searchButton.Paint += roundedButton_Paint;
        // 
        // clearButton
        // 
        clearButton.BackColor = Color.White;
        clearButton.Cursor = Cursors.Hand;
        clearButton.FlatAppearance.BorderSize = 0;
        clearButton.FlatStyle = FlatStyle.Flat;
        clearButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        clearButton.ForeColor = Color.FromArgb(45, 86, 121);
        clearButton.Location = new Point(114, 0);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(92, 33);
        clearButton.TabIndex = 1;
        clearButton.Text = "C&lear";
        clearButton.UseVisualStyleBackColor = false;
        clearButton.Click += clearButton_Click;
        clearButton.Paint += roundedButton_Paint;
        // 
        // gridCardPanel
        // 
        gridCardPanel.BackColor = Color.White;
        gridCardPanel.Controls.Add(grid);
        gridCardPanel.Dock = DockStyle.Fill;
        gridCardPanel.Location = new Point(28, 180);
        gridCardPanel.Margin = new Padding(0, 4, 0, 12);
        gridCardPanel.Name = "gridCardPanel";
        gridCardPanel.Padding = new Padding(1);
        gridCardPanel.Size = new Size(1124, 454);
        gridCardPanel.TabIndex = 2;
        gridCardPanel.Paint += cardPanel_Paint;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 253, 254);
        grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.Columns.AddRange(new DataGridViewColumn[] { licenseColumn, typeColumn, nameColumn, ageColumn, genderColumn, cityColumn, provinceColumn, statusColumn });
        grid.DataSource = driversBindingSource;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 240, 248);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
        grid.DefaultCellStyle = dataGridViewCellStyle3;
        grid.Dock = DockStyle.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.GridColor = Color.FromArgb(235, 240, 245);
        grid.Location = new Point(1, 1);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.RowTemplate.Height = 40;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1122, 452);
        grid.TabIndex = 0;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.CellPainting += grid_CellPainting;
        grid.SelectionChanged += grid_SelectionChanged;
        // 
        // licenseColumn
        // 
        licenseColumn.DataPropertyName = "LicenseNumber";
        licenseColumn.FillWeight = 140F;
        licenseColumn.HeaderText = "LICENSE / PERMIT";
        licenseColumn.MinimumWidth = 140;
        licenseColumn.Name = "licenseColumn";
        licenseColumn.ReadOnly = true;
        // 
        // typeColumn
        // 
        typeColumn.DataPropertyName = "LicenseTypeName";
        typeColumn.FillWeight = 140F;
        typeColumn.HeaderText = "TYPE";
        typeColumn.MinimumWidth = 140;
        typeColumn.Name = "typeColumn";
        typeColumn.ReadOnly = true;
        // 
        // nameColumn
        // 
        nameColumn.DataPropertyName = "DisplayName";
        nameColumn.FillWeight = 190F;
        nameColumn.HeaderText = "DRIVER NAME";
        nameColumn.MinimumWidth = 190;
        nameColumn.Name = "nameColumn";
        nameColumn.ReadOnly = true;
        // 
        // ageColumn
        // 
        ageColumn.DataPropertyName = "CurrentAge";
        ageColumn.FillWeight = 60F;
        ageColumn.HeaderText = "AGE";
        ageColumn.MinimumWidth = 60;
        ageColumn.Name = "ageColumn";
        ageColumn.ReadOnly = true;
        // 
        // genderColumn
        // 
        genderColumn.DataPropertyName = "Gender";
        genderColumn.FillWeight = 90F;
        genderColumn.HeaderText = "GENDER";
        genderColumn.MinimumWidth = 90;
        genderColumn.Name = "genderColumn";
        genderColumn.ReadOnly = true;
        // 
        // cityColumn
        // 
        cityColumn.DataPropertyName = "CityName";
        cityColumn.FillWeight = 150F;
        cityColumn.HeaderText = "CITY / MUNICIPALITY";
        cityColumn.MinimumWidth = 150;
        cityColumn.Name = "cityColumn";
        cityColumn.ReadOnly = true;
        // 
        // provinceColumn
        // 
        provinceColumn.DataPropertyName = "ProvinceName";
        provinceColumn.FillWeight = 130F;
        provinceColumn.HeaderText = "PROVINCE";
        provinceColumn.MinimumWidth = 130;
        provinceColumn.Name = "provinceColumn";
        provinceColumn.ReadOnly = true;
        // 
        // statusColumn
        // 
        statusColumn.DataPropertyName = "Status";
        statusColumn.FillWeight = 95F;
        statusColumn.HeaderText = "STATUS";
        statusColumn.MinimumWidth = 95;
        statusColumn.Name = "statusColumn";
        statusColumn.ReadOnly = true;
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Controls.Add(actionsPanel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(28, 646);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(1124, 54);
        footerPanel.TabIndex = 3;
        // 
        // statusLabel
        // 
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9.25F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(16, 0, 0, 0);
        statusLabel.Size = new Size(574, 54);
        statusLabel.TabIndex = 0;
        statusLabel.Text = "Ready.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // actionsPanel
        // 
        actionsPanel.BackColor = Color.Transparent;
        actionsPanel.Controls.Add(deactivateButton);
        actionsPanel.Controls.Add(addButton);
        actionsPanel.Controls.Add(editButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.FlowDirection = FlowDirection.RightToLeft;
        actionsPanel.Location = new Point(574, 0);
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 8, 0, 8);
        actionsPanel.Size = new Size(550, 54);
        actionsPanel.TabIndex = 1;
        actionsPanel.WrapContents = false;
        // 
        // deactivateButton
        // 
        deactivateButton.BackColor = Color.White;
        deactivateButton.Cursor = Cursors.Hand;
        deactivateButton.FlatAppearance.BorderSize = 0;
        deactivateButton.FlatStyle = FlatStyle.Flat;
        deactivateButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        deactivateButton.ForeColor = Color.FromArgb(185, 28, 28);
        deactivateButton.Location = new Point(416, 8);
        deactivateButton.Margin = new Padding(6, 0, 6, 0);
        deactivateButton.Name = "deactivateButton";
        deactivateButton.Size = new Size(128, 38);
        deactivateButton.TabIndex = 2;
        deactivateButton.Text = "&Deactivate";
        deactivateButton.UseVisualStyleBackColor = false;
        deactivateButton.EnabledChanged += actionButton_EnabledChanged;
        deactivateButton.Click += deactivateButton_Click;
        deactivateButton.Paint += roundedButton_Paint;
        // 
        // addButton
        // 
        addButton.BackColor = Color.FromArgb(15, 39, 68);
        addButton.Cursor = Cursors.Hand;
        addButton.FlatAppearance.BorderSize = 0;
        addButton.FlatStyle = FlatStyle.Flat;
        addButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        addButton.ForeColor = Color.White;
        addButton.Location = new Point(270, 8);
        addButton.Margin = new Padding(4, 0, 6, 0);
        addButton.Name = "addButton";
        addButton.Size = new Size(134, 38);
        addButton.TabIndex = 0;
        addButton.Text = "+ &Add Driver";
        addButton.UseVisualStyleBackColor = false;
        addButton.Click += addButton_Click;
        addButton.Paint += roundedButton_Paint;
        // 
        // editButton
        // 
        editButton.BackColor = Color.White;
        editButton.Cursor = Cursors.Hand;
        editButton.FlatAppearance.BorderSize = 0;
        editButton.FlatStyle = FlatStyle.Flat;
        editButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        editButton.ForeColor = Color.FromArgb(15, 39, 68);
        editButton.Location = new Point(128, 8);
        editButton.Margin = new Padding(6, 0, 6, 0);
        editButton.Name = "editButton";
        editButton.Size = new Size(132, 38);
        editButton.TabIndex = 1;
        editButton.Text = "&View / Edit";
        editButton.UseVisualStyleBackColor = false;
        editButton.EnabledChanged += actionButton_EnabledChanged;
        editButton.Click += editButton_Click;
        editButton.Paint += roundedButton_Paint;
        // 
        // DriversForm
        // 
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = closeButton;
        ClientSize = new Size(1180, 720);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(980, 580);
        Name = "DriversForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Drivers — Manila-TMO";
        WindowState = FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)driversBindingSource).EndInit();
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        searchCardPanel.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        licenseInputWrapper.ResumeLayout(false);
        licenseInputWrapper.PerformLayout();
        lastNameInputWrapper.ResumeLayout(false);
        lastNameInputWrapper.PerformLayout();
        ageInputWrapper.ResumeLayout(false);
        ageInputWrapper.PerformLayout();
        statusComboWrapper.ResumeLayout(false);
        filterButtonsPanel.ResumeLayout(false);
        gridCardPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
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
        else if (btn == deactivateButton)
        {
            fillColor = Color.White;
            borderColor = Color.FromArgb(254, 202, 202);
            textColor = Color.FromArgb(185, 28, 28);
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

    private void statusLabel_Paint(object? sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        int dotY = (statusLabel.Height - 8) / 2;
        using var dotBrush = new SolidBrush(Color.FromArgb(15, 39, 68));
        e.Graphics.FillEllipse(dotBrush, 2, dotY, 8, 8);
    }

    private void grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != statusColumn.Index || e.Graphics is null)
            return;

        e.PaintBackground(e.ClipBounds, true);

        string statusText = e.FormattedValue?.ToString()?.Trim() ?? string.Empty;
        if (statusText.Length > 0)
        {
            bool isActive = statusText.Equals("Active", StringComparison.OrdinalIgnoreCase);
            Color pillBg = isActive ? Color.FromArgb(236, 253, 245) : Color.FromArgb(241, 245, 249);
            Color pillFg = isActive ? Color.FromArgb(4, 120, 87) : Color.FromArgb(100, 116, 139);

            int pillWidth = Math.Min(e.CellBounds.Width - 20, 78);
            int pillHeight = 24;
            Rectangle pillRect = new Rectangle(
                e.CellBounds.X + 10,
                e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2,
                pillWidth,
                pillHeight);

            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var pillPath = CreateRoundedRect(pillRect, 12);
            using var bgBrush = new SolidBrush(pillBg);
            e.Graphics.FillPath(bgBrush, pillPath);

            using var font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
            TextRenderer.DrawText(
                e.Graphics,
                statusText,
                font,
                pillRect,
                pillFg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // Preserve bottom row hairline
        using var linePen = new Pen(Color.FromArgb(235, 240, 245), 1f);
        e.Graphics.DrawLine(linePen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
        e.Handled = true;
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
