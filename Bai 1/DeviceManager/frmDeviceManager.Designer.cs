namespace DeviceManager;

partial class frmDeviceManager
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
        bsDevices = new BindingSource(components);
        errorProvider = new ErrorProvider(components);
        lblTitle = new Label();
        lblDeviceId = new Label();
        lblDeviceName = new Label();
        lblCategory = new Label();
        lblPrice = new Label();
        lblQuantity = new Label();
        txtDeviceId = new TextBox();
        txtDeviceName = new TextBox();
        cboCategory = new ComboBox();
        txtPrice = new TextBox();
        numQuantity = new NumericUpDown();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnClear = new Button();
        dgvDevices = new DataGridView();
        grpInput = new GroupBox();
        grpActions = new GroupBox();
        grpList = new GroupBox();
        ((System.ComponentModel.ISupportInitialize)bsDevices).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
        grpInput.SuspendLayout();
        grpActions.SuspendLayout();
        grpList.SuspendLayout();
        SuspendLayout();
        // 
        // errorProvider
        // 
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // lblTitle
        // 
        lblTitle.BackColor = Color.FromArgb(31, 78, 121);
        lblTitle.Dock = DockStyle.Top;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.White;
        lblTitle.Text = "QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ";
        lblTitle.TextAlign = ContentAlignment.MiddleCenter;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(1000, 48);
        lblTitle.TabIndex = 0;
        // 
        // lblDeviceId
        // 
        lblDeviceId.Text = "Mã thiết bị:";
        lblDeviceId.Location = new Point(16, 41);
        lblDeviceId.Name = "lblDeviceId";
        lblDeviceId.Size = new Size(108, 23);
        // 
        // lblDeviceName
        // 
        lblDeviceName.Text = "Tên thiết bị:";
        lblDeviceName.Location = new Point(16, 83);
        lblDeviceName.Name = "lblDeviceName";
        lblDeviceName.Size = new Size(108, 23);
        // 
        // lblCategory
        // 
        lblCategory.Text = "Loại thiết bị:";
        lblCategory.Location = new Point(16, 125);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(108, 23);
        // 
        // lblPrice
        // 
        lblPrice.Text = "Đơn giá:";
        lblPrice.Location = new Point(16, 167);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(108, 23);
        // 
        // lblQuantity
        // 
        lblQuantity.Text = "Số lượng tồn:";
        lblQuantity.Location = new Point(16, 209);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(108, 23);
        // 
        // txtDeviceId
        // 
        txtDeviceId.ReadOnly = true;
        txtDeviceId.TabStop = false;
        txtDeviceId.Location = new Point(130, 38);
        txtDeviceId.Name = "txtDeviceId";
        txtDeviceId.Size = new Size(205, 25);
        txtDeviceId.TabIndex = 0;
        // 
        // txtDeviceName
        // 
        txtDeviceName.TextChanged += txtDeviceName_TextChanged;
        txtDeviceName.Location = new Point(130, 80);
        txtDeviceName.Name = "txtDeviceName";
        txtDeviceName.Size = new Size(205, 25);
        txtDeviceName.TabIndex = 1;
        // 
        // cboCategory
        // 
        cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategory.FormattingEnabled = true;
        cboCategory.SelectedIndexChanged += cboCategory_SelectedIndexChanged;
        cboCategory.Location = new Point(130, 122);
        cboCategory.Name = "cboCategory";
        cboCategory.Size = new Size(205, 25);
        cboCategory.TabIndex = 2;
        // 
        // txtPrice
        // 
        txtPrice.TextAlign = HorizontalAlignment.Right;
        txtPrice.TextChanged += txtPrice_TextChanged;
        txtPrice.Location = new Point(130, 164);
        txtPrice.Name = "txtPrice";
        txtPrice.Size = new Size(205, 25);
        txtPrice.TabIndex = 3;
        // 
        // numQuantity
        // 
        numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numQuantity.TextAlign = HorizontalAlignment.Right;
        numQuantity.ThousandsSeparator = true;
        numQuantity.Location = new Point(130, 206);
        numQuantity.Name = "numQuantity";
        numQuantity.Size = new Size(205, 25);
        numQuantity.TabIndex = 4;
        // 
        // btnAdd
        // 
        btnAdd.Text = "Thêm mới";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += btnAdd_Click;
        btnAdd.Location = new Point(18, 32);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(160, 36);
        btnAdd.TabIndex = 0;
        // 
        // btnUpdate
        // 
        btnUpdate.Text = "Cập nhật";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += btnUpdate_Click;
        btnUpdate.Location = new Point(192, 32);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(160, 36);
        btnUpdate.TabIndex = 1;
        // 
        // btnDelete
        // 
        btnDelete.Text = "Xóa";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        btnDelete.Location = new Point(18, 78);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(160, 36);
        btnDelete.TabIndex = 2;
        // 
        // btnClear
        // 
        btnClear.Text = "Làm mới / Hủy";
        btnClear.UseVisualStyleBackColor = true;
        btnClear.Click += btnClear_Click;
        btnClear.Location = new Point(192, 78);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(160, 36);
        btnClear.TabIndex = 3;
        // 
        // grpInput
        // 
        grpInput.Controls.Add(lblDeviceId);
        grpInput.Controls.Add(lblDeviceName);
        grpInput.Controls.Add(lblCategory);
        grpInput.Controls.Add(lblPrice);
        grpInput.Controls.Add(lblQuantity);
        grpInput.Controls.Add(txtDeviceId);
        grpInput.Controls.Add(txtDeviceName);
        grpInput.Controls.Add(cboCategory);
        grpInput.Controls.Add(txtPrice);
        grpInput.Controls.Add(numQuantity);
        grpInput.Text = "Thông tin thiết bị";
        grpInput.TabStop = false;
        grpInput.Location = new Point(12, 56);
        grpInput.Name = "grpInput";
        grpInput.Size = new Size(370, 252);
        grpInput.TabIndex = 1;
        // 
        // grpActions
        // 
        grpActions.Controls.Add(btnAdd);
        grpActions.Controls.Add(btnUpdate);
        grpActions.Controls.Add(btnDelete);
        grpActions.Controls.Add(btnClear);
        grpActions.Text = "Chức năng";
        grpActions.TabStop = false;
        grpActions.Location = new Point(12, 318);
        grpActions.Name = "grpActions";
        grpActions.Size = new Size(370, 130);
        grpActions.TabIndex = 2;
        // 
        // grpList
        // 
        grpList.Controls.Add(dgvDevices);
        grpList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpList.Text = "Danh sách thiết bị";
        grpList.TabStop = false;
        grpList.Location = new Point(394, 56);
        grpList.Name = "grpList";
        grpList.Size = new Size(594, 532);
        grpList.TabIndex = 3;
        // 
        // dgvDevices
        // 
        dgvDevices.AllowUserToAddRows = false;
        dgvDevices.AllowUserToDeleteRows = false;
        dgvDevices.AllowUserToResizeRows = false;
        dgvDevices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvDevices.BackgroundColor = Color.White;
        dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvDevices.MultiSelect = false;
        dgvDevices.ReadOnly = true;
        dgvDevices.RowHeadersVisible = false;
        dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvDevices.CellClick += dgvDevices_CellClick;
        dgvDevices.Location = new Point(10, 28);
        dgvDevices.Name = "dgvDevices";
        dgvDevices.Size = new Size(574, 494);
        dgvDevices.TabIndex = 0;
        // 
        // frmDeviceManager
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 600);
        Controls.Add(grpList);
        Controls.Add(grpActions);
        Controls.Add(grpInput);
        Controls.Add(lblTitle);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(900, 540);
        Name = "frmDeviceManager";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý thiết bị điện tử";
        Load += frmDeviceManager_Load;
        Shown += frmDeviceManager_Shown;
        ((System.ComponentModel.ISupportInitialize)bsDevices).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
        grpInput.ResumeLayout(false);
        grpInput.PerformLayout();
        grpActions.ResumeLayout(false);
        grpList.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private BindingSource bsDevices;
    private ErrorProvider errorProvider;
    private Label lblTitle;
    private Label lblDeviceId;
    private Label lblDeviceName;
    private Label lblCategory;
    private Label lblPrice;
    private Label lblQuantity;
    private TextBox txtDeviceId;
    private TextBox txtDeviceName;
    private ComboBox cboCategory;
    private TextBox txtPrice;
    private NumericUpDown numQuantity;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnClear;
    private DataGridView dgvDevices;
    private GroupBox grpInput;
    private GroupBox grpActions;
    private GroupBox grpList;
}
