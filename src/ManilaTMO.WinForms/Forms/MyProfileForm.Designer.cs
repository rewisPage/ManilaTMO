#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class MyProfileForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Label identityLabel = null!;
    private TableLayoutPanel fieldsPanel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Label statusLabel = null!;
    private Button saveButton = null!;
    private Button reloadButton = null!;
    private Button closeButton = null!;
    private Label houseLabel = null!;
    private TextBox houseTextBox = null!;
    private Label streetLabel = null!;
    private TextBox streetTextBox = null!;
    private Label regionLabel = null!;
    private ComboBox regionComboBox = null!;
    private Label cityLabel = null!;
    private ComboBox cityComboBox = null!;
    private Label barangayLabel = null!;
    private ComboBox barangayComboBox = null!;
    private Label zipLabel = null!;
    private TextBox zipTextBox = null!;
    private Label mobileLabel = null!;
    private TextBox mobileTextBox = null!;
    private Label landlineLabel = null!;
    private TextBox landlineTextBox = null!;
    private Label emailLabel = null!;
    private TextBox emailTextBox = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) { ReleaseResources(); components?.Dispose(); }
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        rootLayout = new TableLayoutPanel();
        identityLabel = new Label();
        fieldsPanel = new TableLayoutPanel();
        houseLabel = new Label();
        houseTextBox = new TextBox();
        streetLabel = new Label();
        streetTextBox = new TextBox();
        regionLabel = new Label();
        regionComboBox = new ComboBox();
        cityLabel = new Label();
        cityComboBox = new ComboBox();
        barangayLabel = new Label();
        barangayComboBox = new ComboBox();
        zipLabel = new Label();
        zipTextBox = new TextBox();
        mobileLabel = new Label();
        mobileTextBox = new TextBox();
        landlineLabel = new Label();
        landlineTextBox = new TextBox();
        emailLabel = new Label();
        emailTextBox = new TextBox();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        closeButton = new Button();
        rootLayout.SuspendLayout();
        fieldsPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(identityLabel, 0, 0);
        rootLayout.Controls.Add(fieldsPanel, 0, 1);
        rootLayout.Controls.Add(statusLabel, 0, 2);
        rootLayout.Controls.Add(actionsPanel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(24);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayout.Size = new Size(820, 700);
        rootLayout.TabIndex = 0;
        //
        // identityLabel
        //
        identityLabel.AccessibleName = "Personnel identity";
        identityLabel.Dock = DockStyle.Fill;
        identityLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        identityLabel.Location = new Point(27, 24);
        identityLabel.Name = "identityLabel";
        identityLabel.Size = new Size(766, 76);
        identityLabel.TabIndex = 0;
        identityLabel.Text = "My Profile";
        //
        // fieldsPanel
        //
        fieldsPanel.ColumnCount = 2;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 195F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fieldsPanel.Controls.Add(houseLabel, 0, 0);
        fieldsPanel.Controls.Add(houseTextBox, 1, 0);
        fieldsPanel.Controls.Add(streetLabel, 0, 1);
        fieldsPanel.Controls.Add(streetTextBox, 1, 1);
        fieldsPanel.Controls.Add(regionLabel, 0, 2);
        fieldsPanel.Controls.Add(regionComboBox, 1, 2);
        fieldsPanel.Controls.Add(cityLabel, 0, 3);
        fieldsPanel.Controls.Add(cityComboBox, 1, 3);
        fieldsPanel.Controls.Add(barangayLabel, 0, 4);
        fieldsPanel.Controls.Add(barangayComboBox, 1, 4);
        fieldsPanel.Controls.Add(zipLabel, 0, 5);
        fieldsPanel.Controls.Add(zipTextBox, 1, 5);
        fieldsPanel.Controls.Add(mobileLabel, 0, 6);
        fieldsPanel.Controls.Add(mobileTextBox, 1, 6);
        fieldsPanel.Controls.Add(landlineLabel, 0, 7);
        fieldsPanel.Controls.Add(landlineTextBox, 1, 7);
        fieldsPanel.Controls.Add(emailLabel, 0, 8);
        fieldsPanel.Controls.Add(emailTextBox, 1, 8);
        fieldsPanel.Dock = DockStyle.Fill;
        fieldsPanel.Location = new Point(27, 103);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.RowCount = 9;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        fieldsPanel.Size = new Size(766, 458);
        fieldsPanel.TabIndex = 1;
        //
        // houseLabel
        //
        houseLabel.Dock = DockStyle.Top;
        houseLabel.Location = new Point(3, 0);
        houseLabel.Name = "houseLabel";
        houseLabel.Size = new Size(189, 28);
        houseLabel.TabIndex = 0;
        houseLabel.Text = "House number";
        houseLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // houseTextBox
        //
        houseTextBox.AccessibleName = "House number";
        houseTextBox.Dock = DockStyle.Top;
        houseTextBox.Location = new Point(198, 3);
        houseTextBox.MaxLength = 30;
        houseTextBox.Name = "houseTextBox";
        houseTextBox.Size = new Size(565, 25);
        houseTextBox.TabIndex = 0;
        houseTextBox.TextChanged += edited;
        //
        // streetLabel
        //
        streetLabel.Dock = DockStyle.Top;
        streetLabel.Location = new Point(3, 44);
        streetLabel.Name = "streetLabel";
        streetLabel.Size = new Size(189, 28);
        streetLabel.TabIndex = 1;
        streetLabel.Text = "Street / subdivision *";
        streetLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // streetTextBox
        //
        streetTextBox.AccessibleName = "Street / subdivision *";
        streetTextBox.Dock = DockStyle.Top;
        streetTextBox.Location = new Point(198, 47);
        streetTextBox.MaxLength = 150;
        streetTextBox.Name = "streetTextBox";
        streetTextBox.Size = new Size(565, 25);
        streetTextBox.TabIndex = 1;
        streetTextBox.TextChanged += edited;
        //
        // regionLabel
        //
        regionLabel.Dock = DockStyle.Top;
        regionLabel.Location = new Point(3, 88);
        regionLabel.Name = "regionLabel";
        regionLabel.Size = new Size(189, 28);
        regionLabel.TabIndex = 2;
        regionLabel.Text = "Region *";
        regionLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // regionComboBox
        //
        regionComboBox.AccessibleName = "Region *";
        regionComboBox.Dock = DockStyle.Top;
        regionComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        regionComboBox.Location = new Point(198, 91);
        regionComboBox.Name = "regionComboBox";
        regionComboBox.Size = new Size(565, 25);
        regionComboBox.TabIndex = 2;
        regionComboBox.SelectedIndexChanged += regionComboBox_SelectedIndexChanged;
        //
        // cityLabel
        //
        cityLabel.Dock = DockStyle.Top;
        cityLabel.Location = new Point(3, 132);
        cityLabel.Name = "cityLabel";
        cityLabel.Size = new Size(189, 28);
        cityLabel.TabIndex = 3;
        cityLabel.Text = "City / municipality *";
        cityLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // cityComboBox
        //
        cityComboBox.AccessibleName = "City / municipality *";
        cityComboBox.Dock = DockStyle.Top;
        cityComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        cityComboBox.Location = new Point(198, 135);
        cityComboBox.Name = "cityComboBox";
        cityComboBox.Size = new Size(565, 25);
        cityComboBox.TabIndex = 3;
        cityComboBox.SelectedIndexChanged += cityComboBox_SelectedIndexChanged;
        //
        // barangayLabel
        //
        barangayLabel.Dock = DockStyle.Top;
        barangayLabel.Location = new Point(3, 176);
        barangayLabel.Name = "barangayLabel";
        barangayLabel.Size = new Size(189, 28);
        barangayLabel.TabIndex = 4;
        barangayLabel.Text = "Barangay *";
        barangayLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // barangayComboBox
        //
        barangayComboBox.AccessibleName = "Barangay *";
        barangayComboBox.Dock = DockStyle.Top;
        barangayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        barangayComboBox.Location = new Point(198, 179);
        barangayComboBox.Name = "barangayComboBox";
        barangayComboBox.Size = new Size(565, 25);
        barangayComboBox.TabIndex = 4;
        barangayComboBox.SelectedIndexChanged += edited;
        //
        // zipLabel
        //
        zipLabel.Dock = DockStyle.Top;
        zipLabel.Location = new Point(3, 220);
        zipLabel.Name = "zipLabel";
        zipLabel.Size = new Size(189, 28);
        zipLabel.TabIndex = 5;
        zipLabel.Text = "ZIP code *";
        zipLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // zipTextBox
        //
        zipTextBox.AccessibleName = "ZIP code *";
        zipTextBox.Dock = DockStyle.Top;
        zipTextBox.Location = new Point(198, 223);
        zipTextBox.MaxLength = 4;
        zipTextBox.Name = "zipTextBox";
        zipTextBox.Size = new Size(565, 25);
        zipTextBox.TabIndex = 5;
        zipTextBox.TextChanged += edited;
        //
        // mobileLabel
        //
        mobileLabel.Dock = DockStyle.Top;
        mobileLabel.Location = new Point(3, 264);
        mobileLabel.Name = "mobileLabel";
        mobileLabel.Size = new Size(189, 28);
        mobileLabel.TabIndex = 6;
        mobileLabel.Text = "Mobile number";
        mobileLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // mobileTextBox
        //
        mobileTextBox.AccessibleName = "Mobile number";
        mobileTextBox.Dock = DockStyle.Top;
        mobileTextBox.Location = new Point(198, 267);
        mobileTextBox.MaxLength = 25;
        mobileTextBox.Name = "mobileTextBox";
        mobileTextBox.Size = new Size(565, 25);
        mobileTextBox.TabIndex = 6;
        mobileTextBox.TextChanged += edited;
        //
        // landlineLabel
        //
        landlineLabel.Dock = DockStyle.Top;
        landlineLabel.Location = new Point(3, 308);
        landlineLabel.Name = "landlineLabel";
        landlineLabel.Size = new Size(189, 28);
        landlineLabel.TabIndex = 7;
        landlineLabel.Text = "Landline number";
        landlineLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // landlineTextBox
        //
        landlineTextBox.AccessibleName = "Landline number";
        landlineTextBox.Dock = DockStyle.Top;
        landlineTextBox.Location = new Point(198, 311);
        landlineTextBox.MaxLength = 25;
        landlineTextBox.Name = "landlineTextBox";
        landlineTextBox.Size = new Size(565, 25);
        landlineTextBox.TabIndex = 7;
        landlineTextBox.TextChanged += edited;
        //
        // emailLabel
        //
        emailLabel.Dock = DockStyle.Top;
        emailLabel.Location = new Point(3, 352);
        emailLabel.Name = "emailLabel";
        emailLabel.Size = new Size(189, 28);
        emailLabel.TabIndex = 8;
        emailLabel.Text = "Email address";
        emailLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // emailTextBox
        //
        emailTextBox.AccessibleName = "Email address";
        emailTextBox.Dock = DockStyle.Top;
        emailTextBox.Location = new Point(198, 355);
        emailTextBox.MaxLength = 254;
        emailTextBox.Name = "emailTextBox";
        emailTextBox.Size = new Size(565, 25);
        emailTextBox.TabIndex = 8;
        emailTextBox.TextChanged += edited;
        //
        // statusLabel
        //
        statusLabel.AccessibleName = "Profile status";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(27, 564);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(766, 70);
        statusLabel.TabIndex = 2;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        //
        // actionsPanel
        //
        actionsPanel.Controls.Add(saveButton);
        actionsPanel.Controls.Add(reloadButton);
        actionsPanel.Controls.Add(closeButton);
        actionsPanel.Dock = DockStyle.Fill;
        actionsPanel.Location = new Point(27, 637);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Size = new Size(766, 36);
        actionsPanel.TabIndex = 3;
        //
        // saveButton
        //
        saveButton.AutoSize = true;
        saveButton.Location = new Point(3, 3);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(75, 29);
        saveButton.TabIndex = 0;
        saveButton.Text = "Save";
        saveButton.Click += saveButton_Click;
        //
        // reloadButton
        //
        reloadButton.AutoSize = true;
        reloadButton.Location = new Point(84, 3);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(170, 29);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "Reload / discard changes";
        reloadButton.Click += reloadButton_Click;
        //
        // closeButton
        //
        closeButton.AutoSize = true;
        closeButton.Location = new Point(260, 3);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(75, 29);
        closeButton.TabIndex = 2;
        closeButton.Text = "Close";
        closeButton.Click += closeButton_Click;
        //
        // MyProfileForm
        //
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        CancelButton = closeButton;
        ClientSize = new Size(820, 700);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(720, 730);
        Name = "MyProfileForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "My Profile — Manila-TMO";
        rootLayout.ResumeLayout(false);
        fieldsPanel.ResumeLayout(false);
        fieldsPanel.PerformLayout();
        actionsPanel.ResumeLayout(false);
        actionsPanel.PerformLayout();
        ResumeLayout(false);
    }
}
