using System.ComponentModel;

namespace SupermarketMdi;

public partial class frmAsyncReport : Form
{
    private record SyncData(DateTime Time, int NewOrders, int TotalOrders, decimal ExchangeRate);

    private record SyncRow(string Time, int NewOrders, int TotalOrders, decimal ExchangeRate);

    private readonly BindingList<SyncRow> _syncRows = new();
    private CancellationTokenSource? _reportCts;
    private CancellationTokenSource? _syncCts;
    private frmMain? _main;

    public frmAsyncReport()
    {
        InitializeComponent();
    }

    private void frmAsyncReport_Load(object sender, EventArgs e)
    {
        _main = MdiParent as frmMain;

        dgvRevenue.AutoGenerateColumns = false;
        AddColumn(dgvRevenue, "Tháng", nameof(MonthRevenue.Month), "");
        AddColumn(dgvRevenue, "Số đơn", nameof(MonthRevenue.Orders), "N0");
        AddColumn(dgvRevenue, "Doanh thu", nameof(MonthRevenue.Revenue), "#,##0 'đ'");

        dgvOrders.AutoGenerateColumns = false;
        AddColumn(dgvOrders, "Giờ", nameof(SyncRow.Time), "");
        AddColumn(dgvOrders, "Đơn mới", nameof(SyncRow.NewOrders), "N0");
        AddColumn(dgvOrders, "Tổng đơn", nameof(SyncRow.TotalOrders), "N0");
        AddColumn(dgvOrders, "Tỷ giá USD", nameof(SyncRow.ExchangeRate), "N0");
        dgvOrders.DataSource = _syncRows;
    }

    private static void AddColumn(DataGridView grid, string header, string property, string format)
    {
        var column = new DataGridViewTextBoxColumn { HeaderText = header, DataPropertyName = property };
        column.DefaultCellStyle.Format = format;
        if (format.Length > 0)
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns.Add(column);
    }

    // ===================== SCENARIO B: ASYNC / AWAIT =====================
    private async void btnLoadReport_Click(object sender, EventArgs e)
    {
        // Sao chép dữ liệu trên UI Thread trước khi đưa xuống Thread phụ
        decimal[] prices = AppData.Products.Select(p => p.Price).ToArray();
        if (prices.Length == 0)
        {
            MessageBox.Show(this, "Chưa có sản phẩm để lập báo cáo.", "Thông báo");
            return;
        }

        using var cts = new CancellationTokenSource();
        _reportCts = cts;
        frmMain? main = _main;

        btnLoadReport.Enabled = false;
        btnCancelReport.Enabled = true;
        dgvRevenue.DataSource = null;
        lblTotal.Text = "Tổng doanh thu: -";
        lblReportStatus.Text = "Đang tải... 0%";
        main?.BeginBusy();

        // Progress<T> tạo trên UI Thread nên callback tự chạy trên UI Thread
        var progress = new Progress<int>(percent =>
        {
            if (!IsDisposed && _reportCts == cts)
                lblReportStatus.Text = $"Đang tải... {percent}%";
        });

        try
        {
            List<MonthRevenue> result = await Task.Run(
                () => ReportService.BuildRevenueReport(prices, progress, cts.Token), cts.Token);

            // Sau await, code tiếp tục trên UI Thread
            if (IsDisposed) return;
            dgvRevenue.DataSource = result;
            lblTotal.Text = $"Tổng doanh thu: {result.Sum(r => r.Revenue):N0} đ";
            lblReportStatus.Text = "Hoàn tất.";
        }
        catch (OperationCanceledException)
        {
            if (!IsDisposed) lblReportStatus.Text = "Đã hủy.";
        }
        finally
        {
            _reportCts = null;
            main?.EndBusy();
            if (!IsDisposed)
            {
                btnLoadReport.Enabled = true;
                btnCancelReport.Enabled = false;
            }
        }
    }

    private void btnCancelReport_Click(object sender, EventArgs e) => _reportCts?.Cancel();

    // ===================== SCENARIO C: TIẾN TRÌNH NỀN + INVOKE =====================
    private void btnStartSync_Click(object sender, EventArgs e)
    {
        _syncCts = new CancellationTokenSource();
        CancellationToken token = _syncCts.Token;
        btnStartSync.Enabled = false;
        btnStopSync.Enabled = true;
        lblLastSync.Text = "Đang đồng bộ (2 giây/lần)...";
        _ = Task.Run(() => SyncLoopAsync(token));
    }

    private void btnStopSync_Click(object sender, EventArgs e)
    {
        StopSync();
        btnStartSync.Enabled = true;
        btnStopSync.Enabled = false;
        lblLastSync.Text = "Đã dừng đồng bộ.";
    }

    private void StopSync()
    {
        _syncCts?.Cancel();
        _syncCts?.Dispose();
        _syncCts = null;
        _main?.ShowSyncStatus("Đồng bộ: tắt");
    }

    // Chạy hoàn toàn trên Thread phụ
    private async Task SyncLoopAsync(CancellationToken token)
    {
        decimal rate = 25_400m;
        int total = 0;
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(2000, token).ConfigureAwait(false);
                rate += Random.Shared.Next(-30, 31);
                int newOrders = Random.Shared.Next(0, 11);
                total += newOrders;
                UpdateSyncUi(new SyncData(DateTime.Now, newOrders, total, rate), token);
            }
        }
        catch (OperationCanceledException)
        {
            // Người dùng dừng đồng bộ hoặc đóng Form
        }
    }

    private void UpdateSyncUi(SyncData data, CancellationToken token)
    {
        if (token.IsCancellationRequested || IsDisposed || !IsHandleCreated) return;

        // Đang ở Thread phụ: chuyển lời gọi về UI Thread
        if (InvokeRequired)
        {
            try
            {
                Invoke(() => UpdateSyncUi(data, token));
            }
            catch (Exception ex) when ((ex is ObjectDisposedException or InvalidOperationException)
                                       && (token.IsCancellationRequested || IsDisposed))
            {
                // Form vừa đóng đúng lúc đang gửi dữ liệu
            }
            return;
        }

        // Từ đây chắc chắn đang ở UI Thread
        lblRate.Text = $"Tỷ giá USD/VND: {data.ExchangeRate:N0}";
        lblNewOrders.Text = $"Đơn mới: {data.NewOrders} | Tổng: {data.TotalOrders:N0}";
        lblLastSync.Text = $"Cập nhật lúc {data.Time:HH:mm:ss}";
        _syncRows.Insert(0, new SyncRow(data.Time.ToString("HH:mm:ss"), data.NewOrders, data.TotalOrders, data.ExchangeRate));
        if (_syncRows.Count > 50) _syncRows.RemoveAt(_syncRows.Count - 1);
        _main?.ShowSyncStatus($"Đồng bộ {data.Time:HH:mm:ss}: +{data.NewOrders} đơn, tỷ giá {data.ExchangeRate:N0}");
    }

    // Dùng FormClosed: nếu người dùng chọn "No" khi thoát thì tiến trình vẫn chạy tiếp
    private void frmAsyncReport_FormClosed(object sender, FormClosedEventArgs e)
    {
        _reportCts?.Cancel();
        StopSync();
    }
}
