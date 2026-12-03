using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DeviceManager;

// INotifyPropertyChanged: khi thuộc tính đổi, BindingList báo cho Grid tự cập nhật
public class Device : INotifyPropertyChanged
{
    private string _id = "";
    private string _name = "";
    private string _category = "";
    private decimal _price;
    private int _quantity;

    public string Id { get => _id; set => SetField(ref _id, value); }
    public string Name { get => _name; set => SetField(ref _name, value); }
    public string Category { get => _category; set => SetField(ref _category, value); }
    public decimal Price { get => _price; set => SetField(ref _price, value); }
    public int Quantity { get => _quantity; set => SetField(ref _quantity, value); }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
