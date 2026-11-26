#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class DriversForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Label titleLabel = null!;
    private TableLayoutPanel searchPanel = null!;
    private Label licenseSearchTextBoxLabel = null!;
    private TextBox licenseSearchTextBox = null!;
    private Label lastNameSearchTextBoxLabel = null!;
    private TextBox lastNameSearchTextBox = null!;
    private Label ageTextBoxLabel = null!;
    private TextBox ageTextBox = null!;
    private Label statusComboBoxLabel = null!;
    private ComboBox statusComboBox = null!;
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
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        driversBindingSource = new BindingSource(components);
        rootLayout = new TableLayoutPanel();
        titleLabel = new Label();
        searchPanel = new TableLayoutPanel();
        licenseSearchTextBoxLabel = new Label();
        licenseSearchTextBox = new TextBox();
        lastNameSearchTextBoxLabel = new Label();
        lastNameSearchTextBox = new TextBox();
        ageTextBoxLabel = new Label();
        ageTextBox = new TextBox();
        statusComboBoxLabel = new Label();
        statusComboBox = new ComboBox();
        grid = new DataGridView();
        licenseColumn = new DataGridViewTextBoxColumn();
        typeColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        ageColumn = new DataGridViewTextBoxColumn();
        genderColumn = new DataGridViewTextBoxColumn();
        cityColumn = new DataGridViewTextBoxColumn();
        provinceColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
        actionsPanel = new FlowLayoutPanel();
        searchButton = new Button();
        clearButton = new Button();
        addButton = new Button();
        editButton = new Button();
        deactivateButton = new Button();
        closeButton = new Button();
        statusLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)driversBindingSource).BeginInit();
        rootLayout.SuspendLayout();
        searchPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        actionsPanel.SuspendLayout();
        SuspendLayout();
        //
        // driversBindingSource
        //
        driversBindingSource.DataSource = typeof(Models.DriverRecord);
        //
        // rootLayout
        //
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(titleLabel, 0, 0);
        rootLayout.Controls.Add(searchPanel, 0, 1);
        rootLayout.Controls.Add(grid, 0, 2);
        rootLayout.Controls.Add(actionsPanel, 0, 3);
        rootLayout.Controls.Add(statusLabel, 0, 4);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(20);
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        rootLayout.Size = new Size(1140, 680);
        rootLayout.TabIndex = 0;
        //
        // titleLabel
        //
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 53, 80);
        titleLabel.Location = new Point(23, 20);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(1094, 44);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Driver Management";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // searchPanel
        //
        searchPanel.ColumnCount = 4;
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        searchPanel.Controls.Add(licenseSearchTextBoxLabel, 0, 0);
        searchPanel.Controls.Add(licenseSearchTextBox, 0, 1);
        searchPanel.Controls.Add(lastNameSearchTextBoxLabel, 1, 0);
        searchPanel.Controls.Add(lastNameSearchTextBox, 1, 1);
        searchPanel.Controls.Add(ageTextBoxLabel, 2, 0);
        searchPanel.Controls.Add(ageTextBox, 2, 1);
        searchPanel.Controls.Add(statusComboBoxLabel, 3, 0);
        searchPanel.Controls.Add(statusComboBox, 3, 1);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(23, 67);
        searchPanel.Name = "searchPanel";
        searchPanel.RowCount = 2;
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        searchPanel.Size = new Size(1094, 78);
        searchPanel.TabIndex = 1;
        //
        // licenseSearchTextBoxLabel
        //
        licenseSearchTextBoxLabel.Dock = DockStyle.Fill;
        licenseSearchTextBoxLabel.Location = new Point(3, 0);
        licenseSearchTextBoxLabel.Name = "licenseSearchTextBoxLabel";
        licenseSearchTextBoxLabel.Size = new Size(322, 28);
        licenseSearchTextBoxLabel.TabIndex = 0;
        licenseSearchTextBoxLabel.Text = "License / permit number";
        licenseSearchTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // licenseSearchTextBox
        //
        licenseSearchTextBox.Dock = DockStyle.Fill;
        licenseSearchTextBox.Location = new Point(3, 31);
        licenseSearchTextBox.MaxLength = 25;
        licenseSearchTextBox.Name = "licenseSearchTextBox";
        licenseSearchTextBox.Size = new Size(322, 25);
        licenseSearchTextBox.TabIndex = 0;
        //
        // lastNameSearchTextBoxLabel
        //
        lastNameSearchTextBoxLabel.Dock = DockStyle.Fill;
        lastNameSearchTextBoxLabel.Location = new Point(331, 0);
        lastNameSearchTextBoxLabel.Name = "lastNameSearchTextBoxLabel";
        lastNameSearchTextBoxLabel.Size = new Size(322, 28);
        lastNameSearchTextBoxLabel.TabIndex = 1;
        lastNameSearchTextBoxLabel.Text = "Last name contains";
        lastNameSearchTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lastNameSearchTextBox
        //
        lastNameSearchTextBox.Dock = DockStyle.Fill;
        lastNameSearchTextBox.Location = new Point(331, 31);
        lastNameSearchTextBox.MaxLength = 60;
        lastNameSearchTextBox.Name = "lastNameSearchTextBox";
        lastNameSearchTextBox.Size = new Size(322, 25);
        lastNameSearchTextBox.TabIndex = 1;
        //
        // ageTextBoxLabel
        //
        ageTextBoxLabel.Dock = DockStyle.Fill;
        ageTextBoxLabel.Location = new Point(659, 0);
        ageTextBoxLabel.Name = "ageTextBoxLabel";
        ageTextBoxLabel.Size = new Size(158, 28);
        ageTextBoxLabel.TabIndex = 2;
        ageTextBoxLabel.Text = "Current age";
        ageTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // ageTextBox
        //
        ageTextBox.Dock = DockStyle.Fill;
        ageTextBox.Location = new Point(659, 31);
        ageTextBox.MaxLength = 4;
        ageTextBox.Name = "ageTextBox";
        ageTextBox.Size = new Size(158, 25);
        ageTextBox.TabIndex = 2;
        //
        // statusComboBoxLabel
        //
        statusComboBoxLabel.Dock = DockStyle.Fill;
        statusComboBoxLabel.Location = new Point(823, 0);
        statusComboBoxLabel.Name = "statusComboBoxLabel";
        statusComboBoxLabel.Size = new Size(268, 28);
        statusComboBoxLabel.TabIndex = 3;
        statusComboBoxLabel.Text = "Record status";
        statusComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // statusComboBox
        //
        statusComboBox.Dock = DockStyle.Fill;
        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.Items.AddRange(new object[] { "Active", "Inactive", "All" });
        statusComboBox.Location = new Point(823, 31);
        statusComboBox.Name = "statusComboBox";
        statusComboBox.Size = new Size(268, 25);
        statusComboBox.TabIndex = 3;
        //
        // grid
        //
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.Columns.AddRange(new DataGridViewColumn[] { licenseColumn, typeColumn, nameColumn, ageColumn, genderColumn, cityColumn, provinceColumn, statusColumn });
        grid.DataSource = driversBindingSource;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(23, 151);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1094, 414);
        grid.TabIndex = 1;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.SelectionChanged += grid_SelectionChanged;
        //
        // licenseColumn
        //
        licenseColumn.DataPropertyName = "LicenseNumber";
        licenseColumn.FillWeight = 140F;
        licenseColumn.HeaderText = "License / permit";
        licenseColumn.MinimumWidth = 140;
        licenseColumn.Name = "licenseColumn";
        licenseColumn.ReadOnly = true;
        //
        // typeColumn
        //
        typeColumn.DataPropertyName = "LicenseTypeName";
        typeColumn.FillWeight = 140F;
        typeColumn.HeaderText = "Type";
        typeColumn.MinimumWidth = 140;
        typeColumn.Name = "typeColumn";
        typeColumn.ReadOnly = true;
        //
        // nameColumn
        //
        nameColumn.DataPropertyName = "DisplayName";
        nameColumn.FillWeight = 190F;
        nameColumn.HeaderText = "Driver name";
        nameColumn.MinimumWidth = 190;
        nameColumn.Name = "nameColumn";
        nameColumn.ReadOnly = true;
        //
        // ageColumn
        //
        ageColumn.DataPropertyName = "CurrentAge";
        ageColumn.FillWeight = 60F;
        ageColumn.HeaderText = "Age";
        ageColumn.MinimumWidth = 60;
        ageColumn.Name = "ageColumn";
        ageColumn.ReadOnly = true;
        //
        // genderColumn
        //
        genderColumn.DataPropertyName = "Gender";
        genderColumn.FillWeight = 90F;
        genderColumn.HeaderText = "Gender";
        genderColumn.MinimumWidth = 90;
        genderColumn.Name = "genderColumn";
        genderColumn.ReadOnly = true;
        //
        // cityColumn
        //
        cityColumn.DataPropertyName = "CityName";
        cityColumn.FillWeight = 150F;
        cityColumn.HeaderText = "City / municipality";
        cityColumn.MinimumWidth = 150;
        cityColumn.Name = "cityColumn";
        cityColumn.ReadOnly = true;
        //
        // provinceColumn
        //
        provinceColumn.DataPropertyName = "ProvinceName";
        provinceColumn.FillWeight = 130F;
        provinceColumn.HeaderText = "Province";
        provinceColumn.MinimumWidth = 130;
        provinceColumn.Name = "provinceColumn";
        provinceColumn.ReadOnly = true;
        //
        // statusColumn
        //
        statusColumn.DataPropertyName = "Status";
        statusColumn.FillWeight = 80F;
        statusColumn.HeaderText = "Status";
        statusColumn.MinimumWidth = 80;
        statusColumn.Name = "statusColumn";
        statusColumn.ReadOnly = true;
        //
        // actionsPanel
        //
        actionsPanel.Controls.Add(searchButton);
        actionsPanel.Controls.Add(clearButton);
        actionsPanel.Controls.Add(addButton);
        actionsPanel.Controls.Add(editButton);
        actionsPanel.Controls.Add(deactivateButton);
        actionsPanel.Controls.Add(closeButton);
        actionsPanel.Dock = DockStyle.Fill;
        actionsPanel.Location = new Point(23, 571);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Size = new Size(1094, 42);
        actionsPanel.TabIndex = 2;
        actionsPanel.WrapContents = false;
        //
        // searchButton
        //
        searchButton.Location = new Point(3, 3);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(125, 34);
        searchButton.TabIndex = 0;
        searchButton.Text = "&Search";
        searchButton.UseVisualStyleBackColor = true;
        searchButton.Click += searchButton_Click;
        //
        // clearButton
        //
        clearButton.Location = new Point(134, 3);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(125, 34);
        clearButton.TabIndex = 1;
        clearButton.Text = "C&lear";
        clearButton.UseVisualStyleBackColor = true;
        clearButton.Click += clearButton_Click;
        //
        // addButton
        //
        addButton.Location = new Point(265, 3);
        addButton.Name = "addButton";
        addButton.Size = new Size(125, 34);
        addButton.TabIndex = 2;
        addButton.Text = "&Add Driver";
        addButton.UseVisualStyleBackColor = true;
        addButton.Click += addButton_Click;
        //
        // editButton
        //
        editButton.Location = new Point(396, 3);
        editButton.Name = "editButton";
        editButton.Size = new Size(125, 34);
        editButton.TabIndex = 3;
        editButton.Text = "&View / Edit";
        editButton.UseVisualStyleBackColor = true;
        editButton.Click += editButton_Click;
        //
        // deactivateButton
        //
        deactivateButton.Location = new Point(527, 3);
        deactivateButton.Name = "deactivateButton";
        deactivateButton.Size = new Size(125, 34);
        deactivateButton.TabIndex = 4;
        deactivateButton.Text = "&Deactivate";
        deactivateButton.UseVisualStyleBackColor = true;
        deactivateButton.Click += deactivateButton_Click;
        //
        // closeButton
        //
        closeButton.Location = new Point(658, 3);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(125, 34);
        closeButton.TabIndex = 5;
        closeButton.Text = "&Close";
        closeButton.UseVisualStyleBackColor = true;
        closeButton.Click += closeButton_Click;
        //
        // statusLabel
        //
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(23, 616);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1094, 44);
        statusLabel.TabIndex = 3;
        statusLabel.Text = "Ready.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // DriversForm
        //
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = closeButton;
        ClientSize = new Size(1140, 680);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(950, 540);
        Name = "DriversForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Drivers — Manila-TMO";
        WindowState = FormWindowState.Maximized;
        ((System.ComponentModel.ISupportInitialize)driversBindingSource).EndInit();
        rootLayout.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        actionsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
