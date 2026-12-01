#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class ViolationsForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Label titleLabel = null!;
    private TableLayoutPanel searchPanel = null!;
    private Label searchLabel = null!;
    private TextBox searchTextBox = null!;
    private Label categoryLabel = null!;
    private ComboBox categoryComboBox = null!;
    private Label filterLabel = null!;
    private ComboBox statusComboBox = null!;
    private DataGridView grid = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private FlowLayoutPanel pagingPanel = null!;
    private Label pageLabel = null!;
    private Label statusLabel = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;
    private Button addButton = null!;
    private Button editButton = null!;
    private Button deactivateButton = null!;
    private Button closeButton = null!;
    private Button previousButton = null!;
    private Button nextButton = null!;
    private BindingSource violationsBindingSource = null!;
    private DataGridViewTextBoxColumn idColumn = null!;
    private DataGridViewTextBoxColumn codeColumn = null!;
    private DataGridViewTextBoxColumn nameColumn = null!;
    private DataGridViewTextBoxColumn descriptionColumn = null!;
    private DataGridViewTextBoxColumn categoryColumn = null!;
    private DataGridViewTextBoxColumn fineColumn = null!;
    private DataGridViewTextBoxColumn statusColumn = null!;
    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        rootLayout = new TableLayoutPanel();
        titleLabel = new Label();
        searchPanel = new TableLayoutPanel();
        searchLabel = new Label();
        searchTextBox = new TextBox();
        categoryLabel = new Label();
        categoryComboBox = new ComboBox();
        filterLabel = new Label();
        statusComboBox = new ComboBox();
        grid = new DataGridView();
        violationsBindingSource = new BindingSource(components);
        idColumn = new DataGridViewTextBoxColumn();
        codeColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        descriptionColumn = new DataGridViewTextBoxColumn();
        categoryColumn = new DataGridViewTextBoxColumn();
        fineColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
        actionsPanel = new FlowLayoutPanel();
        searchButton = new Button();
        clearButton = new Button();
        addButton = new Button();
        editButton = new Button();
        deactivateButton = new Button();
        closeButton = new Button();
        pagingPanel = new FlowLayoutPanel();
        previousButton = new Button();
        nextButton = new Button();
        pageLabel = new Label();
        statusLabel = new Label();
        rootLayout.SuspendLayout();
        searchPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)violationsBindingSource).BeginInit();
        actionsPanel.SuspendLayout();
        pagingPanel.SuspendLayout();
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
        rootLayout.Controls.Add(pagingPanel, 0, 4);
        rootLayout.Controls.Add(statusLabel, 0, 5);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(20);
        rootLayout.RowCount = 6;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.Size = new Size(1180, 740);
        rootLayout.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 53, 80);
        titleLabel.Location = new Point(23, 20);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(1134, 48);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Violations Catalog";
        // 
        // searchPanel
        // 
        searchPanel.ColumnCount = 3;
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        searchPanel.Controls.Add(searchLabel, 0, 0);
        searchPanel.Controls.Add(searchTextBox, 0, 1);
        searchPanel.Controls.Add(categoryLabel, 1, 0);
        searchPanel.Controls.Add(categoryComboBox, 1, 1);
        searchPanel.Controls.Add(filterLabel, 2, 0);
        searchPanel.Controls.Add(statusComboBox, 2, 1);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(23, 71);
        searchPanel.Name = "searchPanel";
        searchPanel.RowCount = 2;
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        searchPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        searchPanel.Size = new Size(1134, 74);
        searchPanel.TabIndex = 1;
        // 
        // searchLabel
        // 
        searchLabel.Dock = DockStyle.Fill;
        searchLabel.Font = new Font("Segoe UI", 10F);
        searchLabel.Location = new Point(3, 0);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(447, 28);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "Code or name contains";
        searchLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // searchTextBox
        // 
        searchTextBox.Dock = DockStyle.Top;
        searchTextBox.Location = new Point(3, 31);
        searchTextBox.MaxLength = 150;
        searchTextBox.Name = "searchTextBox";
        searchTextBox.Size = new Size(447, 23);
        searchTextBox.TabIndex = 0;
        // 
        // categoryLabel
        // 
        categoryLabel.Dock = DockStyle.Fill;
        categoryLabel.Font = new Font("Segoe UI", 10F);
        categoryLabel.Location = new Point(456, 0);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Size = new Size(334, 28);
        categoryLabel.TabIndex = 1;
        categoryLabel.Text = "Category";
        categoryLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // categoryComboBox
        // 
        categoryComboBox.Dock = DockStyle.Top;
        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.Items.AddRange(new object[] { "All categories" });
        categoryComboBox.Location = new Point(456, 31);
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.Size = new Size(334, 23);
        categoryComboBox.TabIndex = 1;
        // 
        // filterLabel
        // 
        filterLabel.Dock = DockStyle.Fill;
        filterLabel.Font = new Font("Segoe UI", 10F);
        filterLabel.Location = new Point(796, 0);
        filterLabel.Name = "filterLabel";
        filterLabel.Size = new Size(335, 28);
        filterLabel.TabIndex = 2;
        filterLabel.Text = "Record status";
        filterLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // statusComboBox
        // 
        statusComboBox.Dock = DockStyle.Top;
        statusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        statusComboBox.Items.AddRange(new object[] { "Active", "Inactive", "All" });
        statusComboBox.Location = new Point(796, 31);
        statusComboBox.Name = "statusComboBox";
        statusComboBox.Size = new Size(335, 23);
        statusComboBox.TabIndex = 2;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.Columns.AddRange(new DataGridViewColumn[] { idColumn, codeColumn, nameColumn, descriptionColumn, categoryColumn, fineColumn, statusColumn });
        grid.DataSource = violationsBindingSource;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(23, 151);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1134, 428);
        grid.TabIndex = 1;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.SelectionChanged += grid_SelectionChanged;
        // 
        // violationsBindingSource
        // 
        violationsBindingSource.DataSource = typeof(Models.ViolationRecord);
        // 
        // idColumn
        // 
        idColumn.DataPropertyName = "ViolationID";
        idColumn.HeaderText = "ID";
        idColumn.MinimumWidth = 50;
        idColumn.Name = "idColumn";
        idColumn.ReadOnly = true;
        idColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // codeColumn
        // 
        codeColumn.DataPropertyName = "ViolationCode";
        codeColumn.HeaderText = "Code";
        codeColumn.MinimumWidth = 50;
        codeColumn.Name = "codeColumn";
        codeColumn.ReadOnly = true;
        codeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // nameColumn
        // 
        nameColumn.DataPropertyName = "ViolationName";
        nameColumn.HeaderText = "Name";
        nameColumn.MinimumWidth = 50;
        nameColumn.Name = "nameColumn";
        nameColumn.ReadOnly = true;
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // descriptionColumn
        // 
        descriptionColumn.DataPropertyName = "ViolationDescription";
        descriptionColumn.HeaderText = "Description";
        descriptionColumn.MinimumWidth = 50;
        descriptionColumn.Name = "descriptionColumn";
        descriptionColumn.ReadOnly = true;
        descriptionColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // categoryColumn
        // 
        categoryColumn.DataPropertyName = "Category";
        categoryColumn.HeaderText = "Category";
        categoryColumn.MinimumWidth = 50;
        categoryColumn.Name = "categoryColumn";
        categoryColumn.ReadOnly = true;
        categoryColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // fineColumn
        // 
        fineColumn.DataPropertyName = "FineAmount";
        dataGridViewCellStyle1.Format = "N2";
        dataGridViewCellStyle1.FormatProvider = new System.Globalization.CultureInfo("en-PH");
        fineColumn.DefaultCellStyle = dataGridViewCellStyle1;
        fineColumn.HeaderText = "Current fine (PHP)";
        fineColumn.MinimumWidth = 50;
        fineColumn.Name = "fineColumn";
        fineColumn.ReadOnly = true;
        fineColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // statusColumn
        // 
        statusColumn.DataPropertyName = "Status";
        statusColumn.HeaderText = "Status";
        statusColumn.MinimumWidth = 50;
        statusColumn.Name = "statusColumn";
        statusColumn.ReadOnly = true;
        statusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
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
        actionsPanel.Location = new Point(23, 585);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Size = new Size(1134, 42);
        actionsPanel.TabIndex = 2;
        actionsPanel.WrapContents = false;
        // 
        // searchButton
        // 
        searchButton.Location = new Point(3, 3);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(120, 34);
        searchButton.TabIndex = 0;
        searchButton.Text = "Search";
        searchButton.Click += searchButton_Click;
        // 
        // clearButton
        // 
        clearButton.Location = new Point(129, 3);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(120, 34);
        clearButton.TabIndex = 1;
        clearButton.Text = "Clear";
        clearButton.Click += clearButton_Click;
        // 
        // addButton
        // 
        addButton.Location = new Point(255, 3);
        addButton.Name = "addButton";
        addButton.Size = new Size(120, 34);
        addButton.TabIndex = 2;
        addButton.Text = "Add Violation";
        addButton.Click += addButton_Click;
        // 
        // editButton
        // 
        editButton.Location = new Point(381, 3);
        editButton.Name = "editButton";
        editButton.Size = new Size(120, 34);
        editButton.TabIndex = 3;
        editButton.Text = "View / Edit";
        editButton.Click += editButton_Click;
        // 
        // deactivateButton
        // 
        deactivateButton.Location = new Point(507, 3);
        deactivateButton.Name = "deactivateButton";
        deactivateButton.Size = new Size(120, 34);
        deactivateButton.TabIndex = 4;
        deactivateButton.Text = "Deactivate";
        deactivateButton.Click += deactivateButton_Click;
        // 
        // closeButton
        // 
        closeButton.Location = new Point(633, 3);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(120, 34);
        closeButton.TabIndex = 5;
        closeButton.Text = "Close";
        closeButton.Click += closeButton_Click;
        // 
        // pagingPanel
        // 
        pagingPanel.Controls.Add(previousButton);
        pagingPanel.Controls.Add(nextButton);
        pagingPanel.Controls.Add(pageLabel);
        pagingPanel.Dock = DockStyle.Fill;
        pagingPanel.Location = new Point(23, 633);
        pagingPanel.Name = "pagingPanel";
        pagingPanel.Size = new Size(1134, 36);
        pagingPanel.TabIndex = 3;
        // 
        // previousButton
        // 
        previousButton.Location = new Point(3, 3);
        previousButton.Name = "previousButton";
        previousButton.Size = new Size(120, 34);
        previousButton.TabIndex = 6;
        previousButton.Text = "Previous";
        previousButton.Click += previousButton_Click;
        // 
        // nextButton
        // 
        nextButton.Location = new Point(129, 3);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(120, 34);
        nextButton.TabIndex = 7;
        nextButton.Text = "Next";
        nextButton.Click += nextButton_Click;
        // 
        // pageLabel
        // 
        pageLabel.AutoSize = true;
        pageLabel.Location = new Point(255, 0);
        pageLabel.Name = "pageLabel";
        pageLabel.Padding = new Padding(12, 9, 0, 0);
        pageLabel.Size = new Size(12, 24);
        pageLabel.TabIndex = 8;
        // 
        // statusLabel
        // 
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(23, 672);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1134, 48);
        statusLabel.TabIndex = 4;
        // 
        // ViolationsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 740);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(920, 600);
        Name = "ViolationsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Violations — Manila-TMO";
        rootLayout.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)violationsBindingSource).EndInit();
        actionsPanel.ResumeLayout(false);
        pagingPanel.ResumeLayout(false);
        pagingPanel.PerformLayout();
        ResumeLayout(false);
    }
}
