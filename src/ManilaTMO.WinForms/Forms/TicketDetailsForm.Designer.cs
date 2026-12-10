#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class TicketDetailsForm
{
    private System.ComponentModel.IContainer? components;
    private BindingSource chargesBindingSource = null!;
    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Panel headerTitlePanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private TabControl tabs = null!;
    private TabPage peopleTab = null!;
    private Panel peopleCardPanel = null!;
    private Label peopleHeaderLabel = null!;
    private TextBox peopleTextBox = null!;
    private TabPage incidentTab = null!;
    private TableLayoutPanel incidentLayout = null!;
    private Panel incidentCardPanel = null!;
    private Label incidentHeaderLabel = null!;
    private TextBox incidentTextBox = null!;
    private Panel chargesCardPanel = null!;
    private DataGridView chargesGrid = null!;
    private Panel totalCardPanel = null!;
    private Label totalLabel = null!;
    private TabPage photoTab = null!;
    private Panel photoCardPanel = null!;
    private TableLayoutPanel photoLayout = null!;
    private PictureBox photoPictureBox = null!;
    private Label photoStatusLabel = null!;
    private FlowLayoutPanel actionsLayout = null!;
    private Button refreshButton = null!;
    private Button closeButton = null!;
    private Label statusLabel = null!;
    private DataGridViewTextBoxColumn idColumn = null!;
    private DataGridViewTextBoxColumn codeColumn = null!;
    private DataGridViewTextBoxColumn nameColumn = null!;
    private DataGridViewTextBoxColumn amountColumn = null!;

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
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        chargesBindingSource = new BindingSource(components);
        rootLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        headerTitlePanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        tabs = new TabControl();
        peopleTab = new TabPage();
        peopleCardPanel = new Panel();
        peopleTextBox = new TextBox();
        peopleHeaderLabel = new Label();
        incidentTab = new TabPage();
        incidentLayout = new TableLayoutPanel();
        incidentCardPanel = new Panel();
        incidentTextBox = new TextBox();
        incidentHeaderLabel = new Label();
        chargesCardPanel = new Panel();
        chargesGrid = new DataGridView();
        idColumn = new DataGridViewTextBoxColumn();
        codeColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        amountColumn = new DataGridViewTextBoxColumn();
        totalCardPanel = new Panel();
        totalLabel = new Label();
        photoTab = new TabPage();
        photoCardPanel = new Panel();
        photoLayout = new TableLayoutPanel();
        photoPictureBox = new PictureBox();
        photoStatusLabel = new Label();
        actionsLayout = new FlowLayoutPanel();
        refreshButton = new Button();
        closeButton = new Button();
        statusLabel = new Label();
        ((System.ComponentModel.ISupportInitialize)chargesBindingSource).BeginInit();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitlePanel.SuspendLayout();
        tabs.SuspendLayout();
        peopleTab.SuspendLayout();
        peopleCardPanel.SuspendLayout();
        incidentTab.SuspendLayout();
        incidentLayout.SuspendLayout();
        incidentCardPanel.SuspendLayout();
        chargesCardPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)chargesGrid).BeginInit();
        totalCardPanel.SuspendLayout();
        photoTab.SuspendLayout();
        photoCardPanel.SuspendLayout();
        photoLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).BeginInit();
        actionsLayout.SuspendLayout();
        SuspendLayout();
        // 
        // chargesBindingSource
        // 
        chargesBindingSource.DataSource = typeof(Models.TicketChargeDetail);
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(tabs, 0, 1);
        rootLayout.Controls.Add(actionsLayout, 0, 2);
        rootLayout.Controls.Add(statusLabel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 18, 26, 14);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        rootLayout.Size = new Size(1040, 740);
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
        headerLayout.Size = new Size(988, 54);
        headerLayout.TabIndex = 0;
        // 
        // headerTitlePanel
        // 
        headerTitlePanel.BackColor = Color.Transparent;
        headerTitlePanel.Controls.Add(headerAccentBar);
        headerTitlePanel.Controls.Add(titleLabel);
        headerTitlePanel.Controls.Add(subtitleLabel);
        headerTitlePanel.Dock = DockStyle.Fill;
        headerTitlePanel.Location = new Point(0, 0);
        headerTitlePanel.Margin = new Padding(0);
        headerTitlePanel.Name = "headerTitlePanel";
        headerTitlePanel.Size = new Size(988, 54);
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
        // titleLabel
        // 
        titleLabel.AutoSize = true;
        titleLabel.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        titleLabel.Location = new Point(14, 1);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(174, 35);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Ticket Details";
        // 
        // subtitleLabel
        // 
        subtitleLabel.AutoEllipsis = true;
        subtitleLabel.Font = new Font("Segoe UI", 9F);
        subtitleLabel.ForeColor = Color.FromArgb(82, 102, 122);
        subtitleLabel.Location = new Point(15, 32);
        subtitleLabel.Name = "subtitleLabel";
        subtitleLabel.Size = new Size(920, 18);
        subtitleLabel.TabIndex = 1;
        subtitleLabel.Text = "MANILA-TMO  •  Citation Summary, Violation Charges && Evidence Photograph";
        subtitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // tabs
        // 
        tabs.Controls.Add(peopleTab);
        tabs.Controls.Add(incidentTab);
        tabs.Controls.Add(photoTab);
        tabs.Dock = DockStyle.Fill;
        tabs.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        tabs.Location = new Point(26, 80);
        tabs.Margin = new Padding(0);
        tabs.Name = "tabs";
        tabs.Padding = new Point(12, 8);
        tabs.SelectedIndex = 0;
        tabs.Size = new Size(988, 572);
        tabs.TabIndex = 1;
        // 
        // peopleTab
        // 
        peopleTab.BackColor = Color.FromArgb(244, 247, 250);
        peopleTab.Controls.Add(peopleCardPanel);
        peopleTab.Location = new Point(4, 36);
        peopleTab.Name = "peopleTab";
        peopleTab.Padding = new Padding(10, 12, 10, 12);
        peopleTab.Size = new Size(980, 532);
        peopleTab.TabIndex = 0;
        peopleTab.Text = "Ticket & People";
        // 
        // peopleCardPanel
        // 
        peopleCardPanel.BackColor = Color.White;
        peopleCardPanel.Controls.Add(peopleTextBox);
        peopleCardPanel.Controls.Add(peopleHeaderLabel);
        peopleCardPanel.Dock = DockStyle.Fill;
        peopleCardPanel.Location = new Point(10, 12);
        peopleCardPanel.Name = "peopleCardPanel";
        peopleCardPanel.Padding = new Padding(16, 12, 16, 14);
        peopleCardPanel.Size = new Size(960, 508);
        peopleCardPanel.TabIndex = 0;
        // 
        // peopleTextBox
        // 
        peopleTextBox.BackColor = Color.White;
        peopleTextBox.BorderStyle = BorderStyle.None;
        peopleTextBox.Dock = DockStyle.Fill;
        peopleTextBox.Font = new Font("Segoe UI", 9.5F);
        peopleTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        peopleTextBox.Location = new Point(16, 36);
        peopleTextBox.Multiline = true;
        peopleTextBox.Name = "peopleTextBox";
        peopleTextBox.ReadOnly = true;
        peopleTextBox.ScrollBars = ScrollBars.Vertical;
        peopleTextBox.Size = new Size(928, 458);
        peopleTextBox.TabIndex = 0;
        // 
        // peopleHeaderLabel
        // 
        peopleHeaderLabel.Dock = DockStyle.Top;
        peopleHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        peopleHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        peopleHeaderLabel.Location = new Point(16, 12);
        peopleHeaderLabel.Name = "peopleHeaderLabel";
        peopleHeaderLabel.Size = new Size(928, 24);
        peopleHeaderLabel.TabIndex = 1;
        peopleHeaderLabel.Text = "CITATION, DRIVER && ENFORCER DETAILS";
        peopleHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // incidentTab
        // 
        incidentTab.BackColor = Color.FromArgb(244, 247, 250);
        incidentTab.Controls.Add(incidentLayout);
        incidentTab.Location = new Point(4, 36);
        incidentTab.Name = "incidentTab";
        incidentTab.Padding = new Padding(10, 12, 10, 12);
        incidentTab.Size = new Size(140, 0);
        incidentTab.TabIndex = 1;
        incidentTab.Text = "Incident & Charges";
        // 
        // incidentLayout
        // 
        incidentLayout.BackColor = Color.FromArgb(244, 247, 250);
        incidentLayout.ColumnCount = 1;
        incidentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        incidentLayout.Controls.Add(incidentCardPanel, 0, 0);
        incidentLayout.Controls.Add(chargesCardPanel, 0, 1);
        incidentLayout.Controls.Add(totalCardPanel, 0, 2);
        incidentLayout.Dock = DockStyle.Fill;
        incidentLayout.Location = new Point(10, 12);
        incidentLayout.Name = "incidentLayout";
        incidentLayout.RowCount = 3;
        incidentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 138F));
        incidentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        incidentLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        incidentLayout.Size = new Size(120, 0);
        incidentLayout.TabIndex = 0;
        // 
        // incidentCardPanel
        // 
        incidentCardPanel.BackColor = Color.White;
        incidentCardPanel.Controls.Add(incidentTextBox);
        incidentCardPanel.Controls.Add(incidentHeaderLabel);
        incidentCardPanel.Dock = DockStyle.Fill;
        incidentCardPanel.Location = new Point(0, 0);
        incidentCardPanel.Margin = new Padding(0, 0, 0, 10);
        incidentCardPanel.Name = "incidentCardPanel";
        incidentCardPanel.Padding = new Padding(16, 10, 16, 12);
        incidentCardPanel.Size = new Size(120, 128);
        incidentCardPanel.TabIndex = 0;
        // 
        // incidentTextBox
        // 
        incidentTextBox.BackColor = Color.White;
        incidentTextBox.BorderStyle = BorderStyle.None;
        incidentTextBox.Dock = DockStyle.Fill;
        incidentTextBox.Font = new Font("Segoe UI", 9.5F);
        incidentTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        incidentTextBox.Location = new Point(16, 34);
        incidentTextBox.Multiline = true;
        incidentTextBox.Name = "incidentTextBox";
        incidentTextBox.ReadOnly = true;
        incidentTextBox.ScrollBars = ScrollBars.Vertical;
        incidentTextBox.Size = new Size(88, 82);
        incidentTextBox.TabIndex = 0;
        // 
        // incidentHeaderLabel
        // 
        incidentHeaderLabel.Dock = DockStyle.Top;
        incidentHeaderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        incidentHeaderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        incidentHeaderLabel.Location = new Point(16, 10);
        incidentHeaderLabel.Name = "incidentHeaderLabel";
        incidentHeaderLabel.Size = new Size(88, 24);
        incidentHeaderLabel.TabIndex = 1;
        incidentHeaderLabel.Text = "INCIDENT && LOCATION SUMMARY";
        incidentHeaderLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chargesCardPanel
        // 
        chargesCardPanel.BackColor = Color.White;
        chargesCardPanel.Controls.Add(chargesGrid);
        chargesCardPanel.Dock = DockStyle.Fill;
        chargesCardPanel.Location = new Point(0, 138);
        chargesCardPanel.Margin = new Padding(0);
        chargesCardPanel.Name = "chargesCardPanel";
        chargesCardPanel.Size = new Size(120, 1);
        chargesCardPanel.TabIndex = 1;
        // 
        // chargesGrid
        // 
        chargesGrid.AllowUserToAddRows = false;
        chargesGrid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(251, 253, 255);
        chargesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        chargesGrid.AutoGenerateColumns = false;
        chargesGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        chargesGrid.BackgroundColor = Color.White;
        chargesGrid.BorderStyle = BorderStyle.None;
        chargesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        chargesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.Padding = new Padding(12, 9, 12, 9);
        dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        chargesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        chargesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        chargesGrid.Columns.AddRange(new DataGridViewColumn[] { idColumn, codeColumn, nameColumn, amountColumn });
        chargesGrid.DataSource = chargesBindingSource;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = SystemColors.Window;
        dataGridViewCellStyle5.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle5.Padding = new Padding(12, 7, 12, 7);
        dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
        chargesGrid.DefaultCellStyle = dataGridViewCellStyle5;
        chargesGrid.Dock = DockStyle.Fill;
        chargesGrid.EnableHeadersVisualStyles = false;
        chargesGrid.GridColor = Color.FromArgb(237, 242, 247);
        chargesGrid.Location = new Point(0, 0);
        chargesGrid.MultiSelect = false;
        chargesGrid.Name = "chargesGrid";
        chargesGrid.ReadOnly = true;
        chargesGrid.RowHeadersVisible = false;
        chargesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        chargesGrid.Size = new Size(120, 1);
        chargesGrid.TabIndex = 1;
        // 
        // idColumn
        // 
        idColumn.DataPropertyName = "ViolationID";
        idColumn.HeaderText = "Violation ID";
        idColumn.Name = "idColumn";
        idColumn.ReadOnly = true;
        idColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        idColumn.Width = 105;
        // 
        // codeColumn
        // 
        codeColumn.DataPropertyName = "ViolationCode";
        codeColumn.HeaderText = "Code";
        codeColumn.Name = "codeColumn";
        codeColumn.ReadOnly = true;
        codeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        codeColumn.Width = 145;
        // 
        // nameColumn
        // 
        nameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        nameColumn.DataPropertyName = "ViolationNameAtRecording";
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        nameColumn.DefaultCellStyle = dataGridViewCellStyle3;
        nameColumn.HeaderText = "Recorded Violation Name";
        nameColumn.MinimumWidth = 220;
        nameColumn.Name = "nameColumn";
        nameColumn.ReadOnly = true;
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // amountColumn
        // 
        amountColumn.DataPropertyName = "FineAmountAtRecording";
        dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
        dataGridViewCellStyle4.Format = "N2";
        amountColumn.DefaultCellStyle = dataGridViewCellStyle4;
        amountColumn.HeaderText = "Recorded Fine (PHP)";
        amountColumn.Name = "amountColumn";
        amountColumn.ReadOnly = true;
        amountColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        amountColumn.Width = 165;
        // 
        // totalCardPanel
        // 
        totalCardPanel.BackColor = Color.FromArgb(248, 250, 252);
        totalCardPanel.Controls.Add(totalLabel);
        totalCardPanel.Dock = DockStyle.Fill;
        totalCardPanel.Location = new Point(0, -45);
        totalCardPanel.Margin = new Padding(0);
        totalCardPanel.Name = "totalCardPanel";
        totalCardPanel.Padding = new Padding(16, 0, 16, 0);
        totalCardPanel.Size = new Size(120, 46);
        totalCardPanel.TabIndex = 2;
        // 
        // totalLabel
        // 
        totalLabel.Dock = DockStyle.Fill;
        totalLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        totalLabel.ForeColor = Color.FromArgb(15, 39, 68);
        totalLabel.Location = new Point(16, 0);
        totalLabel.Name = "totalLabel";
        totalLabel.Size = new Size(88, 46);
        totalLabel.TabIndex = 0;
        totalLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // photoTab
        // 
        photoTab.BackColor = Color.FromArgb(244, 247, 250);
        photoTab.Controls.Add(photoCardPanel);
        photoTab.Location = new Point(4, 36);
        photoTab.Name = "photoTab";
        photoTab.Padding = new Padding(10, 12, 10, 12);
        photoTab.Size = new Size(140, 0);
        photoTab.TabIndex = 2;
        photoTab.Text = "Photograph";
        // 
        // photoCardPanel
        // 
        photoCardPanel.BackColor = Color.White;
        photoCardPanel.Controls.Add(photoLayout);
        photoCardPanel.Dock = DockStyle.Fill;
        photoCardPanel.Location = new Point(10, 12);
        photoCardPanel.Name = "photoCardPanel";
        photoCardPanel.Padding = new Padding(16, 16, 16, 12);
        photoCardPanel.Size = new Size(120, 0);
        photoCardPanel.TabIndex = 0;
        // 
        // photoLayout
        // 
        photoLayout.BackColor = Color.White;
        photoLayout.ColumnCount = 1;
        photoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        photoLayout.Controls.Add(photoPictureBox, 0, 0);
        photoLayout.Controls.Add(photoStatusLabel, 0, 1);
        photoLayout.Dock = DockStyle.Fill;
        photoLayout.Location = new Point(16, 16);
        photoLayout.Name = "photoLayout";
        photoLayout.RowCount = 2;
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        photoLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        photoLayout.Size = new Size(88, 0);
        photoLayout.TabIndex = 0;
        // 
        // photoPictureBox
        // 
        photoPictureBox.BackColor = Color.FromArgb(248, 250, 252);
        photoPictureBox.Dock = DockStyle.Fill;
        photoPictureBox.Location = new Point(3, 3);
        photoPictureBox.Name = "photoPictureBox";
        photoPictureBox.Size = new Size(82, 1);
        photoPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        photoPictureBox.TabIndex = 0;
        photoPictureBox.TabStop = false;
        // 
        // photoStatusLabel
        // 
        photoStatusLabel.Dock = DockStyle.Fill;
        photoStatusLabel.Font = new Font("Segoe UI", 9F);
        photoStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        photoStatusLabel.Location = new Point(3, -35);
        photoStatusLabel.Name = "photoStatusLabel";
        photoStatusLabel.Size = new Size(82, 36);
        photoStatusLabel.TabIndex = 1;
        photoStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // actionsLayout
        // 
        actionsLayout.BackColor = Color.FromArgb(244, 247, 250);
        actionsLayout.Controls.Add(refreshButton);
        actionsLayout.Controls.Add(closeButton);
        actionsLayout.Dock = DockStyle.Fill;
        actionsLayout.Location = new Point(26, 652);
        actionsLayout.Margin = new Padding(0);
        actionsLayout.Name = "actionsLayout";
        actionsLayout.Padding = new Padding(0, 8, 0, 4);
        actionsLayout.Size = new Size(988, 48);
        actionsLayout.TabIndex = 2;
        actionsLayout.WrapContents = false;
        // 
        // refreshButton
        // 
        refreshButton.BackColor = Color.White;
        refreshButton.Cursor = Cursors.Hand;
        refreshButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        refreshButton.ForeColor = Color.FromArgb(15, 39, 68);
        refreshButton.Location = new Point(0, 8);
        refreshButton.Margin = new Padding(0, 0, 8, 0);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(106, 34);
        refreshButton.TabIndex = 0;
        refreshButton.Text = "&Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += refreshButton_Click;
        // 
        // closeButton
        // 
        closeButton.BackColor = Color.White;
        closeButton.Cursor = Cursors.Hand;
        closeButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        closeButton.ForeColor = Color.FromArgb(51, 65, 85);
        closeButton.Location = new Point(114, 8);
        closeButton.Margin = new Padding(0);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(96, 34);
        closeButton.TabIndex = 1;
        closeButton.Text = "&Close";
        closeButton.UseVisualStyleBackColor = false;
        closeButton.Click += closeButton_Click;
        // 
        // statusLabel
        // 
        statusLabel.AutoEllipsis = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 8.75F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(26, 700);
        statusLabel.Margin = new Padding(0);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(988, 26);
        statusLabel.TabIndex = 3;
        statusLabel.Text = "Ticket record is read-only.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // TicketDetailsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = closeButton;
        ClientSize = new Size(1040, 740);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 39, 68);
        MinimumSize = new Size(880, 640);
        Name = "TicketDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Manila-TMO — Ticket Details";
        ((System.ComponentModel.ISupportInitialize)chargesBindingSource).EndInit();
        rootLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerTitlePanel.ResumeLayout(false);
        headerTitlePanel.PerformLayout();
        tabs.ResumeLayout(false);
        peopleTab.ResumeLayout(false);
        peopleCardPanel.ResumeLayout(false);
        peopleCardPanel.PerformLayout();
        incidentTab.ResumeLayout(false);
        incidentLayout.ResumeLayout(false);
        incidentCardPanel.ResumeLayout(false);
        incidentCardPanel.PerformLayout();
        chargesCardPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)chargesGrid).EndInit();
        totalCardPanel.ResumeLayout(false);
        photoTab.ResumeLayout(false);
        photoCardPanel.ResumeLayout(false);
        photoLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)photoPictureBox).EndInit();
        actionsLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
