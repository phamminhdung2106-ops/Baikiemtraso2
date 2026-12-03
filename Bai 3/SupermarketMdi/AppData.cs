using System.ComponentModel;

namespace SupermarketMdi;

public record StockTransaction(DateTime Time, string ProductId, string ProductName, string Type, int Quantity, string Note);

// Dữ liệu dùng chung cho các Form con (đóng Form con không mất dữ liệu).
// Chỉ được đọc/ghi trên UI Thread.
public static class AppData
{
    public static BindingList<Product> Products { get; } = new()
    {
        new Product { Id = "SP001", Name = "Gạo ST25 5kg", Category = "Thực phẩm", Price = 180000m, Quantity = 50 },
        new Product { Id = "SP002", Name = "Sữa tươi 1L", Category = "Đồ uống", Price = 36000m, Quantity = 120 },
        new Product { Id = "SP003", Name = "Nước rửa chén 750ml", Category = "Gia dụng", Price = 29000m, Quantity = 80 }
    };

    public static BindingList<StockTransaction> Transactions { get; } = new();

    public static int NextProductNumber { get; set; } = 4;
}
