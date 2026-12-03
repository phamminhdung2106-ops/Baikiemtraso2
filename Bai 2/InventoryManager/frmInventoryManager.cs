using System.ComponentModel;
using System.Globalization;
using System.Text.Json;

namespace InventoryManager;

public partial class frmInventoryManager : Form
{
    private readonly BindingList<Product> _products = new();
    private int _nextNumber = 1;
    private bool _isAddMode = true;
    private string _selectedImagePath = "";

    public frmInventoryManager()
    {
        InitializeComponent();
    }

    // ===================== KHỞI TẠO =====================
    private void frmInventoryManager_Load(object sender, EventArgs e)
    {
        LoadIcons();
        cboCategory.Items.AddRange(new object[]
            { "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện", "Thiết bị mạng" });

        ConfigureGrid();
        SeedData();

        bsProducts.DataSource = _products;
        dgvProducts.DataSource = bsProducts;
        BindControls();

        bsProducts.CurrentChanged += bsProducts_CurrentChanged;
        // Mọi thay đổi (Thêm/Sửa/Xóa/Import) đều cập nhật StatusStrip
        _products.ListChanged += (s, args) => UpdateStatus();

        UpdateStatus();
        UpdateClock();
        timerClock.Start();
    }

    private void frmInventoryManager_Shown(object sender, EventArgs e) => ClearForm();

    private void LoadIcons()
    {
        Image open = LoadIcon("open"), save = LoadIcon("save"), import = LoadIcon("import"),
              export = LoadIcon("export"), exit = LoadIcon("exit");

        mnuOpenFile.Image = tsbOpenFile.Image = open;
        mnuSaveReport.Image = tsbSaveReport.Image = save;
        mnuImportCsv.Image = tsbImportCsv.Image = import;
        mnuExportCsv.Image = tsbExportCsv.Image = export;
        mnuExit.Image = tsbExit.Image = exit;
    }

    private static Image LoadIcon(string name)
    {
        using Stream stream = typeof(frmInventoryManager).Assembly.GetManifestResourceStream($"Icons.{name}.png")!;
        using Image image = Image.FromStream(stream);
        return new Bitmap(image);
    }

    private void ConfigureGrid()
    {
        dgvProducts.AutoGenerateColumns = false;
        dgvProducts.Columns.Clear();

        AddColumn("colId", "Mã SP", nameof(Product.Id), 11);
        AddColumn("colName", "Tên sản phẩm", nameof(Product.Name), 26);
        AddColumn("colCategory", "Loại", nameof(Product.Category), 18);
        var colPrice = AddColumn("colPrice", "Đơn giá", nameof(Product.Price), 17);
        var colQuantity = AddColumn("colQuantity", "SL tồn", nameof(Product.Quantity), 10);
        AddColumn("colImage", "File ảnh", nameof(Product.ImageFileName), 18);

        colPrice.DefaultCellStyle.Format = "#,##0 'đ'";
        colPrice.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colQuantity.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
    }

    private DataGridViewTextBoxColumn AddColumn(string name, string header, string property, float weight)
    {
        var column = new DataGridViewTextBoxColumn
        {
            Name = name,
            HeaderText = header,
            DataPropertyName = property,
            FillWeight = weight
        };
        dgvProducts.Columns.Add(column);
        return column;
    }

    private void SeedData()
    {
        _products.Add(new Product { Id = "SP001", Name = "iPhone 15", Category = "Điện thoại", Price = 19990000m, Quantity = 12 });
        _products.Add(new Product { Id = "SP002", Name = "Dell Inspiron 15", Category = "Laptop", Price = 15500000m, Quantity = 7 });
        _products.Add(new Product { Id = "SP003", Name = "Chuột Logitech M331", Category = "Phụ kiện", Price = 350000m, Quantity = 40 });
        _nextNumber = 4;
    }

    // ===================== DATA BINDING =====================
    private void BindControls()
    {
        Bind(txtProductId, nameof(TextBox.Text), nameof(Product.Id));
        Bind(txtProductName, nameof(TextBox.Text), nameof(Product.Name));
        Bind(cboCategory, nameof(ComboBox.SelectedItem), nameof(Product.Category));
        Bind(txtPrice, nameof(TextBox.Text), nameof(Product.Price), "0.##");
        Bind(numQuantity, nameof(NumericUpDown.Value), nameof(Product.Quantity));
    }

    private void Bind(Control control, string controlProperty, string dataMember, string format = "")
    {
        var binding = new Binding(controlProperty, bsProducts, dataMember, true, DataSourceUpdateMode.Never)
        {
            FormatString = format
        };
        control.DataBindings.Add(binding);
    }

    private void ShowCurrentProduct()
    {
        if (bsProducts.Current is not Product current) return;

        foreach (Control control in new Control[] { txtProductId, txtProductName, cboCategory, txtPrice, numQuantity })
        {
            foreach (Binding binding in control.DataBindings)
                binding.ReadValue();
        }

        _selectedImagePath = current.ImagePath;
        ShowImage(_selectedImagePath);
        errorProvider.Clear();
        SetMode(false);
        if (bsProducts.Position < dgvProducts.Rows.Count)
            dgvProducts.Rows[bsProducts.Position].Selected = true;
    }

    private void bsProducts_CurrentChanged(object? sender, EventArgs e) => ShowCurrentProduct();

    private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) ShowCurrentProduct();
    }

    // ===================== HÌNH ẢNH =====================
    private void btnChooseImage_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Chọn ảnh sản phẩm",
            Filter = "File ảnh (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (!ShowImage(dialog.FileName))
        {
            ShowError("Không đọc được file ảnh này.");
            ShowImage(_selectedImagePath);
            return;
        }
        _selectedImagePath = dialog.FileName;
    }

    private void btnRemoveImage_Click(object sender, EventArgs e)
    {
        _selectedImagePath = "";
        ShowImage("");
    }

    // Nạp bản sao của ảnh để không khóa file trên đĩa
    private bool ShowImage(string path)
    {
        Image? old = picProductImage.Image;
        picProductImage.Image = null;
        old?.Dispose();

        if (!File.Exists(path)) return false;

        try
        {
            using var stream = new MemoryStream(File.ReadAllBytes(path));
            using Image image = Image.FromStream(stream);
            picProductImage.Image = new Bitmap(image);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return false;
        }
    }

    // ===================== VALIDATION =====================
    private bool TryReadInput(out Product input)
    {
        errorProvider.Clear();
        bool isValid = true;

        string name = txtProductName.Text.Trim();
        if (name.Length == 0)
        {
            errorProvider.SetError(txtProductName, "Tên sản phẩm không được để trống.");
            isValid = false;
        }

        string category = cboCategory.SelectedItem?.ToString() ?? "";
        if (category.Length == 0)
        {
            errorProvider.SetError(cboCategory, "Vui lòng chọn loại sản phẩm.");
            isValid = false;
        }

        if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price))
        {
            errorProvider.SetError(txtPrice, "Đơn giá phải là một số hợp lệ.");
            isValid = false;
        }
        else if (price < 0 || price > Product.MaxPrice)
        {
            errorProvider.SetError(txtPrice, $"Đơn giá phải từ 0 đến {Product.MaxPrice:N0}.");
            isValid = false;
        }

        input = new Product
        {
            Name = name,
            Category = category,
            Price = price,
            Quantity = (int)numQuantity.Value,
            ImagePath = _selectedImagePath
        };
        return isValid;
    }

    private void txtProductName_TextChanged(object sender, EventArgs e) => errorProvider.SetError(txtProductName, "");

    private void cboCategory_SelectedIndexChanged(object sender, EventArgs e) => errorProvider.SetError(cboCategory, "");

    private void txtPrice_TextChanged(object sender, EventArgs e) => errorProvider.SetError(txtPrice, "");

    // ===================== THÊM / SỬA / XÓA =====================
    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!_isAddMode)
        {
            ClearForm();
            return;
        }
        if (!TryReadInput(out Product product)) return;

        product.Id = FormatId(_nextNumber++);
        _products.Add(product);
        bsProducts.Position = _products.IndexOf(product);
        ShowCurrentProduct();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (_isAddMode || bsProducts.Current is not Product current) return;
        if (!TryReadInput(out Product input)) return;

        current.Name = input.Name;
        current.Category = input.Category;
        current.Price = input.Price;
        current.Quantity = input.Quantity;
        current.ImagePath = input.ImagePath;

        ShowCurrentProduct();
        ShowInfo("Cập nhật thành công.");
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_isAddMode || bsProducts.Current is not Product current) return;
        if (!Confirm($"Bạn có chắc muốn xóa sản phẩm \"{current.Name}\" ({current.Id})?", "Xác nhận xóa")) return;

        _products.Remove(current);
        ClearForm();
    }

    private void btnClear_Click(object sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        dgvProducts.ClearSelection();
        txtProductId.Text = FormatId(_nextNumber);
        txtProductName.Clear();
        cboCategory.SelectedIndex = -1;
        txtPrice.Clear();
        numQuantity.Value = 0;
        _selectedImagePath = "";
        ShowImage("");
        errorProvider.Clear();
        SetMode(true);
        txtProductName.Focus();
    }

    private void SetMode(bool isAddMode)
    {
        _isAddMode = isAddMode;
        btnUpdate.Enabled = !isAddMode;
        btnDelete.Enabled = !isAddMode;
    }

    private static string FormatId(int number) => $"SP{number:D3}";

    // ===================== MỞ / LƯU / NHẬP / XUẤT =====================
    private void OpenFile_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Mở file dữ liệu kho",
            Filter = "Dữ liệu JSON (*.json)|*.json"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            LoadFrom(dialog.FileName, FileService.LoadJson);
    }

    private void SaveReport_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Lưu báo cáo",
            Filter = "Báo cáo tổng hợp (*.txt)|*.txt|Dữ liệu JSON (*.json)|*.json",
            FileName = $"BaoCaoKho_{DateTime.Now:yyyyMMdd}"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        bool isJson = dialog.FilterIndex == 2;
        TrySave(() =>
        {
            if (isJson) FileService.SaveJson(dialog.FileName, _products);
            else FileService.SaveReport(dialog.FileName, _products);
        }, dialog.FileName);
    }

    private void ImportCsv_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Nhập dữ liệu từ CSV",
            Filter = "File CSV (*.csv)|*.csv"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            LoadFrom(dialog.FileName, FileService.ImportCsv);
    }

    private void ExportCsv_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Xuất báo cáo CSV",
            Filter = "CSV phân cách dấu phẩy (*.csv)|*.csv|CSV phân cách dấu chấm phẩy (*.csv)|*.csv",
            FileName = $"KhoHang_{DateTime.Now:yyyyMMdd}.csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        char delimiter = dialog.FilterIndex == 2 ? ';' : ',';
        TrySave(() => FileService.ExportCsv(dialog.FileName, _products, delimiter), dialog.FileName);
    }

    private void TrySave(Action save, string path)
    {
        try
        {
            save();
            ShowInfo("Đã lưu file:\n" + path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            ShowError("Không lưu được file.\n" + ex.Message);
        }
    }

    private void LoadFrom(string path, Func<string, LoadResult> load)
    {
        LoadResult result;
        try
        {
            result = load(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or JsonException)
        {
            ShowError("Không đọc được file.\n" + ex.Message);
            return;
        }

        string errors = string.Join("\n", result.Errors.Take(10));
        if (result.Products.Count == 0)
        {
            ShowError("File không có sản phẩm hợp lệ, danh sách được giữ nguyên.\n" + errors);
            return;
        }

        string question = $"Đọc được {result.Products.Count} sản phẩm, bỏ qua {result.Errors.Count} bản ghi lỗi.\n{errors}\n\n" +
                          "Thay thế danh sách hiện tại?";
        if (!Confirm(question, "Xác nhận nạp dữ liệu")) return;

        ReplaceProducts(result.Products);
    }

    private void ReplaceProducts(List<Product> items)
    {
        foreach (Product p in items)
        {
            if (!cboCategory.Items.Contains(p.Category))
                cboCategory.Items.Add(p.Category);
        }

        // Tạm tắt sự kiện để Grid chỉ vẽ lại một lần
        _products.RaiseListChangedEvents = false;
        _products.Clear();
        foreach (Product p in items) _products.Add(p);
        _products.RaiseListChangedEvents = true;
        _products.ResetBindings();

        // Mã mới = số lớn nhất đang có + 1
        _nextNumber = 1 + items
            .Select(p => p.Id.StartsWith("SP", StringComparison.OrdinalIgnoreCase)
                         && int.TryParse(p.Id.AsSpan(2), out int n) && n >= 0 && n < 1_000_000_000 ? n : 0)
            .Max();

        // Phòng trường hợp mã trong file không theo dạng SPxxx
        while (_products.Any(p => p.Id.Equals(FormatId(_nextNumber), StringComparison.OrdinalIgnoreCase)))
            _nextNumber++;

        ClearForm();
    }

    // ===================== STATUS STRIP =====================
    private void UpdateStatus()
    {
        lblStatusCount.Text = $"Mặt hàng: {_products.Count} | Tổng số lượng: {_products.Sum(p => (long)p.Quantity):N0}";
        lblStatusValue.Text = $"Tổng giá trị kho: {_products.Sum(p => p.Price * p.Quantity):N0} đ";
    }

    private void UpdateClock() => lblStatusTime.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

    private void timerClock_Tick(object sender, EventArgs e) => UpdateClock();

    // ===================== THOÁT =====================
    private void Exit_Click(object sender, EventArgs e) => Close();

    // Dùng chung cho nút Thoát, menu Exit, nút X và Alt+F4
    private void frmInventoryManager_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.WindowsShutDown) return;
        if (!Confirm("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát"))
            e.Cancel = true;
    }

    // ===================== HỘP THOẠI =====================
    private bool Confirm(string message, string title) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    private void ShowInfo(string message) =>
        MessageBox.Show(this, message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
