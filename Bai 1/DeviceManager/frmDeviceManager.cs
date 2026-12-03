using System.ComponentModel;
using System.Globalization;

namespace DeviceManager;

public partial class frmDeviceManager : Form
{
    private readonly BindingList<Device> _devices = new();
    private int _nextNumber = 1;
    private bool _isAddMode = true;

    public frmDeviceManager()
    {
        InitializeComponent();
    }

    // ===================== 1. KHỞI TẠO =====================
    private void frmDeviceManager_Load(object sender, EventArgs e)
    {
        cboCategory.Items.AddRange(new object[]
            { "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện", "Thiết bị mạng" });

        ConfigureGrid();
        SeedData();

        bsDevices.DataSource = _devices;
        dgvDevices.DataSource = bsDevices;

        BindControls();
        bsDevices.CurrentChanged += bsDevices_CurrentChanged;
    }

    private void frmDeviceManager_Shown(object sender, EventArgs e)
    {
        ClearForm();
    }

    private void ConfigureGrid()
    {
        dgvDevices.AutoGenerateColumns = false;
        dgvDevices.Columns.Clear();

        AddColumn("colId", "Mã TB", nameof(Device.Id), 14);
        AddColumn("colName", "Tên thiết bị", nameof(Device.Name), 32);
        AddColumn("colCategory", "Loại", nameof(Device.Category), 22);
        var colPrice = AddColumn("colPrice", "Đơn giá", nameof(Device.Price), 20);
        var colQuantity = AddColumn("colQuantity", "SL tồn", nameof(Device.Quantity), 12);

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
        dgvDevices.Columns.Add(column);
        return column;
    }

    private void SeedData()
    {
        AddDevice("iPhone 15", "Điện thoại", 19990000m, 12);
        AddDevice("Dell Inspiron 15", "Laptop", 15500000m, 7);
        AddDevice("Chuột Logitech M331", "Phụ kiện", 350000m, 40);
    }

    private void AddDevice(string name, string category, decimal price, int quantity)
    {
        _devices.Add(new Device
        {
            Id = FormatId(_nextNumber++),
            Name = name,
            Category = category,
            Price = price,
            Quantity = quantity
        });
    }

    private static string FormatId(int number) => $"TB{number:D3}";

    // ===================== 2. DATA BINDING =====================
    // Đối tượng -> Control: tự động khi đổi dòng.
    // Control -> Đối tượng: chỉ ghi khi bấm Cập nhật và dữ liệu hợp lệ (nên dùng Never).
    private void BindControls()
    {
        Bind(txtDeviceId, nameof(TextBox.Text), nameof(Device.Id));
        Bind(txtDeviceName, nameof(TextBox.Text), nameof(Device.Name));
        Bind(cboCategory, nameof(ComboBox.SelectedItem), nameof(Device.Category));
        Bind(txtPrice, nameof(TextBox.Text), nameof(Device.Price), "0.##");
        Bind(numQuantity, nameof(NumericUpDown.Value), nameof(Device.Quantity));
    }

    private void Bind(Control control, string controlProperty, string dataMember, string format = "")
    {
        var binding = new Binding(controlProperty, bsDevices, dataMember, true, DataSourceUpdateMode.Never)
        {
            FormatString = format
        };
        control.DataBindings.Add(binding);
    }

    // Đổ lại dữ liệu của dòng đang chọn lên các control
    private void ShowCurrentDevice()
    {
        if (bsDevices.Current is not Device) return;

        foreach (Control control in new Control[] { txtDeviceId, txtDeviceName, cboCategory, txtPrice, numQuantity })
        {
            foreach (Binding binding in control.DataBindings)
                binding.ReadValue();
        }

        errorProvider.Clear();
        SetMode(false);
        if (bsDevices.Position < dgvDevices.Rows.Count)
            dgvDevices.Rows[bsDevices.Position].Selected = true;
    }

    private void bsDevices_CurrentChanged(object? sender, EventArgs e)
    {
        ShowCurrentDevice();
    }

    // Bấm lại đúng dòng hiện tại (sau khi Làm mới) thì CurrentChanged không chạy
    private void dgvDevices_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0) ShowCurrentDevice();
    }

    // ===================== 3. VALIDATION =====================
    private bool TryReadInput(out Device input)
    {
        errorProvider.Clear();
        bool isValid = true;

        string name = txtDeviceName.Text.Trim();
        if (name.Length == 0)
        {
            errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống.");
            isValid = false;
        }

        string category = cboCategory.SelectedItem?.ToString() ?? "";
        if (category.Length == 0)
        {
            errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị.");
            isValid = false;
        }

        if (!decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal price))
        {
            errorProvider.SetError(txtPrice, "Đơn giá phải là một số hợp lệ.");
            isValid = false;
        }
        else if (price < 0)
        {
            errorProvider.SetError(txtPrice, "Đơn giá không được nhỏ hơn 0.");
            isValid = false;
        }

        input = new Device
        {
            Name = name,
            Category = category,
            Price = price,
            Quantity = (int)numQuantity.Value
        };
        return isValid;
    }

    private void txtDeviceName_TextChanged(object sender, EventArgs e) => errorProvider.SetError(txtDeviceName, "");

    private void cboCategory_SelectedIndexChanged(object sender, EventArgs e) => errorProvider.SetError(cboCategory, "");

    private void txtPrice_TextChanged(object sender, EventArgs e) => errorProvider.SetError(txtPrice, "");

    // ===================== 4. CHỨC NĂNG =====================
    private void btnAdd_Click(object sender, EventArgs e)
    {
        // Đang xem một thiết bị: chuyển sang chế độ nhập mới để tránh thêm trùng
        if (!_isAddMode)
        {
            ClearForm();
            return;
        }

        if (!TryReadInput(out Device device)) return;

        device.Id = FormatId(_nextNumber++);
        _devices.Add(device);                       // Grid tự hiển thị dòng mới
        bsDevices.Position = _devices.IndexOf(device);
        ShowCurrentDevice();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (_isAddMode || bsDevices.Current is not Device current) return;

        // Đọc hết dữ liệu trên Form trước, vì mỗi lần gán thuộc tính
        // binding sẽ đổ ngược dữ liệu của đối tượng lên các control
        if (!TryReadInput(out Device input)) return;

        current.Name = input.Name;
        current.Category = input.Category;
        current.Price = input.Price;
        current.Quantity = input.Quantity;

        ShowCurrentDevice();
        MessageBox.Show("Cập nhật thành công.", "Thông báo",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_isAddMode || bsDevices.Current is not Device current) return;

        DialogResult result = MessageBox.Show(
            $"Bạn có chắc muốn xóa thiết bị \"{current.Name}\" ({current.Id})?",
            "Xác nhận xóa",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (result != DialogResult.Yes) return;

        _devices.Remove(current);
        ClearForm();
    }

    private void btnClear_Click(object sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        dgvDevices.ClearSelection();
        txtDeviceId.Text = FormatId(_nextNumber);
        txtDeviceName.Clear();
        cboCategory.SelectedIndex = -1;
        txtPrice.Clear();
        numQuantity.Value = 0;
        errorProvider.Clear();
        SetMode(true);
        txtDeviceName.Focus();
    }

    private void SetMode(bool isAddMode)
    {
        _isAddMode = isAddMode;
        btnUpdate.Enabled = !isAddMode;
        btnDelete.Enabled = !isAddMode;
    }
}
