#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class VehicleEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label breadcrumbLabel = null!;

    private Panel metadataBannerPanel = null!;
    private Label metadataLabel = null!;

    private Panel scrollPanel = null!;
    private TableLayoutPanel fieldsPanel = null!;

    private Panel vehicleDetailsCard = null!;
    private GroupBox vehicleDetailsGroup = null!;
    private Label vehicleSectionLabel = null!;
    private TableLayoutPanel vehicleDetailsLayout = null!;
    private Label plateTextBoxLabel = null!;
    private Panel plateInputWrapper = null!;
    private TextBox plateTextBox = null!;
    private Label typeTextBoxLabel = null!;
    private Panel typeInputWrapper = null!;
    private TextBox typeTextBox = null!;
    private Label colorTextBoxLabel = null!;
    private Panel colorInputWrapper = null!;
    private TextBox colorTextBox = null!;
    private Label makeTextBoxLabel = null!;
    private Panel makeInputWrapper = null!;
    private TextBox makeTextBox = null!;
    private Label plateHintLabel = null!;

    private Panel registeredOwnerCard = null!;
    private GroupBox registeredOwnerGroup = null!;
    private Label ownerSectionLabel = null!;
    private TableLayoutPanel ownerLayout = null!;
    private Label ownerLicenseTextBoxLabel = null!;
    private Panel ownerLicenseInputWrapper = null!;
    private TextBox ownerLicenseTextBox = null!;
    private Button findOwnerButton = null!;
    private Label ownerNameLabel = null!;
    private Label ownerNameValueLabel = null!;
    private Label ownerStatusLabel = null!;
    private Label ownerStatusValueLabel = null!;

    private Panel footerPanel = null!;
    private Label statusLabel = null!;
    private FlowLayoutPanel actionsPanel = null!;
    private Button saveButton = null!;
    private Button reloadButton = null!;
    private Button cancelButton = null!;
    private ErrorProvider errorProvider = null!;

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
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccentBar = new Panel();
        titleLabel = new Label();
        breadcrumbLabel = new Label();
        metadataBannerPanel = new Panel();
        metadataLabel = new Label();
        scrollPanel = new Panel();
        fieldsPanel = new TableLayoutPanel();
        vehicleDetailsCard = new Panel();
        vehicleDetailsLayout = new TableLayoutPanel();
        vehicleSectionLabel = new Label();
        plateTextBoxLabel = new Label();
        typeTextBoxLabel = new Label();
        plateInputWrapper = new Panel();
        plateTextBox = new TextBox();
        typeInputWrapper = new Panel();
        typeTextBox = new TextBox();
        colorTextBoxLabel = new Label();
        makeTextBoxLabel = new Label();
        colorInputWrapper = new Panel();
        colorTextBox = new TextBox();
        makeInputWrapper = new Panel();
        makeTextBox = new TextBox();
        plateHintLabel = new Label();
        registeredOwnerCard = new Panel();
        ownerLayout = new TableLayoutPanel();
        ownerSectionLabel = new Label();
        ownerLicenseTextBoxLabel = new Label();
        ownerLicenseInputWrapper = new Panel();
        ownerLicenseTextBox = new TextBox();
        findOwnerButton = new Button();
        ownerNameLabel = new Label();
        ownerStatusLabel = new Label();
        ownerNameValueLabel = new Label();
        ownerStatusValueLabel = new Label();
        footerPanel = new Panel();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        cancelButton = new Button();
        vehicleDetailsGroup = new GroupBox();
        registeredOwnerGroup = new GroupBox();
        errorProvider = new ErrorProvider(components);
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        metadataBannerPanel.SuspendLayout();
        scrollPanel.SuspendLayout();
        fieldsPanel.SuspendLayout();
        vehicleDetailsCard.SuspendLayout();
        vehicleDetailsLayout.SuspendLayout();
        plateInputWrapper.SuspendLayout();
        typeInputWrapper.SuspendLayout();
        colorInputWrapper.SuspendLayout();
        makeInputWrapper.SuspendLayout();
        registeredOwnerCard.SuspendLayout();
        ownerLayout.SuspendLayout();
        ownerLicenseInputWrapper.SuspendLayout();
        footerPanel.SuspendLayout();
        actionsPanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(metadataBannerPanel, 0, 1);
        rootLayout.Controls.Add(scrollPanel, 0, 2);
        rootLayout.Controls.Add(footerPanel, 0, 3);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 20, 26, 16);
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.Size = new Size(840, 680);
        rootLayout.TabIndex = 0;
        // 
        // headerPanel
        // 
        headerPanel.BackColor = Color.Transparent;
        headerPanel.Controls.Add(headerAccentBar);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(breadcrumbLabel);
        headerPanel.Dock = DockStyle.Fill;
        headerPanel.Location = new Point(26, 20);
        headerPanel.Margin = new Padding(0, 0, 0, 6);
        headerPanel.Name = "headerPanel";
        headerPanel.Size = new Size(788, 52);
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
        titleLabel.Size = new Size(186, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Vehicle Details";
        // 
        // breadcrumbLabel
        // 
        breadcrumbLabel.AutoEllipsis = true;
        breadcrumbLabel.Font = new Font("Segoe UI", 9F);
        breadcrumbLabel.ForeColor = Color.FromArgb(82, 102, 122);
        breadcrumbLabel.Location = new Point(15, 33);
        breadcrumbLabel.Name = "breadcrumbLabel";
        breadcrumbLabel.Size = new Size(765, 17);
        breadcrumbLabel.TabIndex = 2;
        breadcrumbLabel.Text = "MANILA-TMO  •  Vehicle Registry  Plate & Owner Record";
        breadcrumbLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // metadataBannerPanel
        // 
        metadataBannerPanel.BackColor = Color.White;
        metadataBannerPanel.Controls.Add(metadataLabel);
        metadataBannerPanel.Dock = DockStyle.Fill;
        metadataBannerPanel.Location = new Point(26, 78);
        metadataBannerPanel.Margin = new Padding(0, 0, 0, 10);
        metadataBannerPanel.Name = "metadataBannerPanel";
        metadataBannerPanel.Padding = new Padding(16, 4, 14, 4);
        metadataBannerPanel.Size = new Size(788, 36);
        metadataBannerPanel.TabIndex = 1;
        metadataBannerPanel.Paint += metadataBannerPanel_Paint;
        // 
        // metadataLabel
        // 
        metadataLabel.AutoEllipsis = true;
        metadataLabel.BackColor = Color.Transparent;
        metadataLabel.Dock = DockStyle.Fill;
        metadataLabel.Font = new Font("Segoe UI", 9F);
        metadataLabel.ForeColor = Color.FromArgb(82, 102, 122);
        metadataLabel.Location = new Point(16, 4);
        metadataLabel.Name = "metadataLabel";
        metadataLabel.Size = new Size(758, 28);
        metadataLabel.TabIndex = 0;
        metadataLabel.Text = "Required fields are marked *";
        metadataLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // scrollPanel
        // 
        scrollPanel.AutoScroll = true;
        scrollPanel.BackColor = Color.Transparent;
        scrollPanel.Controls.Add(fieldsPanel);
        scrollPanel.Dock = DockStyle.Fill;
        scrollPanel.Location = new Point(26, 124);
        scrollPanel.Margin = new Padding(0, 0, 0, 8);
        scrollPanel.Name = "scrollPanel";
        scrollPanel.Size = new Size(788, 480);
        scrollPanel.TabIndex = 0;
        // 
        // fieldsPanel
        // 
        fieldsPanel.AutoSize = true;
        fieldsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldsPanel.BackColor = Color.Transparent;
        fieldsPanel.ColumnCount = 1;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        fieldsPanel.Controls.Add(vehicleDetailsCard, 0, 0);
        fieldsPanel.Controls.Add(registeredOwnerCard, 0, 1);
        fieldsPanel.Dock = DockStyle.Top;
        fieldsPanel.Location = new Point(0, 0);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.RowCount = 2;
        fieldsPanel.RowStyles.Add(new RowStyle());
        fieldsPanel.RowStyles.Add(new RowStyle());
        fieldsPanel.Size = new Size(788, 390);
        fieldsPanel.TabIndex = 0;
        // 
        // vehicleDetailsCard
        // 
        vehicleDetailsCard.AutoSize = true;
        vehicleDetailsCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        vehicleDetailsCard.BackColor = Color.White;
        vehicleDetailsCard.Controls.Add(vehicleDetailsLayout);
        vehicleDetailsCard.Dock = DockStyle.Top;
        vehicleDetailsCard.Location = new Point(0, 0);
        vehicleDetailsCard.Margin = new Padding(0, 0, 0, 12);
        vehicleDetailsCard.Name = "vehicleDetailsCard";
        vehicleDetailsCard.Padding = new Padding(1);
        vehicleDetailsCard.Size = new Size(788, 208);
        vehicleDetailsCard.TabIndex = 0;
        vehicleDetailsCard.Paint += cardPanel_Paint;
        // 
        // vehicleDetailsLayout
        // 
        vehicleDetailsLayout.AutoSize = true;
        vehicleDetailsLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        vehicleDetailsLayout.BackColor = Color.White;
        vehicleDetailsLayout.ColumnCount = 2;
        vehicleDetailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        vehicleDetailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        vehicleDetailsLayout.Controls.Add(vehicleSectionLabel, 0, 0);
        vehicleDetailsLayout.Controls.Add(plateTextBoxLabel, 0, 1);
        vehicleDetailsLayout.Controls.Add(typeTextBoxLabel, 1, 1);
        vehicleDetailsLayout.Controls.Add(plateInputWrapper, 0, 2);
        vehicleDetailsLayout.Controls.Add(typeInputWrapper, 1, 2);
        vehicleDetailsLayout.Controls.Add(colorTextBoxLabel, 0, 3);
        vehicleDetailsLayout.Controls.Add(makeTextBoxLabel, 1, 3);
        vehicleDetailsLayout.Controls.Add(colorInputWrapper, 0, 4);
        vehicleDetailsLayout.Controls.Add(makeInputWrapper, 1, 4);
        vehicleDetailsLayout.Controls.Add(plateHintLabel, 0, 5);
        vehicleDetailsLayout.Dock = DockStyle.Top;
        vehicleDetailsLayout.Location = new Point(1, 1);
        vehicleDetailsLayout.Name = "vehicleDetailsLayout";
        vehicleDetailsLayout.Padding = new Padding(22, 14, 22, 14);
        vehicleDetailsLayout.RowCount = 6;
        vehicleDetailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        vehicleDetailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        vehicleDetailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        vehicleDetailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        vehicleDetailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        vehicleDetailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        vehicleDetailsLayout.Size = new Size(786, 206);
        vehicleDetailsLayout.TabIndex = 0;
        // 
        // vehicleSectionLabel
        // 
        vehicleDetailsLayout.SetColumnSpan(vehicleSectionLabel, 2);
        vehicleSectionLabel.Dock = DockStyle.Fill;
        vehicleSectionLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        vehicleSectionLabel.ForeColor = Color.FromArgb(15, 39, 68);
        vehicleSectionLabel.Location = new Point(22, 14);
        vehicleSectionLabel.Margin = new Padding(0, 0, 0, 4);
        vehicleSectionLabel.Name = "vehicleSectionLabel";
        vehicleSectionLabel.Size = new Size(742, 24);
        vehicleSectionLabel.TabIndex = 0;
        vehicleSectionLabel.Text = "VEHICLE DETAILS";
        vehicleSectionLabel.TextAlign = ContentAlignment.MiddleLeft;
        vehicleSectionLabel.Paint += sectionHeader_Paint;
        // 
        // plateTextBoxLabel
        // 
        plateTextBoxLabel.Dock = DockStyle.Fill;
        plateTextBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        plateTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        plateTextBoxLabel.Location = new Point(22, 44);
        plateTextBoxLabel.Margin = new Padding(0, 2, 10, 0);
        plateTextBoxLabel.Name = "plateTextBoxLabel";
        plateTextBoxLabel.Size = new Size(361, 20);
        plateTextBoxLabel.TabIndex = 1;
        plateTextBoxLabel.Text = "PLATE NUMBER *";
        plateTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // typeTextBoxLabel
        // 
        typeTextBoxLabel.Dock = DockStyle.Fill;
        typeTextBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        typeTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        typeTextBoxLabel.Location = new Point(403, 44);
        typeTextBoxLabel.Margin = new Padding(10, 2, 0, 0);
        typeTextBoxLabel.Name = "typeTextBoxLabel";
        typeTextBoxLabel.Size = new Size(361, 20);
        typeTextBoxLabel.TabIndex = 3;
        typeTextBoxLabel.Text = "VEHICLE TYPE *";
        typeTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // plateInputWrapper
        // 
        plateInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        plateInputWrapper.Controls.Add(plateTextBox);
        plateInputWrapper.Dock = DockStyle.Fill;
        plateInputWrapper.Location = new Point(22, 67);
        plateInputWrapper.Margin = new Padding(0, 3, 10, 3);
        plateInputWrapper.Name = "plateInputWrapper";
        plateInputWrapper.Padding = new Padding(10, 8, 24, 6);
        plateInputWrapper.Size = new Size(361, 34);
        plateInputWrapper.TabIndex = 2;
        plateInputWrapper.Paint += inputWrapper_Paint;
        // 
        // plateTextBox
        // 
        plateTextBox.BackColor = Color.FromArgb(248, 250, 252);
        plateTextBox.BorderStyle = BorderStyle.None;
        plateTextBox.Dock = DockStyle.Fill;
        plateTextBox.Font = new Font("Segoe UI", 9.5F);
        plateTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        plateTextBox.Location = new Point(10, 8);
        plateTextBox.MaxLength = 20;
        plateTextBox.Name = "plateTextBox";
        plateTextBox.Size = new Size(327, 17);
        plateTextBox.TabIndex = 0;
        plateTextBox.TextChanged += edited;
        plateTextBox.Enter += inputControl_FocusChanged;
        plateTextBox.Leave += inputControl_FocusChanged;
        // 
        // typeInputWrapper
        // 
        typeInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        typeInputWrapper.Controls.Add(typeTextBox);
        typeInputWrapper.Dock = DockStyle.Fill;
        typeInputWrapper.Location = new Point(403, 67);
        typeInputWrapper.Margin = new Padding(10, 3, 0, 3);
        typeInputWrapper.Name = "typeInputWrapper";
        typeInputWrapper.Padding = new Padding(10, 8, 24, 6);
        typeInputWrapper.Size = new Size(361, 34);
        typeInputWrapper.TabIndex = 4;
        typeInputWrapper.Paint += inputWrapper_Paint;
        // 
        // typeTextBox
        // 
        typeTextBox.BackColor = Color.FromArgb(248, 250, 252);
        typeTextBox.BorderStyle = BorderStyle.None;
        typeTextBox.Dock = DockStyle.Fill;
        typeTextBox.Font = new Font("Segoe UI", 9.5F);
        typeTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        typeTextBox.Location = new Point(10, 8);
        typeTextBox.MaxLength = 50;
        typeTextBox.Name = "typeTextBox";
        typeTextBox.Size = new Size(327, 17);
        typeTextBox.TabIndex = 1;
        typeTextBox.TextChanged += edited;
        typeTextBox.Enter += inputControl_FocusChanged;
        typeTextBox.Leave += inputControl_FocusChanged;
        // 
        // colorTextBoxLabel
        // 
        colorTextBoxLabel.Dock = DockStyle.Fill;
        colorTextBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        colorTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        colorTextBoxLabel.Location = new Point(22, 106);
        colorTextBoxLabel.Margin = new Padding(0, 2, 10, 0);
        colorTextBoxLabel.Name = "colorTextBoxLabel";
        colorTextBoxLabel.Size = new Size(361, 22);
        colorTextBoxLabel.TabIndex = 5;
        colorTextBoxLabel.Text = "COLOR *";
        colorTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // makeTextBoxLabel
        // 
        makeTextBoxLabel.Dock = DockStyle.Fill;
        makeTextBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        makeTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        makeTextBoxLabel.Location = new Point(403, 106);
        makeTextBoxLabel.Margin = new Padding(10, 2, 0, 0);
        makeTextBoxLabel.Name = "makeTextBoxLabel";
        makeTextBoxLabel.Size = new Size(361, 22);
        makeTextBoxLabel.TabIndex = 7;
        makeTextBoxLabel.Text = "MAKE *";
        makeTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // colorInputWrapper
        // 
        colorInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        colorInputWrapper.Controls.Add(colorTextBox);
        colorInputWrapper.Dock = DockStyle.Fill;
        colorInputWrapper.Location = new Point(22, 131);
        colorInputWrapper.Margin = new Padding(0, 3, 10, 3);
        colorInputWrapper.Name = "colorInputWrapper";
        colorInputWrapper.Padding = new Padding(10, 8, 24, 6);
        colorInputWrapper.Size = new Size(361, 34);
        colorInputWrapper.TabIndex = 6;
        colorInputWrapper.Paint += inputWrapper_Paint;
        // 
        // colorTextBox
        // 
        colorTextBox.BackColor = Color.FromArgb(248, 250, 252);
        colorTextBox.BorderStyle = BorderStyle.None;
        colorTextBox.Dock = DockStyle.Fill;
        colorTextBox.Font = new Font("Segoe UI", 9.5F);
        colorTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        colorTextBox.Location = new Point(10, 8);
        colorTextBox.MaxLength = 50;
        colorTextBox.Name = "colorTextBox";
        colorTextBox.Size = new Size(327, 17);
        colorTextBox.TabIndex = 2;
        colorTextBox.TextChanged += edited;
        colorTextBox.Enter += inputControl_FocusChanged;
        colorTextBox.Leave += inputControl_FocusChanged;
        // 
        // makeInputWrapper
        // 
        makeInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        makeInputWrapper.Controls.Add(makeTextBox);
        makeInputWrapper.Dock = DockStyle.Fill;
        makeInputWrapper.Location = new Point(403, 131);
        makeInputWrapper.Margin = new Padding(10, 3, 0, 3);
        makeInputWrapper.Name = "makeInputWrapper";
        makeInputWrapper.Padding = new Padding(10, 8, 24, 6);
        makeInputWrapper.Size = new Size(361, 34);
        makeInputWrapper.TabIndex = 8;
        makeInputWrapper.Paint += inputWrapper_Paint;
        // 
        // makeTextBox
        // 
        makeTextBox.BackColor = Color.FromArgb(248, 250, 252);
        makeTextBox.BorderStyle = BorderStyle.None;
        makeTextBox.Dock = DockStyle.Fill;
        makeTextBox.Font = new Font("Segoe UI", 9.5F);
        makeTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        makeTextBox.Location = new Point(10, 8);
        makeTextBox.MaxLength = 80;
        makeTextBox.Name = "makeTextBox";
        makeTextBox.Size = new Size(327, 17);
        makeTextBox.TabIndex = 3;
        makeTextBox.TextChanged += edited;
        makeTextBox.Enter += inputControl_FocusChanged;
        makeTextBox.Leave += inputControl_FocusChanged;
        // 
        // plateHintLabel
        // 
        plateHintLabel.AutoEllipsis = true;
        vehicleDetailsLayout.SetColumnSpan(plateHintLabel, 2);
        plateHintLabel.Dock = DockStyle.Fill;
        plateHintLabel.Font = new Font("Segoe UI", 8.5F);
        plateHintLabel.ForeColor = Color.FromArgb(100, 116, 139);
        plateHintLabel.Location = new Point(22, 172);
        plateHintLabel.Margin = new Padding(0, 4, 0, 0);
        plateHintLabel.Name = "plateHintLabel";
        plateHintLabel.Size = new Size(742, 20);
        plateHintLabel.TabIndex = 9;
        plateHintLabel.Text = "1–20 characters. Spaces and punctuation are allowed; letters are saved in uppercase.";
        plateHintLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // registeredOwnerCard
        // 
        registeredOwnerCard.AutoSize = true;
        registeredOwnerCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        registeredOwnerCard.BackColor = Color.White;
        registeredOwnerCard.Controls.Add(ownerLayout);
        registeredOwnerCard.Dock = DockStyle.Top;
        registeredOwnerCard.Location = new Point(0, 220);
        registeredOwnerCard.Margin = new Padding(0);
        registeredOwnerCard.Name = "registeredOwnerCard";
        registeredOwnerCard.Padding = new Padding(1);
        registeredOwnerCard.Size = new Size(788, 170);
        registeredOwnerCard.TabIndex = 1;
        registeredOwnerCard.Paint += cardPanel_Paint;
        // 
        // ownerLayout
        // 
        ownerLayout.AutoSize = true;
        ownerLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        ownerLayout.BackColor = Color.White;
        ownerLayout.ColumnCount = 2;
        ownerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
        ownerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        ownerLayout.Controls.Add(ownerSectionLabel, 0, 0);
        ownerLayout.Controls.Add(ownerLicenseTextBoxLabel, 0, 1);
        ownerLayout.Controls.Add(ownerLicenseInputWrapper, 0, 2);
        ownerLayout.Controls.Add(findOwnerButton, 1, 2);
        ownerLayout.Controls.Add(ownerNameLabel, 0, 3);
        ownerLayout.Controls.Add(ownerStatusLabel, 1, 3);
        ownerLayout.Controls.Add(ownerNameValueLabel, 0, 4);
        ownerLayout.Controls.Add(ownerStatusValueLabel, 1, 4);
        ownerLayout.Dock = DockStyle.Top;
        ownerLayout.Location = new Point(1, 1);
        ownerLayout.Name = "ownerLayout";
        ownerLayout.Padding = new Padding(22, 14, 22, 16);
        ownerLayout.RowCount = 5;
        ownerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        ownerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        ownerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        ownerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        ownerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        ownerLayout.Size = new Size(786, 168);
        ownerLayout.TabIndex = 0;
        // 
        // ownerSectionLabel
        // 
        ownerLayout.SetColumnSpan(ownerSectionLabel, 2);
        ownerSectionLabel.Dock = DockStyle.Fill;
        ownerSectionLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        ownerSectionLabel.ForeColor = Color.FromArgb(15, 39, 68);
        ownerSectionLabel.Location = new Point(22, 14);
        ownerSectionLabel.Margin = new Padding(0, 0, 0, 4);
        ownerSectionLabel.Name = "ownerSectionLabel";
        ownerSectionLabel.Size = new Size(742, 24);
        ownerSectionLabel.TabIndex = 0;
        ownerSectionLabel.Text = "REGISTERED OWNER";
        ownerSectionLabel.TextAlign = ContentAlignment.MiddleLeft;
        ownerSectionLabel.Paint += sectionHeader_Paint;
        // 
        // ownerLicenseTextBoxLabel
        // 
        ownerLayout.SetColumnSpan(ownerLicenseTextBoxLabel, 2);
        ownerLicenseTextBoxLabel.Dock = DockStyle.Fill;
        ownerLicenseTextBoxLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        ownerLicenseTextBoxLabel.ForeColor = Color.FromArgb(82, 102, 122);
        ownerLicenseTextBoxLabel.Location = new Point(22, 44);
        ownerLicenseTextBoxLabel.Margin = new Padding(0, 2, 0, 0);
        ownerLicenseTextBoxLabel.Name = "ownerLicenseTextBoxLabel";
        ownerLicenseTextBoxLabel.Size = new Size(742, 20);
        ownerLicenseTextBoxLabel.TabIndex = 1;
        ownerLicenseTextBoxLabel.Text = "OWNER LICENSE / PERMIT NUMBER *";
        ownerLicenseTextBoxLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // ownerLicenseInputWrapper
        // 
        ownerLicenseInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        ownerLicenseInputWrapper.Controls.Add(ownerLicenseTextBox);
        ownerLicenseInputWrapper.Dock = DockStyle.Fill;
        ownerLicenseInputWrapper.Location = new Point(22, 67);
        ownerLicenseInputWrapper.Margin = new Padding(0, 3, 12, 3);
        ownerLicenseInputWrapper.Name = "ownerLicenseInputWrapper";
        ownerLicenseInputWrapper.Padding = new Padding(10, 8, 24, 6);
        ownerLicenseInputWrapper.Size = new Size(522, 34);
        ownerLicenseInputWrapper.TabIndex = 2;
        ownerLicenseInputWrapper.Paint += inputWrapper_Paint;
        // 
        // ownerLicenseTextBox
        // 
        ownerLicenseTextBox.BackColor = Color.FromArgb(248, 250, 252);
        ownerLicenseTextBox.BorderStyle = BorderStyle.None;
        ownerLicenseTextBox.Dock = DockStyle.Fill;
        ownerLicenseTextBox.Font = new Font("Segoe UI", 9.5F);
        ownerLicenseTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        ownerLicenseTextBox.Location = new Point(10, 8);
        ownerLicenseTextBox.MaxLength = 25;
        ownerLicenseTextBox.Name = "ownerLicenseTextBox";
        ownerLicenseTextBox.Size = new Size(488, 17);
        ownerLicenseTextBox.TabIndex = 0;
        ownerLicenseTextBox.TextChanged += ownerLicenseTextBox_TextChanged;
        ownerLicenseTextBox.Enter += inputControl_FocusChanged;
        ownerLicenseTextBox.Leave += inputControl_FocusChanged;
        // 
        // findOwnerButton
        // 
        findOwnerButton.BackColor = Color.FromArgb(15, 39, 68);
        findOwnerButton.Cursor = Cursors.Hand;
        findOwnerButton.Dock = DockStyle.Fill;
        findOwnerButton.FlatAppearance.BorderSize = 0;
        findOwnerButton.FlatStyle = FlatStyle.Flat;
        findOwnerButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        findOwnerButton.ForeColor = Color.White;
        findOwnerButton.Location = new Point(556, 67);
        findOwnerButton.Margin = new Padding(0, 3, 0, 3);
        findOwnerButton.Name = "findOwnerButton";
        findOwnerButton.Size = new Size(208, 34);
        findOwnerButton.TabIndex = 1;
        findOwnerButton.Text = "&Find owner";
        findOwnerButton.UseVisualStyleBackColor = false;
        findOwnerButton.EnabledChanged += actionButton_EnabledChanged;
        findOwnerButton.Click += findOwnerButton_Click;
        findOwnerButton.Paint += roundedButton_Paint;
        // 
        // ownerNameLabel
        // 
        ownerNameLabel.Dock = DockStyle.Fill;
        ownerNameLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        ownerNameLabel.ForeColor = Color.FromArgb(82, 102, 122);
        ownerNameLabel.Location = new Point(22, 108);
        ownerNameLabel.Margin = new Padding(0, 4, 12, 0);
        ownerNameLabel.Name = "ownerNameLabel";
        ownerNameLabel.Size = new Size(522, 18);
        ownerNameLabel.TabIndex = 3;
        ownerNameLabel.Text = "NAME";
        ownerNameLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // ownerStatusLabel
        // 
        ownerStatusLabel.Dock = DockStyle.Fill;
        ownerStatusLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        ownerStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        ownerStatusLabel.Location = new Point(556, 108);
        ownerStatusLabel.Margin = new Padding(0, 4, 0, 0);
        ownerStatusLabel.Name = "ownerStatusLabel";
        ownerStatusLabel.Size = new Size(208, 18);
        ownerStatusLabel.TabIndex = 4;
        ownerStatusLabel.Text = "OWNER STATUS";
        ownerStatusLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // ownerNameValueLabel
        // 
        ownerNameValueLabel.AutoEllipsis = true;
        ownerNameValueLabel.Dock = DockStyle.Fill;
        ownerNameValueLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        ownerNameValueLabel.ForeColor = Color.FromArgb(15, 39, 68);
        ownerNameValueLabel.Location = new Point(22, 126);
        ownerNameValueLabel.Margin = new Padding(0, 0, 12, 0);
        ownerNameValueLabel.Name = "ownerNameValueLabel";
        ownerNameValueLabel.Size = new Size(522, 26);
        ownerNameValueLabel.TabIndex = 5;
        ownerNameValueLabel.Text = "No owner selected";
        ownerNameValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // ownerStatusValueLabel
        // 
        ownerStatusValueLabel.AutoEllipsis = true;
        ownerStatusValueLabel.Dock = DockStyle.Fill;
        ownerStatusValueLabel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        ownerStatusValueLabel.ForeColor = Color.FromArgb(82, 102, 122);
        ownerStatusValueLabel.Location = new Point(556, 126);
        ownerStatusValueLabel.Margin = new Padding(0);
        ownerStatusValueLabel.Name = "ownerStatusValueLabel";
        ownerStatusValueLabel.Size = new Size(208, 26);
        ownerStatusValueLabel.TabIndex = 6;
        ownerStatusValueLabel.Text = "—";
        ownerStatusValueLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // footerPanel
        // 
        footerPanel.BackColor = Color.Transparent;
        footerPanel.Controls.Add(statusLabel);
        footerPanel.Controls.Add(actionsPanel);
        footerPanel.Dock = DockStyle.Fill;
        footerPanel.Location = new Point(26, 612);
        footerPanel.Margin = new Padding(0);
        footerPanel.Name = "footerPanel";
        footerPanel.Size = new Size(788, 52);
        footerPanel.TabIndex = 2;
        // 
        // statusLabel
        // 
        statusLabel.AutoEllipsis = true;
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.Font = new Font("Segoe UI", 9F);
        statusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        statusLabel.Location = new Point(0, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.Padding = new Padding(15, 0, 8, 0);
        statusLabel.Size = new Size(424, 52);
        statusLabel.TabIndex = 0;
        statusLabel.Text = "Enter vehicle details and find an active registered owner before saving.";
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        statusLabel.Paint += statusLabel_Paint;
        // 
        // actionsPanel
        // 
        actionsPanel.BackColor = Color.Transparent;
        actionsPanel.Controls.Add(saveButton);
        actionsPanel.Controls.Add(reloadButton);
        actionsPanel.Controls.Add(cancelButton);
        actionsPanel.Dock = DockStyle.Right;
        actionsPanel.Location = new Point(424, 0);
        actionsPanel.Margin = new Padding(0);
        actionsPanel.Name = "actionsPanel";
        actionsPanel.Padding = new Padding(0, 9, 0, 9);
        actionsPanel.Size = new Size(364, 52);
        actionsPanel.TabIndex = 1;
        actionsPanel.WrapContents = false;
        // 
        // saveButton
        // 
        saveButton.BackColor = Color.FromArgb(15, 39, 68);
        saveButton.Cursor = Cursors.Hand;
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.FlatStyle = FlatStyle.Flat;
        saveButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        saveButton.ForeColor = Color.White;
        saveButton.Location = new Point(4, 9);
        saveButton.Margin = new Padding(4, 0, 6, 0);
        saveButton.Name = "saveButton";
        saveButton.Size = new Size(112, 34);
        saveButton.TabIndex = 0;
        saveButton.Text = "&Save";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.EnabledChanged += actionButton_EnabledChanged;
        saveButton.Click += saveButton_Click;
        saveButton.Paint += roundedButton_Paint;
        // 
        // reloadButton
        // 
        reloadButton.BackColor = Color.White;
        reloadButton.Cursor = Cursors.Hand;
        reloadButton.FlatAppearance.BorderSize = 0;
        reloadButton.FlatStyle = FlatStyle.Flat;
        reloadButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        reloadButton.ForeColor = Color.FromArgb(15, 39, 68);
        reloadButton.Location = new Point(128, 9);
        reloadButton.Margin = new Padding(6, 0, 6, 0);
        reloadButton.Name = "reloadButton";
        reloadButton.Size = new Size(112, 34);
        reloadButton.TabIndex = 1;
        reloadButton.Text = "&Reload";
        reloadButton.UseVisualStyleBackColor = false;
        reloadButton.EnabledChanged += actionButton_EnabledChanged;
        reloadButton.Click += reloadButton_Click;
        reloadButton.Paint += roundedButton_Paint;
        // 
        // cancelButton
        // 
        cancelButton.AccessibleName = "Back";
        cancelButton.BackColor = Color.FromArgb(244, 247, 250);
        cancelButton.Cursor = Cursors.Hand;
        cancelButton.FlatAppearance.BorderSize = 0;
        cancelButton.FlatStyle = FlatStyle.Flat;
        cancelButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        cancelButton.ForeColor = Color.FromArgb(51, 65, 85);
        cancelButton.Location = new Point(252, 9);
        cancelButton.Margin = new Padding(6, 0, 0, 0);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(112, 34);
        cancelButton.TabIndex = 2;
        cancelButton.Text = "Back";
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.Click += cancelButton_Click;
        cancelButton.Paint += roundedButton_Paint;
        // 
        // vehicleDetailsGroup
        // 
        vehicleDetailsGroup.Location = new Point(0, 0);
        vehicleDetailsGroup.Name = "vehicleDetailsGroup";
        vehicleDetailsGroup.Size = new Size(200, 100);
        vehicleDetailsGroup.TabIndex = 0;
        vehicleDetailsGroup.TabStop = false;
        vehicleDetailsGroup.Text = "Vehicle details";
        vehicleDetailsGroup.Visible = false;
        // 
        // registeredOwnerGroup
        // 
        registeredOwnerGroup.Location = new Point(0, 0);
        registeredOwnerGroup.Name = "registeredOwnerGroup";
        registeredOwnerGroup.Size = new Size(200, 100);
        registeredOwnerGroup.TabIndex = 0;
        registeredOwnerGroup.TabStop = false;
        registeredOwnerGroup.Text = "Registered owner";
        registeredOwnerGroup.Visible = false;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // VehicleEditForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = cancelButton;
        ClientSize = new Size(840, 680);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(15, 39, 68);
        MinimumSize = new Size(760, 580);
        Name = "VehicleEditForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Vehicle details — Manila-TMO";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        metadataBannerPanel.ResumeLayout(false);
        scrollPanel.ResumeLayout(false);
        scrollPanel.PerformLayout();
        fieldsPanel.ResumeLayout(false);
        fieldsPanel.PerformLayout();
        vehicleDetailsCard.ResumeLayout(false);
        vehicleDetailsCard.PerformLayout();
        vehicleDetailsLayout.ResumeLayout(false);
        plateInputWrapper.ResumeLayout(false);
        plateInputWrapper.PerformLayout();
        typeInputWrapper.ResumeLayout(false);
        typeInputWrapper.PerformLayout();
        colorInputWrapper.ResumeLayout(false);
        colorInputWrapper.PerformLayout();
        makeInputWrapper.ResumeLayout(false);
        makeInputWrapper.PerformLayout();
        registeredOwnerCard.ResumeLayout(false);
        registeredOwnerCard.PerformLayout();
        ownerLayout.ResumeLayout(false);
        ownerLicenseInputWrapper.ResumeLayout(false);
        ownerLicenseInputWrapper.PerformLayout();
        footerPanel.ResumeLayout(false);
        actionsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Rendering Helpers (Driver Edit Form Design Parity)
    // -------------------------------------------------------------------------

    private void cardPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
        using var borderPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
        e.Graphics.DrawRectangle(borderPen, bounds);
    }

    private void metadataBannerPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

        using var path = CreateRoundedRect(bounds, 6);
        using (var bgBrush = new SolidBrush(Color.White))
        {
            e.Graphics.FillPath(bgBrush, path);
        }

        var prevClip = e.Graphics.Clip;
        e.Graphics.SetClip(path);
        using (var accentBrush = new SolidBrush(Color.FromArgb(15, 39, 68)))
        {
            e.Graphics.FillRectangle(accentBrush, 0, 0, 4, panel.Height);
        }
        e.Graphics.Clip = prevClip;

        using var borderPen = new Pen(Color.FromArgb(220, 228, 236), 1f);
        e.Graphics.DrawPath(borderPen, path);
    }

    private void sectionHeader_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Label lbl) return;
        using var borderPen = new Pen(Color.FromArgb(235, 240, 245), 1f);
        e.Graphics.DrawLine(borderPen, 0, lbl.Height - 1, lbl.Width, lbl.Height - 1);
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

        bool isPrimary = btn == saveButton;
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
        else if (btn == cancelButton)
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
