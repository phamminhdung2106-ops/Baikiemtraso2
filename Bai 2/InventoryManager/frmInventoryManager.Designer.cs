namespace InventoryManager;

partial class frmInventoryManager
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        bsProducts = new BindingSource(components);
        errorProvider = new ErrorProvider(components);
        timerClock = new System.Windows.Forms.Timer(components);
        menuStrip = new MenuStrip();
        mnuSystem = new ToolStripMenuItem();
        mnuOpenFile = new ToolStripMenuItem();
        mnuSaveReport = new ToolStripMenuItem();
        mnuSeparator = new ToolStripSeparator();
        mnuExit = new ToolStripMenuItem();
        mnuTools = new ToolStripMenuItem();
        mnuImportCsv = new ToolStripMenuItem();
        mnuExportCsv = new ToolStripMenuItem();
        toolStrip = new ToolStrip();
        tsbOpenFile = new ToolStripButton();
        tsbSaveReport = new ToolStripButton();
        tsbImportCsv = new ToolStripButton();
        tsbExportCsv = new ToolStripButton();
        tsbExit = new ToolStripButton();
        tsSeparator1 = new ToolStripSeparator();
        tsSeparator2 = new ToolStripSeparator();
        statusStrip = new StatusStrip();
        lblStatusCount = new ToolStripStatusLabel();
        lblStatusValue = new ToolStripStatusLabel();
        lblStatusTime = new ToolStripStatusLabel();
        grpInput = new GroupBox();
        lblProductId = new Label();
        lblProductName = new Label();
        lblCategory = new Label();
        lblPrice = new Label();
        lblQuantity = new Label();
        txtProductId = new TextBox();
        txtProductName = new TextBox();
        cboCategory = new ComboBox();
        txtPrice = new TextBox();
        numQuantity = new NumericUpDown();
        grpImage = new GroupBox();
        picProductImage = new PictureBox();
        btnChooseImage = new Button();
        btnRemoveImage = new Button();
        grpActions = new GroupBox();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        grpList = new GroupBox();
        dgvProducts = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)bsProducts).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
        menuStrip.SuspendLayout();
        toolStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        grpInput.SuspendLayout();
        grpImage.SuspendLayout();
        grpActions.SuspendLayout();
        grpList.SuspendLayout();
        SuspendLayout();
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // timerClock
        // 
        timerClock.Interval = 1000;
        timerClock.Tick += timerClock_Tick;
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuSystem, mnuTools });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1150, 28);
        menuStrip.TabIndex = 0;
        // 
        // mnuSystem
        // 
        mnuSystem.DropDownItems.AddRange(new ToolStripItem[] { mnuOpenFile, mnuSaveReport, mnuSeparator, mnuExit });
        mnuSystem.Text = "&System";
        mnuSystem.Name = "mnuSystem";
        // 
        // mnuOpenFile
        // 
        mnuOpenFile.ShortcutKeys = Keys.Control | Keys.O;
        mnuOpenFile.Text = "Open File";
        mnuOpenFile.Click += OpenFile_Click;
        mnuOpenFile.Name = "mnuOpenFile";
        // 
        // mnuSaveReport
        // 
        mnuSaveReport.ShortcutKeys = Keys.Control | Keys.S;
        mnuSaveReport.Text = "Save Report";
        mnuSaveReport.Click += SaveReport_Click;
        mnuSaveReport.Name = "mnuSaveReport";
        // 
        // mnuSeparator
        // 
        mnuSeparator.Name = "mnuSeparator";
        // 
        // mnuExit
        // 
        mnuExit.Text = "Exit";
        mnuExit.Click += Exit_Click;
        mnuExit.Name = "mnuExit";
        // 
        // mnuTools
        // 
        mnuTools.DropDownItems.AddRange(new ToolStripItem[] { mnuImportCsv, mnuExportCsv });
        mnuTools.Text = "&Tools";
        mnuTools.Name = "mnuTools";
        // 
        // mnuImportCsv
        // 
        mnuImportCsv.Text = "Import CSV";
        mnuImportCsv.Click += ImportCsv_Click;
        mnuImportCsv.Name = "mnuImportCsv";
        // 
        // mnuExportCsv
        // 
        mnuExportCsv.Text = "Export CSV";
        mnuExportCsv.Click += ExportCsv_Click;
        mnuExportCsv.Name = "mnuExportCsv";
        // 
        // toolStrip
        // 
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.ImageScalingSize = new Size(24, 24);
        toolStrip.Items.AddRange(new ToolStripItem[] { tsbOpenFile, tsbSaveReport, tsSeparator1, tsbImportCsv, tsbExportCsv, tsSeparator2, tsbExit });
        toolStrip.Location = new Point(0, 28);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(1150, 31);
        toolStrip.TabIndex = 1;
        // 
        // tsbOpenFile
        // 
        tsbOpenFile.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
        tsbOpenFile.Text = "Open File";
        tsbOpenFile.Click += OpenFile_Click;
        tsbOpenFile.Name = "tsbOpenFile";
        // 
        // tsbSaveReport
        // 
        tsbSaveReport.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
        tsbSaveReport.Text = "Save Report";
        tsbSaveReport.Click += SaveReport_Click;
        tsbSaveReport.Name = "tsbSaveReport";
        // 
        // tsbImportCsv
        // 
        tsbImportCsv.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
        tsbImportCsv.Text = "Import CSV";
        tsbImportCsv.Click += ImportCsv_Click;
        tsbImportCsv.Name = "tsbImportCsv";
        // 
        // tsbExportCsv
        // 
        tsbExportCsv.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
        tsbExportCsv.Text = "Export CSV";
        tsbExportCsv.Click += ExportCsv_Click;
        tsbExportCsv.Name = "tsbExportCsv";
        // 
        // tsbExit
        // 
        tsbExit.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
        tsbExit.Text = "Exit";
        tsbExit.Click += Exit_Click;
        tsbExit.Name = "tsbExit";
        // 
        // tsSeparator1
        // 
        tsSeparator1.Name = "tsSeparator1";
        // 
        // tsSeparator2
        // 
        tsSeparator2.Name = "tsSeparator2";
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusCount, lblStatusValue, lblStatusTime });
        statusStrip.Location = new Point(0, 694);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1150, 26);
        statusStrip.TabIndex = 5;
        // 
        // lblStatusCount
        // 
        lblStatusCount.BorderSides = ToolStripStatusLabelBorderSides.Right;
        lblStatusCount.Text = "Mặt hàng: 0 | Tổng số lượng: 0";
        lblStatusCount.Name = "lblStatusCount";
        // 
        // lblStatusValue
        // 
        lblStatusValue.Text = "Tổng giá trị kho: 0 đ";
        lblStatusValue.Name = "lblStatusValue";
        // 
        // lblStatusTime
        // 
        lblStatusTime.Spring = true;
        lblStatusTime.Text = "dd/MM/yyyy HH:mm:ss";
        lblStatusTime.TextAlign = ContentAlignment.MiddleRight;
        lblStatusTime.Name = "lblStatusTime";
        // 
        // grpInput
        // 
        grpInput.Controls.Add(lblProductId);
        grpInput.Controls.Add(lblProductName);
        grpInput.Controls.Add(lblCategory);
        grpInput.Controls.Add(lblPrice);
        grpInput.Controls.Add(lblQuantity);
        grpInput.Controls.Add(txtProductId);
        grpInput.Controls.Add(txtProductName);
        grpInput.Controls.Add(cboCategory);
        grpInput.Controls.Add(txtPrice);
        grpInput.Controls.Add(numQuantity);
        grpInput.Text = "Thông tin sản phẩm";
        grpInput.TabStop = false;
        grpInput.Location = new Point(12, 66);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(390, 244);
        grpInput.TabIndex = 2;
        // 
        // lblProductId
        // 
        lblProductId.Text = "Mã sản phẩm:";
        lblProductId.Location = new Point(16, 37);
        lblProductId.Name = "lblProductId";
        lblProductId.Size = new Size(122, 23);
        // 
        // lblProductName
        // 
        lblProductName.Text = "Tên sản phẩm:";
        lblProductName.Location = new Point(16, 79);
        lblProductName.Name = "lblProductName";
        lblProductName.Size = new Size(122, 23);
        // 
        // lblCategory
        // 
        lblCategory.Text = "Loại sản phẩm:";
        lblCategory.Location = new Point(16, 121);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(122, 23);
        // 
        // lblPrice
        // 
        lblPrice.Text = "Đơn giá:";
        lblPrice.Location = new Point(16, 163);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(122, 23);
        // 
        // lblQuantity
        // 
        lblQuantity.Text = "Số lượng tồn:";
        lblQuantity.Location = new Point(16, 205);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(122, 23);
        // 
        // txtProductId
        // 
        txtProductId.ReadOnly = true;
        txtProductId.TabStop = false;
        txtProductId.Location = new Point(144, 34);
        txtProductId.Name = "txtProductId";
        txtProductId.Size = new Size(212, 25);
        txtProductId.TabIndex = 0;
        // 
        // txtProductName
        // 
        txtProductName.TextChanged += txtProductName_TextChanged;
        txtProductName.Location = new Point(144, 76);
        txtProductName.Name = "txtProductName";
        txtProductName.Size = new Size(212, 25);
        txtProductName.TabIndex = 1;
        // 
        // cboCategory
        // 
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.FormattingEnabled = true;
        cboCategory.SelectedIndexChanged += cboCategory_SelectedIndexChanged;
        cboCategory.Location = new Point(144, 118);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(212, 25);
        cboCategory.TabIndex = 2;
        // 
        // txtPrice
        // 
        txtPrice.TextAlign = HorizontalAlignment.Right;
        txtPrice.TextChanged += txtPrice_TextChanged;
        txtPrice.Location = new Point(144, 160);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(212, 25);
        txtPrice.TabIndex = 3;
        // 
        // numQuantity
        // 
        numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numQuantity.TextAlign = HorizontalAlignment.Right;
        numQuantity.ThousandsSeparator = true;
        numQuantity.Location = new Point(144, 202);
        numQuantity.Name = "numQuantity";
        numQuantity.Size = new Size(212, 25);
        numQuantity.TabIndex = 4;
        // 
        // grpImage
        // 
        grpImage.Controls.Add(picProductImage);
        grpImage.Controls.Add(btnChooseImage);
        grpImage.Controls.Add(btnRemoveImage);
        grpImage.Text = "Ảnh sản phẩm";
        grpImage.TabStop = false;
        grpImage.Location = new Point(12, 318);
        grpImage.Name = "grpImage";
        grpImage.Size = new Size(390, 238);
        grpImage.TabIndex = 3;
        // 
        // picProductImage
        // 
        picProductImage.BackColor = Color.White;
        picProductImage.BorderStyle = BorderStyle.FixedSingle;
        picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
        picProductImage.TabStop = false;
        picProductImage.Location = new Point(16, 28);
        picProductImage.Name = "picProductImage";
        picProductImage.Size = new Size(244, 196);
        // 
        // btnChooseImage
        // 
        btnChooseImage.Text = "Chọn ảnh";
        btnChooseImage.UseVisualStyleBackColor = true;
        btnChooseImage.Click += btnChooseImage_Click;
        btnChooseImage.Location = new Point(272, 28);
        btnChooseImage.Name = "btnChooseImage";
        btnChooseImage.Size = new Size(104, 36);
        btnChooseImage.TabIndex = 0;
        // 
        // btnRemoveImage
        // 
        btnRemoveImage.Text = "Bỏ ảnh";
        btnRemoveImage.UseVisualStyleBackColor = true;
        btnRemoveImage.Click += btnRemoveImage_Click;
        btnRemoveImage.Location = new Point(272, 72);
        btnRemoveImage.Name = "btnRemoveImage";
        btnRemoveImage.Size = new Size(104, 36);
        btnRemoveImage.TabIndex = 1;
        // 
        // grpActions
        // 
        grpActions.Controls.Add(btnAdd);
        grpActions.Controls.Add(btnUpdate);
        grpActions.Controls.Add(btnDelete);
        grpActions.Controls.Add(btnClear);
        grpActions.Text = "Chức năng";
        grpActions.TabStop = false;
        grpActions.Location = new Point(12, 564);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(390, 122);
        grpActions.TabIndex = 4;
        // 
        // btnAdd
        // 
        btnAdd.Text = "Thêm mới";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        btnAdd.Location = new Point(18, 28);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(171, 36);
        btnAdd.TabIndex = 0;
        // 
        // btnUpdate
        // 
        btnUpdate.Text = "Cập nhật";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        btnUpdate.Location = new Point(201, 28);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(171, 36);
        btnUpdate.TabIndex = 1;
        // 
        // btnDelete
        // 
        btnDelete.Text = "Xóa";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        btnDelete.Location = new Point(18, 72);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(171, 36);
        btnDelete.TabIndex = 2;
        // 
        // btnClear
        // 
        btnClear.Text = "Làm mới / Hủy";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        btnClear.Location = new Point(201, 72);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(171, 36);
        btnClear.TabIndex = 3;
        // 
        // grpList
        // 
        grpList.Controls.Add(dgvProducts);
        grpList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpList.Text = "Danh sách sản phẩm trong kho";
        grpList.TabStop = false;
        grpList.Location = new Point(414, 66);
        grpList.Name = "grpList";
        grpList.Size = new Size(724, 620);
        grpList.TabIndex = 6;
        // 
        // dgvProducts
        // 
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.AllowUserToResizeRows = false;
        dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.BackgroundColor = Color.White;
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.MultiSelect = false;
        dgvProducts.ReadOnly = true;
        dgvProducts.RowHeadersVisible = false;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.CellClick += dgvProducts_CellClick;
        dgvProducts.Location = new Point(10, 28);
        dgvProducts.Name = "dgvProducts";
        dgvProducts.Size = new Size(704, 582);
        dgvProducts.TabIndex = 0;
        // 
        // frmInventoryManager
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1150, 720);
        Controls.Add(grpList);
        Controls.Add(grpActions);
        Controls.Add(grpImage);
        Controls.Add(grpInput);
        Controls.Add(statusStrip);
        Controls.Add(toolStrip);
        Controls.Add(menuStrip);
        Font = new Font("Segoe UI", 10F);
        MainMenuStrip = menuStrip;
        MinimumSize = new Size(1000, 750);
        Name = "frmInventoryManager";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Phần mềm quản lý kho";
        FormClosing += frmInventoryManager_FormClosing;
        Load += frmInventoryManager_Load;
        Shown += frmInventoryManager_Shown;
        ((System.ComponentModel.ISupportInitialize)bsProducts).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpImage.ResumeLayout(false);
        grpActions.ResumeLayout(false);
        grpList.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private BindingSource bsProducts;
    private ErrorProvider errorProvider;
    private System.Windows.Forms.Timer timerClock;
    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuSystem;
    private ToolStripMenuItem mnuOpenFile;
    private ToolStripMenuItem mnuSaveReport;
    private ToolStripSeparator mnuSeparator;
    private ToolStripMenuItem mnuExit;
    private ToolStripMenuItem mnuTools;
    private ToolStripMenuItem mnuImportCsv;
    private ToolStripMenuItem mnuExportCsv;
    private ToolStrip toolStrip;
    private ToolStripButton tsbOpenFile;
    private ToolStripButton tsbSaveReport;
    private ToolStripButton tsbImportCsv;
    private ToolStripButton tsbExportCsv;
    private ToolStripButton tsbExit;
    private ToolStripSeparator tsSeparator1;
    private ToolStripSeparator tsSeparator2;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatusCount;
    private ToolStripStatusLabel lblStatusValue;
    private ToolStripStatusLabel lblStatusTime;
    private GroupBox grpInput;
    private Label lblProductId;
    private Label lblProductName;
    private Label lblCategory;
    private Label lblPrice;
    private Label lblQuantity;
    private TextBox txtProductId;
    private TextBox txtProductName;
    private ComboBox cboCategory;
    private TextBox txtPrice;
    private NumericUpDown numQuantity;
    private GroupBox grpImage;
    private PictureBox picProductImage;
    private Button btnChooseImage;
    private Button btnRemoveImage;
    private GroupBox grpActions;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private GroupBox grpList;
    private DataGridView dgvProducts;
}
