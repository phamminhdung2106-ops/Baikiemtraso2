namespace SupermarketMdi;

partial class frmAsyncReport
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
        grpReport = new GroupBox();
        btnLoadReport = new Button();
        btnCancelReport = new Button();
        lblReportStatus = new Label();
        dgvRevenue = new DataGridView();
        lblTotal = new Label();
        grpSync = new GroupBox();
        btnStartSync = new Button();
        btnStopSync = new Button();
        lblRate = new Label();
        lblNewOrders = new Label();
        lblLastSync = new Label();
        dgvOrders = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)dgvRevenue).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
        grpReport.SuspendLayout();
        grpSync.SuspendLayout();
        SuspendLayout();
        // 
        // grpReport
        // 
        grpReport.Controls.Add(btnLoadReport);
        grpReport.Controls.Add(btnCancelReport);
        grpReport.Controls.Add(lblReportStatus);
        grpReport.Controls.Add(dgvRevenue);
        grpReport.Controls.Add(lblTotal);
        grpReport.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpReport.Location = new Point(12, 12);
        grpReport.Name = "grpReport";
        grpReport.Size = new Size(566, 536);
        grpReport.Text = "Báo cáo doanh thu";
        // 
        // btnLoadReport
        // 
        btnLoadReport.UseVisualStyleBackColor = true;
        btnLoadReport.Click += btnLoadReport_Click;
        btnLoadReport.Location = new Point(14, 28);
        btnLoadReport.Name = "btnLoadReport";
        btnLoadReport.Size = new Size(180, 36);
        btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";
        // 
        // btnCancelReport
        // 
        btnCancelReport.UseVisualStyleBackColor = true;
        btnCancelReport.Click += btnCancelReport_Click;
        btnCancelReport.Enabled = false;
        btnCancelReport.Location = new Point(204, 28);
        btnCancelReport.Name = "btnCancelReport";
        btnCancelReport.Size = new Size(80, 36);
        btnCancelReport.Text = "Hủy";
        // 
        // lblReportStatus
        // 
        lblReportStatus.Location = new Point(298, 34);
        lblReportStatus.Name = "lblReportStatus";
        lblReportStatus.Size = new Size(250, 23);
        lblReportStatus.Text = "Chưa tải.";
        // 
        // dgvRevenue
        // 
        dgvRevenue.AllowUserToAddRows = false;
        dgvRevenue.AllowUserToDeleteRows = false;
        dgvRevenue.AllowUserToResizeRows = false;
        dgvRevenue.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRevenue.BackgroundColor = Color.White;
        dgvRevenue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRevenue.MultiSelect = false;
        dgvRevenue.ReadOnly = true;
        dgvRevenue.RowHeadersVisible = false;
        dgvRevenue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRevenue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvRevenue.Location = new Point(14, 76);
        dgvRevenue.Name = "dgvRevenue";
        dgvRevenue.Size = new Size(538, 414);
        // 
        // lblTotal
        // 
        lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblTotal.Location = new Point(14, 500);
        lblTotal.Name = "lblTotal";
        lblTotal.Size = new Size(538, 23);
        lblTotal.Text = "Tổng doanh thu: -";
        // 
        // grpSync
        // 
        grpSync.Controls.Add(btnStartSync);
        grpSync.Controls.Add(btnStopSync);
        grpSync.Controls.Add(lblRate);
        grpSync.Controls.Add(lblNewOrders);
        grpSync.Controls.Add(lblLastSync);
        grpSync.Controls.Add(dgvOrders);
        grpSync.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        grpSync.Location = new Point(590, 12);
        grpSync.Name = "grpSync";
        grpSync.Size = new Size(398, 536);
        grpSync.Text = "Đồng bộ thời gian thực";
        // 
        // btnStartSync
        // 
        btnStartSync.UseVisualStyleBackColor = true;
        btnStartSync.Click += btnStartSync_Click;
        btnStartSync.Location = new Point(14, 28);
        btnStartSync.Name = "btnStartSync";
        btnStartSync.Size = new Size(180, 36);
        btnStartSync.Text = "Bắt đầu đồng bộ";
        // 
        // btnStopSync
        // 
        btnStopSync.UseVisualStyleBackColor = true;
        btnStopSync.Click += btnStopSync_Click;
        btnStopSync.Enabled = false;
        btnStopSync.Location = new Point(204, 28);
        btnStopSync.Name = "btnStopSync";
        btnStopSync.Size = new Size(180, 36);
        btnStopSync.Text = "Dừng đồng bộ";
        // 
        // lblRate
        // 
        lblRate.Location = new Point(14, 78);
        lblRate.Name = "lblRate";
        lblRate.Size = new Size(370, 23);
        lblRate.Text = "Tỷ giá USD/VND: -";
        // 
        // lblNewOrders
        // 
        lblNewOrders.Location = new Point(14, 106);
        lblNewOrders.Name = "lblNewOrders";
        lblNewOrders.Size = new Size(370, 23);
        lblNewOrders.Text = "Đơn mới: -";
        // 
        // lblLastSync
        // 
        lblLastSync.Location = new Point(14, 134);
        lblLastSync.Name = "lblLastSync";
        lblLastSync.Size = new Size(370, 23);
        lblLastSync.Text = "Chưa đồng bộ.";
        // 
        // dgvOrders
        // 
        dgvOrders.AllowUserToAddRows = false;
        dgvOrders.AllowUserToDeleteRows = false;
        dgvOrders.AllowUserToResizeRows = false;
        dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOrders.BackgroundColor = Color.White;
        dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvOrders.MultiSelect = false;
        dgvOrders.ReadOnly = true;
        dgvOrders.RowHeadersVisible = false;
        dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvOrders.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvOrders.Location = new Point(14, 166);
        dgvOrders.Name = "dgvOrders";
        dgvOrders.Size = new Size(370, 356);
        // 
        // frmAsyncReport
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 560);
        Controls.Add(grpReport);
        Controls.Add(grpSync);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(900, 500);
        Load += frmAsyncReport_Load;
        FormClosed += frmAsyncReport_FormClosed;
        Name = "frmAsyncReport";
        Text = "Thống kê doanh thu và đồng bộ";
        ((System.ComponentModel.ISupportInitialize)dgvRevenue).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
        grpReport.ResumeLayout(false);
        grpReport.PerformLayout();
        grpSync.ResumeLayout(false);
        grpSync.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private GroupBox grpReport;
    private Button btnLoadReport;
    private Button btnCancelReport;
    private Label lblReportStatus;
    private DataGridView dgvRevenue;
    private Label lblTotal;
    private GroupBox grpSync;
    private Button btnStartSync;
    private Button btnStopSync;
    private Label lblRate;
    private Label lblNewOrders;
    private Label lblLastSync;
    private DataGridView dgvOrders;
}
