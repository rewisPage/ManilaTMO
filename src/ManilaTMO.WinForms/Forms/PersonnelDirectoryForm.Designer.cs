#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class PersonnelDirectoryForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private FlowLayoutPanel searchPanel = null!;
    private ComboBox fieldComboBox = null!;
    private TextBox searchTextBox = null!;
    private Button searchButton = null!;
    private Button clearButton = null!;
    private Button closeButton = null!;
    private Label statusLabel = null!;
    private DataGridView grid = null!;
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
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
        rootLayout = new TableLayoutPanel();
        searchPanel = new FlowLayoutPanel();
        fieldComboBox = new ComboBox();
        searchTextBox = new TextBox();
        searchButton = new Button();
        clearButton = new Button();
        closeButton = new Button();
        grid = new DataGridView();
        statusLabel = new Label();
        rootLayout.SuspendLayout();
        searchPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(searchPanel, 0, 0);
        rootLayout.Controls.Add(grid, 0, 1);
        rootLayout.Controls.Add(statusLabel, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(20);
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 55F));
        rootLayout.Size = new Size(1120, 660);
        rootLayout.TabIndex = 0;
        // 
        // searchPanel
        // 
        searchPanel.Controls.Add(fieldComboBox);
        searchPanel.Controls.Add(searchTextBox);
        searchPanel.Controls.Add(searchButton);
        searchPanel.Controls.Add(clearButton);
        searchPanel.Controls.Add(closeButton);
        searchPanel.Dock = DockStyle.Fill;
        searchPanel.Location = new Point(23, 23);
        searchPanel.Name = "searchPanel";
        searchPanel.Size = new Size(1074, 64);
        searchPanel.TabIndex = 0;
        // 
        // fieldComboBox
        // 
        fieldComboBox.AccessibleName = "Search field";
        fieldComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        fieldComboBox.Items.AddRange(new object[] { "Personnel ID Number", "Last Name" });
        fieldComboBox.Location = new Point(3, 3);
        fieldComboBox.Name = "fieldComboBox";
        fieldComboBox.Size = new Size(190, 25);
        fieldComboBox.TabIndex = 0;
        // 
        // searchTextBox
        // 
        searchTextBox.AccessibleName = "Search text";
        searchTextBox.Location = new Point(199, 3);
        searchTextBox.MaxLength = 60;
        searchTextBox.Name = "searchTextBox";
        searchTextBox.Size = new Size(190, 25);
        searchTextBox.TabIndex = 1;
        // 
        // searchButton
        // 
        searchButton.AutoSize = true;
        searchButton.Location = new Point(395, 3);
        searchButton.Name = "searchButton";
        searchButton.Size = new Size(75, 29);
        searchButton.TabIndex = 2;
        searchButton.Text = "Search";
        searchButton.Click += searchButton_Click;
        // 
        // clearButton
        // 
        clearButton.AutoSize = true;
        clearButton.Location = new Point(476, 3);
        clearButton.Name = "clearButton";
        clearButton.Size = new Size(75, 29);
        clearButton.TabIndex = 3;
        clearButton.Text = "Show all";
        clearButton.Click += clearButton_Click;
        // 
        // closeButton
        // 
        closeButton.AutoSize = true;
        closeButton.Location = new Point(557, 3);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(75, 29);
        closeButton.TabIndex = 4;
        closeButton.Text = "Close";
        closeButton.Click += closeButton_Click;
        // 
        // grid
        // 
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = SystemColors.Window;
        dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle1.ForeColor = SystemColors.ControlText;
        dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
        grid.DefaultCellStyle = dataGridViewCellStyle1;
        grid.Dock = DockStyle.Fill;
        grid.Location = new Point(23, 93);
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.Size = new Size(1074, 489);
        grid.TabIndex = 1;
        // 
        // statusLabel
        // 
        statusLabel.AccessibleName = "Directory status";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(23, 585);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(1074, 55);
        statusLabel.TabIndex = 2;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // PersonnelDirectoryForm
        // 
        AcceptButton = searchButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = closeButton;
        ClientSize = new Size(1120, 660);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(840, 500);
        Name = "PersonnelDirectoryForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Agency Personnel — Manila-TMO";
        WindowState = FormWindowState.Maximized;
        rootLayout.ResumeLayout(false);
        searchPanel.ResumeLayout(false);
        searchPanel.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }
}
