#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class TrafficEnforcersForm
{
    private System.ComponentModel.IContainer? components;
    private BindingSource trafficEnforcersBindingSource = null!;
    private TableLayoutPanel rootLayout = null!;
    private Label titleLabel = null!;
    private TableLayoutPanel searchPanel = null!;
    private Label badgeLabel = null!;
    private Label nameLabel = null!;
    private Label filterLabel = null!;
    private TextBox badgeSearchTextBox = null!;
    private TextBox nameSearchTextBox = null!;
    private ComboBox statusComboBox = null!;
    private DataGridView grid = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;
    private Button addButton = null!;
    private Button editButton = null!;
    private Button deactivateButton = null!;
    private Button closeButton = null!;
    private Label statusLabel = null!;
    private DataGridViewTextBoxColumn badgeColumn = null!;
    private DataGridViewTextBoxColumn firstNameColumn = null!;
    private DataGridViewTextBoxColumn middleNameColumn = null!;
    private DataGridViewTextBoxColumn lastNameColumn = null!;
    private DataGridViewTextBoxColumn suffixColumn = null!;
    private DataGridViewTextBoxColumn statusColumn = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseResources();
        components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        titleLabel = new Label();
        searchPanel = new TableLayoutPanel();
        badgeLabel = new Label();
        nameLabel = new Label();
        filterLabel = new Label();
        badgeSearchTextBox = new TextBox();
        nameSearchTextBox = new TextBox();
        statusComboBox = new ComboBox();
        grid = new DataGridView();
        trafficEnforcersBindingSource = new BindingSource(components);
        badgeColumn = new DataGridViewTextBoxColumn();
        firstNameColumn = new DataGridViewTextBoxColumn();
        middleNameColumn = new DataGridViewTextBoxColumn();
        lastNameColumn = new DataGridViewTextBoxColumn();
        suffixColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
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
        ((System.ComponentModel.ISupportInitialize)trafficEnforcersBindingSource).BeginInit();
        actionsPanel.SuspendLayout();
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
        rootLayout.Padding = new Padding(24);
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayout.Size = new Size(1108, 648);
        rootLayout.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 55, 82);
        titleLabel.Location = new Point(27, 24);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(1054, 52);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Traffic Enforcer Management";
        // 
        // searchPanel
        // 
        searchPanel.ColumnCount = 3;
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        searchPanel.Controls.Add(badgeLabel, 0, 0);
        searchPanel.Controls.Add(nameLabel, 1, 0);
        searchPanel.Controls.Add(filterLabel, 2, 0);
        searchPanel.Controls.Add(badgeSearchTextBox, 0, 1);
        searchPanel.Controls.Add(nameSearchTextBox, 1, 1);
        searchPanel.Controls.Add(statusComboBox, 2, 1);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(27, 79);
        searchPanel.Name = "searchPanel";
        searchPanel.RowCount = 2;
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        searchPanel.Size = new Size(1054, 74);
        searchPanel.TabIndex = 1;
        // 
        // badgeLabel
        // 
        badgeLabel.Dock = DockStyle.Fill;
        badgeLabel.Location = new Point(3, 0);
        badgeLabel.Name = "badgeLabel";
        badgeLabel.Size = new Size(362, 24);
        badgeLabel.TabIndex = 0;
        badgeLabel.Text = "Exact badge number";
        // 
        // nameLabel
        // 
        nameLabel.Dock = DockStyle.Fill;
        nameLabel.Location = new Point(371, 0);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(415, 24);
        nameLabel.TabIndex = 1;
        nameLabel.Text = "Name contains";
        // 
        // filterLabel
        // 
        filterLabel.Dock = DockStyle.Fill;
        filterLabel.Location = new Point(792, 0);
        filterLabel.Name = "filterLabel";
        filterLabel.Size = new Size(259, 24);
        filterLabel.TabIndex = 2;
        filterLabel.Text = "Record status";
        // 
        // badgeSearchTextBox
        // 
        badgeSearchTextBox.Dock = DockStyle.Top;
        badgeSearchTextBox.Location = new Point(3, 27);
        badgeSearchTextBox.MaxLength = 30;
        badgeSearchTextBox.Name = "badgeSearchTextBox";
        badgeSearchTextBox.Size = new Size(362, 23);
        badgeSearchTextBox.TabIndex = 0;
        // 
        // nameSearchTextBox
        // 
        nameSearchTextBox.Dock = DockStyle.Top;
        nameSearchTextBox.Location = new Point(371, 27);
        nameSearchTextBox.MaxLength = 200;
        nameSearchTextBox.Name = "nameSearchTextBox";
        nameSearchTextBox.Size = new Size(415, 23);
        nameSearchTextBox.TabIndex = 1;
        // 
        // statusComboBox
        // 
        statusComboBox.Dock = DockStyle.Top;
        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.Items.AddRange(new object[] { "Active", "Inactive", "All" });
        statusComboBox.Location = new Point(792, 27);
        statusComboBox.Name = "statusComboBox";
        statusComboBox.Size = new Size(259, 23);
        statusComboBox.TabIndex = 2;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.Columns.AddRange(new DataGridViewColumn[] { badgeColumn, firstNameColumn, middleNameColumn, lastNameColumn, suffixColumn, statusColumn });
        grid.DataSource = trafficEnforcersBindingSource;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(27, 159);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1054, 372);
        grid.TabIndex = 2;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.SelectionChanged += grid_SelectionChanged;
        // 
        // trafficEnforcersBindingSource
        // 
        trafficEnforcersBindingSource.DataSource = typeof(Models.TrafficEnforcerRecord);
        // 
        // badgeColumn
        // 
        badgeColumn.DataPropertyName = "BadgeNumber";
        badgeColumn.HeaderText = "Badge number";
        badgeColumn.MinimumWidth = 80;
        badgeColumn.Name = "badgeColumn";
        badgeColumn.ReadOnly = true;
        // 
        // firstNameColumn
        // 
        firstNameColumn.DataPropertyName = "FirstName";
        firstNameColumn.HeaderText = "First name";
        firstNameColumn.MinimumWidth = 80;
        firstNameColumn.Name = "firstNameColumn";
        firstNameColumn.ReadOnly = true;
        // 
        // middleNameColumn
        // 
        middleNameColumn.DataPropertyName = "MiddleName";
        middleNameColumn.HeaderText = "Middle name";
        middleNameColumn.MinimumWidth = 80;
        middleNameColumn.Name = "middleNameColumn";
        middleNameColumn.ReadOnly = true;
        // 
        // lastNameColumn
        // 
        lastNameColumn.DataPropertyName = "LastName";
        lastNameColumn.HeaderText = "Last name";
        lastNameColumn.MinimumWidth = 80;
        lastNameColumn.Name = "lastNameColumn";
        lastNameColumn.ReadOnly = true;
        // 
        // suffixColumn
        // 
        suffixColumn.DataPropertyName = "Suffix";
        suffixColumn.HeaderText = "Suffix";
        suffixColumn.MinimumWidth = 80;
        suffixColumn.Name = "suffixColumn";
        suffixColumn.ReadOnly = true;
        // 
        // statusColumn
        // 
        statusColumn.DataPropertyName = "Status";
        statusColumn.HeaderText = "Status";
        statusColumn.MinimumWidth = 80;
        statusColumn.Name = "statusColumn";
        statusColumn.ReadOnly = true;
        // 
        // actionsPanel
        // 
        actionsPanel.AutoScroll = true;
        actionsPanel.Controls.Add(searchButton);
        actionsPanel.Controls.Add(clearButton);
        actionsPanel.Controls.Add(addButton);
        actionsPanel.Controls.Add(editButton);
        actionsPanel.Controls.Add(deactivateButton);
        actionsPanel.Controls.Add(closeButton);
        actionsPanel.Dock = DockStyle.Fill;
        actionsPanel.Location = new Point(27, 537);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Size = new Size(1054, 42);
        actionsPanel.TabIndex = 3;
        actionsPanel.WrapContents = false;
        // 
        // searchButton
        // 
        searchButton.Location = new Point(3, 3);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(118, 32);
        searchButton.TabIndex = 0;
        searchButton.Text = "Search";
        searchButton.Click += searchButton_Click;
        // 
        // clearButton
        // 
        clearButton.Location = new Point(127, 3);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(118, 32);
        clearButton.TabIndex = 1;
        clearButton.Text = "Clear";
        clearButton.Click += clearButton_Click;
        // 
        // addButton
        // 
        addButton.Location = new Point(251, 3);
        addButton.Name = "addButton";
        addButton.Size = new Size(118, 32);
        addButton.TabIndex = 2;
        addButton.Text = "Register";
        addButton.Click += addButton_Click;
        // 
        // editButton
        // 
        editButton.Enabled = false;
        editButton.Location = new Point(375, 3);
        editButton.Name = "editButton";
        editButton.Size = new Size(118, 32);
        editButton.TabIndex = 3;
        editButton.Text = "View / Edit";
        editButton.Click += editButton_Click;
        // 
        // deactivateButton
        // 
        deactivateButton.Enabled = false;
        deactivateButton.Location = new Point(499, 3);
        deactivateButton.Name = "deactivateButton";
        deactivateButton.Size = new Size(118, 32);
        deactivateButton.TabIndex = 4;
        deactivateButton.Text = "Deactivate";
        deactivateButton.Click += deactivateButton_Click;
        // 
        // closeButton
        // 
        closeButton.Location = new Point(623, 3);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(118, 32);
        closeButton.TabIndex = 5;
        closeButton.Text = "Close";
        closeButton.Click += closeButton_Click;
        // 
        // statusLabel
        // 
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(27, 582);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1054, 42);
        statusLabel.TabIndex = 4;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // TrafficEnforcersForm
        // 
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = closeButton;
        ClientSize = new Size(1108, 648);
        Controls.Add(rootLayout);
        MinimumSize = new Size(880, 520);
        Name = "TrafficEnforcersForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Traffic Enforcers — Manila-TMO";
        rootLayout.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)trafficEnforcersBindingSource).EndInit();
        actionsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
