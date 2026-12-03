namespace SupermarketMdi;

public partial class frmMain : Form
{
    private int _busyCount;
    private bool _skipExitConfirm;

    public frmMain(string userName)
    {
        InitializeComponent();
        SetUser(userName);
    }

    private void SetUser(string userName) => lblUser.Text = "Người dùng: " + userName;

    // ===================== SCENARIO A: ĐIỀU HƯỚNG MDI =====================
    private void OpenChild<T>() where T : Form, new()
    {
        T? child = MdiChildren.OfType<T>().FirstOrDefault(f => !f.IsDisposed);
        if (child is not null)
        {
            if (child.WindowState == FormWindowState.Minimized)
                child.WindowState = FormWindowState.Normal;
            child.Activate();
            return;
        }

        child = new T { MdiParent = this };
        child.Show();
    }

    private void mnuProducts_Click(object sender, EventArgs e) => OpenChild<frmProductCatalog>();

    private void mnuStock_Click(object sender, EventArgs e) => OpenChild<frmStockTransaction>();

    private void mnuRevenue_Click(object sender, EventArgs e) => OpenChild<frmAsyncReport>();

    private void mnuCascade_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.Cascade);

    private void mnuTileHorizontal_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.TileHorizontal);

    private void mnuTileVertical_Click(object sender, EventArgs e) => LayoutMdi(MdiLayout.TileVertical);

    // ===================== PROGRESSBAR DÙNG CHUNG (gọi trên UI Thread) =====================
    // Đếm số tác vụ để tác vụ xong trước không tắt thanh của tác vụ còn chạy
    public void BeginBusy()
    {
        _busyCount++;
        UpdateBusy();
    }

    public void EndBusy()
    {
        if (_busyCount > 0) _busyCount--;
        UpdateBusy();
    }

    private void UpdateBusy()
    {
        if (IsDisposed) return;
        prgBusy.Visible = _busyCount > 0;
        lblBusy.Text = _busyCount > 0 ? "Đang xử lý..." : "Sẵn sàng";
    }

    public void ShowSyncStatus(string text) => lblSync.Text = text;

    // ===================== ĐĂNG XUẤT / THOÁT =====================
    private void mnuLogout_Click(object sender, EventArgs e)
    {
        if (!Confirm("Bạn có chắc muốn đăng xuất?", "Đăng xuất")) return;

        foreach (Form child in MdiChildren.ToArray())
            child.Close();

        Hide();
        using var login = new frmLogin();
        if (login.ShowDialog() == DialogResult.OK)
        {
            SetUser(login.UserName);
            Show();
        }
        else
        {
            _skipExitConfirm = true;
            Close();
        }
    }

    private void mnuExit_Click(object sender, EventArgs e) => Close();

    private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (_skipExitConfirm || e.CloseReason == CloseReason.WindowsShutDown) return;
        if (!Confirm("Bạn có chắc chắn muốn thoát?", "Xác nhận thoát"))
            e.Cancel = true;
    }

    private bool Confirm(string message, string title) =>
        MessageBox.Show(this, message, title, MessageBoxButtons.YesNo,
            MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
