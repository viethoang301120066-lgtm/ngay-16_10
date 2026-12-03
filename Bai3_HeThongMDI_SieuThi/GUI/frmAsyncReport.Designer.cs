namespace Supermarket.GUI
{
    partial class frmAsyncReport
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;

        // Scenario B: Tải Báo Cáo Doanh Thu (Async/Await)
        private GroupBox grpRevenueReport = null!;
        private TableLayoutPanel tlpRevenue = null!;
        private FlowLayoutPanel flpRevenueActions = null!;
        private Button btnLoadRevenueReport = null!;
        private Button btnCancelReport = null!;
        private Label lblReportStatus = null!;
        private ProgressBar prgReportLocal = null!;
        private DataGridView dgvRevenueReport = null!;
        private Label lblTotalRevenue = null!;

        // Scenario C: Đồng bộ Đơn hàng Thời gian thực (Cross-Thread Safety)
        private GroupBox grpLiveSync = null!;
        private TableLayoutPanel tlpLiveSync = null!;
        private FlowLayoutPanel flpSyncActions = null!;
        private Button btnStartSync = null!;
        private Button btnStopSync = null!;
        private Label lblSyncSummary = null!;
        private DataGridView dgvLiveOrders = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlpRoot = new TableLayoutPanel();

            grpRevenueReport = new GroupBox();
            tlpRevenue = new TableLayoutPanel();
            flpRevenueActions = new FlowLayoutPanel();
            btnLoadRevenueReport = new Button();
            btnCancelReport = new Button();
            lblReportStatus = new Label();
            prgReportLocal = new ProgressBar();
            dgvRevenueReport = new DataGridView();
            lblTotalRevenue = new Label();

            grpLiveSync = new GroupBox();
            tlpLiveSync = new TableLayoutPanel();
            flpSyncActions = new FlowLayoutPanel();
            btnStartSync = new Button();
            btnStopSync = new Button();
            lblSyncSummary = new Label();
            dgvLiveOrders = new DataGridView();

            tlpRoot.SuspendLayout();
            grpRevenueReport.SuspendLayout();
            tlpRevenue.SuspendLayout();
            flpRevenueActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRevenueReport).BeginInit();
            grpLiveSync.SuspendLayout();
            tlpLiveSync.SuspendLayout();
            flpSyncActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiveOrders).BeginInit();
            SuspendLayout();

            // tlpRoot (55% Báo cáo Async / 45% Đồng bộ Cross-Thread)
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(8);
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            // ===== SCENARIO B: BÁO CÁO DOANH THU BẤT ĐỒNG BỘ =====
            grpRevenueReport.Dock = DockStyle.Fill;
            grpRevenueReport.Margin = new Padding(0, 0, 0, 6);
            grpRevenueReport.Padding = new Padding(8, 6, 8, 8);
            grpRevenueReport.Text = "Báo cáo Thống kê Doanh thu Bất đồng bộ (Async / Await + Task.Run)";

            tlpRevenue.ColumnCount = 1;
            tlpRevenue.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRevenue.Dock = DockStyle.Fill;
            tlpRevenue.RowCount = 5;
            tlpRevenue.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRevenue.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRevenue.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRevenue.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRevenue.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            flpRevenueActions.AutoSize = true;
            flpRevenueActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpRevenueActions.Dock = DockStyle.Fill;
            flpRevenueActions.Margin = new Padding(0, 0, 0, 4);

            btnLoadRevenueReport.AutoSize = true;
            btnLoadRevenueReport.Margin = new Padding(0, 0, 8, 2);
            btnLoadRevenueReport.MinimumSize = new Size(185, 32);
            btnLoadRevenueReport.Padding = new Padding(10, 2, 10, 2);
            btnLoadRevenueReport.Text = "Tải Báo Cáo Doanh Thu";
            btnLoadRevenueReport.Click += BtnLoadRevenueReport_Click;
            flpRevenueActions.Controls.Add(btnLoadRevenueReport);

            btnCancelReport.AutoSize = true;
            btnCancelReport.Enabled = false;
            btnCancelReport.Margin = new Padding(0, 0, 0, 2);
            btnCancelReport.MinimumSize = new Size(100, 32);
            btnCancelReport.Padding = new Padding(10, 2, 10, 2);
            btnCancelReport.Text = "Hủy tải";
            btnCancelReport.Click += BtnCancelReport_Click;
            flpRevenueActions.Controls.Add(btnCancelReport);

            tlpRevenue.Controls.Add(flpRevenueActions, 0, 0);

            lblReportStatus.AutoSize = true;
            lblReportStatus.Margin = new Padding(0, 0, 0, 4);
            lblReportStatus.Text = "Trạng thái: Sẵn sàng tải báo cáo doanh thu toàn hệ thống siêu thị.";
            tlpRevenue.Controls.Add(lblReportStatus, 0, 1);

            prgReportLocal.Dock = DockStyle.Fill;
            prgReportLocal.Height = 18;
            prgReportLocal.Margin = new Padding(0, 0, 0, 6);
            prgReportLocal.Maximum = 100;
            prgReportLocal.Minimum = 0;
            prgReportLocal.Style = ProgressBarStyle.Continuous;
            tlpRevenue.Controls.Add(prgReportLocal, 0, 2);

            dgvRevenueReport.AllowUserToAddRows = false;
            dgvRevenueReport.AllowUserToDeleteRows = false;
            dgvRevenueReport.AutoGenerateColumns = false;
            dgvRevenueReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevenueReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRevenueReport.Dock = DockStyle.Fill;
            dgvRevenueReport.ReadOnly = true;
            dgvRevenueReport.RowHeadersVisible = false;
            dgvRevenueReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tlpRevenue.Controls.Add(dgvRevenueReport, 0, 3);

            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotalRevenue.Margin = new Padding(0, 4, 0, 0);
            lblTotalRevenue.Text = "Tổng doanh thu hệ thống: 0 VNĐ";
            tlpRevenue.Controls.Add(lblTotalRevenue, 0, 4);

            grpRevenueReport.Controls.Add(tlpRevenue);
            tlpRoot.Controls.Add(grpRevenueReport, 0, 0);

            // ===== SCENARIO C: ĐỒNG BỘ ĐƠN HÀNG THỜI GIAN THỰC (CROSS-THREAD SAFETY) =====
            grpLiveSync.Dock = DockStyle.Fill;
            grpLiveSync.Margin = new Padding(0, 4, 0, 0);
            grpLiveSync.Padding = new Padding(8, 6, 8, 8);
            grpLiveSync.Text = "Đồng bộ Đơn hàng Thời gian thực mỗi 2 giây (Cross-Thread Safety: InvokeRequired / Invoke)";

            tlpLiveSync.ColumnCount = 1;
            tlpLiveSync.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLiveSync.Dock = DockStyle.Fill;
            tlpLiveSync.RowCount = 3;
            tlpLiveSync.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpLiveSync.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpLiveSync.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            flpSyncActions.AutoSize = true;
            flpSyncActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpSyncActions.Dock = DockStyle.Fill;
            flpSyncActions.Margin = new Padding(0, 0, 0, 4);

            btnStartSync.AutoSize = true;
            btnStartSync.Margin = new Padding(0, 0, 8, 2);
            btnStartSync.MinimumSize = new Size(195, 30);
            btnStartSync.Padding = new Padding(8, 2, 8, 2);
            btnStartSync.Text = "Bắt đầu Đồng bộ Đơn hàng";
            btnStartSync.Click += BtnStartSync_Click;
            flpSyncActions.Controls.Add(btnStartSync);

            btnStopSync.AutoSize = true;
            btnStopSync.Enabled = false;
            btnStopSync.Margin = new Padding(0, 0, 0, 2);
            btnStopSync.MinimumSize = new Size(125, 30);
            btnStopSync.Padding = new Padding(8, 2, 8, 2);
            btnStopSync.Text = "Dừng Đồng bộ";
            btnStopSync.Click += BtnStopSync_Click;
            flpSyncActions.Controls.Add(btnStopSync);

            tlpLiveSync.Controls.Add(flpSyncActions, 0, 0);

            lblSyncSummary.AutoSize = true;
            lblSyncSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSyncSummary.Margin = new Padding(0, 0, 0, 4);
            lblSyncSummary.Text = "Trạng thái đồng bộ: Chưa kích hoạt | Tổng đơn hàng mới: 0 | Cập nhật cuối: --:--:--";
            tlpLiveSync.Controls.Add(lblSyncSummary, 0, 1);

            dgvLiveOrders.AllowUserToAddRows = false;
            dgvLiveOrders.AllowUserToDeleteRows = false;
            dgvLiveOrders.AutoGenerateColumns = false;
            dgvLiveOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLiveOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLiveOrders.Dock = DockStyle.Fill;
            dgvLiveOrders.ReadOnly = true;
            dgvLiveOrders.RowHeadersVisible = false;
            dgvLiveOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tlpLiveSync.Controls.Add(dgvLiveOrders, 0, 2);

            grpLiveSync.Controls.Add(tlpLiveSync);
            tlpRoot.Controls.Add(grpLiveSync, 0, 1);

            // frmAsyncReport
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 620);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(420, 320);
            Name = "frmAsyncReport";
            Text = "Báo cáo Thống kê Doanh thu & Đồng bộ Thời gian thực";
            Load += FrmAsyncReport_Load;
            FormClosing += FrmAsyncReport_FormClosing;

            tlpRoot.ResumeLayout(false);
            grpRevenueReport.ResumeLayout(false);
            tlpRevenue.ResumeLayout(false);
            tlpRevenue.PerformLayout();
            flpRevenueActions.ResumeLayout(false);
            flpRevenueActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRevenueReport).EndInit();
            grpLiveSync.ResumeLayout(false);
            tlpLiveSync.ResumeLayout(false);
            tlpLiveSync.PerformLayout();
            flpSyncActions.ResumeLayout(false);
            flpSyncActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLiveOrders).EndInit();
            ResumeLayout(false);
        }
    }
}
