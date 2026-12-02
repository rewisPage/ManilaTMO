#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class PersonnelDirectoryForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label breadcrumbLabel = null!;
    private Button closeButton = null!;

    private Panel filterCardPanel = null!;
    private TableLayoutPanel filterGrid = null!;
    private FlowLayoutPanel searchPanel = null!;
    private Label fieldComboLabel = null!;
    private Panel fieldComboWrapper = null!;
    private ComboBox fieldComboBox = null!;
    private Label searchTextLabel = null!;
    private Panel searchInputWrapper = null!;
    private TextBox searchTextBox = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;

    private Panel gridCardPanel = null!;
    private DataGridView grid = null!;
    private Panel footerPanel = null!;
    private Label statusLabel = null!;

    private DataGridViewTextBoxColumn PersonnelNumberColumn = null!;
    private DataGridViewTextBoxColumn FirstNameColumn = null!;
    private DataGridViewTextBoxColumn MiddleNameColumn = null!;
    private DataGridViewTextBoxColumn LastNameColumn = null!;
    private DataGridViewTextBoxColumn SuffixColumn = null!;
    private DataGridViewTextBoxColumn AddressColumn = null!;
    private DataGridViewTextBoxColumn MobileNumberColumn = null!;
    private DataGridViewTextBoxColumn LandlineNumberColumn = null!;
    private DataGridViewTextBoxColumn EmailColumn = null!;
    private DataGridViewCheckBoxColumn IsActiveColumn = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        breadcrumbLabel = new Label();
        closeButton = new Button();
        filterCardPanel = new Panel();
        filterGrid = new TableLayoutPanel();
        fieldComboLabel = new Label();
        searchTextLabel = new Label();
        fieldComboWrapper = new Panel();
        fieldComboBox = new ComboBox();
        searchInputWrapper = new Panel();
        searchTextBox = new TextBox();
        searchButton = new Button();
        clearButton = new Button();
        gridCardPanel = new Panel();
        grid = new DataGridView();
        footerPanel = new Panel();
        statusLabel = new Label();
        searchPanel = new FlowLayoutPanel();
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        filterCardPanel.SuspendLayout();
        filterGrid.SuspendLayout();
        fieldComboWrapper.SuspendLayout();
        searchInputWrapper.SuspendLayout();
        gridCardPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        footerPanel.SuspendLayout();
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
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayout.Size = new Size(1120, 660);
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
        headerPanel.Margin = new Padding(0, 0, 0, 8);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(1068, 50);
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
        titleLabel.Size = new Size(224, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Agency Personnel";
        // 
        // breadcrumbLabel
        // 
        breadcrumbLabel.AutoEllipsis = true;
        breadcrumbLabel.Font = new Font("Segoe UI", 9F);
        breadcrumbLabel.ForeColor = Color.FromArgb(82, 102, 122);
        breadcrumbLabel.Location = new Point(15, 33);
        breadcrumbLabel.Name = "breadcrumbLabel";
        breadcrumbLabel.Size = new Size(880, 17);
        breadcrumbLabel.TabIndex = 2;
        breadcrumbLabel.Text = "MANILA-TMO  •  Personnel Registry  Directory Records";
        breadcrumbLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // closeButton
        // 
        closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        closeButton.BackColor = Color.FromArgb(244, 247, 250);
        closeButton.Cursor = Cursors.Hand;
        closeButton.FlatAppearance.BorderSize = 0;
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.Font = new Font("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        closeButton.ForeColor = Color.FromArgb(51, 65, 85);
        closeButton.Location = new Point(960, 4);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(108, 40);
        closeButton.TabIndex = 4;
        closeButton.Text = "← &Back";
        closeButton.UseVisualStyleBackColor = false;
        closeButton.Click += closeButton_Click;
        closeButton.Paint += roundedButton_Paint;
        // 
        // filterCardPanel
        // 
        filterCardPanel.BackColor = Color.White;
        filterCardPanel.Controls.Add(filterGrid);
        filterCardPanel.Dock = DockStyle.Fill;
        filterCardPanel.Location = new Point(26, 78);
        filterCardPanel.Margin = new Padding(0, 0, 0, 10);
        filterCardPanel.Name = "filterCardPanel";
        filterCardPanel.Padding = new Padding(16, 10, 16, 12);
        filterCardPanel.Size = new Size(1068, 74);
        filterCardPanel.TabIndex = 1;
        filterCardPanel.Paint += cardPanel_Paint;
        // 
        // filterGrid
        // 
        filterGrid.BackColor = Color.White;
        filterGrid.ColumnCount = 4;
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 270F));
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        filterGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
        filterGrid.Controls.Add(fieldComboLabel, 0, 0);
        filterGrid.Controls.Add(searchTextLabel, 1, 0);
        filterGrid.Controls.Add(fieldComboWrapper, 0, 1);
        filterGrid.Controls.Add(searchInputWrapper, 1, 1);
        filterGrid.Controls.Add(searchButton, 2, 1);
        filterGrid.Controls.Add(clearButton, 3, 1);
        filterGrid.Dock = DockStyle.Fill;
        filterGrid.Location = new Point(16, 10);
        filterGrid.Margin = new Padding(0);
        filterGrid.Name = "filterGrid";
        filterGrid.RowCount = 2;
        filterGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        filterGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        filterGrid.Size = new Size(1036, 52);
        filterGrid.TabIndex = 0;
        // 
        // fieldComboLabel
        // 
        fieldComboLabel.Dock = DockStyle.Fill;
        fieldComboLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        fieldComboLabel.ForeColor = Color.FromArgb(82, 102, 122);
        fieldComboLabel.Location = new Point(0, 0);
        fieldComboLabel.Margin = new Padding(0, 0, 12, 0);
        fieldComboLabel.Name = "fieldComboLabel";
        fieldComboLabel.Size = new Size(258, 18);
        fieldComboLabel.TabIndex = 0;
        fieldComboLabel.Text = "SEARCH FIELD";
        fieldComboLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // searchTextLabel
        // 
        searchTextLabel.Dock = DockStyle.Fill;
        searchTextLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        searchTextLabel.ForeColor = Color.FromArgb(82, 102, 122);
        searchTextLabel.Location = new Point(270, 0);
        searchTextLabel.Margin = new Padding(0, 0, 12, 0);
        searchTextLabel.Name = "searchTextLabel";
        searchTextLabel.Size = new Size(550, 18);
        searchTextLabel.TabIndex = 1;
        searchTextLabel.Text = "SEARCH VALUE";
        searchTextLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // fieldComboWrapper
        // 
        fieldComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        fieldComboWrapper.Controls.Add(fieldComboBox);
        fieldComboWrapper.Dock = DockStyle.Fill;
        fieldComboWrapper.Location = new Point(0, 20);
        fieldComboWrapper.Margin = new Padding(0, 2, 12, 0);
        fieldComboWrapper.Name = "fieldComboWrapper";
        fieldComboWrapper.Padding = new Padding(6, 4, 6, 3);
        fieldComboWrapper.Size = new Size(258, 32);
        fieldComboWrapper.TabIndex = 2;
        fieldComboWrapper.Paint += inputWrapper_Paint;
        // 
        // fieldComboBox
        // 
        fieldComboBox.AccessibleName = "Search field";
        fieldComboBox.BackColor = Color.FromArgb(248, 250, 252);
        fieldComboBox.Dock = DockStyle.Fill;
        fieldComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        fieldComboBox.FlatStyle = FlatStyle.Flat;
        fieldComboBox.Font = new Font("Segoe UI", 9.5F);
        fieldComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        fieldComboBox.Items.AddRange(new object[] { "Personnel ID Number", "Last Name" });
        fieldComboBox.Location = new Point(6, 4);
        fieldComboBox.Name = "fieldComboBox";
        fieldComboBox.Size = new Size(246, 25);
        fieldComboBox.TabIndex = 0;
        fieldComboBox.Enter += inputControl_FocusChanged;
        fieldComboBox.Leave += inputControl_FocusChanged;
        // 
        // searchInputWrapper
        // 
        searchInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        searchInputWrapper.Controls.Add(searchTextBox);
        searchInputWrapper.Dock = DockStyle.Fill;
        searchInputWrapper.Location = new Point(270, 20);
        searchInputWrapper.Margin = new Padding(0, 2, 12, 0);
        searchInputWrapper.Name = "searchInputWrapper";
        searchInputWrapper.Padding = new Padding(10, 7, 10, 5);
        searchInputWrapper.Size = new Size(550, 32);
        searchInputWrapper.TabIndex = 3;
        searchInputWrapper.Paint += inputWrapper_Paint;
        // 
        // searchTextBox
        // 
        searchTextBox.AccessibleName = "Search text";
        searchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        searchTextBox.BorderStyle = BorderStyle.None;
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.Font = new Font("Segoe UI", 9.5F);
        searchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        searchTextBox.Location = new Point(10, 7);
        searchTextBox.MaxLength = 60;
        searchTextBox.Name = "searchTextBox";
        searchTextBox.Size = new Size(530, 17);
        searchTextBox.TabIndex = 1;
        searchTextBox.Enter += inputControl_FocusChanged;
        searchTextBox.Leave += inputControl_FocusChanged;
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
        searchButton.Location = new Point(832, 20);
        searchButton.Margin = new Padding(0, 2, 8, 0);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(96, 32);
        searchButton.TabIndex = 2;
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
        clearButton.Location = new Point(936, 20);
        clearButton.Margin = new Padding(0, 2, 0, 0);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(100, 32);
        clearButton.TabIndex = 3;
        clearButton.Text = "Show all";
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
        gridCardPanel.Margin = new Padding(0, 0, 0, 6);
        gridCardPanel.Name = "gridCardPanel";
        gridCardPanel.Padding = new Padding(1);
        gridCardPanel.Size = new Size(1068, 436);
        gridCardPanel.TabIndex = 2;
        gridCardPanel.Paint += cardPanel_Paint;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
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
        grid.Size = new Size(1066, 434);
        grid.TabIndex = 1;
        grid.CellPainting += grid_CellPainting;
        grid.ColumnAdded += grid_ColumnAdded;
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(26, 604);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(1068, 42);
        footerPanel.TabIndex = 3;
        // 
        // statusLabel
        // 
        statusLabel.AccessibleName = "Directory status";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(15, 0, 8, 0);
        statusLabel.Size = new Size(1068, 42);
        statusLabel.TabIndex = 0;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // searchPanel
        // 
        searchPanel.Location = new Point(0, 0);
        searchPanel.Name = "searchPanel";
        searchPanel.Size = new Size(200, 100);
        searchPanel.TabIndex = 0;
        searchPanel.Visible = false;
        // 
        // PersonnelDirectoryForm
        // 
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = closeButton;
        ClientSize = new Size(1120, 660);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(840, 500);
        Name = "PersonnelDirectoryForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Agency Personnel — Manila-TMO";
        WindowState = FormWindowState.Maximized;
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        filterCardPanel.ResumeLayout(false);
        filterGrid.ResumeLayout(false);
        fieldComboWrapper.ResumeLayout(false);
        searchInputWrapper.ResumeLayout(false);
        searchInputWrapper.PerformLayout();
        gridCardPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        footerPanel.ResumeLayout(false);
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Rendering Helpers (Driver Management Design Parity)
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

        bool isPrimary = btn == searchButton;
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

    private void grid_ColumnAdded(object? sender, DataGridViewColumnEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(e.Column.HeaderText))
        {
            e.Column.HeaderText = e.Column.HeaderText.ToUpperInvariant();
        }

        if (e.Column == IsActiveColumn
            || string.Equals(e.Column.DataPropertyName, "IsActive", StringComparison.OrdinalIgnoreCase))
        {
            e.Column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            e.Column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }

    private void grid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        DataGridViewColumn col = grid.Columns[e.ColumnIndex];
        bool isStatusColumn = col == IsActiveColumn
            || string.Equals(col.DataPropertyName, "IsActive", StringComparison.OrdinalIgnoreCase)
            || e.Value is bool;

        if (!isStatusColumn) return;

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

        bool isActive = e.Value is bool flag
            ? flag
            : string.Equals(Convert.ToString(e.Value), "Active", StringComparison.OrdinalIgnoreCase)
              || string.Equals(Convert.ToString(e.Value), "True", StringComparison.OrdinalIgnoreCase);

        string badgeText = isActive ? "Active" : "Inactive";
        Color pillFill = isActive
            ? Color.FromArgb(220, 252, 231)
            : Color.FromArgb(241, 245, 249);
        Color pillText = isActive
            ? Color.FromArgb(21, 128, 61)
            : Color.FromArgb(100, 116, 139);

        int pillWidth = 72;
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
