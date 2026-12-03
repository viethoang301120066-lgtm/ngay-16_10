using System.Globalization;
using Supermarket.BUS;
using Supermarket.DTO;

namespace Supermarket.GUI
{
    public partial class frmAsyncReport : Form
    {
        private readonly RevenueReportBUS _reportBus = new();
        private CancellationTokenSource? _reportCts;
        private CancellationTokenSource? _syncCts;
        private volatile bool _isSyncing;
        private int _syncCycleCount;
        private int _accumulatedOrders;

        public frmAsyncReport()
        {
            InitializeComponent();
        }

        private void FrmAsyncReport_Load(object? sender, EventArgs e)
        {
            ConfigureRevenueGrid();
            ConfigureLiveOrdersGrid();
        }

        private void ConfigureRevenueGrid()
        {
            dgvRevenueReport.AutoGenerateColumns = false;
            dgvRevenueReport.Columns.Clear();

            dgvRevenueReport.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BranchName", HeaderText = "Chi nhánh", FillWeight = 24, MinimumWidth = 100 });
            dgvRevenueReport.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "Ngành hàng chủ lực", FillWeight = 24, MinimumWidth = 100 });
            dgvRevenueReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "OrderCount",
                HeaderText = "Số hóa đơn",
                FillWeight = 14,
                MinimumWidth = 78,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", FormatProvider = CultureInfo.InvariantCulture, Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvRevenueReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Revenue",
                HeaderText = "Doanh thu",
                FillWeight = 24,
                MinimumWidth = 115,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 'VNĐ'", FormatProvider = CultureInfo.InvariantCulture, Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvRevenueReport.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GrowthPercent",
                HeaderText = "Tăng trưởng (%)",
                FillWeight = 14,
                MinimumWidth = 85,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "+0.0'%'", FormatProvider = CultureInfo.InvariantCulture, Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void ConfigureLiveOrdersGrid()
        {
            dgvLiveOrders.AutoGenerateColumns = false;
            dgvLiveOrders.Columns.Clear();

            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Chu kỳ", FillWeight = 10, MinimumWidth = 55 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thời gian", FillWeight = 14, MinimumWidth = 75 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Quầy thu ngân", FillWeight = 24, MinimumWidth = 110 });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Đơn mới",
                FillWeight = 11,
                MinimumWidth = 65,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Doanh thu đợt",
                FillWeight = 18,
                MinimumWidth = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvLiveOrders.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ghi chú đồng bộ", FillWeight = 30, MinimumWidth = 130 });
        }

        private frmMain? GetParentMain() => MdiParent as frmMain;

        // ==================== SCENARIO B: ASYNC / AWAIT + TASK.RUN ====================
        private async void BtnLoadRevenueReport_Click(object? sender, EventArgs e)
        {
            if (_reportCts != null)
            {
                return;
            }

            _reportCts = new CancellationTokenSource();
            var token = _reportCts.Token;

            btnLoadRevenueReport.Enabled = false;
            btnCancelReport.Enabled = true;
            prgReportLocal.Value = 0;
            lblReportStatus.Text = "Đang khởi chạy tác vụ tải báo cáo doanh thu bất đồng bộ...";

            var parentMain = GetParentMain();
            parentMain?.UpdateProgressSafe(0, "Đang tải Báo cáo Doanh thu...");

            var progress = new Progress<ReportProgressDTO>(p =>
            {
                if (IsDisposed || Disposing || token.IsCancellationRequested || _reportCts == null)
                {
                    return;
                }

                prgReportLocal.Value = Math.Clamp(p.Percent, 0, 100);
                lblReportStatus.Text = $"[{p.Percent}%] {p.StepDescription}";
                parentMain?.UpdateProgressSafe(p.Percent, $"Đang tải Báo cáo Doanh thu: {p.Percent}%");
            });

            try
            {
                var rows = await _reportBus.LoadRevenueReportAsync(progress, token);

                if (IsDisposed || Disposing)
                {
                    return;
                }

                dgvRevenueReport.DataSource = null;
                dgvRevenueReport.DataSource = rows;

                decimal sumRevenue = rows.Sum(r => r.Revenue);
                int sumOrders = rows.Sum(r => r.OrderCount);
                lblTotalRevenue.Text = $"Tổng doanh thu hệ thống: {sumRevenue.ToString("#,##0", CultureInfo.InvariantCulture)} VNĐ ({sumOrders:N0} hóa đơn)";
                lblReportStatus.Text = $"Hoàn tất tải báo cáo doanh thu lúc {DateTime.Now:HH:mm:ss}.";
                parentMain?.UpdateProgressSafe(100, "Đã tải xong Báo cáo Doanh thu");
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblReportStatus.Text = "Đã hủy tác vụ tải báo cáo doanh thu.";
                }
                parentMain?.UpdateProgressSafe(0, "Trạng thái: Đã hủy tải báo cáo");
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblReportStatus.Text = $"Lỗi tải báo cáo: {ex.Message}";
                }
                parentMain?.UpdateProgressSafe(0, "Trạng thái: Lỗi tải báo cáo");
            }
            finally
            {
                _reportCts?.Dispose();
                _reportCts = null;
                if (!IsDisposed && !Disposing)
                {
                    btnLoadRevenueReport.Enabled = true;
                    btnCancelReport.Enabled = false;
                }
            }
        }

        private void BtnCancelReport_Click(object? sender, EventArgs e)
        {
            if (_reportCts != null && !_reportCts.IsCancellationRequested)
            {
                btnCancelReport.Enabled = false;
                lblReportStatus.Text = "Đang gửi tín hiệu hủy...";
                _reportCts.Cancel();
            }
        }

        // ==================== SCENARIO C: CROSS-THREAD SAFETY (INVOKE) ====================
        private void BtnStartSync_Click(object? sender, EventArgs e)
        {
            if (_isSyncing)
            {
                return;
            }

            var sessionCts = new CancellationTokenSource();
            _syncCts = sessionCts;
            _isSyncing = true;

            btnStartSync.Enabled = false;
            btnStopSync.Enabled = true;
            lblSyncSummary.Text = "Trạng thái đồng bộ: Đang quét đơn hàng mới mỗi 2 giây...";

            // Chạy tiến trình nền định kỳ 2 giây trên Background Thread bằng Task.Run
            _ = Task.Run(() => RunRealTimeSyncLoop(sessionCts));
        }

        private void RunRealTimeSyncLoop(CancellationTokenSource sessionCts)
        {
            var token = sessionCts.Token;
            var random = new Random();

            try
            {
                while (!token.IsCancellationRequested)
                {
                    int cycle = Interlocked.Increment(ref _syncCycleCount);
                    LiveOrderSyncDTO snapshot = _reportBus.FetchLiveOrderSnapshot(cycle, random);

                    // Bắt buộc chuyển ngữ cảnh về Main UI Thread qua InvokeRequired / Invoke
                    UpdateLiveOrderUiThreadSafe(snapshot, token);

                    Task.Delay(TimeSpan.FromSeconds(2), token).GetAwaiter().GetResult();
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
            finally
            {
                sessionCts.Dispose();
            }
        }

        /// <summary>
        /// Quy tắc Thread Safety bắt buộc: kiểm tra InvokeRequired và dùng this.Invoke(new Action(...))
        /// trước khi cập nhật Label và thêm dòng mới vào DataGridView.
        /// </summary>
        private void UpdateLiveOrderUiThreadSafe(LiveOrderSyncDTO snapshot, CancellationToken token)
        {
            if (token.IsCancellationRequested || !_isSyncing || IsDisposed || Disposing || !IsHandleCreated)
            {
                return;
            }

            if (this.InvokeRequired)
            {
                try
                {
                    this.Invoke(new Action(() => UpdateLiveOrderUiThreadSafe(snapshot, token)));
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }
                return;
            }

            if (token.IsCancellationRequested || !_isSyncing || IsDisposed || Disposing)
            {
                return;
            }

            _accumulatedOrders += snapshot.NewOrders;
            lblSyncSummary.Text =
                $"Trạng thái đồng bộ: Đang hoạt động | Chu kỳ: {snapshot.SyncCycle} | Tổng đơn mới: {_accumulatedOrders:N0} | Cập nhật cuối: {snapshot.SyncedAt:HH:mm:ss}";

            dgvLiveOrders.Rows.Insert(
                0,
                $"#{snapshot.SyncCycle}",
                snapshot.SyncedAt.ToString("HH:mm:ss"),
                snapshot.CounterName,
                snapshot.NewOrders.ToString("N0", CultureInfo.InvariantCulture),
                $"{snapshot.OrderRevenue.ToString("#,##0", CultureInfo.InvariantCulture)} VNĐ",
                snapshot.Note);

            dgvLiveOrders.ClearSelection();
            dgvLiveOrders.Rows[0].Selected = true;
        }

        private void BtnStopSync_Click(object? sender, EventArgs e)
        {
            StopLiveSync();
        }

        private void StopLiveSync()
        {
            _isSyncing = false;
            var oldCts = Interlocked.Exchange(ref _syncCts, null);
            if (oldCts != null)
            {
                try { oldCts.Cancel(); } catch (ObjectDisposedException) { }
            }

            if (!IsDisposed && !Disposing)
            {
                btnStartSync.Enabled = true;
                btnStopSync.Enabled = false;
                lblSyncSummary.Text = $"Trạng thái đồng bộ: Đã dừng | Tổng đơn mới đã quét: {_accumulatedOrders:N0}";
            }
        }

        private void FrmAsyncReport_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_reportCts != null && !_reportCts.IsCancellationRequested)
            {
                _reportCts.Cancel();
            }

            _isSyncing = false;
            var oldSync = Interlocked.Exchange(ref _syncCts, null);
            if (oldSync != null)
            {
                try { oldSync.Cancel(); } catch (ObjectDisposedException) { }
            }

            GetParentMain()?.UpdateProgressSafe(0, "Trạng thái: Sẵn sàng");
        }
    }
}
