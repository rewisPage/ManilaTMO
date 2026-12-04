#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class ViolationsForm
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
    private Label searchLabel = null!;
    private Panel searchInputWrapper = null!;
    private TextBox searchTextBox = null!;
    private Label categoryLabel = null!;
    private Panel categoryComboWrapper = null!;
    private ComboBox categoryComboBox = null!;
    private Label filterLabel = null!;
    private Panel statusComboWrapper = null!;
    private ComboBox statusComboBox = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;

    private Panel gridCardPanel = null!;
    private DataGridView grid = null!;
    private BindingSource violationsBindingSource = null!;
    private DataGridViewTextBoxColumn idColumn = null!;
    private DataGridViewTextBoxColumn codeColumn = null!;
    private DataGridViewTextBoxColumn nameColumn = null!;
    private DataGridViewTextBoxColumn descriptionColumn = null!;
    private DataGridViewTextBoxColumn categoryColumn = null!;
    private DataGridViewTextBoxColumn fineColumn = null!;
    private DataGridViewTextBoxColumn statusColumn = null!;

    private Panel footerPanel = null!;
    private FlowLayoutPanel pagingPanel = null!;
    private Button previousButton = null!;
    private Button nextButton = null!;
    private Label pageLabel = null!;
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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        breadcrumbLabel = new Label();
        closeButton = new Button();
        filterCardPanel = new Panel();
        searchPanel = new TableLayoutPanel();
        searchLabel = new Label();
        categoryLabel = new Label();
        filterLabel = new Label();
        searchInputWrapper = new Panel();
        searchTextBox = new TextBox();
        categoryComboWrapper = new Panel();
        categoryComboBox = new ComboBox();
        statusComboWrapper = new Panel();
        statusComboBox = new ComboBox();
        searchButton = new Button();
        clearButton = new Button();
        gridCardPanel = new Panel();
        grid = new DataGridView();
        idColumn = new DataGridViewTextBoxColumn();
        codeColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        descriptionColumn = new DataGridViewTextBoxColumn();
        categoryColumn = new DataGridViewTextBoxColumn();
        fineColumn = new DataGridViewTextBoxColumn();
        statusColumn = new DataGridViewTextBoxColumn();
        violationsBindingSource = new BindingSource(components);
        footerPanel = new Panel();
        pagingPanel = new FlowLayoutPanel();
        previousButton = new Button();
        nextButton = new Button();
        pageLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        addButton = new Button();
        editButton = new Button();
        deactivateButton = new Button();
        statusLabel = new Label();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        filterCardPanel.SuspendLayout();
        searchPanel.SuspendLayout();
        searchInputWrapper.SuspendLayout();
        categoryComboWrapper.SuspendLayout();
        statusComboWrapper.SuspendLayout();
        gridCardPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)violationsBindingSource).BeginInit();
        footerPanel.SuspendLayout();
        pagingPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        SuspendLayout();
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
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 86F));
        rootLayout.Size = new Size(1180, 740);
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
        headerPanel.Size = new Size(1128, 52);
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
        titleLabel.Size = new Size(228, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Violations Catalog";
        // 
        // breadcrumbLabel
        // 
        breadcrumbLabel.AutoEllipsis = true;
        breadcrumbLabel.Font = new Font("Segoe UI", 9F);
        breadcrumbLabel.ForeColor = Color.FromArgb(82, 102, 122);
        breadcrumbLabel.Location = new Point(15, 33);
        breadcrumbLabel.Name = "breadcrumbLabel";
        breadcrumbLabel.Size = new Size(960, 17);
        breadcrumbLabel.TabIndex = 2;
        breadcrumbLabel.Text = "MANILA-TMO  •  Violation Catalog  Offenses, Categories & Fine Schedule";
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
        closeButton.Location = new Point(1020, 4);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(108, 40);
        closeButton.TabIndex = 5;
        closeButton.Text = "Close";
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
        filterCardPanel.Size = new Size(1128, 74);
        filterCardPanel.TabIndex = 1;
        filterCardPanel.Paint += cardPanel_Paint;
        // 
        // searchPanel
        // 
        searchPanel.BackColor = Color.White;
        searchPanel.ColumnCount = 5;
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        searchPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        searchPanel.Controls.Add(searchLabel, 0, 0);
        searchPanel.Controls.Add(categoryLabel, 1, 0);
        searchPanel.Controls.Add(filterLabel, 2, 0);
        searchPanel.Controls.Add(searchInputWrapper, 0, 1);
        searchPanel.Controls.Add(categoryComboWrapper, 1, 1);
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
        searchPanel.Size = new Size(1096, 52);
        searchPanel.TabIndex = 1;
        // 
        // searchLabel
        // 
        searchLabel.Dock = DockStyle.Fill;
        searchLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        searchLabel.ForeColor = Color.FromArgb(82, 102, 122);
        searchLabel.Location = new Point(0, 0);
        searchLabel.Margin = new Padding(0, 0, 12, 0);
        searchLabel.Name = "searchLabel";
        searchLabel.Size = new Size(362, 18);
        searchLabel.TabIndex = 0;
        searchLabel.Text = "CODE OR NAME CONTAINS";
        searchLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // categoryLabel
        // 
        categoryLabel.Dock = DockStyle.Fill;
        categoryLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        categoryLabel.ForeColor = Color.FromArgb(82, 102, 122);
        categoryLabel.Location = new Point(374, 0);
        categoryLabel.Margin = new Padding(0, 0, 12, 0);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Size = new Size(264, 18);
        categoryLabel.TabIndex = 1;
        categoryLabel.Text = "CATEGORY";
        categoryLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // filterLabel
        // 
        filterLabel.Dock = DockStyle.Fill;
        filterLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        filterLabel.ForeColor = Color.FromArgb(82, 102, 122);
        filterLabel.Location = new Point(650, 0);
        filterLabel.Margin = new Padding(0, 0, 12, 0);
        filterLabel.Name = "filterLabel";
        filterLabel.Size = new Size(228, 18);
        filterLabel.TabIndex = 2;
        filterLabel.Text = "RECORD STATUS";
        filterLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // searchInputWrapper
        // 
        searchInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        searchInputWrapper.Controls.Add(searchTextBox);
        searchInputWrapper.Dock = DockStyle.Fill;
        searchInputWrapper.Location = new Point(0, 20);
        searchInputWrapper.Margin = new Padding(0, 2, 12, 0);
        searchInputWrapper.Name = "searchInputWrapper";
        searchInputWrapper.Padding = new Padding(10, 7, 10, 5);
        searchInputWrapper.Size = new Size(362, 32);
        searchInputWrapper.TabIndex = 3;
        searchInputWrapper.Paint += inputWrapper_Paint;
        // 
        // searchTextBox
        // 
        searchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        searchTextBox.BorderStyle = BorderStyle.None;
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.Font = new Font("Segoe UI", 9.5F);
        searchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        searchTextBox.Location = new Point(10, 7);
        searchTextBox.MaxLength = 150;
        searchTextBox.Name = "searchTextBox";
        searchTextBox.Size = new Size(342, 17);
        searchTextBox.TabIndex = 0;
        searchTextBox.Enter += inputControl_FocusChanged;
        searchTextBox.Leave += inputControl_FocusChanged;
        // 
        // categoryComboWrapper
        // 
        categoryComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        categoryComboWrapper.Controls.Add(categoryComboBox);
        categoryComboWrapper.Dock = DockStyle.Fill;
        categoryComboWrapper.Location = new Point(374, 20);
        categoryComboWrapper.Margin = new Padding(0, 2, 12, 0);
        categoryComboWrapper.Name = "categoryComboWrapper";
        categoryComboWrapper.Padding = new Padding(6, 4, 6, 3);
        categoryComboWrapper.Size = new Size(264, 32);
        categoryComboWrapper.TabIndex = 4;
        categoryComboWrapper.Paint += inputWrapper_Paint;
        // 
        // categoryComboBox
        // 
        categoryComboBox.BackColor = Color.FromArgb(248, 250, 252);
        categoryComboBox.Dock = DockStyle.Fill;
        categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        categoryComboBox.FlatStyle = FlatStyle.Flat;
        categoryComboBox.Font = new Font("Segoe UI", 9.5F);
        categoryComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        categoryComboBox.Items.AddRange(new object[] { "All categories" });
        categoryComboBox.Location = new Point(6, 4);
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.Size = new Size(252, 25);
        categoryComboBox.TabIndex = 1;
        categoryComboBox.Enter += inputControl_FocusChanged;
        categoryComboBox.Leave += inputControl_FocusChanged;
        // 
        // statusComboWrapper
        // 
        statusComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        statusComboWrapper.Controls.Add(statusComboBox);
        statusComboWrapper.Dock = DockStyle.Fill;
        statusComboWrapper.Location = new Point(650, 20);
        statusComboWrapper.Margin = new Padding(0, 2, 12, 0);
        statusComboWrapper.Name = "statusComboWrapper";
        statusComboWrapper.Padding = new Padding(6, 4, 6, 3);
        statusComboWrapper.Size = new Size(228, 32);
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
        statusComboBox.Size = new Size(216, 25);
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
        searchButton.Location = new Point(890, 20);
        searchButton.Margin = new Padding(0, 2, 8, 0);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(96, 32);
        searchButton.TabIndex = 0;
        searchButton.Text = "Search";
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
        clearButton.Location = new Point(994, 20);
        clearButton.Margin = new Padding(0, 2, 0, 0);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(102, 32);
        clearButton.TabIndex = 1;
        clearButton.Text = "Clear";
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
        gridCardPanel.Size = new Size(1128, 470);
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
        grid.Columns.AddRange(new DataGridViewColumn[] { idColumn, codeColumn, nameColumn, descriptionColumn, categoryColumn, fineColumn, statusColumn });
        grid.DataSource = violationsBindingSource;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = Color.White;
        dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle3.Padding = new Padding(14, 9, 14, 9);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        grid.DefaultCellStyle = dataGridViewCellStyle3;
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
        grid.Size = new Size(1126, 468);
        grid.TabIndex = 1;
        grid.CellDoubleClick += grid_CellDoubleClick;
        grid.CellPainting += grid_CellPainting;
        grid.SelectionChanged += grid_SelectionChanged;
        // 
        // idColumn
        // 
        idColumn.DataPropertyName = "ViolationID";
        idColumn.FillWeight = 52F;
        idColumn.HeaderText = "ID";
        idColumn.MinimumWidth = 50;
        idColumn.Name = "idColumn";
        idColumn.ReadOnly = true;
        idColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // codeColumn
        // 
        codeColumn.DataPropertyName = "ViolationCode";
        codeColumn.FillWeight = 85F;
        codeColumn.HeaderText = "CODE";
        codeColumn.MinimumWidth = 75;
        codeColumn.Name = "codeColumn";
        codeColumn.ReadOnly = true;
        codeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // nameColumn
        // 
        nameColumn.DataPropertyName = "ViolationName";
        nameColumn.FillWeight = 165F;
        nameColumn.HeaderText = "NAME";
        nameColumn.MinimumWidth = 130;
        nameColumn.Name = "nameColumn";
        nameColumn.ReadOnly = true;
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // descriptionColumn
        // 
        descriptionColumn.DataPropertyName = "ViolationDescription";
        descriptionColumn.FillWeight = 220F;
        descriptionColumn.HeaderText = "DESCRIPTION";
        descriptionColumn.MinimumWidth = 160;
        descriptionColumn.Name = "descriptionColumn";
        descriptionColumn.ReadOnly = true;
        descriptionColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // categoryColumn
        // 
        categoryColumn.DataPropertyName = "Category";
        categoryColumn.FillWeight = 115F;
        categoryColumn.HeaderText = "CATEGORY";
        categoryColumn.MinimumWidth = 95;
        categoryColumn.Name = "categoryColumn";
        categoryColumn.ReadOnly = true;
        categoryColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // fineColumn
        // 
        fineColumn.DataPropertyName = "FineAmount";
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle2.Format = "N2";
        dataGridViewCellStyle2.FormatProvider = new System.Globalization.CultureInfo("en-PH");
        fineColumn.DefaultCellStyle = dataGridViewCellStyle2;
        fineColumn.FillWeight = 115F;
        fineColumn.HeaderText = "CURRENT FINE (PHP)";
        fineColumn.MinimumWidth = 115;
        fineColumn.Name = "fineColumn";
        fineColumn.ReadOnly = true;
        fineColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // statusColumn
        // 
        statusColumn.DataPropertyName = "Status";
        statusColumn.FillWeight = 90F;
        statusColumn.HeaderText = "STATUS";
        statusColumn.MinimumWidth = 90;
        statusColumn.Name = "statusColumn";
        statusColumn.ReadOnly = true;
        statusColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // violationsBindingSource
        // 
        violationsBindingSource.DataSource = typeof(Models.ViolationRecord);
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(pagingPanel);
        footerPanel.Controls.Add(actionsPanel);
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(26, 640);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(1128, 86);
        footerPanel.TabIndex = 3;
        // 
        // pagingPanel
        // 
        pagingPanel.BackColor = Color.Transparent;
        pagingPanel.Controls.Add(previousButton);
        pagingPanel.Controls.Add(nextButton);
        pagingPanel.Controls.Add(pageLabel);
        pagingPanel.Dock = DockStyle.Left;
        pagingPanel.Location = new Point(0, 0);
        pagingPanel.Margin = new Padding(0);
        pagingPanel.Name = "pagingPanel";
        pagingPanel.Padding = new Padding(0, 6, 0, 6);
        pagingPanel.Size = new Size(460, 52);
        pagingPanel.TabIndex = 3;
        pagingPanel.WrapContents = false;
        // 
        // previousButton
        // 
        previousButton.BackColor = Color.White;
        previousButton.Cursor = Cursors.Hand;
        previousButton.FlatAppearance.BorderSize = 0;
        previousButton.FlatStyle = FlatStyle.Flat;
        previousButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        previousButton.ForeColor = Color.FromArgb(15, 39, 68);
        previousButton.Location = new Point(0, 6);
        previousButton.Margin = new Padding(0, 0, 6, 0);
        previousButton.Name = "previousButton";
        previousButton.Size = new Size(104, 36);
        previousButton.TabIndex = 6;
        previousButton.Text = "Previous";
        previousButton.UseVisualStyleBackColor = false;
        previousButton.EnabledChanged += actionButton_EnabledChanged;
        previousButton.Click += previousButton_Click;
        previousButton.Paint += roundedButton_Paint;
        // 
        // nextButton
        // 
        nextButton.BackColor = Color.White;
        nextButton.Cursor = Cursors.Hand;
        nextButton.FlatAppearance.BorderSize = 0;
        nextButton.FlatStyle = FlatStyle.Flat;
        nextButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        nextButton.ForeColor = Color.FromArgb(15, 39, 68);
        nextButton.Location = new Point(110, 6);
        nextButton.Margin = new Padding(0, 0, 10, 0);
        nextButton.Name = "nextButton";
        nextButton.Size = new Size(104, 36);
        nextButton.TabIndex = 7;
        nextButton.Text = "Next";
        nextButton.UseVisualStyleBackColor = false;
        nextButton.EnabledChanged += actionButton_EnabledChanged;
        nextButton.Click += nextButton_Click;
        nextButton.Paint += roundedButton_Paint;
        // 
        // pageLabel
        // 
        pageLabel.AutoSize = true;
        pageLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        pageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        pageLabel.Location = new Point(224, 6);
        pageLabel.Margin = new Padding(0);
        pageLabel.Name = "pageLabel";
        pageLabel.Padding = new Padding(4, 10, 0, 0);
        pageLabel.Size = new Size(4, 25);
        pageLabel.TabIndex = 8;
        // 
        // actionsPanel
        // 
        actionsPanel.BackColor = Color.Transparent;
        actionsPanel.Controls.Add(addButton);
        actionsPanel.Controls.Add(editButton);
        actionsPanel.Controls.Add(deactivateButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.Location = new Point(734, 0);
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 6, 0, 6);
        actionsPanel.Size = new Size(394, 52);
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
        addButton.Size = new Size(124, 36);
        addButton.TabIndex = 2;
        addButton.Text = "+ Add Violation";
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
        editButton.Location = new Point(140, 6);
        editButton.Margin = new Padding(6, 0, 6, 0);
        editButton.Name = "editButton";
        editButton.Size = new Size(118, 36);
        editButton.TabIndex = 3;
        editButton.Text = "View / Edit";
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
        deactivateButton.Location = new Point(270, 6);
        deactivateButton.Margin = new Padding(6, 0, 0, 0);
        deactivateButton.Name = "deactivateButton";
        deactivateButton.Size = new Size(120, 36);
        deactivateButton.TabIndex = 4;
        deactivateButton.Text = "Deactivate";
        deactivateButton.UseVisualStyleBackColor = false;
        deactivateButton.EnabledChanged += actionButton_EnabledChanged;
        deactivateButton.Click += deactivateButton_Click;
        deactivateButton.Paint += roundedButton_Paint;
        // 
        // statusLabel
        // 
        statusLabel.AutoEllipsis = true;
        statusLabel.Dock = DockStyle.Bottom;
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(0, 52);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(15, 0, 8, 0);
        statusLabel.Size = new Size(1128, 34);
        statusLabel.TabIndex = 4;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // ViolationsForm
        // 
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = closeButton;
        ClientSize = new Size(1180, 740);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(920, 600);
        Name = "ViolationsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Violations — Manila-TMO";
        WindowState = FormWindowState.Maximized;
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        filterCardPanel.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchInputWrapper.ResumeLayout(false);
        searchInputWrapper.PerformLayout();
        categoryComboWrapper.ResumeLayout(false);
        statusComboWrapper.ResumeLayout(false);
        gridCardPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)violationsBindingSource).EndInit();
        footerPanel.ResumeLayout(false);
        pagingPanel.ResumeLayout(false);
        pagingPanel.PerformLayout();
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
        if (grid.Columns[e.ColumnIndex] != statusColumn) return;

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
