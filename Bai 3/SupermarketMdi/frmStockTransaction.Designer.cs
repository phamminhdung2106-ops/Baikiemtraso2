namespace SupermarketMdi;

partial class frmStockTransaction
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
        bsPicker = new BindingSource(components);
        errorProvider = new ErrorProvider(components);
        grpEntry = new GroupBox();
        lblProduct = new Label();
        lblType = new Label();
        lblQty = new Label();
        lblNote = new Label();
        cboProduct = new ComboBox();
        cboType = new ComboBox();
        numQuantity = new NumericUpDown();
        txtNote = new TextBox();
        lblStock = new Label();
        btnSave = new Button();
        grpHistory = new GroupBox();
        dgvTransactions = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)bsPicker).BeginInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
        grpEntry.SuspendLayout();
        grpHistory.SuspendLayout();
        SuspendLayout();
        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;
        // 
        // grpEntry
        // 
        grpEntry.Controls.Add(lblProduct);
        grpEntry.Controls.Add(lblType);
        grpEntry.Controls.Add(lblQty);
        grpEntry.Controls.Add(lblNote);
        grpEntry.Controls.Add(cboProduct);
        grpEntry.Controls.Add(cboType);
        grpEntry.Controls.Add(numQuantity);
        grpEntry.Controls.Add(txtNote);
        grpEntry.Controls.Add(lblStock);
        grpEntry.Controls.Add(btnSave);
        grpEntry.Location = new Point(12, 12);
        grpEntry.Name = "grpEntry";
        grpEntry.Size = new Size(360, 290);
        grpEntry.Text = "Phiếu nhập / xuất";
        // 
        // lblProduct
        // 
        lblProduct.Location = new Point(16, 35);
        lblProduct.Name = "lblProduct";
        lblProduct.Size = new Size(95, 23);
        lblProduct.Text = "Sản phẩm:";
        // 
        // lblType
        // 
        lblType.Location = new Point(16, 77);
        lblType.Name = "lblType";
        lblType.Size = new Size(95, 23);
        lblType.Text = "Loại phiếu:";
        // 
        // lblQty
        // 
        lblQty.Location = new Point(16, 119);
        lblQty.Name = "lblQty";
        lblQty.Size = new Size(95, 23);
        lblQty.Text = "Số lượng:";
        // 
        // lblNote
        // 
        lblNote.Location = new Point(16, 161);
        lblNote.Name = "lblNote";
        lblNote.Size = new Size(95, 23);
        lblNote.Text = "Ghi chú:";
        // 
        // cboProduct
        // 
        cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
        cboProduct.FormattingEnabled = true;
        cboProduct.SelectedIndexChanged += cboProduct_SelectedIndexChanged;
        cboProduct.Location = new Point(116, 32);
        cboProduct.Name = "cboProduct";
        cboProduct.Size = new Size(208, 25);
        // 
        // cboType
        // 
        cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboType.Location = new Point(116, 74);
        cboType.Name = "cboType";
        cboType.Size = new Size(208, 25);
        // 
        // numQuantity
        // 
        numQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        numQuantity.Location = new Point(116, 116);
        numQuantity.Name = "numQuantity";
        numQuantity.Size = new Size(208, 25);
        // 
        // txtNote
        // 
        txtNote.Location = new Point(116, 158);
        txtNote.Name = "txtNote";
        txtNote.Size = new Size(208, 25);
        // 
        // lblStock
        // 
        lblStock.Location = new Point(116, 196);
        lblStock.Name = "lblStock";
        lblStock.Size = new Size(220, 23);
        lblStock.Text = "Tồn hiện tại: -";
        // 
        // btnSave
        // 
        btnSave.UseVisualStyleBackColor = true;
        btnSave.Click += btnSave_Click;
        btnSave.Location = new Point(116, 232);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(208, 36);
        btnSave.Text = "Lưu phiếu";
        // 
        // grpHistory
        // 
        grpHistory.Controls.Add(dgvTransactions);
        grpHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpHistory.Location = new Point(384, 12);
        grpHistory.Name = "grpHistory";
        grpHistory.Size = new Size(544, 456);
        grpHistory.Text = "Lịch sử nhập xuất";
        // 
        // dgvTransactions
        // 
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AllowUserToDeleteRows = false;
        dgvTransactions.AllowUserToResizeRows = false;
        dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvTransactions.BackgroundColor = Color.White;
        dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvTransactions.MultiSelect = false;
        dgvTransactions.ReadOnly = true;
        dgvTransactions.RowHeadersVisible = false;
        dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvTransactions.Location = new Point(10, 26);
        dgvTransactions.Name = "dgvTransactions";
        dgvTransactions.Size = new Size(524, 420);
        // 
        // frmStockTransaction
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 480);
        Controls.Add(grpEntry);
        Controls.Add(grpHistory);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(800, 400);
        Load += frmStockTransaction_Load;
        FormClosed += frmStockTransaction_FormClosed;
        Name = "frmStockTransaction";
        Text = "Quản lý nhập xuất";
        ((System.ComponentModel.ISupportInitialize)bsPicker).EndInit();
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
        grpEntry.ResumeLayout(false);
        grpEntry.PerformLayout();
        grpHistory.ResumeLayout(false);
        grpHistory.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private BindingSource bsPicker;
    private ErrorProvider errorProvider;
    private GroupBox grpEntry;
    private Label lblProduct;
    private Label lblType;
    private Label lblQty;
    private Label lblNote;
    private ComboBox cboProduct;
    private ComboBox cboType;
    private NumericUpDown numQuantity;
    private TextBox txtNote;
    private Label lblStock;
    private Button btnSave;
    private GroupBox grpHistory;
    private DataGridView dgvTransactions;
}
