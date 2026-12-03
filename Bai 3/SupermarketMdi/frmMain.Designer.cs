namespace SupermarketMdi;

partial class frmMain
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        menuStrip = new MenuStrip();
        mnuSystem = new ToolStripMenuItem();
        mnuLogout = new ToolStripMenuItem();
        mnuExit = new ToolStripMenuItem();
        mnuCatalog = new ToolStripMenuItem();
        mnuProducts = new ToolStripMenuItem();
        mnuStock = new ToolStripMenuItem();
        mnuReport = new ToolStripMenuItem();
        mnuRevenue = new ToolStripMenuItem();
        mnuWindow = new ToolStripMenuItem();
        mnuCascade = new ToolStripMenuItem();
        mnuTileHorizontal = new ToolStripMenuItem();
        mnuTileVertical = new ToolStripMenuItem();
        statusStrip = new StatusStrip();
        lblUser = new ToolStripStatusLabel();
        lblSync = new ToolStripStatusLabel();
        lblBusy = new ToolStripStatusLabel();
        prgBusy = new ToolStripProgressBar();
        menuStrip.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        // 
        // menuStrip
        // 
        menuStrip.Items.AddRange(new ToolStripItem[] { mnuSystem, mnuCatalog, mnuReport, mnuWindow });
        menuStrip.MdiWindowListItem = mnuWindow;
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1280, 28);
        // 
        // mnuSystem
        // 
        mnuSystem.DropDownItems.AddRange(new ToolStripItem[] { mnuLogout, mnuExit });
        mnuSystem.Name = "mnuSystem";
        mnuSystem.Text = "Hệ thống";
        // 
        // mnuLogout
        // 
        mnuLogout.Click += mnuLogout_Click;
        mnuLogout.Name = "mnuLogout";
        mnuLogout.Text = "Đăng xuất";
        // 
        // mnuExit
        // 
        mnuExit.Click += mnuExit_Click;
        mnuExit.Name = "mnuExit";
        mnuExit.Text = "Thoát";
        // 
        // mnuCatalog
        // 
        mnuCatalog.DropDownItems.AddRange(new ToolStripItem[] { mnuProducts, mnuStock });
        mnuCatalog.Name = "mnuCatalog";
        mnuCatalog.Text = "Danh mục";
        // 
        // mnuProducts
        // 
        mnuProducts.Click += mnuProducts_Click;
        mnuProducts.Name = "mnuProducts";
        mnuProducts.Text = "Quản lý Sản phẩm";
        // 
        // mnuStock
        // 
        mnuStock.Click += mnuStock_Click;
        mnuStock.Name = "mnuStock";
        mnuStock.Text = "Quản lý Nhập xuất";
        // 
        // mnuReport
        // 
        mnuReport.DropDownItems.AddRange(new ToolStripItem[] { mnuRevenue });
        mnuReport.Name = "mnuReport";
        mnuReport.Text = "Báo cáo";
        // 
        // mnuRevenue
        // 
        mnuRevenue.Click += mnuRevenue_Click;
        mnuRevenue.Name = "mnuRevenue";
        mnuRevenue.Text = "Thống kê Doanh thu";
        // 
        // mnuWindow
        // 
        mnuWindow.DropDownItems.AddRange(new ToolStripItem[] { mnuCascade, mnuTileHorizontal, mnuTileVertical });
        mnuWindow.Name = "mnuWindow";
        mnuWindow.Text = "Cửa sổ";
        // 
        // mnuCascade
        // 
        mnuCascade.Click += mnuCascade_Click;
        mnuCascade.Name = "mnuCascade";
        mnuCascade.Text = "Cascade";
        // 
        // mnuTileHorizontal
        // 
        mnuTileHorizontal.Click += mnuTileHorizontal_Click;
        mnuTileHorizontal.Name = "mnuTileHorizontal";
        mnuTileHorizontal.Text = "Tile Horizontal";
        // 
        // mnuTileVertical
        // 
        mnuTileVertical.Click += mnuTileVertical_Click;
        mnuTileVertical.Name = "mnuTileVertical";
        mnuTileVertical.Text = "Tile Vertical";
        // 
        // statusStrip
        // 
        statusStrip.Items.AddRange(new ToolStripItem[] { lblUser, lblSync, lblBusy, prgBusy });
        statusStrip.Location = new Point(0, 732);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(1280, 28);
        // 
        // lblUser
        // 
        lblUser.Name = "lblUser";
        lblUser.Text = "Người dùng:";
        // 
        // lblSync
        // 
        lblSync.Spring = true;
        lblSync.Name = "lblSync";
        lblSync.Text = "Đồng bộ: tắt";
        // 
        // lblBusy
        // 
        lblBusy.Name = "lblBusy";
        lblBusy.Text = "Sẵn sàng";
        // 
        // prgBusy
        // 
        prgBusy.MarqueeAnimationSpeed = 30;
        prgBusy.Style = ProgressBarStyle.Marquee;
        prgBusy.Visible = false;
        prgBusy.Name = "prgBusy";
        prgBusy.Size = new Size(160, 20);
        // 
        // frmMain
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 760);
        Controls.Add(statusStrip);
        Controls.Add(menuStrip);
        Font = new Font("Segoe UI", 10F);
        IsMdiContainer = true;
        MainMenuStrip = menuStrip;
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        FormClosing += frmMain_FormClosing;
        Name = "frmMain";
        Text = "Hệ thống quản lý siêu thị";
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip;
    private ToolStripMenuItem mnuSystem;
    private ToolStripMenuItem mnuLogout;
    private ToolStripMenuItem mnuExit;
    private ToolStripMenuItem mnuCatalog;
    private ToolStripMenuItem mnuProducts;
    private ToolStripMenuItem mnuStock;
    private ToolStripMenuItem mnuReport;
    private ToolStripMenuItem mnuRevenue;
    private ToolStripMenuItem mnuWindow;
    private ToolStripMenuItem mnuCascade;
    private ToolStripMenuItem mnuTileHorizontal;
    private ToolStripMenuItem mnuTileVertical;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblUser;
    private ToolStripStatusLabel lblSync;
    private ToolStripStatusLabel lblBusy;
    private ToolStripProgressBar prgBusy;
}
