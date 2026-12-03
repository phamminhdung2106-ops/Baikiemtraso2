using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace InventoryManager;

public record LoadResult(List<Product> Products, List<string> Errors);

public static class FileService
{
    private static readonly string[] Header = { "Id", "Name", "Category", "Price", "Quantity", "ImagePath" };

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    // ===================== CSV =====================
    public static void ExportCsv(string path, IEnumerable<Product> products, char delimiter)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(delimiter, Header));

        foreach (Product p in products)
        {
            string[] fields =
            {
                p.Id, p.Name, p.Category,
                p.Price.ToString(CultureInfo.InvariantCulture),
                p.Quantity.ToString(CultureInfo.InvariantCulture),
                p.ImagePath
            };
            sb.AppendLine(string.Join(delimiter, fields.Select(f => Escape(f, delimiter))));
        }

        // UTF-8 có BOM để Excel đọc đúng tiếng Việt
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
    }

    // Trường chứa dấu phân cách, dấu nháy hoặc xuống dòng phải đặt trong ""
    private static string Escape(string value, char delimiter)
    {
        if (value.IndexOfAny(new[] { delimiter, '"', '\r', '\n' }) < 0) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }

    public static LoadResult ImportCsv(string path)
    {
        string text = File.ReadAllText(path, Encoding.UTF8);
        string firstLine = text.Split('\n')[0];
        char delimiter = firstLine.Count(c => c == ';') > firstLine.Count(c => c == ',') ? ';' : ',';

        List<List<string>> rows = ParseCsv(text, delimiter);
        if (rows.Count == 0 || !rows[0].Select(h => h.Trim()).SequenceEqual(Header, StringComparer.OrdinalIgnoreCase))
            throw new FormatException("Dòng tiêu đề phải là: " + string.Join(delimiter, Header));

        var products = new List<Product>();
        var errors = new List<string>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 1; i < rows.Count; i++)
        {
            List<string> f = rows[i];
            if (f.All(string.IsNullOrWhiteSpace)) continue;

            string line = $"Bản ghi {i}: ";
            if (f.Count != Header.Length)
            {
                errors.Add(line + "sai số cột");
                continue;
            }

            // Chấp nhận cả dấu chấm và dấu phẩy thập phân, không dùng dấu ngăn hàng nghìn
            if (!decimal.TryParse(f[3].Trim().Replace(',', '.'),
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture, out decimal price))
            {
                errors.Add(line + "đơn giá không hợp lệ");
                continue;
            }

            if (!int.TryParse(f[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int quantity))
            {
                errors.Add(line + "số lượng không hợp lệ");
                continue;
            }

            var product = new Product
            {
                Id = f[0].Trim(),
                Name = f[1].Trim(),
                Category = f[2].Trim(),
                Price = price,
                Quantity = quantity,
                ImagePath = f[5].Trim()
            };
            AddIfValid(product, line, products, errors, ids);
        }

        return new LoadResult(products, errors);
    }

    private static List<List<string>> ParseCsv(string text, char delimiter)
    {
        var rows = new List<List<string>>();
        var row = new List<string>();
        var field = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (inQuotes)
            {
                if (c != '"') field.Append(c);
                else if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                else inQuotes = false;
            }
            else if (c == '"' && field.Length == 0) inQuotes = true;
            else if (c == delimiter) { row.Add(field.ToString()); field.Clear(); }
            else if (c == '\n')
            {
                row.Add(field.ToString()); field.Clear();
                rows.Add(row); row = new List<string>();
            }
            else if (c != '\r') field.Append(c);
        }

        if (inQuotes) throw new FormatException("File CSV thiếu dấu nháy kép đóng.");

        if (field.Length > 0 || row.Count > 0)
        {
            row.Add(field.ToString());
            rows.Add(row);
        }
        return rows;
    }

    // ===================== JSON =====================
    public static void SaveJson(string path, IEnumerable<Product> products)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(products.ToList(), JsonOptions), Encoding.UTF8);
    }

    public static LoadResult LoadJson(string path)
    {
        var items = JsonSerializer.Deserialize<List<Product?>>(File.ReadAllText(path, Encoding.UTF8), JsonOptions)
                    ?? throw new FormatException("File JSON không có dữ liệu.");

        var products = new List<Product>();
        var errors = new List<string>();
        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < items.Count; i++)
        {
            string line = $"Bản ghi {i + 1}: ";
            Product? product = items[i];
            if (product is null) { errors.Add(line + "rỗng"); continue; }
            product.ImagePath ??= "";
            AddIfValid(product, line, products, errors, ids);
        }
        return new LoadResult(products, errors);
    }

    private static void AddIfValid(Product product, string line,
        List<Product> products, List<string> errors, HashSet<string> ids)
    {
        string? error = product.GetError();
        if (error is null && !ids.Add(product.Id)) error = "trùng mã " + product.Id;

        if (error is null) products.Add(product);
        else errors.Add(line + error);
    }

    // ===================== BÁO CÁO TỔNG HỢP =====================
    public static void SaveReport(string path, IReadOnlyCollection<Product> products)
    {
        var sb = new StringBuilder();
        sb.AppendLine("BÁO CÁO TỔNG HỢP KHO HÀNG");
        sb.AppendLine($"Ngày lập: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
        sb.AppendLine(new string('=', 60));
        sb.AppendLine($"Số mặt hàng    : {products.Count}");
        sb.AppendLine($"Tổng số lượng  : {products.Sum(p => (long)p.Quantity):N0}");
        sb.AppendLine($"Tổng giá trị   : {products.Sum(p => p.Price * p.Quantity):N0} đ");
        sb.AppendLine();
        sb.AppendLine("THỐNG KÊ THEO LOẠI");
        foreach (var g in products.GroupBy(p => p.Category).OrderBy(g => g.Key))
            sb.AppendLine($"- {g.Key}: {g.Count()} mặt hàng, SL {g.Sum(p => (long)p.Quantity):N0}, giá trị {g.Sum(p => p.Price * p.Quantity):N0} đ");
        sb.AppendLine();
        sb.AppendLine("CHI TIẾT");
        foreach (Product p in products)
            sb.AppendLine($"{p.Id} | {p.Name} | {p.Category} | {p.Price:N0} đ x {p.Quantity:N0} = {p.Price * p.Quantity:N0} đ");

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
    }
}
