#nullable enable
namespace ManilaTMO.WinForms.Forms;

partial class TrafficEnforcerEditForm
{
    private System.ComponentModel.IContainer? components;
    private ErrorProvider errorProvider = null!;
    private TableLayoutPanel rootLayout = null!;
    private Label titleLabel = null!;
    private Label metadataLabel = null!;
    private TableLayoutPanel fieldsPanel = null!;
    private Label statusLabel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button saveButton = null!;
    private Button reloadButton = null!;
    private Button cancelButton = null!;
    private Label badgeLabel = null!;
    private TextBox badgeTextBox = null!;
    private Label firstNameLabel = null!;
    private TextBox firstNameTextBox = null!;
    private Label middleNameLabel = null!;
    private TextBox middleNameTextBox = null!;
    private Label lastNameLabel = null!;
    private TextBox lastNameTextBox = null!;
    private Label suffixLabel = null!;
    private TextBox suffixTextBox = null!;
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
        metadataLabel = new Label();
        fieldsPanel = new TableLayoutPanel();
        badgeLabel = new Label();
        badgeTextBox = new TextBox();
        firstNameLabel = new Label();
        firstNameTextBox = new TextBox();
        middleNameLabel = new Label();
        middleNameTextBox = new TextBox();
        lastNameLabel = new Label();
        lastNameTextBox = new TextBox();
        suffixLabel = new Label();
        suffixTextBox = new TextBox();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        rootLayout.SuspendLayout();
        fieldsPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(titleLabel, 0, 0);
        rootLayout.Controls.Add(metadataLabel, 0, 1);
        rootLayout.Controls.Add(fieldsPanel, 0, 2);
        rootLayout.Controls.Add(statusLabel, 0, 3);
        rootLayout.Controls.Add(actionsPanel, 0, 4);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(24);
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        rootLayout.Size = new Size(728, 568);
        rootLayout.TabIndex = 0;
        // 
        // titleLabel
        // 
        titleLabel.Dock = DockStyle.Fill;
        titleLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(24, 55, 82);
        titleLabel.Location = new Point(27, 24);
        titleLabel.Name = "titleLabel";
        titleLabel.Size = new Size(674, 52);
        titleLabel.TabIndex = 0;
        titleLabel.Text = "Traffic Enforcer Details";
        // 
        // metadataLabel
        // 
        metadataLabel.Dock = DockStyle.Fill;
        metadataLabel.Location = new Point(27, 76);
        metadataLabel.Name = "metadataLabel";
        metadataLabel.Size = new Size(674, 50);
        metadataLabel.TabIndex = 1;
        // 
        // fieldsPanel
        // 
        fieldsPanel.AutoScroll = true;
        fieldsPanel.ColumnCount = 2;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fieldsPanel.Controls.Add(badgeLabel, 0, 0);
        fieldsPanel.Controls.Add(badgeTextBox, 1, 0);
        fieldsPanel.Controls.Add(firstNameLabel, 0, 1);
        fieldsPanel.Controls.Add(firstNameTextBox, 1, 1);
        fieldsPanel.Controls.Add(middleNameLabel, 0, 2);
        fieldsPanel.Controls.Add(middleNameTextBox, 1, 2);
        fieldsPanel.Controls.Add(lastNameLabel, 0, 3);
        fieldsPanel.Controls.Add(lastNameTextBox, 1, 3);
        fieldsPanel.Controls.Add(suffixLabel, 0, 4);
        fieldsPanel.Controls.Add(suffixTextBox, 1, 4);
        fieldsPanel.Dock = DockStyle.Fill;
        fieldsPanel.Location = new Point(27, 129);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(0, 0, 24, 0);
        fieldsPanel.RowCount = 6;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        fieldsPanel.Size = new Size(674, 304);
        fieldsPanel.TabIndex = 2;
        // 
        // badgeLabel
        // 
        badgeLabel.Dock = DockStyle.Fill;
        badgeLabel.Location = new Point(3, 0);
        badgeLabel.Name = "badgeLabel";
        badgeLabel.Size = new Size(174, 46);
        badgeLabel.TabIndex = 0;
        badgeLabel.Text = "Badge number *";
        // 
        // badgeTextBox
        // 
        badgeTextBox.Dock = DockStyle.Top;
        badgeTextBox.Location = new Point(183, 3);
        badgeTextBox.MaxLength = 30;
        badgeTextBox.Name = "badgeTextBox";
        badgeTextBox.Size = new Size(464, 23);
        badgeTextBox.TabIndex = 0;
        badgeTextBox.TextChanged += edited;
        // 
        // firstNameLabel
        // 
        firstNameLabel.Dock = DockStyle.Fill;
        firstNameLabel.Location = new Point(3, 46);
        firstNameLabel.Name = "firstNameLabel";
        firstNameLabel.Size = new Size(174, 46);
        firstNameLabel.TabIndex = 1;
        firstNameLabel.Text = "First name *";
        // 
        // firstNameTextBox
        // 
        firstNameTextBox.Dock = DockStyle.Top;
        firstNameTextBox.Location = new Point(183, 49);
        firstNameTextBox.MaxLength = 60;
        firstNameTextBox.Name = "firstNameTextBox";
        firstNameTextBox.Size = new Size(464, 23);
        firstNameTextBox.TabIndex = 1;
        firstNameTextBox.TextChanged += edited;
        // 
        // middleNameLabel
        // 
        middleNameLabel.Dock = DockStyle.Fill;
        middleNameLabel.Location = new Point(3, 92);
        middleNameLabel.Name = "middleNameLabel";
        middleNameLabel.Size = new Size(174, 46);
        middleNameLabel.TabIndex = 2;
        middleNameLabel.Text = "Middle name (optional)";
        // 
        // middleNameTextBox
        // 
        middleNameTextBox.Dock = DockStyle.Top;
        middleNameTextBox.Location = new Point(183, 95);
        middleNameTextBox.MaxLength = 60;
        middleNameTextBox.Name = "middleNameTextBox";
        middleNameTextBox.Size = new Size(464, 23);
        middleNameTextBox.TabIndex = 2;
        middleNameTextBox.TextChanged += edited;
        // 
        // lastNameLabel
        // 
        lastNameLabel.Dock = DockStyle.Fill;
        lastNameLabel.Location = new Point(3, 138);
        lastNameLabel.Name = "lastNameLabel";
        lastNameLabel.Size = new Size(174, 46);
        lastNameLabel.TabIndex = 3;
        lastNameLabel.Text = "Last name *";
        // 
        // lastNameTextBox
        // 
        lastNameTextBox.Dock = DockStyle.Top;
        lastNameTextBox.Location = new Point(183, 141);
        lastNameTextBox.MaxLength = 60;
        lastNameTextBox.Name = "lastNameTextBox";
        lastNameTextBox.Size = new Size(464, 23);
        lastNameTextBox.TabIndex = 3;
        lastNameTextBox.TextChanged += edited;
        // 
        // suffixLabel
        // 
        suffixLabel.Dock = DockStyle.Fill;
        suffixLabel.Location = new Point(3, 184);
        suffixLabel.Name = "suffixLabel";
        suffixLabel.Size = new Size(174, 46);
        suffixLabel.TabIndex = 4;
        suffixLabel.Text = "Suffix (optional)";
        // 
        // suffixTextBox
        // 
        suffixTextBox.Dock = DockStyle.Top;
        suffixTextBox.Location = new Point(183, 187);
        suffixTextBox.MaxLength = 15;
        suffixTextBox.Name = "suffixTextBox";
        suffixTextBox.Size = new Size(464, 23);
        suffixTextBox.TabIndex = 4;
        suffixTextBox.TextChanged += edited;
        // 
        // statusLabel
        // 
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Location = new Point(27, 436);
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(674, 62);
        statusLabel.TabIndex = 3;
        // 
        // actionsPanel
        // 
        actionsPanel.Controls.Add(saveButton);
        actionsPanel.Controls.Add(reloadButton);
        actionsPanel.Controls.Add(cancelButton);
        actionsPanel.Dock = DockStyle.Fill;
        actionsPanel.Location = new Point(27, 501);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Size = new Size(674, 40);
        actionsPanel.TabIndex = 4;
        // 
        // saveButton
        // 
        saveButton.Location = new Point(3, 3);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(120, 32);
        saveButton.TabIndex = 0;
        saveButton.Text = "Save";
        saveButton.Click += saveButton_Click;
        // 
        // reloadButton
        // 
        reloadButton.Location = new Point(129, 3);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(120, 32);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "Reload";
        reloadButton.Click += reloadButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.Location = new Point(255, 3);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(120, 32);
        cancelButton.TabIndex = 2;
        cancelButton.Text = "Cancel / Close";
        cancelButton.Click += cancelButton_Click;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // TrafficEnforcerEditForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = cancelButton;
        ClientSize = new Size(728, 568);
        Controls.Add(rootLayout);
        MinimumSize = new Size(650, 540);
        Name = "TrafficEnforcerEditForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Traffic Enforcer Details — Manila-TMO";
        rootLayout.ResumeLayout(false);
        fieldsPanel.ResumeLayout(false);
        fieldsPanel.PerformLayout();
        actionsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }
}
