#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class VehiclesForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Label titleLabel = null!;
    private TableLayoutPanel searchPanel = null!;
    private Label plateSearchTextBoxLabel = null!;
    private TextBox plateSearchTextBox = null!;
    private Label ownerSearchTextBoxLabel = null!;
    private TextBox ownerSearchTextBox = null!;
    private Label statusComboBoxLabel = null!;
    private ComboBox statusComboBox = null!;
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
        titleLabel = new Label();
        searchPanel = new TableLayoutPanel();
        plateSearchTextBoxLabel = new Label();
        plateSearchTextBox = new TextBox();
        ownerSearchTextBoxLabel = new Label();
        ownerSearchTextBox = new TextBox();
        statusComboBoxLabel = new Label();
        statusComboBox = new ComboBox();
        grid = new DataGridView();
        actionsPanel = new FlowLayoutPanel();
        searchButton = new Button();
        clearButton = new Button();
        addButton = new Button();
        editButton = new Button();
        deactivateButton = new Button();
        closeButton = new Button();
        statusLabel = new Label();
        rootLayout.SuspendLayout();
        searchPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        actionsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)vehiclesBindingSource).BeginInit();
        vehiclesBindingSource.DataSource = typeof(Models.VehicleRecord);
        SuspendLayout();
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
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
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
        titleLabel.Text = "Vehicle Registration";
        titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // searchPanel
        //
        searchPanel.ColumnCount = 3;
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 37F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        searchPanel.Controls.Add(plateSearchTextBoxLabel, 0, 0);
        searchPanel.Controls.Add(plateSearchTextBox, 0, 1);
        searchPanel.Controls.Add(ownerSearchTextBoxLabel, 1, 0);
        searchPanel.Controls.Add(ownerSearchTextBox, 1, 1);
        searchPanel.Controls.Add(statusComboBoxLabel, 2, 0);
        searchPanel.Controls.Add(statusComboBox, 2, 1);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(23, 67);
        searchPanel.Name = "searchPanel";
        searchPanel.RowCount = 2;
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        searchPanel.Size = new Size(1094, 76);
        searchPanel.TabIndex = 0;
        //
        // plateSearchTextBoxLabel
        //
        plateSearchTextBoxLabel.Dock = DockStyle.Fill;
        plateSearchTextBoxLabel.Location = new Point(3, 0);
        plateSearchTextBoxLabel.Name = "plateSearchTextBoxLabel";
        plateSearchTextBoxLabel.Size = new Size(398, 28);
        plateSearchTextBoxLabel.TabIndex = 0;
        plateSearchTextBoxLabel.Text = "Exact plate number";
        plateSearchTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // plateSearchTextBox
        //
        plateSearchTextBox.Dock = DockStyle.Fill;
        plateSearchTextBox.Location = new Point(3, 31);
        plateSearchTextBox.MaxLength = 20;
        plateSearchTextBox.Name = "plateSearchTextBox";
        plateSearchTextBox.Size = new Size(398, 25);
        plateSearchTextBox.TabIndex = 0;
        //
        // ownerSearchTextBoxLabel
        //
        ownerSearchTextBoxLabel.Dock = DockStyle.Fill;
        ownerSearchTextBoxLabel.Location = new Point(407, 0);
        ownerSearchTextBoxLabel.Name = "ownerSearchTextBoxLabel";
        ownerSearchTextBoxLabel.Size = new Size(409, 28);
        ownerSearchTextBoxLabel.TabIndex = 1;
        ownerSearchTextBoxLabel.Text = "Exact owner license / permit number";
        ownerSearchTextBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // ownerSearchTextBox
        //
        ownerSearchTextBox.Dock = DockStyle.Fill;
        ownerSearchTextBox.Location = new Point(407, 31);
        ownerSearchTextBox.MaxLength = 25;
        ownerSearchTextBox.Name = "ownerSearchTextBox";
        ownerSearchTextBox.Size = new Size(409, 25);
        ownerSearchTextBox.TabIndex = 1;
        //
        // statusComboBoxLabel
        //
        statusComboBoxLabel.Dock = DockStyle.Fill;
        statusComboBoxLabel.Location = new Point(822, 0);
        statusComboBoxLabel.Name = "statusComboBoxLabel";
        statusComboBoxLabel.Size = new Size(269, 28);
        statusComboBoxLabel.TabIndex = 2;
        statusComboBoxLabel.Text = "Record status";
        statusComboBoxLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // statusComboBox
        //
        statusComboBox.Dock = DockStyle.Fill;
        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.Items.AddRange(new object[] { "Active", "Inactive", "All" });
        statusComboBox.Location = new Point(822, 31);
        statusComboBox.Name = "statusComboBox";
        statusComboBox.Size = new Size(269, 25);
        statusComboBox.TabIndex = 2;
        //
        // grid
        //
        plateColumn.Name = "plateColumn";
        plateColumn.HeaderText = "Plate";
        plateColumn.DataPropertyName = "PlateNumber";
        plateColumn.MinimumWidth = 110;
        plateColumn.FillWeight = 110F;
        plateColumn.ReadOnly = true;
        typeColumn.Name = "typeColumn";
        typeColumn.HeaderText = "Type";
        typeColumn.DataPropertyName = "VehicleType";
        typeColumn.MinimumWidth = 85;
        typeColumn.FillWeight = 85F;
        typeColumn.ReadOnly = true;
        colorColumn.Name = "colorColumn";
        colorColumn.HeaderText = "Color";
        colorColumn.DataPropertyName = "VehicleColor";
        colorColumn.MinimumWidth = 85;
        colorColumn.FillWeight = 85F;
        colorColumn.ReadOnly = true;
        makeColumn.Name = "makeColumn";
        makeColumn.HeaderText = "Make";
        makeColumn.DataPropertyName = "VehicleMake";
        makeColumn.MinimumWidth = 100;
        makeColumn.FillWeight = 100F;
        makeColumn.ReadOnly = true;
        ownerLicenseColumn.Name = "ownerLicenseColumn";
        ownerLicenseColumn.HeaderText = "Owner license / permit";
        ownerLicenseColumn.DataPropertyName = "OwnerLicenseNumber";
        ownerLicenseColumn.MinimumWidth = 150;
        ownerLicenseColumn.FillWeight = 150F;
        ownerLicenseColumn.ReadOnly = true;
        ownerNameColumn.Name = "ownerNameColumn";
        ownerNameColumn.HeaderText = "Registered owner";
        ownerNameColumn.DataPropertyName = "OwnerName";
        ownerNameColumn.MinimumWidth = 175;
        ownerNameColumn.FillWeight = 175F;
        ownerNameColumn.ReadOnly = true;
        ownerStatusColumn.Name = "ownerStatusColumn";
        ownerStatusColumn.HeaderText = "Owner status";
        ownerStatusColumn.DataPropertyName = "OwnerStatus";
        ownerStatusColumn.MinimumWidth = 95;
        ownerStatusColumn.FillWeight = 95F;
        ownerStatusColumn.ReadOnly = true;
        statusColumn.Name = "statusColumn";
        statusColumn.HeaderText = "Vehicle status";
        statusColumn.DataPropertyName = "Status";
        statusColumn.MinimumWidth = 95;
        statusColumn.FillWeight = 95F;
        statusColumn.ReadOnly = true;
        grid.Columns.AddRange(new DataGridViewColumn[] { plateColumn, typeColumn, colorColumn, makeColumn, ownerLicenseColumn, ownerNameColumn, ownerStatusColumn, statusColumn });
        grid.AutoGenerateColumns = false;
        grid.DataSource = vehiclesBindingSource;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(23, 149);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1094, 416);
        grid.TabIndex = 1;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.SelectionChanged += grid_SelectionChanged;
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
        searchButton.Size = new Size(128, 34);
        searchButton.TabIndex = 0;
        searchButton.Text = "&Search";
        searchButton.UseVisualStyleBackColor = true;
        searchButton.Click += searchButton_Click;
        //
        // clearButton
        //
        clearButton.Location = new Point(137, 3);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(128, 34);
        clearButton.TabIndex = 1;
        clearButton.Text = "C&lear";
        clearButton.UseVisualStyleBackColor = true;
        clearButton.Click += clearButton_Click;
        //
        // addButton
        //
        addButton.Location = new Point(271, 3);
        addButton.Name = "addButton";
        addButton.Size = new Size(128, 34);
        addButton.TabIndex = 2;
        addButton.Text = "&Register";
        addButton.UseVisualStyleBackColor = true;
        addButton.Click += addButton_Click;
        //
        // editButton
        //
        editButton.Location = new Point(405, 3);
        editButton.Name = "editButton";
        editButton.Size = new Size(128, 34);
        editButton.TabIndex = 3;
        editButton.Text = "&View / Edit";
        editButton.UseVisualStyleBackColor = true;
        editButton.Click += editButton_Click;
        //
        // deactivateButton
        //
        deactivateButton.Location = new Point(539, 3);
        deactivateButton.Name = "deactivateButton";
        deactivateButton.Size = new Size(128, 34);
        deactivateButton.TabIndex = 4;
        deactivateButton.Text = "&Deactivate";
        deactivateButton.UseVisualStyleBackColor = true;
        deactivateButton.Click += deactivateButton_Click;
        //
        // closeButton
        //
        closeButton.Location = new Point(673, 3);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(128, 34);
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
        // VehiclesForm
        //
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = closeButton;
        ClientSize = new Size(1140, 680);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(960, 540);
        Name = "VehiclesForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Vehicles — Manila-TMO";
        rootLayout.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        actionsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)vehiclesBindingSource).EndInit();
        ResumeLayout(false);
    }
}
