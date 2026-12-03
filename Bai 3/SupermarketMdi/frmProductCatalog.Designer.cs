namespace SupermarketMdi;

partial class frmProductCatalog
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
        toolStrip = new ToolStrip();
        tsbOpenFile = new ToolStripButton();
        tsbSaveReport = new ToolStripButton();
        tsbImportCsv = new ToolStripButton();
        tsbExportCsv = new ToolStripButton();
        statusStrip = new StatusStrip();
        lblStatusCount = new ToolStripStatusLabel();
        lblStatusValue = new ToolStripStatusLabel();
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
        toolStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        grpInput.SuspendLayout();
        grpImage.SuspendLayout();
        grpActions.SuspendLayout();
        grpList.SuspendLayout();
        SuspendLayout();
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // toolStrip
        // 
        toolStrip.Items.AddRange(new ToolStripItem[] { tsbOpenFile, tsbSaveReport, tsbImportCsv, tsbExportCsv });
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(1000, 28);
        // 
        // tsbOpenFile
        // 
        tsbOpenFile.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbOpenFile.Click += OpenFile_Click;
        tsbOpenFile.Name = "tsbOpenFile";
        tsbOpenFile.Text = "Open File";
        // 
        // tsbSaveReport
        // 
        tsbSaveReport.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbSaveReport.Click += SaveReport_Click;
        tsbSaveReport.Name = "tsbSaveReport";
        tsbSaveReport.Text = "Save Report";
        // 
        // tsbImportCsv
        // 
        tsbImportCsv.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbImportCsv.Click += ImportCsv_Click;
        tsbImportCsv.Name = "tsbImportCsv";
        tsbImportCsv.Text = "Import CSV";
        // 
        // tsbExportCsv
        // 
        tsbExportCsv.DisplayStyle = ToolStripItemDisplayStyle.Text;
        tsbExportCsv.Click += ExportCsv_Click;
        tsbExportCsv.Name = "tsbExportCsv";
        tsbExportCsv.Text = "Export CSV";
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatusCount, lblStatusValue });
        statusStrip.Location = new Point(0, 594);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1000, 26);
        // 
        // lblStatusCount
        // 
        lblStatusCount.Name = "lblStatusCount";
        lblStatusCount.Text = "Mặt hàng: 0";
        // 
        // lblStatusValue
        // 
        lblStatusValue.Name = "lblStatusValue";
        lblStatusValue.Text = "Tổng giá trị kho: 0 đ";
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
        grpInput.Location = new Point(12, 36);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(370, 230);
        grpInput.Text = "Thông tin sản phẩm";
        // 
        // lblProductId
        // 
        lblProductId.Location = new Point(16, 31);
        lblProductId.Name = "lblProductId";
        lblProductId.Size = new Size(110, 23);
        lblProductId.Text = "Mã sản phẩm:";
        // 
        // lblProductName
        // 
        lblProductName.Location = new Point(16, 70);
        lblProductName.Name = "lblProductName";
        lblProductName.Size = new Size(110, 23);
        lblProductName.Text = "Tên sản phẩm:";
        // 
        // lblCategory
        // 
        lblCategory.Location = new Point(16, 109);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(110, 23);
        lblCategory.Text = "Loại sản phẩm:";
        // 
        // lblPrice
        // 
        lblPrice.Location = new Point(16, 148);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(110, 23);
        lblPrice.Text = "Đơn giá:";
        // 
        // lblQuantity
        // 
        lblQuantity.Location = new Point(16, 187);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(110, 23);
        lblQuantity.Text = "Số lượng tồn:";
        // 
        // txtProductId
        // 
        txtProductId.ReadOnly = true;
        txtProductId.TabStop = false;
        txtProductId.Location = new Point(130, 28);
        txtProductId.Name = "txtProductId";
        txtProductId.Size = new Size(205, 25);
        // 
        // txtProductName
        // 
        txtProductName.TextChanged += txtProductName_TextChanged;
        txtProductName.Location = new Point(130, 67);
        txtProductName.Name = "txtProductName";
        txtProductName.Size = new Size(205, 25);
        // 
        // cboCategory
        // 
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.FormattingEnabled = true;
        cboCategory.SelectedIndexChanged += cboCategory_SelectedIndexChanged;
        cboCategory.Location = new Point(130, 106);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(205, 25);
        // 
        // txtPrice
        // 
        txtPrice.TextAlign = HorizontalAlignment.Right;
        txtPrice.TextChanged += txtPrice_TextChanged;
        txtPrice.Location = new Point(130, 145);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(205, 25);
        // 
        // numQuantity
        // 
        numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numQuantity.TextAlign = HorizontalAlignment.Right;
        numQuantity.ThousandsSeparator = true;
        numQuantity.Location = new Point(130, 184);
        numQuantity.Name = "numQuantity";
        numQuantity.Size = new Size(205, 25);
        // 
        // grpImage
        // 
        grpImage.Controls.Add(picProductImage);
        grpImage.Controls.Add(btnChooseImage);
        grpImage.Controls.Add(btnRemoveImage);
        grpImage.Location = new Point(12, 272);
        grpImage.Name = "grpImage";
        grpImage.Size = new Size(370, 200);
        grpImage.Text = "Ảnh sản phẩm";
        // 
        // picProductImage
        // 
        picProductImage.BackColor = Color.White;
        picProductImage.BorderStyle = BorderStyle.FixedSingle;
        picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
        picProductImage.TabStop = false;
        picProductImage.Location = new Point(16, 26);
        picProductImage.Name = "picProductImage";
        picProductImage.Size = new Size(230, 160);
        // 
        // btnChooseImage
        // 
        btnChooseImage.UseVisualStyleBackColor = true;
        btnChooseImage.Click += btnChooseImage_Click;
        btnChooseImage.Location = new Point(256, 26);
        btnChooseImage.Name = "btnChooseImage";
        btnChooseImage.Size = new Size(100, 36);
        btnChooseImage.Text = "Chọn ảnh";
        // 
        // btnRemoveImage
        // 
        btnRemoveImage.UseVisualStyleBackColor = true;
        btnRemoveImage.Click += btnRemoveImage_Click;
        btnRemoveImage.Location = new Point(256, 68);
        btnRemoveImage.Name = "btnRemoveImage";
        btnRemoveImage.Size = new Size(100, 36);
        btnRemoveImage.Text = "Bỏ ảnh";
        // 
        // grpActions
        // 
        grpActions.Controls.Add(btnAdd);
        grpActions.Controls.Add(btnUpdate);
        grpActions.Controls.Add(btnDelete);
        grpActions.Controls.Add(btnClear);
        grpActions.Location = new Point(12, 478);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(370, 112);
        grpActions.Text = "Chức năng";
        // 
        // btnAdd
        // 
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        btnAdd.Location = new Point(16, 26);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(164, 34);
        btnAdd.Text = "Thêm mới";
        // 
        // btnUpdate
        // 
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        btnUpdate.Location = new Point(190, 26);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(164, 34);
        btnUpdate.Text = "Cập nhật";
        // 
        // btnDelete
        // 
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        btnDelete.Location = new Point(16, 66);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(164, 34);
        btnDelete.Text = "Xóa";
        // 
        // btnClear
        // 
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        btnClear.Location = new Point(190, 66);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(164, 34);
        btnClear.Text = "Làm mới / Hủy";
        // 
        // grpList
        // 
        grpList.Controls.Add(dgvProducts);
        grpList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpList.Location = new Point(394, 36);
        grpList.Name = "grpList";
        grpList.Size = new Size(594, 554);
        grpList.Text = "Danh sách sản phẩm";
        // 
        // dgvProducts
        // 
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.AllowUserToDeleteRows = false;
        dgvProducts.AllowUserToResizeRows = false;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.BackgroundColor = Color.White;
        dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvProducts.MultiSelect = false;
        dgvProducts.ReadOnly = true;
        dgvProducts.RowHeadersVisible = false;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvProducts.CellClick += dgvProducts_CellClick;
        dgvProducts.Location = new Point(10, 26);
        dgvProducts.Name = "dgvProducts";
        dgvProducts.Size = new Size(574, 518);
        // 
        // frmProductCatalog
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 620);
        Controls.Add(grpInput);
        Controls.Add(grpImage);
        Controls.Add(grpActions);
        Controls.Add(grpList);
        Controls.Add(statusStrip);
        Controls.Add(toolStrip);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(900, 660);
        Load += frmProductCatalog_Load;
        Shown += frmProductCatalog_Shown;
        FormClosed += frmProductCatalog_FormClosed;
        Name = "frmProductCatalog";
        Text = "Quản lý sản phẩm";
        ((System.ComponentModel.ISupportInitialize)bsProducts).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpImage.ResumeLayout(false);
        grpImage.PerformLayout();
        grpActions.ResumeLayout(false);
        grpActions.PerformLayout();
        grpList.ResumeLayout(false);
        grpList.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private BindingSource bsProducts;
    private ErrorProvider errorProvider;
    private ToolStrip toolStrip;
    private ToolStripButton tsbOpenFile;
    private ToolStripButton tsbSaveReport;
    private ToolStripButton tsbImportCsv;
    private ToolStripButton tsbExportCsv;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatusCount;
    private ToolStripStatusLabel lblStatusValue;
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
