#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class ViolationEditForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccentBar = null!;
    private Label titleLabel = null!;
    private Label breadcrumbLabel = null!;

    private Panel metadataBannerPanel = null!;
    private Label metadataLabel = null!;

    private Panel formCardPanel = null!;
    private Panel scrollPanel = null!;
    private TableLayoutPanel fieldsPanel = null!;
    private Label sectionHeadingLabel = null!;

    private Label codeLabel = null!;
    private Panel codeInputWrapper = null!;
    private TextBox codeTextBox = null!;

    private Label nameLabel = null!;
    private Panel nameInputWrapper = null!;
    private TextBox nameTextBox = null!;

    private Label categoryLabel = null!;
    private Panel categoryComboWrapper = null!;
    private ComboBox categoryComboBox = null!;

    private Label fineLabel = null!;
    private Panel fineInputWrapper = null!;
    private TextBox fineTextBox = null!;

    private Label descriptionLabel = null!;
    private Panel descriptionInputWrapper = null!;
    private TextBox descriptionTextBox = null!;

    private Panel hintBannerPanel = null!;
    private Label hintLabel = null!;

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
        formCardPanel = new Panel();
        scrollPanel = new Panel();
        fieldsPanel = new TableLayoutPanel();
        sectionHeadingLabel = new Label();
        codeLabel = new Label();
        nameLabel = new Label();
        codeInputWrapper = new Panel();
        codeTextBox = new TextBox();
        nameInputWrapper = new Panel();
        nameTextBox = new TextBox();
        categoryLabel = new Label();
        fineLabel = new Label();
        categoryComboWrapper = new Panel();
        categoryComboBox = new ComboBox();
        fineInputWrapper = new Panel();
        fineTextBox = new TextBox();
        descriptionLabel = new Label();
        descriptionInputWrapper = new Panel();
        descriptionTextBox = new TextBox();
        hintBannerPanel = new Panel();
        hintLabel = new Label();
        footerPanel = new Panel();
        statusLabel = new Label();
        actionsPanel = new FlowLayoutPanel();
        saveButton = new Button();
        reloadButton = new Button();
        cancelButton = new Button();
        errorProvider = new ErrorProvider(components);
        rootLayout.SuspendLayout();
        headerPanel.SuspendLayout();
        metadataBannerPanel.SuspendLayout();
        formCardPanel.SuspendLayout();
        scrollPanel.SuspendLayout();
        fieldsPanel.SuspendLayout();
        codeInputWrapper.SuspendLayout();
        nameInputWrapper.SuspendLayout();
        categoryComboWrapper.SuspendLayout();
        fineInputWrapper.SuspendLayout();
        descriptionInputWrapper.SuspendLayout();
        hintBannerPanel.SuspendLayout();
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
        rootLayout.Controls.Add(formCardPanel, 0, 2);
        rootLayout.Controls.Add(hintBannerPanel, 0, 3);
        rootLayout.Controls.Add(footerPanel, 0, 4);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 20, 26, 16);
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        rootLayout.Size = new Size(800, 680);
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
        headerPanel.Size = new Size(748, 52);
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
        titleLabel.Size = new Size(208, 35);
        titleLabel.TabIndex = 1;
        titleLabel.Text = "Violation Details";
        // 
        // breadcrumbLabel
        // 
        breadcrumbLabel.AutoEllipsis = true;
        breadcrumbLabel.Font = new Font("Segoe UI", 9F);
        breadcrumbLabel.ForeColor = Color.FromArgb(82, 102, 122);
        breadcrumbLabel.Location = new Point(15, 33);
        breadcrumbLabel.Name = "breadcrumbLabel";
        breadcrumbLabel.Size = new Size(725, 17);
        breadcrumbLabel.TabIndex = 2;
        breadcrumbLabel.Text = "MANILA-TMO  •  Violation Catalog  Offense & Fine Schedule";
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
        metadataBannerPanel.Size = new Size(748, 36);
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
        metadataLabel.Size = new Size(718, 28);
        metadataLabel.TabIndex = 0;
        metadataLabel.Text = "Required fields are marked *";
        metadataLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // formCardPanel
        // 
        formCardPanel.BackColor = Color.White;
        formCardPanel.Controls.Add(scrollPanel);
        formCardPanel.Dock = DockStyle.Fill;
        formCardPanel.Location = new Point(26, 124);
        formCardPanel.Margin = new Padding(0, 0, 0, 8);
        formCardPanel.Name = "formCardPanel";
        formCardPanel.Padding = new Padding(1);
        formCardPanel.Size = new Size(748, 422);
        formCardPanel.TabIndex = 2;
        formCardPanel.Paint += cardPanel_Paint;
        // 
        // scrollPanel
        // 
        scrollPanel.AutoScroll = true;
        scrollPanel.BackColor = Color.White;
        scrollPanel.Controls.Add(fieldsPanel);
        scrollPanel.Dock = DockStyle.Fill;
        scrollPanel.Location = new Point(1, 1);
        scrollPanel.Name = "scrollPanel";
        scrollPanel.Size = new Size(746, 420);
        scrollPanel.TabIndex = 0;
        // 
        // fieldsPanel
        // 
        fieldsPanel.AutoSize = true;
        fieldsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldsPanel.BackColor = Color.White;
        fieldsPanel.ColumnCount = 2;
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        fieldsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        fieldsPanel.Controls.Add(sectionHeadingLabel, 0, 0);
        fieldsPanel.Controls.Add(codeLabel, 0, 1);
        fieldsPanel.Controls.Add(nameLabel, 1, 1);
        fieldsPanel.Controls.Add(codeInputWrapper, 0, 2);
        fieldsPanel.Controls.Add(nameInputWrapper, 1, 2);
        fieldsPanel.Controls.Add(categoryLabel, 0, 3);
        fieldsPanel.Controls.Add(fineLabel, 1, 3);
        fieldsPanel.Controls.Add(categoryComboWrapper, 0, 4);
        fieldsPanel.Controls.Add(fineInputWrapper, 1, 4);
        fieldsPanel.Controls.Add(descriptionLabel, 0, 5);
        fieldsPanel.Controls.Add(descriptionInputWrapper, 0, 6);
        fieldsPanel.Dock = DockStyle.Top;
        fieldsPanel.Location = new Point(0, 0);
        fieldsPanel.Name = "fieldsPanel";
        fieldsPanel.Padding = new Padding(22, 16, 22, 18);
        fieldsPanel.RowCount = 7;
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        fieldsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 148F));
        fieldsPanel.Size = new Size(746, 360);
        fieldsPanel.TabIndex = 0;
        // 
        // sectionHeadingLabel
        // 
        fieldsPanel.SetColumnSpan(sectionHeadingLabel, 2);
        sectionHeadingLabel.Dock = DockStyle.Fill;
        sectionHeadingLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        sectionHeadingLabel.ForeColor = Color.FromArgb(15, 39, 68);
        sectionHeadingLabel.Location = new Point(22, 16);
        sectionHeadingLabel.Margin = new Padding(0, 0, 0, 4);
        sectionHeadingLabel.Name = "sectionHeadingLabel";
        sectionHeadingLabel.Size = new Size(702, 24);
        sectionHeadingLabel.TabIndex = 0;
        sectionHeadingLabel.Text = "VIOLATION CLASSIFICATION & FINE";
        sectionHeadingLabel.TextAlign = ContentAlignment.MiddleLeft;
        sectionHeadingLabel.Paint += sectionHeader_Paint;
        // 
        // codeLabel
        // 
        codeLabel.Dock = DockStyle.Fill;
        codeLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        codeLabel.ForeColor = Color.FromArgb(82, 102, 122);
        codeLabel.Location = new Point(22, 46);
        codeLabel.Margin = new Padding(0, 2, 10, 0);
        codeLabel.Name = "codeLabel";
        codeLabel.Size = new Size(284, 20);
        codeLabel.TabIndex = 1;
        codeLabel.Text = "CODE *";
        codeLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // nameLabel
        // 
        nameLabel.Dock = DockStyle.Fill;
        nameLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        nameLabel.ForeColor = Color.FromArgb(82, 102, 122);
        nameLabel.Location = new Point(326, 46);
        nameLabel.Margin = new Padding(10, 2, 0, 0);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(398, 20);
        nameLabel.TabIndex = 3;
        nameLabel.Text = "NAME *";
        nameLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // codeInputWrapper
        // 
        codeInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        codeInputWrapper.Controls.Add(codeTextBox);
        codeInputWrapper.Dock = DockStyle.Fill;
        codeInputWrapper.Location = new Point(22, 69);
        codeInputWrapper.Margin = new Padding(0, 3, 10, 3);
        codeInputWrapper.Name = "codeInputWrapper";
        codeInputWrapper.Padding = new Padding(10, 8, 24, 6);
        codeInputWrapper.Size = new Size(284, 34);
        codeInputWrapper.TabIndex = 2;
        codeInputWrapper.Paint += inputWrapper_Paint;
        // 
        // codeTextBox
        // 
        codeTextBox.BackColor = Color.FromArgb(248, 250, 252);
        codeTextBox.BorderStyle = BorderStyle.None;
        codeTextBox.Dock = DockStyle.Fill;
        codeTextBox.Font = new Font("Segoe UI", 9.5F);
        codeTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        codeTextBox.Location = new Point(10, 8);
        codeTextBox.MaxLength = 20;
        codeTextBox.Name = "codeTextBox";
        codeTextBox.Size = new Size(250, 17);
        codeTextBox.TabIndex = 0;
        codeTextBox.TextChanged += edited;
        codeTextBox.Enter += inputControl_FocusChanged;
        codeTextBox.Leave += inputControl_FocusChanged;
        // 
        // nameInputWrapper
        // 
        nameInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        nameInputWrapper.Controls.Add(nameTextBox);
        nameInputWrapper.Dock = DockStyle.Fill;
        nameInputWrapper.Location = new Point(326, 69);
        nameInputWrapper.Margin = new Padding(10, 3, 0, 3);
        nameInputWrapper.Name = "nameInputWrapper";
        nameInputWrapper.Padding = new Padding(10, 8, 24, 6);
        nameInputWrapper.Size = new Size(398, 34);
        nameInputWrapper.TabIndex = 4;
        nameInputWrapper.Paint += inputWrapper_Paint;
        // 
        // nameTextBox
        // 
        nameTextBox.BackColor = Color.FromArgb(248, 250, 252);
        nameTextBox.BorderStyle = BorderStyle.None;
        nameTextBox.Dock = DockStyle.Fill;
        nameTextBox.Font = new Font("Segoe UI", 9.5F);
        nameTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        nameTextBox.Location = new Point(10, 8);
        nameTextBox.MaxLength = 150;
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(364, 17);
        nameTextBox.TabIndex = 1;
        nameTextBox.TextChanged += edited;
        nameTextBox.Enter += inputControl_FocusChanged;
        nameTextBox.Leave += inputControl_FocusChanged;
        // 
        // categoryLabel
        // 
        categoryLabel.Dock = DockStyle.Fill;
        categoryLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        categoryLabel.ForeColor = Color.FromArgb(82, 102, 122);
        categoryLabel.Location = new Point(22, 108);
        categoryLabel.Margin = new Padding(0, 2, 10, 0);
        categoryLabel.Name = "categoryLabel";
        categoryLabel.Size = new Size(284, 22);
        categoryLabel.TabIndex = 5;
        categoryLabel.Text = "CATEGORY *";
        categoryLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // fineLabel
        // 
        fineLabel.Dock = DockStyle.Fill;
        fineLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        fineLabel.ForeColor = Color.FromArgb(82, 102, 122);
        fineLabel.Location = new Point(326, 108);
        fineLabel.Margin = new Padding(10, 2, 0, 0);
        fineLabel.Name = "fineLabel";
        fineLabel.Size = new Size(398, 22);
        fineLabel.TabIndex = 7;
        fineLabel.Text = "CURRENT FINE (PHP) *";
        fineLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // categoryComboWrapper
        // 
        categoryComboWrapper.BackColor = Color.FromArgb(248, 250, 252);
        categoryComboWrapper.Controls.Add(categoryComboBox);
        categoryComboWrapper.Dock = DockStyle.Fill;
        categoryComboWrapper.Location = new Point(22, 133);
        categoryComboWrapper.Margin = new Padding(0, 3, 10, 3);
        categoryComboWrapper.Name = "categoryComboWrapper";
        categoryComboWrapper.Padding = new Padding(6, 5, 24, 3);
        categoryComboWrapper.Size = new Size(284, 34);
        categoryComboWrapper.TabIndex = 6;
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
        categoryComboBox.Location = new Point(6, 5);
        categoryComboBox.Name = "categoryComboBox";
        categoryComboBox.Size = new Size(254, 25);
        categoryComboBox.TabIndex = 2;
        categoryComboBox.SelectedIndexChanged += edited;
        categoryComboBox.Enter += inputControl_FocusChanged;
        categoryComboBox.Leave += inputControl_FocusChanged;
        // 
        // fineInputWrapper
        // 
        fineInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        fineInputWrapper.Controls.Add(fineTextBox);
        fineInputWrapper.Dock = DockStyle.Fill;
        fineInputWrapper.Location = new Point(326, 133);
        fineInputWrapper.Margin = new Padding(10, 3, 0, 3);
        fineInputWrapper.Name = "fineInputWrapper";
        fineInputWrapper.Padding = new Padding(10, 8, 24, 6);
        fineInputWrapper.Size = new Size(398, 34);
        fineInputWrapper.TabIndex = 8;
        fineInputWrapper.Paint += inputWrapper_Paint;
        // 
        // fineTextBox
        // 
        fineTextBox.BackColor = Color.FromArgb(248, 250, 252);
        fineTextBox.BorderStyle = BorderStyle.None;
        fineTextBox.Dock = DockStyle.Fill;
        fineTextBox.Font = new Font("Segoe UI", 9.5F);
        fineTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        fineTextBox.Location = new Point(10, 8);
        fineTextBox.MaxLength = 32;
        fineTextBox.Name = "fineTextBox";
        fineTextBox.Size = new Size(364, 17);
        fineTextBox.TabIndex = 3;
        fineTextBox.TextChanged += edited;
        fineTextBox.Enter += inputControl_FocusChanged;
        fineTextBox.Leave += inputControl_FocusChanged;
        // 
        // descriptionLabel
        // 
        fieldsPanel.SetColumnSpan(descriptionLabel, 2);
        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.Font = new Font("Segoe UI Semibold", 7.75F, FontStyle.Bold);
        descriptionLabel.ForeColor = Color.FromArgb(82, 102, 122);
        descriptionLabel.Location = new Point(22, 172);
        descriptionLabel.Margin = new Padding(0, 2, 0, 0);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(702, 22);
        descriptionLabel.TabIndex = 9;
        descriptionLabel.Text = "DESCRIPTION *";
        descriptionLabel.TextAlign = ContentAlignment.BottomLeft;
        // 
        // descriptionInputWrapper
        // 
        descriptionInputWrapper.BackColor = Color.FromArgb(248, 250, 252);
        fieldsPanel.SetColumnSpan(descriptionInputWrapper, 2);
        descriptionInputWrapper.Controls.Add(descriptionTextBox);
        descriptionInputWrapper.Dock = DockStyle.Fill;
        descriptionInputWrapper.Location = new Point(22, 197);
        descriptionInputWrapper.Margin = new Padding(0, 3, 0, 0);
        descriptionInputWrapper.Name = "descriptionInputWrapper";
        descriptionInputWrapper.Padding = new Padding(10, 8, 24, 8);
        descriptionInputWrapper.Size = new Size(702, 145);
        descriptionInputWrapper.TabIndex = 10;
        descriptionInputWrapper.Paint += inputWrapper_Paint;
        // 
        // descriptionTextBox
        // 
        descriptionTextBox.AcceptsReturn = true;
        descriptionTextBox.BackColor = Color.FromArgb(248, 250, 252);
        descriptionTextBox.BorderStyle = BorderStyle.None;
        descriptionTextBox.Dock = DockStyle.Fill;
        descriptionTextBox.Font = new Font("Segoe UI", 9.5F);
        descriptionTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        descriptionTextBox.Location = new Point(10, 8);
        descriptionTextBox.MaxLength = 500;
        descriptionTextBox.Multiline = true;
        descriptionTextBox.Name = "descriptionTextBox";
        descriptionTextBox.ScrollBars = ScrollBars.Vertical;
        descriptionTextBox.Size = new Size(668, 129);
        descriptionTextBox.TabIndex = 4;
        descriptionTextBox.TextChanged += edited;
        descriptionTextBox.Enter += inputControl_FocusChanged;
        descriptionTextBox.Leave += inputControl_FocusChanged;
        // 
        // hintBannerPanel
        // 
        hintBannerPanel.BackColor = Color.FromArgb(248, 250, 252);
        hintBannerPanel.Controls.Add(hintLabel);
        hintBannerPanel.Dock = DockStyle.Fill;
        hintBannerPanel.Location = new Point(26, 554);
        hintBannerPanel.Margin = new Padding(0, 0, 0, 8);
        hintBannerPanel.Name = "hintBannerPanel";
        hintBannerPanel.Padding = new Padding(14, 6, 14, 6);
        hintBannerPanel.Size = new Size(748, 50);
        hintBannerPanel.TabIndex = 3;
        hintBannerPanel.Paint += hintBannerPanel_Paint;
        // 
        // hintLabel
        // 
        hintLabel.BackColor = Color.Transparent;
        hintLabel.Dock = DockStyle.Fill;
        hintLabel.Font = new Font("Segoe UI", 8.5F);
        hintLabel.ForeColor = Color.FromArgb(82, 102, 122);
        hintLabel.Location = new Point(14, 6);
        hintLabel.Name = "hintLabel";
        hintLabel.Size = new Size(720, 38);
        hintLabel.TabIndex = 0;
        hintLabel.Text = "Changing the current name or fine does not change historical ticket charges.\r\nUse digits and a decimal point for PHP (e.g. 100.00). Catalog amounts are not automatically verified official penalties.";
        hintLabel.TextAlign = ContentAlignment.MiddleLeft;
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
        footerPanel.Size = new Size(748, 52);
        footerPanel.TabIndex = 4;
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
        statusLabel.Size = new Size(384, 52);
        statusLabel.TabIndex = 0;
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
        actionsPanel.Location = new Point(384, 0);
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
        saveButton.Text = "Save";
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
        reloadButton.Text = "Reload";
        reloadButton.UseVisualStyleBackColor = false;
        reloadButton.EnabledChanged += actionButton_EnabledChanged;
        reloadButton.Click += reloadButton_Click;
        reloadButton.Paint += roundedButton_Paint;
        // 
        // cancelButton
        // 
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
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        cancelButton.Click += cancelButton_Click;
        cancelButton.Paint += roundedButton_Paint;
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // ViolationEditForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        CancelButton = cancelButton;
        ClientSize = new Size(800, 680);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(680, 560);
        Name = "ViolationEditForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Violation Details — Manila-TMO";
        rootLayout.ResumeLayout(false);
        headerPanel.ResumeLayout(false);
        headerPanel.PerformLayout();
        metadataBannerPanel.ResumeLayout(false);
        formCardPanel.ResumeLayout(false);
        scrollPanel.ResumeLayout(false);
        scrollPanel.PerformLayout();
        fieldsPanel.ResumeLayout(false);
        codeInputWrapper.ResumeLayout(false);
        codeInputWrapper.PerformLayout();
        nameInputWrapper.ResumeLayout(false);
        nameInputWrapper.PerformLayout();
        categoryComboWrapper.ResumeLayout(false);
        fineInputWrapper.ResumeLayout(false);
        fineInputWrapper.PerformLayout();
        descriptionInputWrapper.ResumeLayout(false);
        descriptionInputWrapper.PerformLayout();
        hintBannerPanel.ResumeLayout(false);
        footerPanel.ResumeLayout(false);
        actionsPanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
    }

    // -------------------------------------------------------------------------
    // Modern Minimalist Rendering Helpers (Manila-TMO Edit Form Design Parity)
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

    private void hintBannerPanel_Paint(object? sender, PaintEventArgs e)
    {
        if (sender is not Panel panel) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        Rectangle bounds = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
        using var path = CreateRoundedRect(bounds, 6);
        using (var bgBrush = new SolidBrush(Color.FromArgb(248, 250, 252)))
        {
            e.Graphics.FillPath(bgBrush, path);
        }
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
