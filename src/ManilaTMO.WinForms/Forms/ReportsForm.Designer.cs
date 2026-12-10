#nullable enable

namespace ManilaTMO.WinForms.Forms;

partial class ReportsForm
{
    private System.ComponentModel.IContainer? components;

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
        DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle15 = new DataGridViewCellStyle();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportsForm));
        rootLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        headerTitlePanel = new Panel();
        headerAccentBar = new Panel();
        headingLabel = new Label();
        brandLabel = new Label();
        refreshButton = new Button();
        closeButton = new Button();
        managementTabs = new TabControl();
        driversTab = new TabPage();
        driversLayout = new TableLayoutPanel();
        driversFiltersLayout = new FlowLayoutPanel();
        driversReportPanel = new Panel();
        driversReportLabel = new Label();
        driversReportComboBox = new ComboBox();
        driversSearchPanel = new Panel();
        driversSearchLabel = new Label();
        driversSearchTextBox = new TextBox();
        driversStatusPanel = new Panel();
        driversStatusFilterLabel = new Label();
        driversStatusComboBox = new ComboBox();
        driversAgePanel = new Panel();
        driversAgeCheckBox = new CheckBox();
        driversAgeNumeric = new NumericUpDown();
        driversGenderPanel = new Panel();
        driversGenderLabel = new Label();
        driversGenderComboBox = new ComboBox();
        driversActionsLayout = new TableLayoutPanel();
        driversActionButtons = new FlowLayoutPanel();
        driversApplyButton = new Button();
        driversResetButton = new Button();
        driversCancelButton = new Button();
        driversExportButton = new Button();
        driversMetadataLayout = new TableLayoutPanel();
        driversTitleLabel = new Label();
        driversUpdatedLabel = new Label();
        driversAppliedLabel = new Label();
        driversGrid = new DataGridView();
        driversDetailsTextBox = new TextBox();
        driversFooterLayout = new TableLayoutPanel();
        driversCountLabel = new Label();
        driversDetailsButton = new Button();
        driversPreviousButton = new Button();
        driversPageLabel = new Label();
        driversNextButton = new Button();
        driversStatusLabel = new Label();
        vehiclesTab = new TabPage();
        vehiclesLayout = new TableLayoutPanel();
        vehiclesFiltersLayout = new FlowLayoutPanel();
        vehiclesReportPanel = new Panel();
        vehiclesReportLabel = new Label();
        vehiclesReportComboBox = new ComboBox();
        vehiclesSearchPanel = new Panel();
        vehiclesSearchLabel = new Label();
        vehiclesSearchTextBox = new TextBox();
        vehiclesStatusPanel = new Panel();
        vehiclesStatusFilterLabel = new Label();
        vehiclesStatusComboBox = new ComboBox();
        vehiclesColorPanel = new Panel();
        vehiclesColorLabel = new Label();
        vehiclesColorComboBox = new ComboBox();
        vehiclesMakePanel = new Panel();
        vehiclesMakeLabel = new Label();
        vehiclesMakeComboBox = new ComboBox();
        vehiclesActionsLayout = new TableLayoutPanel();
        vehiclesActionButtons = new FlowLayoutPanel();
        vehiclesApplyButton = new Button();
        vehiclesResetButton = new Button();
        vehiclesCancelButton = new Button();
        vehiclesExportButton = new Button();
        vehiclesMetadataLayout = new TableLayoutPanel();
        vehiclesTitleLabel = new Label();
        vehiclesUpdatedLabel = new Label();
        vehiclesAppliedLabel = new Label();
        vehiclesGrid = new DataGridView();
        vehiclesDetailsTextBox = new TextBox();
        vehiclesFooterLayout = new TableLayoutPanel();
        vehiclesCountLabel = new Label();
        vehiclesDetailsButton = new Button();
        vehiclesPreviousButton = new Button();
        vehiclesPageLabel = new Label();
        vehiclesNextButton = new Button();
        vehiclesStatusLabel = new Label();
        personnelTab = new TabPage();
        personnelLayout = new TableLayoutPanel();
        personnelFiltersLayout = new FlowLayoutPanel();
        personnelReportPanel = new Panel();
        personnelReportLabel = new Label();
        personnelReportComboBox = new ComboBox();
        personnelSearchPanel = new Panel();
        personnelSearchLabel = new Label();
        personnelSearchTextBox = new TextBox();
        personnelStatusPanel = new Panel();
        personnelStatusFilterLabel = new Label();
        personnelStatusComboBox = new ComboBox();
        personnelActionsLayout = new TableLayoutPanel();
        personnelActionButtons = new FlowLayoutPanel();
        personnelApplyButton = new Button();
        personnelResetButton = new Button();
        personnelCancelButton = new Button();
        personnelExportButton = new Button();
        personnelMetadataLayout = new TableLayoutPanel();
        personnelTitleLabel = new Label();
        personnelUpdatedLabel = new Label();
        personnelAppliedLabel = new Label();
        personnelGrid = new DataGridView();
        personnelDetailsTextBox = new TextBox();
        personnelFooterLayout = new TableLayoutPanel();
        personnelCountLabel = new Label();
        personnelDetailsButton = new Button();
        personnelPreviousButton = new Button();
        personnelPageLabel = new Label();
        personnelNextButton = new Button();
        personnelStatusLabel = new Label();
        catalogTab = new TabPage();
        catalogLayout = new TableLayoutPanel();
        catalogFiltersLayout = new FlowLayoutPanel();
        catalogReportPanel = new Panel();
        catalogReportLabel = new Label();
        catalogReportComboBox = new ComboBox();
        catalogSearchPanel = new Panel();
        catalogSearchLabel = new Label();
        catalogSearchTextBox = new TextBox();
        catalogStatusPanel = new Panel();
        catalogStatusFilterLabel = new Label();
        catalogStatusComboBox = new ComboBox();
        catalogCategoryPanel = new Panel();
        catalogCategoryLabel = new Label();
        catalogCategoryComboBox = new ComboBox();
        catalogMinimumFinePanel = new Panel();
        catalogMinimumFineCheckBox = new CheckBox();
        catalogMinimumFineNumeric = new NumericUpDown();
        catalogMaximumFinePanel = new Panel();
        catalogMaximumFineCheckBox = new CheckBox();
        catalogMaximumFineNumeric = new NumericUpDown();
        catalogActionsLayout = new TableLayoutPanel();
        catalogActionButtons = new FlowLayoutPanel();
        catalogApplyButton = new Button();
        catalogResetButton = new Button();
        catalogCancelButton = new Button();
        catalogExportButton = new Button();
        catalogMetadataLayout = new TableLayoutPanel();
        catalogTitleLabel = new Label();
        catalogUpdatedLabel = new Label();
        catalogAppliedLabel = new Label();
        catalogGrid = new DataGridView();
        catalogDetailsTextBox = new TextBox();
        catalogFooterLayout = new TableLayoutPanel();
        catalogCountLabel = new Label();
        catalogDetailsButton = new Button();
        catalogPreviousButton = new Button();
        catalogPageLabel = new Label();
        catalogNextButton = new Button();
        catalogStatusLabel = new Label();
        chargesTab = new TabPage();
        chargesLayout = new TableLayoutPanel();
        chargesFiltersLayout = new FlowLayoutPanel();
        chargesReportPanel = new Panel();
        chargesReportLabel = new Label();
        chargesReportComboBox = new ComboBox();
        chargesSearchPanel = new Panel();
        chargesSearchLabel = new Label();
        chargesSearchTextBox = new TextBox();
        chargesFindPanel = new Panel();
        chargesFindDriverButton = new Button();
        chargesClearDriverButton = new Button();
        chargesDriverPanel = new Panel();
        chargesDriverLabel = new Label();
        chargesDriverComboBox = new ComboBox();
        chargesFromDatePanel = new Panel();
        chargesFromDateLabel = new Label();
        chargesFromDatePicker = new DateTimePicker();
        chargesThroughDatePanel = new Panel();
        chargesThroughDateLabel = new Label();
        chargesThroughDatePicker = new DateTimePicker();
        chargesBarangayPanel = new Panel();
        chargesBarangayLabel = new Label();
        chargesBarangayComboBox = new ComboBox();
        chargesStreetPanel = new Panel();
        chargesStreetLabel = new Label();
        chargesStreetTextBox = new TextBox();
        chargesActionsLayout = new TableLayoutPanel();
        chargesActionButtons = new FlowLayoutPanel();
        chargesApplyButton = new Button();
        chargesResetButton = new Button();
        chargesCancelButton = new Button();
        chargesExportButton = new Button();
        chargesMetadataLayout = new TableLayoutPanel();
        chargesTitleLabel = new Label();
        chargesUpdatedLabel = new Label();
        chargesAppliedLabel = new Label();
        chargesGrid = new DataGridView();
        chargesDetailsTextBox = new TextBox();
        chargesFooterLayout = new TableLayoutPanel();
        chargesCountLabel = new Label();
        chargesDetailsButton = new Button();
        chargesPreviousButton = new Button();
        chargesPageLabel = new Label();
        chargesNextButton = new Button();
        chargesStatusLabel = new Label();
        errors = new ErrorProvider(components);
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitlePanel.SuspendLayout();
        managementTabs.SuspendLayout();
        driversTab.SuspendLayout();
        driversLayout.SuspendLayout();
        driversFiltersLayout.SuspendLayout();
        driversReportPanel.SuspendLayout();
        driversSearchPanel.SuspendLayout();
        driversStatusPanel.SuspendLayout();
        driversAgePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)driversAgeNumeric).BeginInit();
        driversGenderPanel.SuspendLayout();
        driversActionsLayout.SuspendLayout();
        driversActionButtons.SuspendLayout();
        driversMetadataLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)driversGrid).BeginInit();
        driversFooterLayout.SuspendLayout();
        vehiclesTab.SuspendLayout();
        vehiclesLayout.SuspendLayout();
        vehiclesFiltersLayout.SuspendLayout();
        vehiclesReportPanel.SuspendLayout();
        vehiclesSearchPanel.SuspendLayout();
        vehiclesStatusPanel.SuspendLayout();
        vehiclesColorPanel.SuspendLayout();
        vehiclesMakePanel.SuspendLayout();
        vehiclesActionsLayout.SuspendLayout();
        vehiclesActionButtons.SuspendLayout();
        vehiclesMetadataLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)vehiclesGrid).BeginInit();
        vehiclesFooterLayout.SuspendLayout();
        personnelTab.SuspendLayout();
        personnelLayout.SuspendLayout();
        personnelFiltersLayout.SuspendLayout();
        personnelReportPanel.SuspendLayout();
        personnelSearchPanel.SuspendLayout();
        personnelStatusPanel.SuspendLayout();
        personnelActionsLayout.SuspendLayout();
        personnelActionButtons.SuspendLayout();
        personnelMetadataLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)personnelGrid).BeginInit();
        personnelFooterLayout.SuspendLayout();
        catalogTab.SuspendLayout();
        catalogLayout.SuspendLayout();
        catalogFiltersLayout.SuspendLayout();
        catalogReportPanel.SuspendLayout();
        catalogSearchPanel.SuspendLayout();
        catalogStatusPanel.SuspendLayout();
        catalogCategoryPanel.SuspendLayout();
        catalogMinimumFinePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)catalogMinimumFineNumeric).BeginInit();
        catalogMaximumFinePanel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)catalogMaximumFineNumeric).BeginInit();
        catalogActionsLayout.SuspendLayout();
        catalogActionButtons.SuspendLayout();
        catalogMetadataLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)catalogGrid).BeginInit();
        catalogFooterLayout.SuspendLayout();
        chargesTab.SuspendLayout();
        chargesLayout.SuspendLayout();
        chargesFiltersLayout.SuspendLayout();
        chargesReportPanel.SuspendLayout();
        chargesSearchPanel.SuspendLayout();
        chargesFindPanel.SuspendLayout();
        chargesDriverPanel.SuspendLayout();
        chargesFromDatePanel.SuspendLayout();
        chargesThroughDatePanel.SuspendLayout();
        chargesBarangayPanel.SuspendLayout();
        chargesStreetPanel.SuspendLayout();
        chargesActionsLayout.SuspendLayout();
        chargesActionButtons.SuspendLayout();
        chargesMetadataLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)chargesGrid).BeginInit();
        chargesFooterLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)errors).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Color.FromArgb(244, 247, 250);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(managementTabs, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(26, 18, 26, 14);
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1380, 850);
        rootLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.BackColor = Color.FromArgb(244, 247, 250);
        headerLayout.ColumnCount = 3;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        headerLayout.Controls.Add(headerTitlePanel, 0, 0);
        headerLayout.Controls.Add(refreshButton, 1, 0);
        headerLayout.Controls.Add(closeButton, 2, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(26, 18);
        headerLayout.Margin = new Padding(0, 0, 0, 6);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Size = new Size(1328, 56);
        headerLayout.TabIndex = 1;
        // 
        // headerTitlePanel
        // 
        headerTitlePanel.BackColor = Color.Transparent;
        headerTitlePanel.Controls.Add(headerAccentBar);
        headerTitlePanel.Controls.Add(headingLabel);
        headerTitlePanel.Controls.Add(brandLabel);
        headerTitlePanel.Dock = DockStyle.Fill;
        headerTitlePanel.Location = new Point(3, 3);
        headerTitlePanel.Name = "headerTitlePanel";
        headerTitlePanel.Size = new Size(1104, 50);
        headerTitlePanel.TabIndex = 0;
        // 
        // headerAccentBar
        // 
        headerAccentBar.BackColor = Color.FromArgb(15, 39, 68);
        headerAccentBar.Location = new Point(0, 5);
        headerAccentBar.Name = "headerAccentBar";
        headerAccentBar.Size = new Size(4, 38);
        headerAccentBar.TabIndex = 0;
        // 
        // headingLabel
        // 
        headingLabel.AutoSize = true;
        headingLabel.Font = new Font("Segoe UI", 18.5F, FontStyle.Bold);
        headingLabel.ForeColor = Color.FromArgb(15, 39, 68);
        headingLabel.Location = new Point(14, 1);
        headingLabel.Name = "headingLabel";
        headingLabel.Size = new Size(182, 35);
        headingLabel.TabIndex = 3;
        headingLabel.Text = "Report Center";
        // 
        // brandLabel
        // 
        brandLabel.AutoEllipsis = true;
        brandLabel.Font = new Font("Segoe UI", 9F);
        brandLabel.ForeColor = Color.FromArgb(82, 102, 122);
        brandLabel.Location = new Point(15, 33);
        brandLabel.Name = "brandLabel";
        brandLabel.Size = new Size(880, 18);
        brandLabel.TabIndex = 2;
        brandLabel.Text = "MANILA-TMO  •  Analytics, Operational Summaries && Exportable Reports";
        brandLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // refreshButton
        // 
        refreshButton.Anchor = AnchorStyles.Right;
        refreshButton.BackColor = Color.White;
        refreshButton.Cursor = Cursors.Hand;
        refreshButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        refreshButton.FlatStyle = FlatStyle.Flat;
        refreshButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        refreshButton.ForeColor = Color.FromArgb(15, 39, 68);
        refreshButton.Location = new Point(1112, 11);
        refreshButton.Margin = new Padding(0, 0, 8, 0);
        refreshButton.Name = "refreshButton";
        refreshButton.Size = new Size(104, 34);
        refreshButton.TabIndex = 4;
        refreshButton.Text = "Refresh";
        refreshButton.UseVisualStyleBackColor = false;
        refreshButton.Click += refreshButton_Click;
        // 
        // closeButton
        // 
        closeButton.Anchor = AnchorStyles.Right;
        closeButton.BackColor = Color.White;
        closeButton.Cursor = Cursors.Hand;
        closeButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        closeButton.FlatStyle = FlatStyle.Flat;
        closeButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        closeButton.ForeColor = Color.FromArgb(51, 65, 85);
        closeButton.Location = new Point(1232, 11);
        closeButton.Margin = new Padding(0);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(96, 34);
        closeButton.TabIndex = 5;
        closeButton.Text = "Close";
        closeButton.UseVisualStyleBackColor = false;
        closeButton.Click += closeButton_Click;
        // 
        // managementTabs
        // 
        managementTabs.Controls.Add(driversTab);
        managementTabs.Controls.Add(vehiclesTab);
        managementTabs.Controls.Add(personnelTab);
        managementTabs.Controls.Add(catalogTab);
        managementTabs.Controls.Add(chargesTab);
        managementTabs.Dock = DockStyle.Fill;
        managementTabs.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        managementTabs.ItemSize = new Size(180, 38);
        managementTabs.Location = new Point(29, 83);
        managementTabs.Name = "managementTabs";
        managementTabs.SelectedIndex = 0;
        managementTabs.Size = new Size(1322, 750);
        managementTabs.SizeMode = TabSizeMode.Fixed;
        managementTabs.TabIndex = 6;
        managementTabs.DrawItem += managementTabs_DrawItem;
        managementTabs.SelectedIndexChanged += managementTabs_SelectedIndexChanged;
        // 
        // driversTab
        // 
        driversTab.BackColor = Color.FromArgb(244, 247, 250);
        driversTab.Controls.Add(driversLayout);
        driversTab.Location = new Point(4, 42);
        driversTab.Name = "driversTab";
        driversTab.Padding = new Padding(14, 12, 14, 10);
        driversTab.Size = new Size(1314, 704);
        driversTab.TabIndex = 7;
        driversTab.Text = "Drivers";
        // 
        // driversLayout
        // 
        driversLayout.BackColor = Color.FromArgb(244, 247, 250);
        driversLayout.ColumnCount = 1;
        driversLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        driversLayout.Controls.Add(driversFiltersLayout, 0, 0);
        driversLayout.Controls.Add(driversActionsLayout, 0, 1);
        driversLayout.Controls.Add(driversMetadataLayout, 0, 2);
        driversLayout.Controls.Add(driversGrid, 0, 3);
        driversLayout.Controls.Add(driversDetailsTextBox, 0, 4);
        driversLayout.Controls.Add(driversFooterLayout, 0, 5);
        driversLayout.Controls.Add(driversStatusLabel, 0, 6);
        driversLayout.Dock = DockStyle.Fill;
        driversLayout.Location = new Point(14, 12);
        driversLayout.Name = "driversLayout";
        driversLayout.RowCount = 7;
        driversLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        driversLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        driversLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        driversLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        driversLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
        driversLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        driversLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        driversLayout.Size = new Size(1286, 682);
        driversLayout.TabIndex = 8;
        // 
        // driversFiltersLayout
        // 
        driversFiltersLayout.AutoScroll = true;
        driversFiltersLayout.BackColor = Color.White;
        driversFiltersLayout.Controls.Add(driversReportPanel);
        driversFiltersLayout.Controls.Add(driversSearchPanel);
        driversFiltersLayout.Controls.Add(driversStatusPanel);
        driversFiltersLayout.Controls.Add(driversAgePanel);
        driversFiltersLayout.Controls.Add(driversGenderPanel);
        driversFiltersLayout.Dock = DockStyle.Fill;
        driversFiltersLayout.Location = new Point(0, 0);
        driversFiltersLayout.Margin = new Padding(0);
        driversFiltersLayout.Name = "driversFiltersLayout";
        driversFiltersLayout.Padding = new Padding(12, 8, 12, 2);
        driversFiltersLayout.Size = new Size(1286, 72);
        driversFiltersLayout.TabIndex = 9;
        // 
        // driversReportPanel
        // 
        driversReportPanel.BackColor = Color.White;
        driversReportPanel.Controls.Add(driversReportLabel);
        driversReportPanel.Controls.Add(driversReportComboBox);
        driversReportPanel.Location = new Point(12, 8);
        driversReportPanel.Margin = new Padding(0, 0, 12, 2);
        driversReportPanel.Name = "driversReportPanel";
        driversReportPanel.Size = new Size(260, 56);
        driversReportPanel.TabIndex = 29;
        // 
        // driversReportLabel
        // 
        driversReportLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        driversReportLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversReportLabel.Location = new Point(0, 0);
        driversReportLabel.Name = "driversReportLabel";
        driversReportLabel.Size = new Size(260, 20);
        driversReportLabel.TabIndex = 30;
        driversReportLabel.Text = "REPORT";
        // 
        // driversReportComboBox
        // 
        driversReportComboBox.AccessibleName = "Report";
        driversReportComboBox.BackColor = Color.FromArgb(248, 250, 252);
        driversReportComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        driversReportComboBox.DropDownWidth = 400;
        driversReportComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        driversReportComboBox.Location = new Point(0, 22);
        driversReportComboBox.Name = "driversReportComboBox";
        driversReportComboBox.Size = new Size(255, 25);
        driversReportComboBox.TabIndex = 31;
        driversReportComboBox.SelectedIndexChanged += reportComboBox_SelectedIndexChanged;
        // 
        // driversSearchPanel
        // 
        driversSearchPanel.BackColor = Color.White;
        driversSearchPanel.Controls.Add(driversSearchLabel);
        driversSearchPanel.Controls.Add(driversSearchTextBox);
        driversSearchPanel.Location = new Point(284, 8);
        driversSearchPanel.Margin = new Padding(0, 0, 12, 2);
        driversSearchPanel.Name = "driversSearchPanel";
        driversSearchPanel.Size = new Size(250, 56);
        driversSearchPanel.TabIndex = 32;
        // 
        // driversSearchLabel
        // 
        driversSearchLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        driversSearchLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversSearchLabel.Location = new Point(0, 0);
        driversSearchLabel.Name = "driversSearchLabel";
        driversSearchLabel.Size = new Size(250, 20);
        driversSearchLabel.TabIndex = 33;
        driversSearchLabel.Text = "SEARCH";
        // 
        // driversSearchTextBox
        // 
        driversSearchTextBox.AccessibleName = "Search";
        driversSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        driversSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        driversSearchTextBox.Location = new Point(0, 22);
        driversSearchTextBox.MaxLength = 150;
        driversSearchTextBox.Name = "driversSearchTextBox";
        driversSearchTextBox.Size = new Size(245, 24);
        driversSearchTextBox.TabIndex = 34;
        driversSearchTextBox.TextChanged += inputs_Changed;
        driversSearchTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // driversStatusPanel
        // 
        driversStatusPanel.BackColor = Color.White;
        driversStatusPanel.Controls.Add(driversStatusFilterLabel);
        driversStatusPanel.Controls.Add(driversStatusComboBox);
        driversStatusPanel.Location = new Point(546, 8);
        driversStatusPanel.Margin = new Padding(0, 0, 12, 2);
        driversStatusPanel.Name = "driversStatusPanel";
        driversStatusPanel.Size = new Size(135, 56);
        driversStatusPanel.TabIndex = 35;
        // 
        // driversStatusFilterLabel
        // 
        driversStatusFilterLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        driversStatusFilterLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversStatusFilterLabel.Location = new Point(0, 0);
        driversStatusFilterLabel.Name = "driversStatusFilterLabel";
        driversStatusFilterLabel.Size = new Size(135, 20);
        driversStatusFilterLabel.TabIndex = 0;
        driversStatusFilterLabel.Text = "STATUS";
        // 
        // driversStatusComboBox
        // 
        driversStatusComboBox.AccessibleName = "Status";
        driversStatusComboBox.BackColor = Color.FromArgb(248, 250, 252);
        driversStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        driversStatusComboBox.DropDownWidth = 400;
        driversStatusComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        driversStatusComboBox.Location = new Point(0, 22);
        driversStatusComboBox.Name = "driversStatusComboBox";
        driversStatusComboBox.Size = new Size(130, 25);
        driversStatusComboBox.TabIndex = 36;
        driversStatusComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // driversAgePanel
        // 
        driversAgePanel.BackColor = Color.White;
        driversAgePanel.Controls.Add(driversAgeCheckBox);
        driversAgePanel.Controls.Add(driversAgeNumeric);
        driversAgePanel.Location = new Point(693, 8);
        driversAgePanel.Margin = new Padding(0, 0, 12, 2);
        driversAgePanel.Name = "driversAgePanel";
        driversAgePanel.Size = new Size(130, 56);
        driversAgePanel.TabIndex = 37;
        // 
        // driversAgeCheckBox
        // 
        driversAgeCheckBox.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        driversAgeCheckBox.ForeColor = Color.FromArgb(82, 102, 122);
        driversAgeCheckBox.Location = new Point(0, 0);
        driversAgeCheckBox.Name = "driversAgeCheckBox";
        driversAgeCheckBox.Size = new Size(130, 20);
        driversAgeCheckBox.TabIndex = 38;
        driversAgeCheckBox.Text = "EXACT AGE";
        driversAgeCheckBox.CheckedChanged += inputs_Changed;
        // 
        // driversAgeNumeric
        // 
        driversAgeNumeric.AccessibleName = "Exact age";
        driversAgeNumeric.BackColor = Color.FromArgb(248, 250, 252);
        driversAgeNumeric.ForeColor = Color.FromArgb(15, 39, 68);
        driversAgeNumeric.Location = new Point(0, 22);
        driversAgeNumeric.Maximum = new decimal(new int[] { 9998, 0, 0, 0 });
        driversAgeNumeric.Name = "driversAgeNumeric";
        driversAgeNumeric.Size = new Size(124, 24);
        driversAgeNumeric.TabIndex = 39;
        driversAgeNumeric.ThousandsSeparator = true;
        driversAgeNumeric.ValueChanged += inputs_Changed;
        // 
        // driversGenderPanel
        // 
        driversGenderPanel.BackColor = Color.White;
        driversGenderPanel.Controls.Add(driversGenderLabel);
        driversGenderPanel.Controls.Add(driversGenderComboBox);
        driversGenderPanel.Location = new Point(835, 8);
        driversGenderPanel.Margin = new Padding(0, 0, 12, 2);
        driversGenderPanel.Name = "driversGenderPanel";
        driversGenderPanel.Size = new Size(175, 56);
        driversGenderPanel.TabIndex = 40;
        // 
        // driversGenderLabel
        // 
        driversGenderLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        driversGenderLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversGenderLabel.Location = new Point(0, 0);
        driversGenderLabel.Name = "driversGenderLabel";
        driversGenderLabel.Size = new Size(175, 20);
        driversGenderLabel.TabIndex = 41;
        driversGenderLabel.Text = "RECORDED GENDER";
        // 
        // driversGenderComboBox
        // 
        driversGenderComboBox.AccessibleName = "Recorded gender";
        driversGenderComboBox.BackColor = Color.FromArgb(248, 250, 252);
        driversGenderComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        driversGenderComboBox.DropDownWidth = 400;
        driversGenderComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        driversGenderComboBox.Location = new Point(0, 22);
        driversGenderComboBox.Name = "driversGenderComboBox";
        driversGenderComboBox.Size = new Size(170, 25);
        driversGenderComboBox.TabIndex = 42;
        driversGenderComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // driversActionsLayout
        // 
        driversActionsLayout.BackColor = Color.White;
        driversActionsLayout.ColumnCount = 2;
        driversActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        driversActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        driversActionsLayout.Controls.Add(driversActionButtons, 0, 0);
        driversActionsLayout.Controls.Add(driversExportButton, 1, 0);
        driversActionsLayout.Dock = DockStyle.Fill;
        driversActionsLayout.Location = new Point(0, 72);
        driversActionsLayout.Margin = new Padding(0, 0, 0, 8);
        driversActionsLayout.Name = "driversActionsLayout";
        driversActionsLayout.Padding = new Padding(12, 6, 12, 6);
        driversActionsLayout.RowCount = 1;
        driversActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        driversActionsLayout.Size = new Size(1286, 50);
        driversActionsLayout.TabIndex = 10;
        // 
        // driversActionButtons
        // 
        driversActionButtons.Anchor = AnchorStyles.Left;
        driversActionButtons.AutoSize = true;
        driversActionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        driversActionButtons.BackColor = Color.White;
        driversActionButtons.Controls.Add(driversApplyButton);
        driversActionButtons.Controls.Add(driversResetButton);
        driversActionButtons.Controls.Add(driversCancelButton);
        driversActionButtons.Location = new Point(12, 8);
        driversActionButtons.Margin = new Padding(0);
        driversActionButtons.Name = "driversActionButtons";
        driversActionButtons.Size = new Size(378, 34);
        driversActionButtons.TabIndex = 11;
        driversActionButtons.WrapContents = false;
        // 
        // driversApplyButton
        // 
        driversApplyButton.BackColor = Color.FromArgb(15, 39, 68);
        driversApplyButton.Cursor = Cursors.Hand;
        driversApplyButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        driversApplyButton.FlatStyle = FlatStyle.Flat;
        driversApplyButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        driversApplyButton.ForeColor = Color.White;
        driversApplyButton.Location = new Point(0, 0);
        driversApplyButton.Margin = new Padding(0, 0, 8, 0);
        driversApplyButton.Name = "driversApplyButton";
        driversApplyButton.Size = new Size(128, 34);
        driversApplyButton.TabIndex = 12;
        driversApplyButton.Text = "Apply Filters";
        driversApplyButton.UseVisualStyleBackColor = false;
        driversApplyButton.Click += applyButton_Click;
        // 
        // driversResetButton
        // 
        driversResetButton.BackColor = Color.White;
        driversResetButton.Cursor = Cursors.Hand;
        driversResetButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        driversResetButton.FlatStyle = FlatStyle.Flat;
        driversResetButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        driversResetButton.ForeColor = Color.FromArgb(15, 39, 68);
        driversResetButton.Location = new Point(136, 0);
        driversResetButton.Margin = new Padding(0, 0, 8, 0);
        driversResetButton.Name = "driversResetButton";
        driversResetButton.Size = new Size(100, 34);
        driversResetButton.TabIndex = 13;
        driversResetButton.Text = "Reset";
        driversResetButton.UseVisualStyleBackColor = false;
        driversResetButton.Click += resetButton_Click;
        // 
        // driversCancelButton
        // 
        driversCancelButton.BackColor = Color.FromArgb(185, 28, 28);
        driversCancelButton.Cursor = Cursors.Hand;
        driversCancelButton.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
        driversCancelButton.FlatStyle = FlatStyle.Flat;
        driversCancelButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        driversCancelButton.ForeColor = Color.White;
        driversCancelButton.Location = new Point(244, 0);
        driversCancelButton.Margin = new Padding(0);
        driversCancelButton.Name = "driversCancelButton";
        driversCancelButton.Size = new Size(134, 34);
        driversCancelButton.TabIndex = 14;
        driversCancelButton.Text = "Cancel Loading";
        driversCancelButton.UseVisualStyleBackColor = false;
        driversCancelButton.Visible = false;
        driversCancelButton.Click += cancelButton_Click;
        // 
        // driversExportButton
        // 
        driversExportButton.Anchor = AnchorStyles.Right;
        driversExportButton.BackColor = Color.White;
        driversExportButton.Enabled = false;
        driversExportButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        driversExportButton.FlatStyle = FlatStyle.Flat;
        driversExportButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        driversExportButton.ForeColor = Color.FromArgb(15, 39, 68);
        driversExportButton.Location = new Point(1138, 8);
        driversExportButton.Margin = new Padding(0);
        driversExportButton.Name = "driversExportButton";
        driversExportButton.Size = new Size(136, 34);
        driversExportButton.TabIndex = 15;
        driversExportButton.Text = "Export PDF";
        driversExportButton.UseVisualStyleBackColor = false;
        // 
        // driversMetadataLayout
        // 
        driversMetadataLayout.BackColor = Color.White;
        driversMetadataLayout.ColumnCount = 2;
        driversMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        driversMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
        driversMetadataLayout.Controls.Add(driversTitleLabel, 0, 0);
        driversMetadataLayout.Controls.Add(driversUpdatedLabel, 1, 0);
        driversMetadataLayout.Controls.Add(driversAppliedLabel, 0, 1);
        driversMetadataLayout.Dock = DockStyle.Fill;
        driversMetadataLayout.Location = new Point(0, 130);
        driversMetadataLayout.Margin = new Padding(0);
        driversMetadataLayout.Name = "driversMetadataLayout";
        driversMetadataLayout.Padding = new Padding(14, 6, 14, 4);
        driversMetadataLayout.RowCount = 2;
        driversMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        driversMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        driversMetadataLayout.Size = new Size(1286, 66);
        driversMetadataLayout.TabIndex = 16;
        // 
        // driversTitleLabel
        // 
        driversTitleLabel.AutoEllipsis = true;
        driversTitleLabel.Dock = DockStyle.Fill;
        driversTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        driversTitleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        driversTitleLabel.Location = new Point(17, 6);
        driversTitleLabel.Name = "driversTitleLabel";
        driversTitleLabel.Size = new Size(942, 28);
        driversTitleLabel.TabIndex = 17;
        driversTitleLabel.Text = "Choose a report";
        driversTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // driversUpdatedLabel
        // 
        driversUpdatedLabel.AutoEllipsis = true;
        driversUpdatedLabel.Dock = DockStyle.Fill;
        driversUpdatedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversUpdatedLabel.Location = new Point(965, 6);
        driversUpdatedLabel.Name = "driversUpdatedLabel";
        driversUpdatedLabel.Size = new Size(304, 28);
        driversUpdatedLabel.TabIndex = 19;
        driversUpdatedLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // driversAppliedLabel
        // 
        driversAppliedLabel.AutoEllipsis = true;
        driversMetadataLayout.SetColumnSpan(driversAppliedLabel, 2);
        driversAppliedLabel.Dock = DockStyle.Fill;
        driversAppliedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversAppliedLabel.Location = new Point(17, 34);
        driversAppliedLabel.Name = "driversAppliedLabel";
        driversAppliedLabel.Size = new Size(1252, 28);
        driversAppliedLabel.TabIndex = 18;
        driversAppliedLabel.Text = "No applied report";
        driversAppliedLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // driversGrid
        // 
        driversGrid.AllowUserToAddRows = false;
        driversGrid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle1.BackColor = Color.FromArgb(251, 253, 255);
        driversGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
        driversGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        driversGrid.BackgroundColor = Color.White;
        driversGrid.BorderStyle = BorderStyle.None;
        driversGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        driversGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle2.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle2.Padding = new Padding(12, 9, 12, 9);
        dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
        driversGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
        driversGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = SystemColors.Window;
        dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle3.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle3.Padding = new Padding(12, 7, 12, 7);
        dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
        driversGrid.DefaultCellStyle = dataGridViewCellStyle3;
        driversGrid.Dock = DockStyle.Fill;
        driversGrid.EnableHeadersVisualStyles = false;
        driversGrid.GridColor = Color.FromArgb(237, 242, 247);
        driversGrid.Location = new Point(3, 199);
        driversGrid.MultiSelect = false;
        driversGrid.Name = "driversGrid";
        driversGrid.ReadOnly = true;
        driversGrid.RowHeadersVisible = false;
        driversGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        driversGrid.Size = new Size(1280, 410);
        driversGrid.TabIndex = 20;
        driversGrid.VirtualMode = true;
        driversGrid.CellFormatting += grid_CellFormatting;
        driversGrid.CellValueNeeded += grid_CellValueNeeded;
        driversGrid.CurrentCellChanged += grid_CurrentCellChanged;
        // 
        // driversDetailsTextBox
        // 
        driversDetailsTextBox.AccessibleName = "Selected cell full value";
        driversDetailsTextBox.BackColor = Color.White;
        driversDetailsTextBox.Dock = DockStyle.Fill;
        driversDetailsTextBox.Location = new Point(3, 615);
        driversDetailsTextBox.Multiline = true;
        driversDetailsTextBox.Name = "driversDetailsTextBox";
        driversDetailsTextBox.ReadOnly = true;
        driversDetailsTextBox.ScrollBars = ScrollBars.Vertical;
        driversDetailsTextBox.Size = new Size(1280, 1);
        driversDetailsTextBox.TabIndex = 21;
        driversDetailsTextBox.Visible = false;
        // 
        // driversFooterLayout
        // 
        driversFooterLayout.ColumnCount = 5;
        driversFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        driversFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        driversFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        driversFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        driversFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        driversFooterLayout.Controls.Add(driversCountLabel, 0, 0);
        driversFooterLayout.Controls.Add(driversDetailsButton, 1, 0);
        driversFooterLayout.Controls.Add(driversPreviousButton, 2, 0);
        driversFooterLayout.Controls.Add(driversPageLabel, 3, 0);
        driversFooterLayout.Controls.Add(driversNextButton, 4, 0);
        driversFooterLayout.Dock = DockStyle.Fill;
        driversFooterLayout.Location = new Point(3, 615);
        driversFooterLayout.Name = "driversFooterLayout";
        driversFooterLayout.RowCount = 1;
        driversFooterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        driversFooterLayout.Size = new Size(1280, 38);
        driversFooterLayout.TabIndex = 22;
        // 
        // driversCountLabel
        // 
        driversCountLabel.Dock = DockStyle.Fill;
        driversCountLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        driversCountLabel.ForeColor = Color.FromArgb(15, 39, 68);
        driversCountLabel.Location = new Point(3, 0);
        driversCountLabel.Name = "driversCountLabel";
        driversCountLabel.Size = new Size(819, 38);
        driversCountLabel.TabIndex = 23;
        driversCountLabel.Text = "No report loaded";
        driversCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // driversDetailsButton
        // 
        driversDetailsButton.BackColor = Color.White;
        driversDetailsButton.Dock = DockStyle.Fill;
        driversDetailsButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        driversDetailsButton.FlatStyle = FlatStyle.Flat;
        driversDetailsButton.ForeColor = Color.FromArgb(15, 39, 68);
        driversDetailsButton.Location = new Point(829, 5);
        driversDetailsButton.Margin = new Padding(4, 5, 4, 5);
        driversDetailsButton.Name = "driversDetailsButton";
        driversDetailsButton.Size = new Size(147, 28);
        driversDetailsButton.TabIndex = 24;
        driversDetailsButton.Text = "View full cell text";
        driversDetailsButton.UseVisualStyleBackColor = false;
        driversDetailsButton.Click += detailsButton_Click;
        // 
        // driversPreviousButton
        // 
        driversPreviousButton.BackColor = Color.White;
        driversPreviousButton.Dock = DockStyle.Fill;
        driversPreviousButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        driversPreviousButton.FlatStyle = FlatStyle.Flat;
        driversPreviousButton.ForeColor = Color.FromArgb(15, 39, 68);
        driversPreviousButton.Location = new Point(984, 5);
        driversPreviousButton.Margin = new Padding(4, 5, 4, 5);
        driversPreviousButton.Name = "driversPreviousButton";
        driversPreviousButton.Size = new Size(90, 28);
        driversPreviousButton.TabIndex = 25;
        driversPreviousButton.Text = "Previous";
        driversPreviousButton.UseVisualStyleBackColor = false;
        driversPreviousButton.Click += previousButton_Click;
        // 
        // driversPageLabel
        // 
        driversPageLabel.Dock = DockStyle.Fill;
        driversPageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversPageLabel.Location = new Point(1081, 0);
        driversPageLabel.Name = "driversPageLabel";
        driversPageLabel.Size = new Size(108, 38);
        driversPageLabel.TabIndex = 27;
        driversPageLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // driversNextButton
        // 
        driversNextButton.BackColor = Color.White;
        driversNextButton.Dock = DockStyle.Fill;
        driversNextButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        driversNextButton.FlatStyle = FlatStyle.Flat;
        driversNextButton.ForeColor = Color.FromArgb(15, 39, 68);
        driversNextButton.Location = new Point(1196, 5);
        driversNextButton.Margin = new Padding(4, 5, 4, 5);
        driversNextButton.Name = "driversNextButton";
        driversNextButton.Size = new Size(80, 28);
        driversNextButton.TabIndex = 26;
        driversNextButton.Text = "Next";
        driversNextButton.UseVisualStyleBackColor = false;
        driversNextButton.Click += nextButton_Click;
        // 
        // driversStatusLabel
        // 
        driversStatusLabel.AutoEllipsis = true;
        driversStatusLabel.Dock = DockStyle.Fill;
        driversStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        driversStatusLabel.Location = new Point(3, 656);
        driversStatusLabel.Name = "driversStatusLabel";
        driversStatusLabel.Size = new Size(1280, 26);
        driversStatusLabel.TabIndex = 28;
        driversStatusLabel.Text = "Reports are read-only · Export includes all applied matching rows.";
        driversStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // vehiclesTab
        // 
        vehiclesTab.BackColor = Color.FromArgb(244, 247, 250);
        vehiclesTab.Controls.Add(vehiclesLayout);
        vehiclesTab.Location = new Point(4, 42);
        vehiclesTab.Name = "vehiclesTab";
        vehiclesTab.Padding = new Padding(14, 12, 14, 10);
        vehiclesTab.Size = new Size(134, 0);
        vehiclesTab.TabIndex = 43;
        vehiclesTab.Text = "Vehicles";
        // 
        // vehiclesLayout
        // 
        vehiclesLayout.BackColor = Color.FromArgb(244, 247, 250);
        vehiclesLayout.ColumnCount = 1;
        vehiclesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        vehiclesLayout.Controls.Add(vehiclesFiltersLayout, 0, 0);
        vehiclesLayout.Controls.Add(vehiclesActionsLayout, 0, 1);
        vehiclesLayout.Controls.Add(vehiclesMetadataLayout, 0, 2);
        vehiclesLayout.Controls.Add(vehiclesGrid, 0, 3);
        vehiclesLayout.Controls.Add(vehiclesDetailsTextBox, 0, 4);
        vehiclesLayout.Controls.Add(vehiclesFooterLayout, 0, 5);
        vehiclesLayout.Controls.Add(vehiclesStatusLabel, 0, 6);
        vehiclesLayout.Dock = DockStyle.Fill;
        vehiclesLayout.Location = new Point(14, 12);
        vehiclesLayout.Name = "vehiclesLayout";
        vehiclesLayout.RowCount = 7;
        vehiclesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        vehiclesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        vehiclesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        vehiclesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        vehiclesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
        vehiclesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        vehiclesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        vehiclesLayout.Size = new Size(106, 0);
        vehiclesLayout.TabIndex = 44;
        // 
        // vehiclesFiltersLayout
        // 
        vehiclesFiltersLayout.AutoScroll = true;
        vehiclesFiltersLayout.BackColor = Color.White;
        vehiclesFiltersLayout.Controls.Add(vehiclesReportPanel);
        vehiclesFiltersLayout.Controls.Add(vehiclesSearchPanel);
        vehiclesFiltersLayout.Controls.Add(vehiclesStatusPanel);
        vehiclesFiltersLayout.Controls.Add(vehiclesColorPanel);
        vehiclesFiltersLayout.Controls.Add(vehiclesMakePanel);
        vehiclesFiltersLayout.Dock = DockStyle.Fill;
        vehiclesFiltersLayout.Location = new Point(0, 0);
        vehiclesFiltersLayout.Margin = new Padding(0);
        vehiclesFiltersLayout.Name = "vehiclesFiltersLayout";
        vehiclesFiltersLayout.Padding = new Padding(12, 8, 12, 2);
        vehiclesFiltersLayout.Size = new Size(106, 72);
        vehiclesFiltersLayout.TabIndex = 45;
        // 
        // vehiclesReportPanel
        // 
        vehiclesReportPanel.BackColor = Color.White;
        vehiclesReportPanel.Controls.Add(vehiclesReportLabel);
        vehiclesReportPanel.Controls.Add(vehiclesReportComboBox);
        vehiclesReportPanel.Location = new Point(12, 8);
        vehiclesReportPanel.Margin = new Padding(0, 0, 12, 2);
        vehiclesReportPanel.Name = "vehiclesReportPanel";
        vehiclesReportPanel.Size = new Size(260, 56);
        vehiclesReportPanel.TabIndex = 65;
        // 
        // vehiclesReportLabel
        // 
        vehiclesReportLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        vehiclesReportLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesReportLabel.Location = new Point(0, 0);
        vehiclesReportLabel.Name = "vehiclesReportLabel";
        vehiclesReportLabel.Size = new Size(260, 20);
        vehiclesReportLabel.TabIndex = 66;
        vehiclesReportLabel.Text = "REPORT";
        // 
        // vehiclesReportComboBox
        // 
        vehiclesReportComboBox.AccessibleName = "Report";
        vehiclesReportComboBox.BackColor = Color.FromArgb(248, 250, 252);
        vehiclesReportComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        vehiclesReportComboBox.DropDownWidth = 400;
        vehiclesReportComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesReportComboBox.Location = new Point(0, 22);
        vehiclesReportComboBox.Name = "vehiclesReportComboBox";
        vehiclesReportComboBox.Size = new Size(255, 25);
        vehiclesReportComboBox.TabIndex = 67;
        vehiclesReportComboBox.SelectedIndexChanged += reportComboBox_SelectedIndexChanged;
        // 
        // vehiclesSearchPanel
        // 
        vehiclesSearchPanel.BackColor = Color.White;
        vehiclesSearchPanel.Controls.Add(vehiclesSearchLabel);
        vehiclesSearchPanel.Controls.Add(vehiclesSearchTextBox);
        vehiclesSearchPanel.Location = new Point(12, 66);
        vehiclesSearchPanel.Margin = new Padding(0, 0, 12, 2);
        vehiclesSearchPanel.Name = "vehiclesSearchPanel";
        vehiclesSearchPanel.Size = new Size(250, 56);
        vehiclesSearchPanel.TabIndex = 68;
        // 
        // vehiclesSearchLabel
        // 
        vehiclesSearchLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        vehiclesSearchLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesSearchLabel.Location = new Point(0, 0);
        vehiclesSearchLabel.Name = "vehiclesSearchLabel";
        vehiclesSearchLabel.Size = new Size(250, 20);
        vehiclesSearchLabel.TabIndex = 69;
        vehiclesSearchLabel.Text = "SEARCH";
        // 
        // vehiclesSearchTextBox
        // 
        vehiclesSearchTextBox.AccessibleName = "Search";
        vehiclesSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        vehiclesSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesSearchTextBox.Location = new Point(0, 22);
        vehiclesSearchTextBox.MaxLength = 150;
        vehiclesSearchTextBox.Name = "vehiclesSearchTextBox";
        vehiclesSearchTextBox.Size = new Size(245, 24);
        vehiclesSearchTextBox.TabIndex = 70;
        vehiclesSearchTextBox.TextChanged += inputs_Changed;
        vehiclesSearchTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // vehiclesStatusPanel
        // 
        vehiclesStatusPanel.BackColor = Color.White;
        vehiclesStatusPanel.Controls.Add(vehiclesStatusFilterLabel);
        vehiclesStatusPanel.Controls.Add(vehiclesStatusComboBox);
        vehiclesStatusPanel.Location = new Point(12, 124);
        vehiclesStatusPanel.Margin = new Padding(0, 0, 12, 2);
        vehiclesStatusPanel.Name = "vehiclesStatusPanel";
        vehiclesStatusPanel.Size = new Size(135, 56);
        vehiclesStatusPanel.TabIndex = 71;
        // 
        // vehiclesStatusFilterLabel
        // 
        vehiclesStatusFilterLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        vehiclesStatusFilterLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesStatusFilterLabel.Location = new Point(0, 0);
        vehiclesStatusFilterLabel.Name = "vehiclesStatusFilterLabel";
        vehiclesStatusFilterLabel.Size = new Size(135, 20);
        vehiclesStatusFilterLabel.TabIndex = 0;
        vehiclesStatusFilterLabel.Text = "STATUS";
        // 
        // vehiclesStatusComboBox
        // 
        vehiclesStatusComboBox.AccessibleName = "Status";
        vehiclesStatusComboBox.BackColor = Color.FromArgb(248, 250, 252);
        vehiclesStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        vehiclesStatusComboBox.DropDownWidth = 400;
        vehiclesStatusComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesStatusComboBox.Location = new Point(0, 22);
        vehiclesStatusComboBox.Name = "vehiclesStatusComboBox";
        vehiclesStatusComboBox.Size = new Size(130, 25);
        vehiclesStatusComboBox.TabIndex = 72;
        vehiclesStatusComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // vehiclesColorPanel
        // 
        vehiclesColorPanel.BackColor = Color.White;
        vehiclesColorPanel.Controls.Add(vehiclesColorLabel);
        vehiclesColorPanel.Controls.Add(vehiclesColorComboBox);
        vehiclesColorPanel.Location = new Point(12, 182);
        vehiclesColorPanel.Margin = new Padding(0, 0, 12, 2);
        vehiclesColorPanel.Name = "vehiclesColorPanel";
        vehiclesColorPanel.Size = new Size(175, 56);
        vehiclesColorPanel.TabIndex = 73;
        // 
        // vehiclesColorLabel
        // 
        vehiclesColorLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        vehiclesColorLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesColorLabel.Location = new Point(0, 0);
        vehiclesColorLabel.Name = "vehiclesColorLabel";
        vehiclesColorLabel.Size = new Size(175, 20);
        vehiclesColorLabel.TabIndex = 74;
        vehiclesColorLabel.Text = "COLOR";
        // 
        // vehiclesColorComboBox
        // 
        vehiclesColorComboBox.AccessibleName = "Color";
        vehiclesColorComboBox.BackColor = Color.FromArgb(248, 250, 252);
        vehiclesColorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        vehiclesColorComboBox.DropDownWidth = 400;
        vehiclesColorComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesColorComboBox.Location = new Point(0, 22);
        vehiclesColorComboBox.Name = "vehiclesColorComboBox";
        vehiclesColorComboBox.Size = new Size(170, 25);
        vehiclesColorComboBox.TabIndex = 75;
        vehiclesColorComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // vehiclesMakePanel
        // 
        vehiclesMakePanel.BackColor = Color.White;
        vehiclesMakePanel.Controls.Add(vehiclesMakeLabel);
        vehiclesMakePanel.Controls.Add(vehiclesMakeComboBox);
        vehiclesMakePanel.Location = new Point(12, 240);
        vehiclesMakePanel.Margin = new Padding(0, 0, 12, 2);
        vehiclesMakePanel.Name = "vehiclesMakePanel";
        vehiclesMakePanel.Size = new Size(175, 56);
        vehiclesMakePanel.TabIndex = 76;
        // 
        // vehiclesMakeLabel
        // 
        vehiclesMakeLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        vehiclesMakeLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesMakeLabel.Location = new Point(0, 0);
        vehiclesMakeLabel.Name = "vehiclesMakeLabel";
        vehiclesMakeLabel.Size = new Size(175, 20);
        vehiclesMakeLabel.TabIndex = 77;
        vehiclesMakeLabel.Text = "MAKE";
        // 
        // vehiclesMakeComboBox
        // 
        vehiclesMakeComboBox.AccessibleName = "Make";
        vehiclesMakeComboBox.BackColor = Color.FromArgb(248, 250, 252);
        vehiclesMakeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        vehiclesMakeComboBox.DropDownWidth = 400;
        vehiclesMakeComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesMakeComboBox.Location = new Point(0, 22);
        vehiclesMakeComboBox.Name = "vehiclesMakeComboBox";
        vehiclesMakeComboBox.Size = new Size(170, 25);
        vehiclesMakeComboBox.TabIndex = 78;
        vehiclesMakeComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // vehiclesActionsLayout
        // 
        vehiclesActionsLayout.BackColor = Color.White;
        vehiclesActionsLayout.ColumnCount = 2;
        vehiclesActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        vehiclesActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        vehiclesActionsLayout.Controls.Add(vehiclesActionButtons, 0, 0);
        vehiclesActionsLayout.Controls.Add(vehiclesExportButton, 1, 0);
        vehiclesActionsLayout.Dock = DockStyle.Fill;
        vehiclesActionsLayout.Location = new Point(0, 72);
        vehiclesActionsLayout.Margin = new Padding(0, 0, 0, 8);
        vehiclesActionsLayout.Name = "vehiclesActionsLayout";
        vehiclesActionsLayout.Padding = new Padding(12, 6, 12, 6);
        vehiclesActionsLayout.RowCount = 1;
        vehiclesActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        vehiclesActionsLayout.Size = new Size(106, 50);
        vehiclesActionsLayout.TabIndex = 46;
        // 
        // vehiclesActionButtons
        // 
        vehiclesActionButtons.Anchor = AnchorStyles.Left;
        vehiclesActionButtons.AutoSize = true;
        vehiclesActionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        vehiclesActionButtons.BackColor = Color.White;
        vehiclesActionButtons.Controls.Add(vehiclesApplyButton);
        vehiclesActionButtons.Controls.Add(vehiclesResetButton);
        vehiclesActionButtons.Controls.Add(vehiclesCancelButton);
        vehiclesActionButtons.Location = new Point(12, 8);
        vehiclesActionButtons.Margin = new Padding(0);
        vehiclesActionButtons.Name = "vehiclesActionButtons";
        vehiclesActionButtons.Size = new Size(1, 34);
        vehiclesActionButtons.TabIndex = 47;
        vehiclesActionButtons.WrapContents = false;
        // 
        // vehiclesApplyButton
        // 
        vehiclesApplyButton.BackColor = Color.FromArgb(15, 39, 68);
        vehiclesApplyButton.Cursor = Cursors.Hand;
        vehiclesApplyButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        vehiclesApplyButton.FlatStyle = FlatStyle.Flat;
        vehiclesApplyButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        vehiclesApplyButton.ForeColor = Color.White;
        vehiclesApplyButton.Location = new Point(0, 0);
        vehiclesApplyButton.Margin = new Padding(0, 0, 8, 0);
        vehiclesApplyButton.Name = "vehiclesApplyButton";
        vehiclesApplyButton.Size = new Size(128, 34);
        vehiclesApplyButton.TabIndex = 48;
        vehiclesApplyButton.Text = "Apply Filters";
        vehiclesApplyButton.UseVisualStyleBackColor = false;
        vehiclesApplyButton.Click += applyButton_Click;
        // 
        // vehiclesResetButton
        // 
        vehiclesResetButton.BackColor = Color.White;
        vehiclesResetButton.Cursor = Cursors.Hand;
        vehiclesResetButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        vehiclesResetButton.FlatStyle = FlatStyle.Flat;
        vehiclesResetButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        vehiclesResetButton.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesResetButton.Location = new Point(136, 0);
        vehiclesResetButton.Margin = new Padding(0, 0, 8, 0);
        vehiclesResetButton.Name = "vehiclesResetButton";
        vehiclesResetButton.Size = new Size(100, 34);
        vehiclesResetButton.TabIndex = 49;
        vehiclesResetButton.Text = "Reset";
        vehiclesResetButton.UseVisualStyleBackColor = false;
        vehiclesResetButton.Click += resetButton_Click;
        // 
        // vehiclesCancelButton
        // 
        vehiclesCancelButton.BackColor = Color.FromArgb(185, 28, 28);
        vehiclesCancelButton.Cursor = Cursors.Hand;
        vehiclesCancelButton.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
        vehiclesCancelButton.FlatStyle = FlatStyle.Flat;
        vehiclesCancelButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        vehiclesCancelButton.ForeColor = Color.White;
        vehiclesCancelButton.Location = new Point(244, 0);
        vehiclesCancelButton.Margin = new Padding(0);
        vehiclesCancelButton.Name = "vehiclesCancelButton";
        vehiclesCancelButton.Size = new Size(134, 34);
        vehiclesCancelButton.TabIndex = 50;
        vehiclesCancelButton.Text = "Cancel Loading";
        vehiclesCancelButton.UseVisualStyleBackColor = false;
        vehiclesCancelButton.Visible = false;
        vehiclesCancelButton.Click += cancelButton_Click;
        // 
        // vehiclesExportButton
        // 
        vehiclesExportButton.Anchor = AnchorStyles.Right;
        vehiclesExportButton.BackColor = Color.White;
        vehiclesExportButton.Enabled = false;
        vehiclesExportButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        vehiclesExportButton.FlatStyle = FlatStyle.Flat;
        vehiclesExportButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        vehiclesExportButton.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesExportButton.Location = new Point(-42, 8);
        vehiclesExportButton.Margin = new Padding(0);
        vehiclesExportButton.Name = "vehiclesExportButton";
        vehiclesExportButton.Size = new Size(136, 34);
        vehiclesExportButton.TabIndex = 51;
        vehiclesExportButton.Text = "Export PDF";
        vehiclesExportButton.UseVisualStyleBackColor = false;
        // 
        // vehiclesMetadataLayout
        // 
        vehiclesMetadataLayout.BackColor = Color.White;
        vehiclesMetadataLayout.ColumnCount = 2;
        vehiclesMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        vehiclesMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
        vehiclesMetadataLayout.Controls.Add(vehiclesTitleLabel, 0, 0);
        vehiclesMetadataLayout.Controls.Add(vehiclesUpdatedLabel, 1, 0);
        vehiclesMetadataLayout.Controls.Add(vehiclesAppliedLabel, 0, 1);
        vehiclesMetadataLayout.Dock = DockStyle.Fill;
        vehiclesMetadataLayout.Location = new Point(0, 130);
        vehiclesMetadataLayout.Margin = new Padding(0);
        vehiclesMetadataLayout.Name = "vehiclesMetadataLayout";
        vehiclesMetadataLayout.Padding = new Padding(14, 6, 14, 4);
        vehiclesMetadataLayout.RowCount = 2;
        vehiclesMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        vehiclesMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        vehiclesMetadataLayout.Size = new Size(106, 66);
        vehiclesMetadataLayout.TabIndex = 52;
        // 
        // vehiclesTitleLabel
        // 
        vehiclesTitleLabel.AutoEllipsis = true;
        vehiclesTitleLabel.Dock = DockStyle.Fill;
        vehiclesTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        vehiclesTitleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesTitleLabel.Location = new Point(17, 6);
        vehiclesTitleLabel.Name = "vehiclesTitleLabel";
        vehiclesTitleLabel.Size = new Size(1, 28);
        vehiclesTitleLabel.TabIndex = 53;
        vehiclesTitleLabel.Text = "Choose a report";
        vehiclesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // vehiclesUpdatedLabel
        // 
        vehiclesUpdatedLabel.AutoEllipsis = true;
        vehiclesUpdatedLabel.Dock = DockStyle.Fill;
        vehiclesUpdatedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesUpdatedLabel.Location = new Point(-215, 6);
        vehiclesUpdatedLabel.Name = "vehiclesUpdatedLabel";
        vehiclesUpdatedLabel.Size = new Size(304, 28);
        vehiclesUpdatedLabel.TabIndex = 55;
        vehiclesUpdatedLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // vehiclesAppliedLabel
        // 
        vehiclesAppliedLabel.AutoEllipsis = true;
        vehiclesMetadataLayout.SetColumnSpan(vehiclesAppliedLabel, 2);
        vehiclesAppliedLabel.Dock = DockStyle.Fill;
        vehiclesAppliedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesAppliedLabel.Location = new Point(17, 34);
        vehiclesAppliedLabel.Name = "vehiclesAppliedLabel";
        vehiclesAppliedLabel.Size = new Size(72, 28);
        vehiclesAppliedLabel.TabIndex = 54;
        vehiclesAppliedLabel.Text = "No applied report";
        vehiclesAppliedLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // vehiclesGrid
        // 
        vehiclesGrid.AllowUserToAddRows = false;
        vehiclesGrid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle4.BackColor = Color.FromArgb(251, 253, 255);
        vehiclesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
        vehiclesGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        vehiclesGrid.BackgroundColor = Color.White;
        vehiclesGrid.BorderStyle = BorderStyle.None;
        vehiclesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        vehiclesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle5.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle5.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle5.Padding = new Padding(12, 9, 12, 9);
        dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
        vehiclesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
        vehiclesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle6.BackColor = SystemColors.Window;
        dataGridViewCellStyle6.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle6.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle6.Padding = new Padding(12, 7, 12, 7);
        dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
        vehiclesGrid.DefaultCellStyle = dataGridViewCellStyle6;
        vehiclesGrid.Dock = DockStyle.Fill;
        vehiclesGrid.EnableHeadersVisualStyles = false;
        vehiclesGrid.GridColor = Color.FromArgb(237, 242, 247);
        vehiclesGrid.Location = new Point(3, 199);
        vehiclesGrid.MultiSelect = false;
        vehiclesGrid.Name = "vehiclesGrid";
        vehiclesGrid.ReadOnly = true;
        vehiclesGrid.RowHeadersVisible = false;
        vehiclesGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        vehiclesGrid.Size = new Size(100, 1);
        vehiclesGrid.TabIndex = 56;
        vehiclesGrid.VirtualMode = true;
        vehiclesGrid.CellFormatting += grid_CellFormatting;
        vehiclesGrid.CellValueNeeded += grid_CellValueNeeded;
        vehiclesGrid.CurrentCellChanged += grid_CurrentCellChanged;
        // 
        // vehiclesDetailsTextBox
        // 
        vehiclesDetailsTextBox.AccessibleName = "Selected cell full value";
        vehiclesDetailsTextBox.BackColor = Color.White;
        vehiclesDetailsTextBox.Dock = DockStyle.Fill;
        vehiclesDetailsTextBox.Location = new Point(3, -66);
        vehiclesDetailsTextBox.Multiline = true;
        vehiclesDetailsTextBox.Name = "vehiclesDetailsTextBox";
        vehiclesDetailsTextBox.ReadOnly = true;
        vehiclesDetailsTextBox.ScrollBars = ScrollBars.Vertical;
        vehiclesDetailsTextBox.Size = new Size(100, 1);
        vehiclesDetailsTextBox.TabIndex = 57;
        vehiclesDetailsTextBox.Visible = false;
        // 
        // vehiclesFooterLayout
        // 
        vehiclesFooterLayout.ColumnCount = 5;
        vehiclesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        vehiclesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        vehiclesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        vehiclesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        vehiclesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        vehiclesFooterLayout.Controls.Add(vehiclesCountLabel, 0, 0);
        vehiclesFooterLayout.Controls.Add(vehiclesDetailsButton, 1, 0);
        vehiclesFooterLayout.Controls.Add(vehiclesPreviousButton, 2, 0);
        vehiclesFooterLayout.Controls.Add(vehiclesPageLabel, 3, 0);
        vehiclesFooterLayout.Controls.Add(vehiclesNextButton, 4, 0);
        vehiclesFooterLayout.Dock = DockStyle.Fill;
        vehiclesFooterLayout.Location = new Point(3, -66);
        vehiclesFooterLayout.Name = "vehiclesFooterLayout";
        vehiclesFooterLayout.RowCount = 1;
        vehiclesFooterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        vehiclesFooterLayout.Size = new Size(100, 38);
        vehiclesFooterLayout.TabIndex = 58;
        // 
        // vehiclesCountLabel
        // 
        vehiclesCountLabel.Dock = DockStyle.Fill;
        vehiclesCountLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        vehiclesCountLabel.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesCountLabel.Location = new Point(3, 0);
        vehiclesCountLabel.Name = "vehiclesCountLabel";
        vehiclesCountLabel.Size = new Size(1, 38);
        vehiclesCountLabel.TabIndex = 59;
        vehiclesCountLabel.Text = "No report loaded";
        vehiclesCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // vehiclesDetailsButton
        // 
        vehiclesDetailsButton.BackColor = Color.White;
        vehiclesDetailsButton.Dock = DockStyle.Fill;
        vehiclesDetailsButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        vehiclesDetailsButton.FlatStyle = FlatStyle.Flat;
        vehiclesDetailsButton.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesDetailsButton.Location = new Point(-351, 5);
        vehiclesDetailsButton.Margin = new Padding(4, 5, 4, 5);
        vehiclesDetailsButton.Name = "vehiclesDetailsButton";
        vehiclesDetailsButton.Size = new Size(147, 28);
        vehiclesDetailsButton.TabIndex = 60;
        vehiclesDetailsButton.Text = "View full cell text";
        vehiclesDetailsButton.UseVisualStyleBackColor = false;
        vehiclesDetailsButton.Click += detailsButton_Click;
        // 
        // vehiclesPreviousButton
        // 
        vehiclesPreviousButton.BackColor = Color.White;
        vehiclesPreviousButton.Dock = DockStyle.Fill;
        vehiclesPreviousButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        vehiclesPreviousButton.FlatStyle = FlatStyle.Flat;
        vehiclesPreviousButton.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesPreviousButton.Location = new Point(-196, 5);
        vehiclesPreviousButton.Margin = new Padding(4, 5, 4, 5);
        vehiclesPreviousButton.Name = "vehiclesPreviousButton";
        vehiclesPreviousButton.Size = new Size(90, 28);
        vehiclesPreviousButton.TabIndex = 61;
        vehiclesPreviousButton.Text = "Previous";
        vehiclesPreviousButton.UseVisualStyleBackColor = false;
        vehiclesPreviousButton.Click += previousButton_Click;
        // 
        // vehiclesPageLabel
        // 
        vehiclesPageLabel.Dock = DockStyle.Fill;
        vehiclesPageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesPageLabel.Location = new Point(-99, 0);
        vehiclesPageLabel.Name = "vehiclesPageLabel";
        vehiclesPageLabel.Size = new Size(108, 38);
        vehiclesPageLabel.TabIndex = 63;
        vehiclesPageLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // vehiclesNextButton
        // 
        vehiclesNextButton.BackColor = Color.White;
        vehiclesNextButton.Dock = DockStyle.Fill;
        vehiclesNextButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        vehiclesNextButton.FlatStyle = FlatStyle.Flat;
        vehiclesNextButton.ForeColor = Color.FromArgb(15, 39, 68);
        vehiclesNextButton.Location = new Point(16, 5);
        vehiclesNextButton.Margin = new Padding(4, 5, 4, 5);
        vehiclesNextButton.Name = "vehiclesNextButton";
        vehiclesNextButton.Size = new Size(80, 28);
        vehiclesNextButton.TabIndex = 62;
        vehiclesNextButton.Text = "Next";
        vehiclesNextButton.UseVisualStyleBackColor = false;
        vehiclesNextButton.Click += nextButton_Click;
        // 
        // vehiclesStatusLabel
        // 
        vehiclesStatusLabel.AutoEllipsis = true;
        vehiclesStatusLabel.Dock = DockStyle.Fill;
        vehiclesStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        vehiclesStatusLabel.Location = new Point(3, -25);
        vehiclesStatusLabel.Name = "vehiclesStatusLabel";
        vehiclesStatusLabel.Size = new Size(100, 26);
        vehiclesStatusLabel.TabIndex = 64;
        vehiclesStatusLabel.Text = "Reports are read-only · Export includes all applied matching rows.";
        vehiclesStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // personnelTab
        // 
        personnelTab.BackColor = Color.FromArgb(244, 247, 250);
        personnelTab.Controls.Add(personnelLayout);
        personnelTab.Location = new Point(4, 42);
        personnelTab.Name = "personnelTab";
        personnelTab.Padding = new Padding(14, 12, 14, 10);
        personnelTab.Size = new Size(134, 0);
        personnelTab.TabIndex = 79;
        personnelTab.Text = "Agency Personnel";
        // 
        // personnelLayout
        // 
        personnelLayout.BackColor = Color.FromArgb(244, 247, 250);
        personnelLayout.ColumnCount = 1;
        personnelLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        personnelLayout.Controls.Add(personnelFiltersLayout, 0, 0);
        personnelLayout.Controls.Add(personnelActionsLayout, 0, 1);
        personnelLayout.Controls.Add(personnelMetadataLayout, 0, 2);
        personnelLayout.Controls.Add(personnelGrid, 0, 3);
        personnelLayout.Controls.Add(personnelDetailsTextBox, 0, 4);
        personnelLayout.Controls.Add(personnelFooterLayout, 0, 5);
        personnelLayout.Controls.Add(personnelStatusLabel, 0, 6);
        personnelLayout.Dock = DockStyle.Fill;
        personnelLayout.Location = new Point(14, 12);
        personnelLayout.Name = "personnelLayout";
        personnelLayout.RowCount = 7;
        personnelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
        personnelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        personnelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        personnelLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        personnelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
        personnelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        personnelLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        personnelLayout.Size = new Size(106, 0);
        personnelLayout.TabIndex = 80;
        // 
        // personnelFiltersLayout
        // 
        personnelFiltersLayout.AutoScroll = true;
        personnelFiltersLayout.BackColor = Color.White;
        personnelFiltersLayout.Controls.Add(personnelReportPanel);
        personnelFiltersLayout.Controls.Add(personnelSearchPanel);
        personnelFiltersLayout.Controls.Add(personnelStatusPanel);
        personnelFiltersLayout.Dock = DockStyle.Fill;
        personnelFiltersLayout.Location = new Point(0, 0);
        personnelFiltersLayout.Margin = new Padding(0);
        personnelFiltersLayout.Name = "personnelFiltersLayout";
        personnelFiltersLayout.Padding = new Padding(12, 8, 12, 2);
        personnelFiltersLayout.Size = new Size(106, 72);
        personnelFiltersLayout.TabIndex = 81;
        // 
        // personnelReportPanel
        // 
        personnelReportPanel.BackColor = Color.White;
        personnelReportPanel.Controls.Add(personnelReportLabel);
        personnelReportPanel.Controls.Add(personnelReportComboBox);
        personnelReportPanel.Location = new Point(12, 8);
        personnelReportPanel.Margin = new Padding(0, 0, 12, 2);
        personnelReportPanel.Name = "personnelReportPanel";
        personnelReportPanel.Size = new Size(260, 56);
        personnelReportPanel.TabIndex = 101;
        // 
        // personnelReportLabel
        // 
        personnelReportLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        personnelReportLabel.ForeColor = Color.FromArgb(82, 102, 122);
        personnelReportLabel.Location = new Point(0, 0);
        personnelReportLabel.Name = "personnelReportLabel";
        personnelReportLabel.Size = new Size(260, 20);
        personnelReportLabel.TabIndex = 102;
        personnelReportLabel.Text = "REPORT";
        // 
        // personnelReportComboBox
        // 
        personnelReportComboBox.AccessibleName = "Report";
        personnelReportComboBox.BackColor = Color.FromArgb(248, 250, 252);
        personnelReportComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        personnelReportComboBox.DropDownWidth = 400;
        personnelReportComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        personnelReportComboBox.Location = new Point(0, 22);
        personnelReportComboBox.Name = "personnelReportComboBox";
        personnelReportComboBox.Size = new Size(255, 25);
        personnelReportComboBox.TabIndex = 103;
        personnelReportComboBox.SelectedIndexChanged += reportComboBox_SelectedIndexChanged;
        // 
        // personnelSearchPanel
        // 
        personnelSearchPanel.BackColor = Color.White;
        personnelSearchPanel.Controls.Add(personnelSearchLabel);
        personnelSearchPanel.Controls.Add(personnelSearchTextBox);
        personnelSearchPanel.Location = new Point(12, 66);
        personnelSearchPanel.Margin = new Padding(0, 0, 12, 2);
        personnelSearchPanel.Name = "personnelSearchPanel";
        personnelSearchPanel.Size = new Size(250, 56);
        personnelSearchPanel.TabIndex = 104;
        // 
        // personnelSearchLabel
        // 
        personnelSearchLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        personnelSearchLabel.ForeColor = Color.FromArgb(82, 102, 122);
        personnelSearchLabel.Location = new Point(0, 0);
        personnelSearchLabel.Name = "personnelSearchLabel";
        personnelSearchLabel.Size = new Size(250, 20);
        personnelSearchLabel.TabIndex = 105;
        personnelSearchLabel.Text = "SEARCH";
        // 
        // personnelSearchTextBox
        // 
        personnelSearchTextBox.AccessibleName = "Search";
        personnelSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        personnelSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        personnelSearchTextBox.Location = new Point(0, 22);
        personnelSearchTextBox.MaxLength = 150;
        personnelSearchTextBox.Name = "personnelSearchTextBox";
        personnelSearchTextBox.Size = new Size(245, 24);
        personnelSearchTextBox.TabIndex = 106;
        personnelSearchTextBox.TextChanged += inputs_Changed;
        personnelSearchTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // personnelStatusPanel
        // 
        personnelStatusPanel.BackColor = Color.White;
        personnelStatusPanel.Controls.Add(personnelStatusFilterLabel);
        personnelStatusPanel.Controls.Add(personnelStatusComboBox);
        personnelStatusPanel.Location = new Point(12, 124);
        personnelStatusPanel.Margin = new Padding(0, 0, 12, 2);
        personnelStatusPanel.Name = "personnelStatusPanel";
        personnelStatusPanel.Size = new Size(135, 56);
        personnelStatusPanel.TabIndex = 107;
        // 
        // personnelStatusFilterLabel
        // 
        personnelStatusFilterLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        personnelStatusFilterLabel.ForeColor = Color.FromArgb(82, 102, 122);
        personnelStatusFilterLabel.Location = new Point(0, 0);
        personnelStatusFilterLabel.Name = "personnelStatusFilterLabel";
        personnelStatusFilterLabel.Size = new Size(135, 20);
        personnelStatusFilterLabel.TabIndex = 0;
        personnelStatusFilterLabel.Text = "STATUS";
        // 
        // personnelStatusComboBox
        // 
        personnelStatusComboBox.AccessibleName = "Status";
        personnelStatusComboBox.BackColor = Color.FromArgb(248, 250, 252);
        personnelStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        personnelStatusComboBox.DropDownWidth = 400;
        personnelStatusComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        personnelStatusComboBox.Location = new Point(0, 22);
        personnelStatusComboBox.Name = "personnelStatusComboBox";
        personnelStatusComboBox.Size = new Size(130, 25);
        personnelStatusComboBox.TabIndex = 108;
        personnelStatusComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // personnelActionsLayout
        // 
        personnelActionsLayout.BackColor = Color.White;
        personnelActionsLayout.ColumnCount = 2;
        personnelActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        personnelActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        personnelActionsLayout.Controls.Add(personnelActionButtons, 0, 0);
        personnelActionsLayout.Controls.Add(personnelExportButton, 1, 0);
        personnelActionsLayout.Dock = DockStyle.Fill;
        personnelActionsLayout.Location = new Point(0, 72);
        personnelActionsLayout.Margin = new Padding(0, 0, 0, 8);
        personnelActionsLayout.Name = "personnelActionsLayout";
        personnelActionsLayout.Padding = new Padding(12, 6, 12, 6);
        personnelActionsLayout.RowCount = 1;
        personnelActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        personnelActionsLayout.Size = new Size(106, 50);
        personnelActionsLayout.TabIndex = 82;
        // 
        // personnelActionButtons
        // 
        personnelActionButtons.Anchor = AnchorStyles.Left;
        personnelActionButtons.AutoSize = true;
        personnelActionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        personnelActionButtons.BackColor = Color.White;
        personnelActionButtons.Controls.Add(personnelApplyButton);
        personnelActionButtons.Controls.Add(personnelResetButton);
        personnelActionButtons.Controls.Add(personnelCancelButton);
        personnelActionButtons.Location = new Point(12, 8);
        personnelActionButtons.Margin = new Padding(0);
        personnelActionButtons.Name = "personnelActionButtons";
        personnelActionButtons.Size = new Size(1, 34);
        personnelActionButtons.TabIndex = 83;
        personnelActionButtons.WrapContents = false;
        // 
        // personnelApplyButton
        // 
        personnelApplyButton.BackColor = Color.FromArgb(15, 39, 68);
        personnelApplyButton.Cursor = Cursors.Hand;
        personnelApplyButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        personnelApplyButton.FlatStyle = FlatStyle.Flat;
        personnelApplyButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        personnelApplyButton.ForeColor = Color.White;
        personnelApplyButton.Location = new Point(0, 0);
        personnelApplyButton.Margin = new Padding(0, 0, 8, 0);
        personnelApplyButton.Name = "personnelApplyButton";
        personnelApplyButton.Size = new Size(128, 34);
        personnelApplyButton.TabIndex = 84;
        personnelApplyButton.Text = "Apply Filters";
        personnelApplyButton.UseVisualStyleBackColor = false;
        personnelApplyButton.Click += applyButton_Click;
        // 
        // personnelResetButton
        // 
        personnelResetButton.BackColor = Color.White;
        personnelResetButton.Cursor = Cursors.Hand;
        personnelResetButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        personnelResetButton.FlatStyle = FlatStyle.Flat;
        personnelResetButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        personnelResetButton.ForeColor = Color.FromArgb(15, 39, 68);
        personnelResetButton.Location = new Point(136, 0);
        personnelResetButton.Margin = new Padding(0, 0, 8, 0);
        personnelResetButton.Name = "personnelResetButton";
        personnelResetButton.Size = new Size(100, 34);
        personnelResetButton.TabIndex = 85;
        personnelResetButton.Text = "Reset";
        personnelResetButton.UseVisualStyleBackColor = false;
        personnelResetButton.Click += resetButton_Click;
        // 
        // personnelCancelButton
        // 
        personnelCancelButton.BackColor = Color.FromArgb(185, 28, 28);
        personnelCancelButton.Cursor = Cursors.Hand;
        personnelCancelButton.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
        personnelCancelButton.FlatStyle = FlatStyle.Flat;
        personnelCancelButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        personnelCancelButton.ForeColor = Color.White;
        personnelCancelButton.Location = new Point(244, 0);
        personnelCancelButton.Margin = new Padding(0);
        personnelCancelButton.Name = "personnelCancelButton";
        personnelCancelButton.Size = new Size(134, 34);
        personnelCancelButton.TabIndex = 86;
        personnelCancelButton.Text = "Cancel Loading";
        personnelCancelButton.UseVisualStyleBackColor = false;
        personnelCancelButton.Visible = false;
        personnelCancelButton.Click += cancelButton_Click;
        // 
        // personnelExportButton
        // 
        personnelExportButton.Anchor = AnchorStyles.Right;
        personnelExportButton.BackColor = Color.White;
        personnelExportButton.Enabled = false;
        personnelExportButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        personnelExportButton.FlatStyle = FlatStyle.Flat;
        personnelExportButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        personnelExportButton.ForeColor = Color.FromArgb(15, 39, 68);
        personnelExportButton.Location = new Point(-42, 8);
        personnelExportButton.Margin = new Padding(0);
        personnelExportButton.Name = "personnelExportButton";
        personnelExportButton.Size = new Size(136, 34);
        personnelExportButton.TabIndex = 87;
        personnelExportButton.Text = "Export PDF";
        personnelExportButton.UseVisualStyleBackColor = false;
        // 
        // personnelMetadataLayout
        // 
        personnelMetadataLayout.BackColor = Color.White;
        personnelMetadataLayout.ColumnCount = 2;
        personnelMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        personnelMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
        personnelMetadataLayout.Controls.Add(personnelTitleLabel, 0, 0);
        personnelMetadataLayout.Controls.Add(personnelUpdatedLabel, 1, 0);
        personnelMetadataLayout.Controls.Add(personnelAppliedLabel, 0, 1);
        personnelMetadataLayout.Dock = DockStyle.Fill;
        personnelMetadataLayout.Location = new Point(0, 130);
        personnelMetadataLayout.Margin = new Padding(0);
        personnelMetadataLayout.Name = "personnelMetadataLayout";
        personnelMetadataLayout.Padding = new Padding(14, 6, 14, 4);
        personnelMetadataLayout.RowCount = 2;
        personnelMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        personnelMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        personnelMetadataLayout.Size = new Size(106, 66);
        personnelMetadataLayout.TabIndex = 88;
        // 
        // personnelTitleLabel
        // 
        personnelTitleLabel.AutoEllipsis = true;
        personnelTitleLabel.Dock = DockStyle.Fill;
        personnelTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        personnelTitleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        personnelTitleLabel.Location = new Point(17, 6);
        personnelTitleLabel.Name = "personnelTitleLabel";
        personnelTitleLabel.Size = new Size(1, 28);
        personnelTitleLabel.TabIndex = 89;
        personnelTitleLabel.Text = "Choose a report";
        personnelTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // personnelUpdatedLabel
        // 
        personnelUpdatedLabel.AutoEllipsis = true;
        personnelUpdatedLabel.Dock = DockStyle.Fill;
        personnelUpdatedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        personnelUpdatedLabel.Location = new Point(-215, 6);
        personnelUpdatedLabel.Name = "personnelUpdatedLabel";
        personnelUpdatedLabel.Size = new Size(304, 28);
        personnelUpdatedLabel.TabIndex = 91;
        personnelUpdatedLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // personnelAppliedLabel
        // 
        personnelAppliedLabel.AutoEllipsis = true;
        personnelMetadataLayout.SetColumnSpan(personnelAppliedLabel, 2);
        personnelAppliedLabel.Dock = DockStyle.Fill;
        personnelAppliedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        personnelAppliedLabel.Location = new Point(17, 34);
        personnelAppliedLabel.Name = "personnelAppliedLabel";
        personnelAppliedLabel.Size = new Size(72, 28);
        personnelAppliedLabel.TabIndex = 90;
        personnelAppliedLabel.Text = "No applied report";
        personnelAppliedLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // personnelGrid
        // 
        personnelGrid.AllowUserToAddRows = false;
        personnelGrid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle7.BackColor = Color.FromArgb(251, 253, 255);
        personnelGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
        personnelGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        personnelGrid.BackgroundColor = Color.White;
        personnelGrid.BorderStyle = BorderStyle.None;
        personnelGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        personnelGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle8.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle8.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle8.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle8.Padding = new Padding(12, 9, 12, 9);
        dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle8.WrapMode = DataGridViewTriState.True;
        personnelGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
        personnelGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle9.BackColor = SystemColors.Window;
        dataGridViewCellStyle9.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle9.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle9.Padding = new Padding(12, 7, 12, 7);
        dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle9.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
        personnelGrid.DefaultCellStyle = dataGridViewCellStyle9;
        personnelGrid.Dock = DockStyle.Fill;
        personnelGrid.EnableHeadersVisualStyles = false;
        personnelGrid.GridColor = Color.FromArgb(237, 242, 247);
        personnelGrid.Location = new Point(3, 199);
        personnelGrid.MultiSelect = false;
        personnelGrid.Name = "personnelGrid";
        personnelGrid.ReadOnly = true;
        personnelGrid.RowHeadersVisible = false;
        personnelGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        personnelGrid.Size = new Size(100, 1);
        personnelGrid.TabIndex = 92;
        personnelGrid.VirtualMode = true;
        personnelGrid.CellFormatting += grid_CellFormatting;
        personnelGrid.CellValueNeeded += grid_CellValueNeeded;
        personnelGrid.CurrentCellChanged += grid_CurrentCellChanged;
        // 
        // personnelDetailsTextBox
        // 
        personnelDetailsTextBox.AccessibleName = "Selected cell full value";
        personnelDetailsTextBox.BackColor = Color.White;
        personnelDetailsTextBox.Dock = DockStyle.Fill;
        personnelDetailsTextBox.Location = new Point(3, -66);
        personnelDetailsTextBox.Multiline = true;
        personnelDetailsTextBox.Name = "personnelDetailsTextBox";
        personnelDetailsTextBox.ReadOnly = true;
        personnelDetailsTextBox.ScrollBars = ScrollBars.Vertical;
        personnelDetailsTextBox.Size = new Size(100, 1);
        personnelDetailsTextBox.TabIndex = 93;
        personnelDetailsTextBox.Visible = false;
        // 
        // personnelFooterLayout
        // 
        personnelFooterLayout.ColumnCount = 5;
        personnelFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        personnelFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        personnelFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        personnelFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        personnelFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        personnelFooterLayout.Controls.Add(personnelCountLabel, 0, 0);
        personnelFooterLayout.Controls.Add(personnelDetailsButton, 1, 0);
        personnelFooterLayout.Controls.Add(personnelPreviousButton, 2, 0);
        personnelFooterLayout.Controls.Add(personnelPageLabel, 3, 0);
        personnelFooterLayout.Controls.Add(personnelNextButton, 4, 0);
        personnelFooterLayout.Dock = DockStyle.Fill;
        personnelFooterLayout.Location = new Point(3, -66);
        personnelFooterLayout.Name = "personnelFooterLayout";
        personnelFooterLayout.RowCount = 1;
        personnelFooterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        personnelFooterLayout.Size = new Size(100, 38);
        personnelFooterLayout.TabIndex = 94;
        // 
        // personnelCountLabel
        // 
        personnelCountLabel.Dock = DockStyle.Fill;
        personnelCountLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        personnelCountLabel.ForeColor = Color.FromArgb(15, 39, 68);
        personnelCountLabel.Location = new Point(3, 0);
        personnelCountLabel.Name = "personnelCountLabel";
        personnelCountLabel.Size = new Size(1, 38);
        personnelCountLabel.TabIndex = 95;
        personnelCountLabel.Text = "No report loaded";
        personnelCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // personnelDetailsButton
        // 
        personnelDetailsButton.BackColor = Color.White;
        personnelDetailsButton.Dock = DockStyle.Fill;
        personnelDetailsButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        personnelDetailsButton.FlatStyle = FlatStyle.Flat;
        personnelDetailsButton.ForeColor = Color.FromArgb(15, 39, 68);
        personnelDetailsButton.Location = new Point(-351, 5);
        personnelDetailsButton.Margin = new Padding(4, 5, 4, 5);
        personnelDetailsButton.Name = "personnelDetailsButton";
        personnelDetailsButton.Size = new Size(147, 28);
        personnelDetailsButton.TabIndex = 96;
        personnelDetailsButton.Text = "View full cell text";
        personnelDetailsButton.UseVisualStyleBackColor = false;
        personnelDetailsButton.Click += detailsButton_Click;
        // 
        // personnelPreviousButton
        // 
        personnelPreviousButton.BackColor = Color.White;
        personnelPreviousButton.Dock = DockStyle.Fill;
        personnelPreviousButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        personnelPreviousButton.FlatStyle = FlatStyle.Flat;
        personnelPreviousButton.ForeColor = Color.FromArgb(15, 39, 68);
        personnelPreviousButton.Location = new Point(-196, 5);
        personnelPreviousButton.Margin = new Padding(4, 5, 4, 5);
        personnelPreviousButton.Name = "personnelPreviousButton";
        personnelPreviousButton.Size = new Size(90, 28);
        personnelPreviousButton.TabIndex = 97;
        personnelPreviousButton.Text = "Previous";
        personnelPreviousButton.UseVisualStyleBackColor = false;
        personnelPreviousButton.Click += previousButton_Click;
        // 
        // personnelPageLabel
        // 
        personnelPageLabel.Dock = DockStyle.Fill;
        personnelPageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        personnelPageLabel.Location = new Point(-99, 0);
        personnelPageLabel.Name = "personnelPageLabel";
        personnelPageLabel.Size = new Size(108, 38);
        personnelPageLabel.TabIndex = 99;
        personnelPageLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // personnelNextButton
        // 
        personnelNextButton.BackColor = Color.White;
        personnelNextButton.Dock = DockStyle.Fill;
        personnelNextButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        personnelNextButton.FlatStyle = FlatStyle.Flat;
        personnelNextButton.ForeColor = Color.FromArgb(15, 39, 68);
        personnelNextButton.Location = new Point(16, 5);
        personnelNextButton.Margin = new Padding(4, 5, 4, 5);
        personnelNextButton.Name = "personnelNextButton";
        personnelNextButton.Size = new Size(80, 28);
        personnelNextButton.TabIndex = 98;
        personnelNextButton.Text = "Next";
        personnelNextButton.UseVisualStyleBackColor = false;
        personnelNextButton.Click += nextButton_Click;
        // 
        // personnelStatusLabel
        // 
        personnelStatusLabel.AutoEllipsis = true;
        personnelStatusLabel.Dock = DockStyle.Fill;
        personnelStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        personnelStatusLabel.Location = new Point(3, -25);
        personnelStatusLabel.Name = "personnelStatusLabel";
        personnelStatusLabel.Size = new Size(100, 26);
        personnelStatusLabel.TabIndex = 100;
        personnelStatusLabel.Text = "Reports are read-only · Export includes all applied matching rows.";
        personnelStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // catalogTab
        // 
        catalogTab.BackColor = Color.FromArgb(244, 247, 250);
        catalogTab.Controls.Add(catalogLayout);
        catalogTab.Location = new Point(4, 42);
        catalogTab.Name = "catalogTab";
        catalogTab.Padding = new Padding(14, 12, 14, 10);
        catalogTab.Size = new Size(134, 0);
        catalogTab.TabIndex = 109;
        catalogTab.Text = "Violation Catalog";
        // 
        // catalogLayout
        // 
        catalogLayout.BackColor = Color.FromArgb(244, 247, 250);
        catalogLayout.ColumnCount = 1;
        catalogLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogLayout.Controls.Add(catalogFiltersLayout, 0, 0);
        catalogLayout.Controls.Add(catalogActionsLayout, 0, 1);
        catalogLayout.Controls.Add(catalogMetadataLayout, 0, 2);
        catalogLayout.Controls.Add(catalogGrid, 0, 3);
        catalogLayout.Controls.Add(catalogDetailsTextBox, 0, 4);
        catalogLayout.Controls.Add(catalogFooterLayout, 0, 5);
        catalogLayout.Controls.Add(catalogStatusLabel, 0, 6);
        catalogLayout.Dock = DockStyle.Fill;
        catalogLayout.Location = new Point(14, 12);
        catalogLayout.Name = "catalogLayout";
        catalogLayout.RowCount = 7;
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        catalogLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        catalogLayout.Size = new Size(106, 0);
        catalogLayout.TabIndex = 110;
        // 
        // catalogFiltersLayout
        // 
        catalogFiltersLayout.AutoScroll = true;
        catalogFiltersLayout.BackColor = Color.White;
        catalogFiltersLayout.Controls.Add(catalogReportPanel);
        catalogFiltersLayout.Controls.Add(catalogSearchPanel);
        catalogFiltersLayout.Controls.Add(catalogStatusPanel);
        catalogFiltersLayout.Controls.Add(catalogCategoryPanel);
        catalogFiltersLayout.Controls.Add(catalogMinimumFinePanel);
        catalogFiltersLayout.Controls.Add(catalogMaximumFinePanel);
        catalogFiltersLayout.Dock = DockStyle.Fill;
        catalogFiltersLayout.Location = new Point(0, 0);
        catalogFiltersLayout.Margin = new Padding(0);
        catalogFiltersLayout.Name = "catalogFiltersLayout";
        catalogFiltersLayout.Padding = new Padding(12, 8, 12, 2);
        catalogFiltersLayout.Size = new Size(106, 134);
        catalogFiltersLayout.TabIndex = 111;
        // 
        // catalogReportPanel
        // 
        catalogReportPanel.BackColor = Color.White;
        catalogReportPanel.Controls.Add(catalogReportLabel);
        catalogReportPanel.Controls.Add(catalogReportComboBox);
        catalogReportPanel.Location = new Point(12, 8);
        catalogReportPanel.Margin = new Padding(0, 0, 12, 2);
        catalogReportPanel.Name = "catalogReportPanel";
        catalogReportPanel.Size = new Size(260, 56);
        catalogReportPanel.TabIndex = 131;
        // 
        // catalogReportLabel
        // 
        catalogReportLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        catalogReportLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogReportLabel.Location = new Point(0, 0);
        catalogReportLabel.Name = "catalogReportLabel";
        catalogReportLabel.Size = new Size(260, 20);
        catalogReportLabel.TabIndex = 132;
        catalogReportLabel.Text = "REPORT";
        // 
        // catalogReportComboBox
        // 
        catalogReportComboBox.AccessibleName = "Report";
        catalogReportComboBox.BackColor = Color.FromArgb(248, 250, 252);
        catalogReportComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        catalogReportComboBox.DropDownWidth = 400;
        catalogReportComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        catalogReportComboBox.Location = new Point(0, 22);
        catalogReportComboBox.Name = "catalogReportComboBox";
        catalogReportComboBox.Size = new Size(255, 25);
        catalogReportComboBox.TabIndex = 133;
        catalogReportComboBox.SelectedIndexChanged += reportComboBox_SelectedIndexChanged;
        // 
        // catalogSearchPanel
        // 
        catalogSearchPanel.BackColor = Color.White;
        catalogSearchPanel.Controls.Add(catalogSearchLabel);
        catalogSearchPanel.Controls.Add(catalogSearchTextBox);
        catalogSearchPanel.Location = new Point(12, 66);
        catalogSearchPanel.Margin = new Padding(0, 0, 12, 2);
        catalogSearchPanel.Name = "catalogSearchPanel";
        catalogSearchPanel.Size = new Size(250, 56);
        catalogSearchPanel.TabIndex = 134;
        // 
        // catalogSearchLabel
        // 
        catalogSearchLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        catalogSearchLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogSearchLabel.Location = new Point(0, 0);
        catalogSearchLabel.Name = "catalogSearchLabel";
        catalogSearchLabel.Size = new Size(250, 20);
        catalogSearchLabel.TabIndex = 135;
        catalogSearchLabel.Text = "SEARCH";
        // 
        // catalogSearchTextBox
        // 
        catalogSearchTextBox.AccessibleName = "Search";
        catalogSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        catalogSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        catalogSearchTextBox.Location = new Point(0, 22);
        catalogSearchTextBox.MaxLength = 150;
        catalogSearchTextBox.Name = "catalogSearchTextBox";
        catalogSearchTextBox.Size = new Size(245, 24);
        catalogSearchTextBox.TabIndex = 136;
        catalogSearchTextBox.TextChanged += inputs_Changed;
        catalogSearchTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // catalogStatusPanel
        // 
        catalogStatusPanel.BackColor = Color.White;
        catalogStatusPanel.Controls.Add(catalogStatusFilterLabel);
        catalogStatusPanel.Controls.Add(catalogStatusComboBox);
        catalogStatusPanel.Location = new Point(12, 124);
        catalogStatusPanel.Margin = new Padding(0, 0, 12, 2);
        catalogStatusPanel.Name = "catalogStatusPanel";
        catalogStatusPanel.Size = new Size(135, 56);
        catalogStatusPanel.TabIndex = 137;
        // 
        // catalogStatusFilterLabel
        // 
        catalogStatusFilterLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        catalogStatusFilterLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogStatusFilterLabel.Location = new Point(0, 0);
        catalogStatusFilterLabel.Name = "catalogStatusFilterLabel";
        catalogStatusFilterLabel.Size = new Size(135, 20);
        catalogStatusFilterLabel.TabIndex = 0;
        catalogStatusFilterLabel.Text = "STATUS";
        // 
        // catalogStatusComboBox
        // 
        catalogStatusComboBox.AccessibleName = "Status";
        catalogStatusComboBox.BackColor = Color.FromArgb(248, 250, 252);
        catalogStatusComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        catalogStatusComboBox.DropDownWidth = 400;
        catalogStatusComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        catalogStatusComboBox.Location = new Point(0, 22);
        catalogStatusComboBox.Name = "catalogStatusComboBox";
        catalogStatusComboBox.Size = new Size(130, 25);
        catalogStatusComboBox.TabIndex = 138;
        catalogStatusComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // catalogCategoryPanel
        // 
        catalogCategoryPanel.BackColor = Color.White;
        catalogCategoryPanel.Controls.Add(catalogCategoryLabel);
        catalogCategoryPanel.Controls.Add(catalogCategoryComboBox);
        catalogCategoryPanel.Location = new Point(12, 182);
        catalogCategoryPanel.Margin = new Padding(0, 0, 12, 2);
        catalogCategoryPanel.Name = "catalogCategoryPanel";
        catalogCategoryPanel.Size = new Size(195, 56);
        catalogCategoryPanel.TabIndex = 139;
        // 
        // catalogCategoryLabel
        // 
        catalogCategoryLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        catalogCategoryLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogCategoryLabel.Location = new Point(0, 0);
        catalogCategoryLabel.Name = "catalogCategoryLabel";
        catalogCategoryLabel.Size = new Size(195, 20);
        catalogCategoryLabel.TabIndex = 140;
        catalogCategoryLabel.Text = "CATEGORY";
        // 
        // catalogCategoryComboBox
        // 
        catalogCategoryComboBox.AccessibleName = "Category";
        catalogCategoryComboBox.BackColor = Color.FromArgb(248, 250, 252);
        catalogCategoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        catalogCategoryComboBox.DropDownWidth = 400;
        catalogCategoryComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        catalogCategoryComboBox.Location = new Point(0, 22);
        catalogCategoryComboBox.Name = "catalogCategoryComboBox";
        catalogCategoryComboBox.Size = new Size(190, 25);
        catalogCategoryComboBox.TabIndex = 141;
        catalogCategoryComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // catalogMinimumFinePanel
        // 
        catalogMinimumFinePanel.BackColor = Color.White;
        catalogMinimumFinePanel.Controls.Add(catalogMinimumFineCheckBox);
        catalogMinimumFinePanel.Controls.Add(catalogMinimumFineNumeric);
        catalogMinimumFinePanel.Location = new Point(12, 240);
        catalogMinimumFinePanel.Margin = new Padding(0, 0, 12, 2);
        catalogMinimumFinePanel.Name = "catalogMinimumFinePanel";
        catalogMinimumFinePanel.Size = new Size(150, 56);
        catalogMinimumFinePanel.TabIndex = 142;
        // 
        // catalogMinimumFineCheckBox
        // 
        catalogMinimumFineCheckBox.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        catalogMinimumFineCheckBox.ForeColor = Color.FromArgb(82, 102, 122);
        catalogMinimumFineCheckBox.Location = new Point(0, 0);
        catalogMinimumFineCheckBox.Name = "catalogMinimumFineCheckBox";
        catalogMinimumFineCheckBox.Size = new Size(150, 20);
        catalogMinimumFineCheckBox.TabIndex = 143;
        catalogMinimumFineCheckBox.Text = "MIN. FINE (PHP)";
        catalogMinimumFineCheckBox.CheckedChanged += inputs_Changed;
        // 
        // catalogMinimumFineNumeric
        // 
        catalogMinimumFineNumeric.AccessibleName = "Min. fine (PHP)";
        catalogMinimumFineNumeric.BackColor = Color.FromArgb(248, 250, 252);
        catalogMinimumFineNumeric.DecimalPlaces = 2;
        catalogMinimumFineNumeric.ForeColor = Color.FromArgb(15, 39, 68);
        catalogMinimumFineNumeric.Location = new Point(0, 22);
        catalogMinimumFineNumeric.Maximum = new decimal(new int[] { -727379969, 232, 0, 131072 });
        catalogMinimumFineNumeric.Name = "catalogMinimumFineNumeric";
        catalogMinimumFineNumeric.Size = new Size(144, 24);
        catalogMinimumFineNumeric.TabIndex = 144;
        catalogMinimumFineNumeric.ThousandsSeparator = true;
        catalogMinimumFineNumeric.ValueChanged += inputs_Changed;
        // 
        // catalogMaximumFinePanel
        // 
        catalogMaximumFinePanel.BackColor = Color.White;
        catalogMaximumFinePanel.Controls.Add(catalogMaximumFineCheckBox);
        catalogMaximumFinePanel.Controls.Add(catalogMaximumFineNumeric);
        catalogMaximumFinePanel.Location = new Point(12, 298);
        catalogMaximumFinePanel.Margin = new Padding(0, 0, 12, 2);
        catalogMaximumFinePanel.Name = "catalogMaximumFinePanel";
        catalogMaximumFinePanel.Size = new Size(150, 56);
        catalogMaximumFinePanel.TabIndex = 145;
        // 
        // catalogMaximumFineCheckBox
        // 
        catalogMaximumFineCheckBox.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        catalogMaximumFineCheckBox.ForeColor = Color.FromArgb(82, 102, 122);
        catalogMaximumFineCheckBox.Location = new Point(0, 0);
        catalogMaximumFineCheckBox.Name = "catalogMaximumFineCheckBox";
        catalogMaximumFineCheckBox.Size = new Size(150, 20);
        catalogMaximumFineCheckBox.TabIndex = 146;
        catalogMaximumFineCheckBox.Text = "MAX. FINE (PHP)";
        catalogMaximumFineCheckBox.CheckedChanged += inputs_Changed;
        // 
        // catalogMaximumFineNumeric
        // 
        catalogMaximumFineNumeric.AccessibleName = "Max. fine (PHP)";
        catalogMaximumFineNumeric.BackColor = Color.FromArgb(248, 250, 252);
        catalogMaximumFineNumeric.DecimalPlaces = 2;
        catalogMaximumFineNumeric.ForeColor = Color.FromArgb(15, 39, 68);
        catalogMaximumFineNumeric.Location = new Point(0, 22);
        catalogMaximumFineNumeric.Maximum = new decimal(new int[] { -727379969, 232, 0, 131072 });
        catalogMaximumFineNumeric.Name = "catalogMaximumFineNumeric";
        catalogMaximumFineNumeric.Size = new Size(144, 24);
        catalogMaximumFineNumeric.TabIndex = 147;
        catalogMaximumFineNumeric.ThousandsSeparator = true;
        catalogMaximumFineNumeric.ValueChanged += inputs_Changed;
        // 
        // catalogActionsLayout
        // 
        catalogActionsLayout.BackColor = Color.White;
        catalogActionsLayout.ColumnCount = 2;
        catalogActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        catalogActionsLayout.Controls.Add(catalogActionButtons, 0, 0);
        catalogActionsLayout.Controls.Add(catalogExportButton, 1, 0);
        catalogActionsLayout.Dock = DockStyle.Fill;
        catalogActionsLayout.Location = new Point(0, 134);
        catalogActionsLayout.Margin = new Padding(0, 0, 0, 8);
        catalogActionsLayout.Name = "catalogActionsLayout";
        catalogActionsLayout.Padding = new Padding(12, 6, 12, 6);
        catalogActionsLayout.RowCount = 1;
        catalogActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogActionsLayout.Size = new Size(106, 50);
        catalogActionsLayout.TabIndex = 112;
        // 
        // catalogActionButtons
        // 
        catalogActionButtons.Anchor = AnchorStyles.Left;
        catalogActionButtons.AutoSize = true;
        catalogActionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        catalogActionButtons.BackColor = Color.White;
        catalogActionButtons.Controls.Add(catalogApplyButton);
        catalogActionButtons.Controls.Add(catalogResetButton);
        catalogActionButtons.Controls.Add(catalogCancelButton);
        catalogActionButtons.Location = new Point(12, 8);
        catalogActionButtons.Margin = new Padding(0);
        catalogActionButtons.Name = "catalogActionButtons";
        catalogActionButtons.Size = new Size(1, 34);
        catalogActionButtons.TabIndex = 113;
        catalogActionButtons.WrapContents = false;
        // 
        // catalogApplyButton
        // 
        catalogApplyButton.BackColor = Color.FromArgb(15, 39, 68);
        catalogApplyButton.Cursor = Cursors.Hand;
        catalogApplyButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        catalogApplyButton.FlatStyle = FlatStyle.Flat;
        catalogApplyButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        catalogApplyButton.ForeColor = Color.White;
        catalogApplyButton.Location = new Point(0, 0);
        catalogApplyButton.Margin = new Padding(0, 0, 8, 0);
        catalogApplyButton.Name = "catalogApplyButton";
        catalogApplyButton.Size = new Size(128, 34);
        catalogApplyButton.TabIndex = 114;
        catalogApplyButton.Text = "Apply Filters";
        catalogApplyButton.UseVisualStyleBackColor = false;
        catalogApplyButton.Click += applyButton_Click;
        // 
        // catalogResetButton
        // 
        catalogResetButton.BackColor = Color.White;
        catalogResetButton.Cursor = Cursors.Hand;
        catalogResetButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        catalogResetButton.FlatStyle = FlatStyle.Flat;
        catalogResetButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        catalogResetButton.ForeColor = Color.FromArgb(15, 39, 68);
        catalogResetButton.Location = new Point(136, 0);
        catalogResetButton.Margin = new Padding(0, 0, 8, 0);
        catalogResetButton.Name = "catalogResetButton";
        catalogResetButton.Size = new Size(100, 34);
        catalogResetButton.TabIndex = 115;
        catalogResetButton.Text = "Reset";
        catalogResetButton.UseVisualStyleBackColor = false;
        catalogResetButton.Click += resetButton_Click;
        // 
        // catalogCancelButton
        // 
        catalogCancelButton.BackColor = Color.FromArgb(185, 28, 28);
        catalogCancelButton.Cursor = Cursors.Hand;
        catalogCancelButton.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
        catalogCancelButton.FlatStyle = FlatStyle.Flat;
        catalogCancelButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        catalogCancelButton.ForeColor = Color.White;
        catalogCancelButton.Location = new Point(244, 0);
        catalogCancelButton.Margin = new Padding(0);
        catalogCancelButton.Name = "catalogCancelButton";
        catalogCancelButton.Size = new Size(134, 34);
        catalogCancelButton.TabIndex = 116;
        catalogCancelButton.Text = "Cancel Loading";
        catalogCancelButton.UseVisualStyleBackColor = false;
        catalogCancelButton.Visible = false;
        catalogCancelButton.Click += cancelButton_Click;
        // 
        // catalogExportButton
        // 
        catalogExportButton.Anchor = AnchorStyles.Right;
        catalogExportButton.BackColor = Color.White;
        catalogExportButton.Enabled = false;
        catalogExportButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        catalogExportButton.FlatStyle = FlatStyle.Flat;
        catalogExportButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        catalogExportButton.ForeColor = Color.FromArgb(15, 39, 68);
        catalogExportButton.Location = new Point(-42, 8);
        catalogExportButton.Margin = new Padding(0);
        catalogExportButton.Name = "catalogExportButton";
        catalogExportButton.Size = new Size(136, 34);
        catalogExportButton.TabIndex = 117;
        catalogExportButton.Text = "Export PDF";
        catalogExportButton.UseVisualStyleBackColor = false;
        // 
        // catalogMetadataLayout
        // 
        catalogMetadataLayout.BackColor = Color.White;
        catalogMetadataLayout.ColumnCount = 2;
        catalogMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
        catalogMetadataLayout.Controls.Add(catalogTitleLabel, 0, 0);
        catalogMetadataLayout.Controls.Add(catalogUpdatedLabel, 1, 0);
        catalogMetadataLayout.Controls.Add(catalogAppliedLabel, 0, 1);
        catalogMetadataLayout.Dock = DockStyle.Fill;
        catalogMetadataLayout.Location = new Point(0, 192);
        catalogMetadataLayout.Margin = new Padding(0);
        catalogMetadataLayout.Name = "catalogMetadataLayout";
        catalogMetadataLayout.Padding = new Padding(14, 6, 14, 4);
        catalogMetadataLayout.RowCount = 2;
        catalogMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        catalogMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogMetadataLayout.Size = new Size(106, 66);
        catalogMetadataLayout.TabIndex = 118;
        // 
        // catalogTitleLabel
        // 
        catalogTitleLabel.AutoEllipsis = true;
        catalogTitleLabel.Dock = DockStyle.Fill;
        catalogTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        catalogTitleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        catalogTitleLabel.Location = new Point(17, 6);
        catalogTitleLabel.Name = "catalogTitleLabel";
        catalogTitleLabel.Size = new Size(1, 28);
        catalogTitleLabel.TabIndex = 119;
        catalogTitleLabel.Text = "Choose a report";
        catalogTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // catalogUpdatedLabel
        // 
        catalogUpdatedLabel.AutoEllipsis = true;
        catalogUpdatedLabel.Dock = DockStyle.Fill;
        catalogUpdatedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogUpdatedLabel.Location = new Point(-215, 6);
        catalogUpdatedLabel.Name = "catalogUpdatedLabel";
        catalogUpdatedLabel.Size = new Size(304, 28);
        catalogUpdatedLabel.TabIndex = 121;
        catalogUpdatedLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // catalogAppliedLabel
        // 
        catalogAppliedLabel.AutoEllipsis = true;
        catalogMetadataLayout.SetColumnSpan(catalogAppliedLabel, 2);
        catalogAppliedLabel.Dock = DockStyle.Fill;
        catalogAppliedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogAppliedLabel.Location = new Point(17, 34);
        catalogAppliedLabel.Name = "catalogAppliedLabel";
        catalogAppliedLabel.Size = new Size(72, 28);
        catalogAppliedLabel.TabIndex = 120;
        catalogAppliedLabel.Text = "No applied report";
        catalogAppliedLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // catalogGrid
        // 
        catalogGrid.AllowUserToAddRows = false;
        catalogGrid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle10.BackColor = Color.FromArgb(251, 253, 255);
        catalogGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
        catalogGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        catalogGrid.BackgroundColor = Color.White;
        catalogGrid.BorderStyle = BorderStyle.None;
        catalogGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        catalogGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle11.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle11.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle11.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle11.Padding = new Padding(12, 9, 12, 9);
        dataGridViewCellStyle11.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle11.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle11.WrapMode = DataGridViewTriState.True;
        catalogGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
        catalogGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle12.BackColor = SystemColors.Window;
        dataGridViewCellStyle12.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle12.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle12.Padding = new Padding(12, 7, 12, 7);
        dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle12.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle12.WrapMode = DataGridViewTriState.True;
        catalogGrid.DefaultCellStyle = dataGridViewCellStyle12;
        catalogGrid.Dock = DockStyle.Fill;
        catalogGrid.EnableHeadersVisualStyles = false;
        catalogGrid.GridColor = Color.FromArgb(237, 242, 247);
        catalogGrid.Location = new Point(3, 261);
        catalogGrid.MultiSelect = false;
        catalogGrid.Name = "catalogGrid";
        catalogGrid.ReadOnly = true;
        catalogGrid.RowHeadersVisible = false;
        catalogGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        catalogGrid.Size = new Size(100, 1);
        catalogGrid.TabIndex = 122;
        catalogGrid.VirtualMode = true;
        catalogGrid.CellFormatting += grid_CellFormatting;
        catalogGrid.CellValueNeeded += grid_CellValueNeeded;
        catalogGrid.CurrentCellChanged += grid_CurrentCellChanged;
        // 
        // catalogDetailsTextBox
        // 
        catalogDetailsTextBox.AccessibleName = "Selected cell full value";
        catalogDetailsTextBox.BackColor = Color.White;
        catalogDetailsTextBox.Dock = DockStyle.Fill;
        catalogDetailsTextBox.Location = new Point(3, -66);
        catalogDetailsTextBox.Multiline = true;
        catalogDetailsTextBox.Name = "catalogDetailsTextBox";
        catalogDetailsTextBox.ReadOnly = true;
        catalogDetailsTextBox.ScrollBars = ScrollBars.Vertical;
        catalogDetailsTextBox.Size = new Size(100, 1);
        catalogDetailsTextBox.TabIndex = 123;
        catalogDetailsTextBox.Visible = false;
        // 
        // catalogFooterLayout
        // 
        catalogFooterLayout.ColumnCount = 5;
        catalogFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        catalogFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        catalogFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        catalogFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        catalogFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        catalogFooterLayout.Controls.Add(catalogCountLabel, 0, 0);
        catalogFooterLayout.Controls.Add(catalogDetailsButton, 1, 0);
        catalogFooterLayout.Controls.Add(catalogPreviousButton, 2, 0);
        catalogFooterLayout.Controls.Add(catalogPageLabel, 3, 0);
        catalogFooterLayout.Controls.Add(catalogNextButton, 4, 0);
        catalogFooterLayout.Dock = DockStyle.Fill;
        catalogFooterLayout.Location = new Point(3, -66);
        catalogFooterLayout.Name = "catalogFooterLayout";
        catalogFooterLayout.RowCount = 1;
        catalogFooterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        catalogFooterLayout.Size = new Size(100, 38);
        catalogFooterLayout.TabIndex = 124;
        // 
        // catalogCountLabel
        // 
        catalogCountLabel.Dock = DockStyle.Fill;
        catalogCountLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        catalogCountLabel.ForeColor = Color.FromArgb(15, 39, 68);
        catalogCountLabel.Location = new Point(3, 0);
        catalogCountLabel.Name = "catalogCountLabel";
        catalogCountLabel.Size = new Size(1, 38);
        catalogCountLabel.TabIndex = 125;
        catalogCountLabel.Text = "No report loaded";
        catalogCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // catalogDetailsButton
        // 
        catalogDetailsButton.BackColor = Color.White;
        catalogDetailsButton.Dock = DockStyle.Fill;
        catalogDetailsButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        catalogDetailsButton.FlatStyle = FlatStyle.Flat;
        catalogDetailsButton.ForeColor = Color.FromArgb(15, 39, 68);
        catalogDetailsButton.Location = new Point(-351, 5);
        catalogDetailsButton.Margin = new Padding(4, 5, 4, 5);
        catalogDetailsButton.Name = "catalogDetailsButton";
        catalogDetailsButton.Size = new Size(147, 28);
        catalogDetailsButton.TabIndex = 126;
        catalogDetailsButton.Text = "View full cell text";
        catalogDetailsButton.UseVisualStyleBackColor = false;
        catalogDetailsButton.Click += detailsButton_Click;
        // 
        // catalogPreviousButton
        // 
        catalogPreviousButton.BackColor = Color.White;
        catalogPreviousButton.Dock = DockStyle.Fill;
        catalogPreviousButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        catalogPreviousButton.FlatStyle = FlatStyle.Flat;
        catalogPreviousButton.ForeColor = Color.FromArgb(15, 39, 68);
        catalogPreviousButton.Location = new Point(-196, 5);
        catalogPreviousButton.Margin = new Padding(4, 5, 4, 5);
        catalogPreviousButton.Name = "catalogPreviousButton";
        catalogPreviousButton.Size = new Size(90, 28);
        catalogPreviousButton.TabIndex = 127;
        catalogPreviousButton.Text = "Previous";
        catalogPreviousButton.UseVisualStyleBackColor = false;
        catalogPreviousButton.Click += previousButton_Click;
        // 
        // catalogPageLabel
        // 
        catalogPageLabel.Dock = DockStyle.Fill;
        catalogPageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogPageLabel.Location = new Point(-99, 0);
        catalogPageLabel.Name = "catalogPageLabel";
        catalogPageLabel.Size = new Size(108, 38);
        catalogPageLabel.TabIndex = 129;
        catalogPageLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // catalogNextButton
        // 
        catalogNextButton.BackColor = Color.White;
        catalogNextButton.Dock = DockStyle.Fill;
        catalogNextButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        catalogNextButton.FlatStyle = FlatStyle.Flat;
        catalogNextButton.ForeColor = Color.FromArgb(15, 39, 68);
        catalogNextButton.Location = new Point(16, 5);
        catalogNextButton.Margin = new Padding(4, 5, 4, 5);
        catalogNextButton.Name = "catalogNextButton";
        catalogNextButton.Size = new Size(80, 28);
        catalogNextButton.TabIndex = 128;
        catalogNextButton.Text = "Next";
        catalogNextButton.UseVisualStyleBackColor = false;
        catalogNextButton.Click += nextButton_Click;
        // 
        // catalogStatusLabel
        // 
        catalogStatusLabel.AutoEllipsis = true;
        catalogStatusLabel.Dock = DockStyle.Fill;
        catalogStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        catalogStatusLabel.Location = new Point(3, -25);
        catalogStatusLabel.Name = "catalogStatusLabel";
        catalogStatusLabel.Size = new Size(100, 26);
        catalogStatusLabel.TabIndex = 130;
        catalogStatusLabel.Text = "Reports are read-only · Export includes all applied matching rows.";
        catalogStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chargesTab
        // 
        chargesTab.BackColor = Color.FromArgb(244, 247, 250);
        chargesTab.Controls.Add(chargesLayout);
        chargesTab.Location = new Point(4, 42);
        chargesTab.Name = "chargesTab";
        chargesTab.Padding = new Padding(14, 12, 14, 10);
        chargesTab.Size = new Size(134, 0);
        chargesTab.TabIndex = 148;
        chargesTab.Text = "Driver Violations";
        // 
        // chargesLayout
        // 
        chargesLayout.BackColor = Color.FromArgb(244, 247, 250);
        chargesLayout.ColumnCount = 1;
        chargesLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chargesLayout.Controls.Add(chargesFiltersLayout, 0, 0);
        chargesLayout.Controls.Add(chargesActionsLayout, 0, 1);
        chargesLayout.Controls.Add(chargesMetadataLayout, 0, 2);
        chargesLayout.Controls.Add(chargesGrid, 0, 3);
        chargesLayout.Controls.Add(chargesDetailsTextBox, 0, 4);
        chargesLayout.Controls.Add(chargesFooterLayout, 0, 5);
        chargesLayout.Controls.Add(chargesStatusLabel, 0, 6);
        chargesLayout.Dock = DockStyle.Fill;
        chargesLayout.Location = new Point(14, 12);
        chargesLayout.Name = "chargesLayout";
        chargesLayout.RowCount = 7;
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 134F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        chargesLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        chargesLayout.Size = new Size(106, 0);
        chargesLayout.TabIndex = 149;
        // 
        // chargesFiltersLayout
        // 
        chargesFiltersLayout.AutoScroll = true;
        chargesFiltersLayout.BackColor = Color.White;
        chargesFiltersLayout.Controls.Add(chargesReportPanel);
        chargesFiltersLayout.Controls.Add(chargesSearchPanel);
        chargesFiltersLayout.Controls.Add(chargesFindPanel);
        chargesFiltersLayout.Controls.Add(chargesDriverPanel);
        chargesFiltersLayout.Controls.Add(chargesFromDatePanel);
        chargesFiltersLayout.Controls.Add(chargesThroughDatePanel);
        chargesFiltersLayout.Controls.Add(chargesBarangayPanel);
        chargesFiltersLayout.Controls.Add(chargesStreetPanel);
        chargesFiltersLayout.Dock = DockStyle.Fill;
        chargesFiltersLayout.Location = new Point(0, 0);
        chargesFiltersLayout.Margin = new Padding(0);
        chargesFiltersLayout.Name = "chargesFiltersLayout";
        chargesFiltersLayout.Padding = new Padding(12, 8, 12, 2);
        chargesFiltersLayout.Size = new Size(106, 134);
        chargesFiltersLayout.TabIndex = 150;
        // 
        // chargesReportPanel
        // 
        chargesReportPanel.BackColor = Color.White;
        chargesReportPanel.Controls.Add(chargesReportLabel);
        chargesReportPanel.Controls.Add(chargesReportComboBox);
        chargesReportPanel.Location = new Point(12, 8);
        chargesReportPanel.Margin = new Padding(0, 0, 12, 2);
        chargesReportPanel.Name = "chargesReportPanel";
        chargesReportPanel.Size = new Size(260, 56);
        chargesReportPanel.TabIndex = 170;
        // 
        // chargesReportLabel
        // 
        chargesReportLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        chargesReportLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesReportLabel.Location = new Point(0, 0);
        chargesReportLabel.Name = "chargesReportLabel";
        chargesReportLabel.Size = new Size(260, 20);
        chargesReportLabel.TabIndex = 171;
        chargesReportLabel.Text = "REPORT";
        // 
        // chargesReportComboBox
        // 
        chargesReportComboBox.AccessibleName = "Report";
        chargesReportComboBox.BackColor = Color.FromArgb(248, 250, 252);
        chargesReportComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        chargesReportComboBox.DropDownWidth = 400;
        chargesReportComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        chargesReportComboBox.Location = new Point(0, 22);
        chargesReportComboBox.Name = "chargesReportComboBox";
        chargesReportComboBox.Size = new Size(255, 25);
        chargesReportComboBox.TabIndex = 172;
        chargesReportComboBox.SelectedIndexChanged += reportComboBox_SelectedIndexChanged;
        // 
        // chargesSearchPanel
        // 
        chargesSearchPanel.BackColor = Color.White;
        chargesSearchPanel.Controls.Add(chargesSearchLabel);
        chargesSearchPanel.Controls.Add(chargesSearchTextBox);
        chargesSearchPanel.Location = new Point(12, 66);
        chargesSearchPanel.Margin = new Padding(0, 0, 12, 2);
        chargesSearchPanel.Name = "chargesSearchPanel";
        chargesSearchPanel.Size = new Size(230, 56);
        chargesSearchPanel.TabIndex = 173;
        // 
        // chargesSearchLabel
        // 
        chargesSearchLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        chargesSearchLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesSearchLabel.Location = new Point(0, 0);
        chargesSearchLabel.Name = "chargesSearchLabel";
        chargesSearchLabel.Size = new Size(230, 20);
        chargesSearchLabel.TabIndex = 174;
        chargesSearchLabel.Text = "SEARCH";
        // 
        // chargesSearchTextBox
        // 
        chargesSearchTextBox.AccessibleName = "Search";
        chargesSearchTextBox.BackColor = Color.FromArgb(248, 250, 252);
        chargesSearchTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        chargesSearchTextBox.Location = new Point(0, 22);
        chargesSearchTextBox.MaxLength = 150;
        chargesSearchTextBox.Name = "chargesSearchTextBox";
        chargesSearchTextBox.Size = new Size(225, 24);
        chargesSearchTextBox.TabIndex = 175;
        chargesSearchTextBox.TextChanged += inputs_Changed;
        chargesSearchTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // chargesFindPanel
        // 
        chargesFindPanel.BackColor = Color.White;
        chargesFindPanel.Controls.Add(chargesFindDriverButton);
        chargesFindPanel.Controls.Add(chargesClearDriverButton);
        chargesFindPanel.Location = new Point(12, 124);
        chargesFindPanel.Margin = new Padding(0, 0, 12, 2);
        chargesFindPanel.Name = "chargesFindPanel";
        chargesFindPanel.Size = new Size(192, 56);
        chargesFindPanel.TabIndex = 176;
        // 
        // chargesFindDriverButton
        // 
        chargesFindDriverButton.BackColor = Color.White;
        chargesFindDriverButton.Cursor = Cursors.Hand;
        chargesFindDriverButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        chargesFindDriverButton.FlatStyle = FlatStyle.Flat;
        chargesFindDriverButton.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        chargesFindDriverButton.ForeColor = Color.FromArgb(15, 39, 68);
        chargesFindDriverButton.Location = new Point(0, 22);
        chargesFindDriverButton.Name = "chargesFindDriverButton";
        chargesFindDriverButton.Size = new Size(106, 28);
        chargesFindDriverButton.TabIndex = 177;
        chargesFindDriverButton.Text = "Find Driver";
        chargesFindDriverButton.UseVisualStyleBackColor = false;
        chargesFindDriverButton.Click += findDriverButton_Click;
        // 
        // chargesClearDriverButton
        // 
        chargesClearDriverButton.BackColor = Color.FromArgb(244, 247, 250);
        chargesClearDriverButton.Cursor = Cursors.Hand;
        chargesClearDriverButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        chargesClearDriverButton.FlatStyle = FlatStyle.Flat;
        chargesClearDriverButton.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
        chargesClearDriverButton.ForeColor = Color.FromArgb(51, 65, 85);
        chargesClearDriverButton.Location = new Point(112, 22);
        chargesClearDriverButton.Name = "chargesClearDriverButton";
        chargesClearDriverButton.Size = new Size(72, 28);
        chargesClearDriverButton.TabIndex = 178;
        chargesClearDriverButton.Text = "Clear";
        chargesClearDriverButton.UseVisualStyleBackColor = false;
        chargesClearDriverButton.Click += clearDriverButton_Click;
        // 
        // chargesDriverPanel
        // 
        chargesDriverPanel.BackColor = Color.White;
        chargesDriverPanel.Controls.Add(chargesDriverLabel);
        chargesDriverPanel.Controls.Add(chargesDriverComboBox);
        chargesDriverPanel.Location = new Point(12, 182);
        chargesDriverPanel.Margin = new Padding(0, 0, 12, 2);
        chargesDriverPanel.Name = "chargesDriverPanel";
        chargesDriverPanel.Size = new Size(330, 56);
        chargesDriverPanel.TabIndex = 179;
        // 
        // chargesDriverLabel
        // 
        chargesDriverLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        chargesDriverLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesDriverLabel.Location = new Point(0, 0);
        chargesDriverLabel.Name = "chargesDriverLabel";
        chargesDriverLabel.Size = new Size(330, 20);
        chargesDriverLabel.TabIndex = 180;
        chargesDriverLabel.Text = "SELECTED DRIVER";
        // 
        // chargesDriverComboBox
        // 
        chargesDriverComboBox.AccessibleName = "Selected driver";
        chargesDriverComboBox.BackColor = Color.FromArgb(248, 250, 252);
        chargesDriverComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        chargesDriverComboBox.DropDownWidth = 400;
        chargesDriverComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        chargesDriverComboBox.Location = new Point(0, 22);
        chargesDriverComboBox.Name = "chargesDriverComboBox";
        chargesDriverComboBox.Size = new Size(325, 25);
        chargesDriverComboBox.TabIndex = 181;
        chargesDriverComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // chargesFromDatePanel
        // 
        chargesFromDatePanel.BackColor = Color.White;
        chargesFromDatePanel.Controls.Add(chargesFromDateLabel);
        chargesFromDatePanel.Controls.Add(chargesFromDatePicker);
        chargesFromDatePanel.Location = new Point(12, 240);
        chargesFromDatePanel.Margin = new Padding(0, 0, 12, 2);
        chargesFromDatePanel.Name = "chargesFromDatePanel";
        chargesFromDatePanel.Size = new Size(170, 56);
        chargesFromDatePanel.TabIndex = 182;
        // 
        // chargesFromDateLabel
        // 
        chargesFromDateLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        chargesFromDateLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesFromDateLabel.Location = new Point(0, 0);
        chargesFromDateLabel.Name = "chargesFromDateLabel";
        chargesFromDateLabel.Size = new Size(170, 20);
        chargesFromDateLabel.TabIndex = 183;
        chargesFromDateLabel.Text = "INCIDENT DATE FROM";
        // 
        // chargesFromDatePicker
        // 
        chargesFromDatePicker.AccessibleName = "Incident date from";
        chargesFromDatePicker.CustomFormat = "dd MMM yyyy";
        chargesFromDatePicker.Format = DateTimePickerFormat.Custom;
        chargesFromDatePicker.Location = new Point(0, 22);
        chargesFromDatePicker.Name = "chargesFromDatePicker";
        chargesFromDatePicker.ShowCheckBox = true;
        chargesFromDatePicker.Size = new Size(165, 24);
        chargesFromDatePicker.TabIndex = 184;
        chargesFromDatePicker.ValueChanged += inputs_Changed;
        // 
        // chargesThroughDatePanel
        // 
        chargesThroughDatePanel.BackColor = Color.White;
        chargesThroughDatePanel.Controls.Add(chargesThroughDateLabel);
        chargesThroughDatePanel.Controls.Add(chargesThroughDatePicker);
        chargesThroughDatePanel.Location = new Point(12, 298);
        chargesThroughDatePanel.Margin = new Padding(0, 0, 12, 2);
        chargesThroughDatePanel.Name = "chargesThroughDatePanel";
        chargesThroughDatePanel.Size = new Size(170, 56);
        chargesThroughDatePanel.TabIndex = 185;
        // 
        // chargesThroughDateLabel
        // 
        chargesThroughDateLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        chargesThroughDateLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesThroughDateLabel.Location = new Point(0, 0);
        chargesThroughDateLabel.Name = "chargesThroughDateLabel";
        chargesThroughDateLabel.Size = new Size(170, 20);
        chargesThroughDateLabel.TabIndex = 186;
        chargesThroughDateLabel.Text = "INCIDENT DATE THROUGH";
        // 
        // chargesThroughDatePicker
        // 
        chargesThroughDatePicker.AccessibleName = "Incident date through";
        chargesThroughDatePicker.CustomFormat = "dd MMM yyyy";
        chargesThroughDatePicker.Format = DateTimePickerFormat.Custom;
        chargesThroughDatePicker.Location = new Point(0, 22);
        chargesThroughDatePicker.Name = "chargesThroughDatePicker";
        chargesThroughDatePicker.ShowCheckBox = true;
        chargesThroughDatePicker.Size = new Size(165, 24);
        chargesThroughDatePicker.TabIndex = 187;
        chargesThroughDatePicker.ValueChanged += inputs_Changed;
        // 
        // chargesBarangayPanel
        // 
        chargesBarangayPanel.BackColor = Color.White;
        chargesBarangayPanel.Controls.Add(chargesBarangayLabel);
        chargesBarangayPanel.Controls.Add(chargesBarangayComboBox);
        chargesBarangayPanel.Location = new Point(12, 356);
        chargesBarangayPanel.Margin = new Padding(0, 0, 12, 2);
        chargesBarangayPanel.Name = "chargesBarangayPanel";
        chargesBarangayPanel.Size = new Size(175, 56);
        chargesBarangayPanel.TabIndex = 188;
        // 
        // chargesBarangayLabel
        // 
        chargesBarangayLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        chargesBarangayLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesBarangayLabel.Location = new Point(0, 0);
        chargesBarangayLabel.Name = "chargesBarangayLabel";
        chargesBarangayLabel.Size = new Size(175, 20);
        chargesBarangayLabel.TabIndex = 189;
        chargesBarangayLabel.Text = "MANILA BARANGAY";
        // 
        // chargesBarangayComboBox
        // 
        chargesBarangayComboBox.AccessibleName = "Manila barangay";
        chargesBarangayComboBox.BackColor = Color.FromArgb(248, 250, 252);
        chargesBarangayComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        chargesBarangayComboBox.DropDownWidth = 400;
        chargesBarangayComboBox.ForeColor = Color.FromArgb(15, 39, 68);
        chargesBarangayComboBox.Location = new Point(0, 22);
        chargesBarangayComboBox.Name = "chargesBarangayComboBox";
        chargesBarangayComboBox.Size = new Size(170, 25);
        chargesBarangayComboBox.TabIndex = 190;
        chargesBarangayComboBox.SelectedIndexChanged += inputs_Changed;
        // 
        // chargesStreetPanel
        // 
        chargesStreetPanel.BackColor = Color.White;
        chargesStreetPanel.Controls.Add(chargesStreetLabel);
        chargesStreetPanel.Controls.Add(chargesStreetTextBox);
        chargesStreetPanel.Location = new Point(12, 414);
        chargesStreetPanel.Margin = new Padding(0, 0, 12, 2);
        chargesStreetPanel.Name = "chargesStreetPanel";
        chargesStreetPanel.Size = new Size(230, 56);
        chargesStreetPanel.TabIndex = 191;
        // 
        // chargesStreetLabel
        // 
        chargesStreetLabel.Font = new Font("Segoe UI Semibold", 7.5F, FontStyle.Bold);
        chargesStreetLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesStreetLabel.Location = new Point(0, 0);
        chargesStreetLabel.Name = "chargesStreetLabel";
        chargesStreetLabel.Size = new Size(230, 20);
        chargesStreetLabel.TabIndex = 192;
        chargesStreetLabel.Text = "STREET / ROAD / LANDMARK";
        // 
        // chargesStreetTextBox
        // 
        chargesStreetTextBox.AccessibleName = "Street / road / landmark";
        chargesStreetTextBox.BackColor = Color.FromArgb(248, 250, 252);
        chargesStreetTextBox.ForeColor = Color.FromArgb(15, 39, 68);
        chargesStreetTextBox.Location = new Point(0, 22);
        chargesStreetTextBox.MaxLength = 200;
        chargesStreetTextBox.Name = "chargesStreetTextBox";
        chargesStreetTextBox.Size = new Size(225, 24);
        chargesStreetTextBox.TabIndex = 193;
        chargesStreetTextBox.TextChanged += inputs_Changed;
        chargesStreetTextBox.KeyDown += searchTextBox_KeyDown;
        // 
        // chargesActionsLayout
        // 
        chargesActionsLayout.BackColor = Color.White;
        chargesActionsLayout.ColumnCount = 2;
        chargesActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chargesActionsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        chargesActionsLayout.Controls.Add(chargesActionButtons, 0, 0);
        chargesActionsLayout.Controls.Add(chargesExportButton, 1, 0);
        chargesActionsLayout.Dock = DockStyle.Fill;
        chargesActionsLayout.Location = new Point(0, 134);
        chargesActionsLayout.Margin = new Padding(0, 0, 0, 8);
        chargesActionsLayout.Name = "chargesActionsLayout";
        chargesActionsLayout.Padding = new Padding(12, 6, 12, 6);
        chargesActionsLayout.RowCount = 1;
        chargesActionsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chargesActionsLayout.Size = new Size(106, 50);
        chargesActionsLayout.TabIndex = 151;
        // 
        // chargesActionButtons
        // 
        chargesActionButtons.Anchor = AnchorStyles.Left;
        chargesActionButtons.AutoSize = true;
        chargesActionButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        chargesActionButtons.BackColor = Color.White;
        chargesActionButtons.Controls.Add(chargesApplyButton);
        chargesActionButtons.Controls.Add(chargesResetButton);
        chargesActionButtons.Controls.Add(chargesCancelButton);
        chargesActionButtons.Location = new Point(12, 8);
        chargesActionButtons.Margin = new Padding(0);
        chargesActionButtons.Name = "chargesActionButtons";
        chargesActionButtons.Size = new Size(1, 34);
        chargesActionButtons.TabIndex = 152;
        chargesActionButtons.WrapContents = false;
        // 
        // chargesApplyButton
        // 
        chargesApplyButton.BackColor = Color.FromArgb(15, 39, 68);
        chargesApplyButton.Cursor = Cursors.Hand;
        chargesApplyButton.FlatAppearance.BorderColor = Color.FromArgb(15, 39, 68);
        chargesApplyButton.FlatStyle = FlatStyle.Flat;
        chargesApplyButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        chargesApplyButton.ForeColor = Color.White;
        chargesApplyButton.Location = new Point(0, 0);
        chargesApplyButton.Margin = new Padding(0, 0, 8, 0);
        chargesApplyButton.Name = "chargesApplyButton";
        chargesApplyButton.Size = new Size(128, 34);
        chargesApplyButton.TabIndex = 153;
        chargesApplyButton.Text = "Apply Filters";
        chargesApplyButton.UseVisualStyleBackColor = false;
        chargesApplyButton.Click += applyButton_Click;
        // 
        // chargesResetButton
        // 
        chargesResetButton.BackColor = Color.White;
        chargesResetButton.Cursor = Cursors.Hand;
        chargesResetButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        chargesResetButton.FlatStyle = FlatStyle.Flat;
        chargesResetButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        chargesResetButton.ForeColor = Color.FromArgb(15, 39, 68);
        chargesResetButton.Location = new Point(136, 0);
        chargesResetButton.Margin = new Padding(0, 0, 8, 0);
        chargesResetButton.Name = "chargesResetButton";
        chargesResetButton.Size = new Size(100, 34);
        chargesResetButton.TabIndex = 154;
        chargesResetButton.Text = "Reset";
        chargesResetButton.UseVisualStyleBackColor = false;
        chargesResetButton.Click += resetButton_Click;
        // 
        // chargesCancelButton
        // 
        chargesCancelButton.BackColor = Color.FromArgb(185, 28, 28);
        chargesCancelButton.Cursor = Cursors.Hand;
        chargesCancelButton.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
        chargesCancelButton.FlatStyle = FlatStyle.Flat;
        chargesCancelButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        chargesCancelButton.ForeColor = Color.White;
        chargesCancelButton.Location = new Point(244, 0);
        chargesCancelButton.Margin = new Padding(0);
        chargesCancelButton.Name = "chargesCancelButton";
        chargesCancelButton.Size = new Size(134, 34);
        chargesCancelButton.TabIndex = 155;
        chargesCancelButton.Text = "Cancel Loading";
        chargesCancelButton.UseVisualStyleBackColor = false;
        chargesCancelButton.Visible = false;
        chargesCancelButton.Click += cancelButton_Click;
        // 
        // chargesExportButton
        // 
        chargesExportButton.Anchor = AnchorStyles.Right;
        chargesExportButton.BackColor = Color.White;
        chargesExportButton.Enabled = false;
        chargesExportButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        chargesExportButton.FlatStyle = FlatStyle.Flat;
        chargesExportButton.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        chargesExportButton.ForeColor = Color.FromArgb(15, 39, 68);
        chargesExportButton.Location = new Point(-42, 8);
        chargesExportButton.Margin = new Padding(0);
        chargesExportButton.Name = "chargesExportButton";
        chargesExportButton.Size = new Size(136, 34);
        chargesExportButton.TabIndex = 156;
        chargesExportButton.Text = "Export PDF";
        chargesExportButton.UseVisualStyleBackColor = false;
        // 
        // chargesMetadataLayout
        // 
        chargesMetadataLayout.BackColor = Color.White;
        chargesMetadataLayout.ColumnCount = 2;
        chargesMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chargesMetadataLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 310F));
        chargesMetadataLayout.Controls.Add(chargesTitleLabel, 0, 0);
        chargesMetadataLayout.Controls.Add(chargesUpdatedLabel, 1, 0);
        chargesMetadataLayout.Controls.Add(chargesAppliedLabel, 0, 1);
        chargesMetadataLayout.Dock = DockStyle.Fill;
        chargesMetadataLayout.Location = new Point(0, 192);
        chargesMetadataLayout.Margin = new Padding(0);
        chargesMetadataLayout.Name = "chargesMetadataLayout";
        chargesMetadataLayout.Padding = new Padding(14, 6, 14, 4);
        chargesMetadataLayout.RowCount = 2;
        chargesMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        chargesMetadataLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chargesMetadataLayout.Size = new Size(106, 66);
        chargesMetadataLayout.TabIndex = 157;
        // 
        // chargesTitleLabel
        // 
        chargesTitleLabel.AutoEllipsis = true;
        chargesTitleLabel.Dock = DockStyle.Fill;
        chargesTitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        chargesTitleLabel.ForeColor = Color.FromArgb(15, 39, 68);
        chargesTitleLabel.Location = new Point(17, 6);
        chargesTitleLabel.Name = "chargesTitleLabel";
        chargesTitleLabel.Size = new Size(1, 28);
        chargesTitleLabel.TabIndex = 158;
        chargesTitleLabel.Text = "Choose a report";
        chargesTitleLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chargesUpdatedLabel
        // 
        chargesUpdatedLabel.AutoEllipsis = true;
        chargesUpdatedLabel.Dock = DockStyle.Fill;
        chargesUpdatedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesUpdatedLabel.Location = new Point(-215, 6);
        chargesUpdatedLabel.Name = "chargesUpdatedLabel";
        chargesUpdatedLabel.Size = new Size(304, 28);
        chargesUpdatedLabel.TabIndex = 160;
        chargesUpdatedLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // chargesAppliedLabel
        // 
        chargesAppliedLabel.AutoEllipsis = true;
        chargesMetadataLayout.SetColumnSpan(chargesAppliedLabel, 2);
        chargesAppliedLabel.Dock = DockStyle.Fill;
        chargesAppliedLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesAppliedLabel.Location = new Point(17, 34);
        chargesAppliedLabel.Name = "chargesAppliedLabel";
        chargesAppliedLabel.Size = new Size(72, 28);
        chargesAppliedLabel.TabIndex = 159;
        chargesAppliedLabel.Text = "No applied report";
        chargesAppliedLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chargesGrid
        // 
        chargesGrid.AllowUserToAddRows = false;
        chargesGrid.AllowUserToDeleteRows = false;
        dataGridViewCellStyle13.BackColor = Color.FromArgb(251, 253, 255);
        chargesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle13;
        chargesGrid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        chargesGrid.BackgroundColor = Color.White;
        chargesGrid.BorderStyle = BorderStyle.None;
        chargesGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        chargesGrid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle14.BackColor = Color.FromArgb(248, 250, 252);
        dataGridViewCellStyle14.Font = new Font("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        dataGridViewCellStyle14.ForeColor = Color.FromArgb(82, 102, 122);
        dataGridViewCellStyle14.Padding = new Padding(12, 9, 12, 9);
        dataGridViewCellStyle14.SelectionBackColor = SystemColors.Highlight;
        dataGridViewCellStyle14.SelectionForeColor = SystemColors.HighlightText;
        dataGridViewCellStyle14.WrapMode = DataGridViewTriState.True;
        chargesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle14;
        chargesGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewCellStyle15.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle15.BackColor = SystemColors.Window;
        dataGridViewCellStyle15.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        dataGridViewCellStyle15.ForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle15.Padding = new Padding(12, 7, 12, 7);
        dataGridViewCellStyle15.SelectionBackColor = Color.FromArgb(235, 241, 246);
        dataGridViewCellStyle15.SelectionForeColor = Color.FromArgb(15, 39, 68);
        dataGridViewCellStyle15.WrapMode = DataGridViewTriState.True;
        chargesGrid.DefaultCellStyle = dataGridViewCellStyle15;
        chargesGrid.Dock = DockStyle.Fill;
        chargesGrid.EnableHeadersVisualStyles = false;
        chargesGrid.GridColor = Color.FromArgb(237, 242, 247);
        chargesGrid.Location = new Point(3, 261);
        chargesGrid.MultiSelect = false;
        chargesGrid.Name = "chargesGrid";
        chargesGrid.ReadOnly = true;
        chargesGrid.RowHeadersVisible = false;
        chargesGrid.SelectionMode = DataGridViewSelectionMode.CellSelect;
        chargesGrid.Size = new Size(100, 1);
        chargesGrid.TabIndex = 161;
        chargesGrid.VirtualMode = true;
        chargesGrid.CellFormatting += grid_CellFormatting;
        chargesGrid.CellValueNeeded += grid_CellValueNeeded;
        chargesGrid.CurrentCellChanged += grid_CurrentCellChanged;
        // 
        // chargesDetailsTextBox
        // 
        chargesDetailsTextBox.AccessibleName = "Selected cell full value";
        chargesDetailsTextBox.BackColor = Color.White;
        chargesDetailsTextBox.Dock = DockStyle.Fill;
        chargesDetailsTextBox.Location = new Point(3, -66);
        chargesDetailsTextBox.Multiline = true;
        chargesDetailsTextBox.Name = "chargesDetailsTextBox";
        chargesDetailsTextBox.ReadOnly = true;
        chargesDetailsTextBox.ScrollBars = ScrollBars.Vertical;
        chargesDetailsTextBox.Size = new Size(100, 1);
        chargesDetailsTextBox.TabIndex = 162;
        chargesDetailsTextBox.Visible = false;
        // 
        // chargesFooterLayout
        // 
        chargesFooterLayout.ColumnCount = 5;
        chargesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        chargesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        chargesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        chargesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        chargesFooterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 88F));
        chargesFooterLayout.Controls.Add(chargesCountLabel, 0, 0);
        chargesFooterLayout.Controls.Add(chargesDetailsButton, 1, 0);
        chargesFooterLayout.Controls.Add(chargesPreviousButton, 2, 0);
        chargesFooterLayout.Controls.Add(chargesPageLabel, 3, 0);
        chargesFooterLayout.Controls.Add(chargesNextButton, 4, 0);
        chargesFooterLayout.Dock = DockStyle.Fill;
        chargesFooterLayout.Location = new Point(3, -66);
        chargesFooterLayout.Name = "chargesFooterLayout";
        chargesFooterLayout.RowCount = 1;
        chargesFooterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        chargesFooterLayout.Size = new Size(100, 38);
        chargesFooterLayout.TabIndex = 163;
        // 
        // chargesCountLabel
        // 
        chargesCountLabel.Dock = DockStyle.Fill;
        chargesCountLabel.Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold);
        chargesCountLabel.ForeColor = Color.FromArgb(15, 39, 68);
        chargesCountLabel.Location = new Point(3, 0);
        chargesCountLabel.Name = "chargesCountLabel";
        chargesCountLabel.Size = new Size(1, 38);
        chargesCountLabel.TabIndex = 164;
        chargesCountLabel.Text = "No report loaded";
        chargesCountLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // chargesDetailsButton
        // 
        chargesDetailsButton.BackColor = Color.White;
        chargesDetailsButton.Dock = DockStyle.Fill;
        chargesDetailsButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        chargesDetailsButton.FlatStyle = FlatStyle.Flat;
        chargesDetailsButton.ForeColor = Color.FromArgb(15, 39, 68);
        chargesDetailsButton.Location = new Point(-351, 5);
        chargesDetailsButton.Margin = new Padding(4, 5, 4, 5);
        chargesDetailsButton.Name = "chargesDetailsButton";
        chargesDetailsButton.Size = new Size(147, 28);
        chargesDetailsButton.TabIndex = 165;
        chargesDetailsButton.Text = "View full cell text";
        chargesDetailsButton.UseVisualStyleBackColor = false;
        chargesDetailsButton.Click += detailsButton_Click;
        // 
        // chargesPreviousButton
        // 
        chargesPreviousButton.BackColor = Color.White;
        chargesPreviousButton.Dock = DockStyle.Fill;
        chargesPreviousButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        chargesPreviousButton.FlatStyle = FlatStyle.Flat;
        chargesPreviousButton.ForeColor = Color.FromArgb(15, 39, 68);
        chargesPreviousButton.Location = new Point(-196, 5);
        chargesPreviousButton.Margin = new Padding(4, 5, 4, 5);
        chargesPreviousButton.Name = "chargesPreviousButton";
        chargesPreviousButton.Size = new Size(90, 28);
        chargesPreviousButton.TabIndex = 166;
        chargesPreviousButton.Text = "Previous";
        chargesPreviousButton.UseVisualStyleBackColor = false;
        chargesPreviousButton.Click += previousButton_Click;
        // 
        // chargesPageLabel
        // 
        chargesPageLabel.Dock = DockStyle.Fill;
        chargesPageLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesPageLabel.Location = new Point(-99, 0);
        chargesPageLabel.Name = "chargesPageLabel";
        chargesPageLabel.Size = new Size(108, 38);
        chargesPageLabel.TabIndex = 168;
        chargesPageLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // chargesNextButton
        // 
        chargesNextButton.BackColor = Color.White;
        chargesNextButton.Dock = DockStyle.Fill;
        chargesNextButton.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
        chargesNextButton.FlatStyle = FlatStyle.Flat;
        chargesNextButton.ForeColor = Color.FromArgb(15, 39, 68);
        chargesNextButton.Location = new Point(16, 5);
        chargesNextButton.Margin = new Padding(4, 5, 4, 5);
        chargesNextButton.Name = "chargesNextButton";
        chargesNextButton.Size = new Size(80, 28);
        chargesNextButton.TabIndex = 167;
        chargesNextButton.Text = "Next";
        chargesNextButton.UseVisualStyleBackColor = false;
        chargesNextButton.Click += nextButton_Click;
        // 
        // chargesStatusLabel
        // 
        chargesStatusLabel.AutoEllipsis = true;
        chargesStatusLabel.Dock = DockStyle.Fill;
        chargesStatusLabel.ForeColor = Color.FromArgb(82, 102, 122);
        chargesStatusLabel.Location = new Point(3, -25);
        chargesStatusLabel.Name = "chargesStatusLabel";
        chargesStatusLabel.Size = new Size(100, 26);
        chargesStatusLabel.TabIndex = 169;
        chargesStatusLabel.Text = "Reports are read-only · Export includes all applied matching rows.";
        chargesStatusLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // errors
        // 
        errors.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errors.ContainerControl = this;
        // 
        // ReportsForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 250);
        ClientSize = new Size(1380, 850);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        ForeColor = Color.FromArgb(15, 39, 68);
        FormBorderStyle = FormBorderStyle.None;
        Icon = (Icon)resources.GetObject("$this.Icon");
        MinimumSize = new Size(1120, 780);
        Name = "ReportsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Manila-TMO — Report Center";
        WindowState = FormWindowState.Maximized;
        rootLayout.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerTitlePanel.ResumeLayout(false);
        headerTitlePanel.PerformLayout();
        managementTabs.ResumeLayout(false);
        driversTab.ResumeLayout(false);
        driversLayout.ResumeLayout(false);
        driversLayout.PerformLayout();
        driversFiltersLayout.ResumeLayout(false);
        driversReportPanel.ResumeLayout(false);
        driversSearchPanel.ResumeLayout(false);
        driversSearchPanel.PerformLayout();
        driversStatusPanel.ResumeLayout(false);
        driversAgePanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)driversAgeNumeric).EndInit();
        driversGenderPanel.ResumeLayout(false);
        driversActionsLayout.ResumeLayout(false);
        driversActionsLayout.PerformLayout();
        driversActionButtons.ResumeLayout(false);
        driversMetadataLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)driversGrid).EndInit();
        driversFooterLayout.ResumeLayout(false);
        vehiclesTab.ResumeLayout(false);
        vehiclesLayout.ResumeLayout(false);
        vehiclesLayout.PerformLayout();
        vehiclesFiltersLayout.ResumeLayout(false);
        vehiclesReportPanel.ResumeLayout(false);
        vehiclesSearchPanel.ResumeLayout(false);
        vehiclesSearchPanel.PerformLayout();
        vehiclesStatusPanel.ResumeLayout(false);
        vehiclesColorPanel.ResumeLayout(false);
        vehiclesMakePanel.ResumeLayout(false);
        vehiclesActionsLayout.ResumeLayout(false);
        vehiclesActionsLayout.PerformLayout();
        vehiclesActionButtons.ResumeLayout(false);
        vehiclesMetadataLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)vehiclesGrid).EndInit();
        vehiclesFooterLayout.ResumeLayout(false);
        personnelTab.ResumeLayout(false);
        personnelLayout.ResumeLayout(false);
        personnelLayout.PerformLayout();
        personnelFiltersLayout.ResumeLayout(false);
        personnelReportPanel.ResumeLayout(false);
        personnelSearchPanel.ResumeLayout(false);
        personnelSearchPanel.PerformLayout();
        personnelStatusPanel.ResumeLayout(false);
        personnelActionsLayout.ResumeLayout(false);
        personnelActionsLayout.PerformLayout();
        personnelActionButtons.ResumeLayout(false);
        personnelMetadataLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)personnelGrid).EndInit();
        personnelFooterLayout.ResumeLayout(false);
        catalogTab.ResumeLayout(false);
        catalogLayout.ResumeLayout(false);
        catalogLayout.PerformLayout();
        catalogFiltersLayout.ResumeLayout(false);
        catalogReportPanel.ResumeLayout(false);
        catalogSearchPanel.ResumeLayout(false);
        catalogSearchPanel.PerformLayout();
        catalogStatusPanel.ResumeLayout(false);
        catalogCategoryPanel.ResumeLayout(false);
        catalogMinimumFinePanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)catalogMinimumFineNumeric).EndInit();
        catalogMaximumFinePanel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)catalogMaximumFineNumeric).EndInit();
        catalogActionsLayout.ResumeLayout(false);
        catalogActionsLayout.PerformLayout();
        catalogActionButtons.ResumeLayout(false);
        catalogMetadataLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)catalogGrid).EndInit();
        catalogFooterLayout.ResumeLayout(false);
        chargesTab.ResumeLayout(false);
        chargesLayout.ResumeLayout(false);
        chargesLayout.PerformLayout();
        chargesFiltersLayout.ResumeLayout(false);
        chargesReportPanel.ResumeLayout(false);
        chargesSearchPanel.ResumeLayout(false);
        chargesSearchPanel.PerformLayout();
        chargesFindPanel.ResumeLayout(false);
        chargesDriverPanel.ResumeLayout(false);
        chargesFromDatePanel.ResumeLayout(false);
        chargesThroughDatePanel.ResumeLayout(false);
        chargesBarangayPanel.ResumeLayout(false);
        chargesStreetPanel.ResumeLayout(false);
        chargesStreetPanel.PerformLayout();
        chargesActionsLayout.ResumeLayout(false);
        chargesActionsLayout.PerformLayout();
        chargesActionButtons.ResumeLayout(false);
        chargesMetadataLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)chargesGrid).EndInit();
        chargesFooterLayout.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)errors).EndInit();
        ResumeLayout(false);
    }

    private TableLayoutPanel rootLayout = null!;
    private TableLayoutPanel headerLayout = null!;
    private Panel headerTitlePanel = null!;
    private Panel headerAccentBar = null!;
    private Label brandLabel = null!;
    private Label headingLabel = null!;
    private Button refreshButton = null!;
    private Button closeButton = null!;
    private TabControl managementTabs = null!;

    private TabPage driversTab = null!;
    private TableLayoutPanel driversLayout = null!;
    private FlowLayoutPanel driversFiltersLayout = null!;
    private TableLayoutPanel driversActionsLayout = null!;
    private FlowLayoutPanel driversActionButtons = null!;
    private Button driversApplyButton = null!;
    private Button driversResetButton = null!;
    private Button driversCancelButton = null!;
    private Button driversExportButton = null!;
    private TableLayoutPanel driversMetadataLayout = null!;
    private Label driversTitleLabel = null!;
    private Label driversAppliedLabel = null!;
    private Label driversUpdatedLabel = null!;
    private DataGridView driversGrid = null!;
    private TextBox driversDetailsTextBox = null!;
    private TableLayoutPanel driversFooterLayout = null!;
    private Label driversCountLabel = null!;
    private Button driversDetailsButton = null!;
    private Button driversPreviousButton = null!;
    private Button driversNextButton = null!;
    private Label driversPageLabel = null!;
    private Label driversStatusLabel = null!;
    private Panel driversReportPanel = null!;
    private Label driversReportLabel = null!;
    private ComboBox driversReportComboBox = null!;
    private Panel driversSearchPanel = null!;
    private Label driversSearchLabel = null!;
    private TextBox driversSearchTextBox = null!;
    private Panel driversStatusPanel = null!;
    private Label driversStatusFilterLabel = null!;
    private ComboBox driversStatusComboBox = null!;
    private Panel driversAgePanel = null!;
    private CheckBox driversAgeCheckBox = null!;
    private NumericUpDown driversAgeNumeric = null!;
    private Panel driversGenderPanel = null!;
    private Label driversGenderLabel = null!;
    private ComboBox driversGenderComboBox = null!;

    private TabPage vehiclesTab = null!;
    private TableLayoutPanel vehiclesLayout = null!;
    private FlowLayoutPanel vehiclesFiltersLayout = null!;
    private TableLayoutPanel vehiclesActionsLayout = null!;
    private FlowLayoutPanel vehiclesActionButtons = null!;
    private Button vehiclesApplyButton = null!;
    private Button vehiclesResetButton = null!;
    private Button vehiclesCancelButton = null!;
    private Button vehiclesExportButton = null!;
    private TableLayoutPanel vehiclesMetadataLayout = null!;
    private Label vehiclesTitleLabel = null!;
    private Label vehiclesAppliedLabel = null!;
    private Label vehiclesUpdatedLabel = null!;
    private DataGridView vehiclesGrid = null!;
    private TextBox vehiclesDetailsTextBox = null!;
    private TableLayoutPanel vehiclesFooterLayout = null!;
    private Label vehiclesCountLabel = null!;
    private Button vehiclesDetailsButton = null!;
    private Button vehiclesPreviousButton = null!;
    private Button vehiclesNextButton = null!;
    private Label vehiclesPageLabel = null!;
    private Label vehiclesStatusLabel = null!;
    private Panel vehiclesReportPanel = null!;
    private Label vehiclesReportLabel = null!;
    private ComboBox vehiclesReportComboBox = null!;
    private Panel vehiclesSearchPanel = null!;
    private Label vehiclesSearchLabel = null!;
    private TextBox vehiclesSearchTextBox = null!;
    private Panel vehiclesStatusPanel = null!;
    private Label vehiclesStatusFilterLabel = null!;
    private ComboBox vehiclesStatusComboBox = null!;
    private Panel vehiclesColorPanel = null!;
    private Label vehiclesColorLabel = null!;
    private ComboBox vehiclesColorComboBox = null!;
    private Panel vehiclesMakePanel = null!;
    private Label vehiclesMakeLabel = null!;
    private ComboBox vehiclesMakeComboBox = null!;

    private TabPage personnelTab = null!;
    private TableLayoutPanel personnelLayout = null!;
    private FlowLayoutPanel personnelFiltersLayout = null!;
    private TableLayoutPanel personnelActionsLayout = null!;
    private FlowLayoutPanel personnelActionButtons = null!;
    private Button personnelApplyButton = null!;
    private Button personnelResetButton = null!;
    private Button personnelCancelButton = null!;
    private Button personnelExportButton = null!;
    private TableLayoutPanel personnelMetadataLayout = null!;
    private Label personnelTitleLabel = null!;
    private Label personnelAppliedLabel = null!;
    private Label personnelUpdatedLabel = null!;
    private DataGridView personnelGrid = null!;
    private TextBox personnelDetailsTextBox = null!;
    private TableLayoutPanel personnelFooterLayout = null!;
    private Label personnelCountLabel = null!;
    private Button personnelDetailsButton = null!;
    private Button personnelPreviousButton = null!;
    private Button personnelNextButton = null!;
    private Label personnelPageLabel = null!;
    private Label personnelStatusLabel = null!;
    private Panel personnelReportPanel = null!;
    private Label personnelReportLabel = null!;
    private ComboBox personnelReportComboBox = null!;
    private Panel personnelSearchPanel = null!;
    private Label personnelSearchLabel = null!;
    private TextBox personnelSearchTextBox = null!;
    private Panel personnelStatusPanel = null!;
    private Label personnelStatusFilterLabel = null!;
    private ComboBox personnelStatusComboBox = null!;

    private TabPage catalogTab = null!;
    private TableLayoutPanel catalogLayout = null!;
    private FlowLayoutPanel catalogFiltersLayout = null!;
    private TableLayoutPanel catalogActionsLayout = null!;
    private FlowLayoutPanel catalogActionButtons = null!;
    private Button catalogApplyButton = null!;
    private Button catalogResetButton = null!;
    private Button catalogCancelButton = null!;
    private Button catalogExportButton = null!;
    private TableLayoutPanel catalogMetadataLayout = null!;
    private Label catalogTitleLabel = null!;
    private Label catalogAppliedLabel = null!;
    private Label catalogUpdatedLabel = null!;
    private DataGridView catalogGrid = null!;
    private TextBox catalogDetailsTextBox = null!;
    private TableLayoutPanel catalogFooterLayout = null!;
    private Label catalogCountLabel = null!;
    private Button catalogDetailsButton = null!;
    private Button catalogPreviousButton = null!;
    private Button catalogNextButton = null!;
    private Label catalogPageLabel = null!;
    private Label catalogStatusLabel = null!;
    private Panel catalogReportPanel = null!;
    private Label catalogReportLabel = null!;
    private ComboBox catalogReportComboBox = null!;
    private Panel catalogSearchPanel = null!;
    private Label catalogSearchLabel = null!;
    private TextBox catalogSearchTextBox = null!;
    private Panel catalogStatusPanel = null!;
    private Label catalogStatusFilterLabel = null!;
    private ComboBox catalogStatusComboBox = null!;
    private Panel catalogCategoryPanel = null!;
    private Label catalogCategoryLabel = null!;
    private ComboBox catalogCategoryComboBox = null!;
    private Panel catalogMinimumFinePanel = null!;
    private CheckBox catalogMinimumFineCheckBox = null!;
    private NumericUpDown catalogMinimumFineNumeric = null!;
    private Panel catalogMaximumFinePanel = null!;
    private CheckBox catalogMaximumFineCheckBox = null!;
    private NumericUpDown catalogMaximumFineNumeric = null!;

    private TabPage chargesTab = null!;
    private TableLayoutPanel chargesLayout = null!;
    private FlowLayoutPanel chargesFiltersLayout = null!;
    private TableLayoutPanel chargesActionsLayout = null!;
    private FlowLayoutPanel chargesActionButtons = null!;
    private Button chargesApplyButton = null!;
    private Button chargesResetButton = null!;
    private Button chargesCancelButton = null!;
    private Button chargesExportButton = null!;
    private TableLayoutPanel chargesMetadataLayout = null!;
    private Label chargesTitleLabel = null!;
    private Label chargesAppliedLabel = null!;
    private Label chargesUpdatedLabel = null!;
    private DataGridView chargesGrid = null!;
    private TextBox chargesDetailsTextBox = null!;
    private TableLayoutPanel chargesFooterLayout = null!;
    private Label chargesCountLabel = null!;
    private Button chargesDetailsButton = null!;
    private Button chargesPreviousButton = null!;
    private Button chargesNextButton = null!;
    private Label chargesPageLabel = null!;
    private Label chargesStatusLabel = null!;
    private Panel chargesReportPanel = null!;
    private Label chargesReportLabel = null!;
    private ComboBox chargesReportComboBox = null!;
    private Panel chargesSearchPanel = null!;
    private Label chargesSearchLabel = null!;
    private TextBox chargesSearchTextBox = null!;
    private Panel chargesFindPanel = null!;
    private Button chargesFindDriverButton = null!;
    private Button chargesClearDriverButton = null!;
    private Panel chargesDriverPanel = null!;
    private Label chargesDriverLabel = null!;
    private ComboBox chargesDriverComboBox = null!;
    private Panel chargesFromDatePanel = null!;
    private Label chargesFromDateLabel = null!;
    private DateTimePicker chargesFromDatePicker = null!;
    private Panel chargesThroughDatePanel = null!;
    private Label chargesThroughDateLabel = null!;
    private DateTimePicker chargesThroughDatePicker = null!;
    private Panel chargesBarangayPanel = null!;
    private Label chargesBarangayLabel = null!;
    private ComboBox chargesBarangayComboBox = null!;
    private Panel chargesStreetPanel = null!;
    private Label chargesStreetLabel = null!;
    private TextBox chargesStreetTextBox = null!;

    private ErrorProvider errors = null!;
}
