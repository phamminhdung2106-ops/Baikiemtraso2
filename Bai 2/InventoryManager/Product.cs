using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace InventoryManager;

public class Product : INotifyPropertyChanged
{
    public const decimal MaxPrice = 1_000_000_000_000m;
    public const int MaxQuantity = 1_000_000;

    private string _id = "";
    private string _name = "";
    private string _category = "";
    private decimal _price;
    private int _quantity;
    private string _imagePath = "";

    public string Id { get => _id; set => SetField(ref _id, value); }
    public string Name { get => _name; set => SetField(ref _name, value); }
    public string Category { get => _category; set => SetField(ref _category, value); }
    public decimal Price { get => _price; set => SetField(ref _price, value); }
    public int Quantity { get => _quantity; set => SetField(ref _quantity, value); }
    public string ImagePath { get => _imagePath; set => SetField(ref _imagePath, value); }

    // Grid chỉ hiển thị tên file, không nạp ảnh vào từng dòng
    [JsonIgnore]
    public string ImageFileName => Path.GetFileName(ImagePath ?? "");

    // Kiểm tra dữ liệu đọc từ file; trả về null nếu hợp lệ
    public string? GetError()
    {
        if (string.IsNullOrWhiteSpace(Id)) return "thiếu mã sản phẩm";
        if (string.IsNullOrWhiteSpace(Name)) return "thiếu tên sản phẩm";
        if (string.IsNullOrWhiteSpace(Category)) return "thiếu loại sản phẩm";
        if (Price < 0 || Price > MaxPrice) return "đơn giá ngoài phạm vi";
        if (Quantity < 0 || Quantity > MaxQuantity) return "số lượng ngoài phạm vi";
        return null;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
