using System.ComponentModel;

namespace SupermarketMdi;

public partial class frmStockTransaction : Form
{
    public frmStockTransaction()
    {
        InitializeComponent();
    }

    private void frmStockTransaction_Load(object sender, EventArgs e)
    {
        bsPicker.DataSource = AppData.Products;
        cboProduct.DisplayMember = nameof(Product.Name);
        cboProduct.DataSource = bsPicker;

        cboType.Items.AddRange(new object[] { "Nhập kho", "Xuất kho" });
        cboType.SelectedIndex = 0;

        dgvTransactions.AutoGenerateColumns = false;
        AddColumn("Thời gian", nameof(StockTransaction.Time), "dd/MM HH:mm:ss");
        AddColumn("Mã SP", nameof(StockTransaction.ProductId), "");
        AddColumn("Tên sản phẩm", nameof(StockTransaction.ProductName), "");
        AddColumn("Loại", nameof(StockTransaction.Type), "");
        AddColumn("SL", nameof(StockTransaction.Quantity), "N0");
        AddColumn("Ghi chú", nameof(StockTransaction.Note), "");
        dgvTransactions.DataSource = AppData.Transactions;

        AppData.Products.ListChanged += Products_ListChanged;
        ShowStock();
    }

    private void AddColumn(string header, string property, string format)
    {
        var column = new DataGridViewTextBoxColumn { HeaderText = header, DataPropertyName = property };
        column.DefaultCellStyle.Format = format;
        dgvTransactions.Columns.Add(column);
    }

    private void frmStockTransaction_FormClosed(object sender, FormClosedEventArgs e)
    {
        AppData.Products.ListChanged -= Products_ListChanged;
    }

    private void Products_ListChanged(object? sender, ListChangedEventArgs e) => ShowStock();

    private void cboProduct_SelectedIndexChanged(object sender, EventArgs e) => ShowStock();

    private void ShowStock()
    {
        lblStock.Text = cboProduct.SelectedItem is Product p ? $"Tồn hiện tại: {p.Quantity:N0}" : "Tồn hiện tại: -";
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        errorProvider.Clear();
        if (cboProduct.SelectedItem is not Product product)
        {
            errorProvider.SetError(cboProduct, "Vui lòng chọn sản phẩm.");
            return;
        }

        int quantity = (int)numQuantity.Value;
        bool isImport = cboType.SelectedIndex == 0;
        if (quantity <= 0)
        {
            errorProvider.SetError(numQuantity, "Số lượng phải lớn hơn 0.");
            return;
        }
        if (!isImport && quantity > product.Quantity)
        {
            errorProvider.SetError(numQuantity, "Số lượng xuất vượt quá tồn kho.");
            return;
        }
        if (isImport && quantity > Product.MaxQuantity - product.Quantity)
        {
            errorProvider.SetError(numQuantity, $"Tồn kho không được vượt {Product.MaxQuantity:N0}.");
            return;
        }

        product.Quantity += isImport ? quantity : -quantity;   // Form Sản phẩm tự cập nhật theo
        AppData.Transactions.Insert(0, new StockTransaction(DateTime.Now, product.Id, product.Name,
            cboType.Text, quantity, txtNote.Text.Trim()));

        numQuantity.Value = 0;
        txtNote.Clear();
        ShowStock();
    }
}
