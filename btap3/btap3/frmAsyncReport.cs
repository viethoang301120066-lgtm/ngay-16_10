using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace btap3
{
    public class frmAsyncReport : Form
    {
        private Button btnLoadReport;
        private ListBox lstLiveSync;
        private bool isSyncing = true;

        public frmAsyncReport()
        {
            this.Text = "Thống kê Doanh thu & Đồng bộ";
            this.Size = new System.Drawing.Size(550, 450);

            // Giao diện
            btnLoadReport = new Button
            {
                Text = "TẢI BÁO CÁO DOANH THU (Chạy ngầm 5 giây)",
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = System.Drawing.Color.LightSkyBlue,
                Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold)
            };
            btnLoadReport.Click += BtnLoadReport_Click;

            lstLiveSync = new ListBox { Dock = DockStyle.Fill, Font = new System.Drawing.Font("Consolas", 10) };
            lstLiveSync.Items.Add("--- Lịch sử đồng bộ thời gian thực ---");

            this.Controls.Add(lstLiveSync);
            this.Controls.Add(btnLoadReport);

            // Dừng luồng ngầm khi người dùng bấm tắt form này
            this.FormClosing += (s, e) => isSyncing = false;

            // Kích hoạt luồng chạy ngầm ngay khi mở form
            StartLiveSync();
        }

        // =========================================================================
        // TẢI DỮ LIỆU BẤT ĐỒNG BỘ (ASYNC/AWAIT & TASK.RUN)
        // =========================================================================
        private async void BtnLoadReport_Click(object sender, EventArgs e)
        {
            btnLoadReport.Enabled = false;
            btnLoadReport.Text = "Đang tính toán dữ liệu nặng, giao diện vẫn không bị đơ...";

            var parentForm = (frmMain)this.MdiParent;
            parentForm.ShowProgress(true);

            // Đẩy tác vụ nặng xuống luồng phụ
            await Task.Run(async () =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    await Task.Delay(1000); // Giả lập mất 1 giây tính toán mỗi bước
                    parentForm.UpdateProgress(i * 20);
                }
            });

            parentForm.ShowProgress(false);
            parentForm.UpdateProgress(0);

            MessageBox.Show("Truy xuất báo cáo doanh thu thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

            btnLoadReport.Text = "TẢI BÁO CÁO DOANH THU (Chạy ngầm 5 giây)";
            btnLoadReport.Enabled = true;
        }

        // =========================================================================
        // CẬP NHẬT UI AN TOÀN TỪ LUỒNG NGẦM (CROSS-THREAD)
        // =========================================================================
        private void StartLiveSync()
        {
            Task.Run(async () =>
            {
                Random rnd = new Random();
                while (isSyncing)
                {
                    await Task.Delay(2000); // Quét 2s / lần
                    int newOrders = rnd.Next(1, 15);
                    string syncMessage = $"[Đồng bộ] Vừa nhận {newOrders} đơn hàng lúc {DateTime.Now:HH:mm:ss}";

                    // QUY TẮC THREAD SAFETY (Invoke)
                    if (lstLiveSync.InvokeRequired)
                    {
                        lstLiveSync.Invoke(new Action(() => lstLiveSync.Items.Insert(1, syncMessage)));
                    }
                    else
                    {
                        lstLiveSync.Items.Insert(1, syncMessage);
                    }
                }
            });
        }
    }
}