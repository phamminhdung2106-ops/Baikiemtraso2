namespace SupermarketMdi;

public record MonthRevenue(string Month, int Orders, decimal Revenue);

public static class ReportService
{
    // Chạy trên Thread phụ: chỉ nhận bản sao dữ liệu, không đụng tới Control
    public static List<MonthRevenue> BuildRevenueReport(decimal[] prices, IProgress<int> progress, CancellationToken token)
    {
        const int steps = 40;
        const int ordersPerStep = 50_000;
        var orders = new int[12];
        var revenue = new decimal[12];

        for (int step = 1; step <= steps; step++)
        {
            token.ThrowIfCancellationRequested();

            for (int i = 0; i < ordersPerStep; i++)
            {
                int month = Random.Shared.Next(12);
                orders[month]++;
                revenue[month] += prices[Random.Shared.Next(prices.Length)] * Random.Shared.Next(1, 4);
            }

            Thread.Sleep(90);                       // giả lập truy xuất CSDL chậm (tổng khoảng 4 giây)
            progress.Report(step * 100 / steps);
        }

        return Enumerable.Range(0, 12)
            .Select(m => new MonthRevenue($"Tháng {m + 1}", orders[m], revenue[m]))
            .ToList();
    }
}
