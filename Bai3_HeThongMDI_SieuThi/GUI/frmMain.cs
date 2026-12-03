namespace Supermarket.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Scenario A: Điều hướng MDI chống mở trùng lặp Form con.
        /// Nếu Form con đã mở -> Activate(); nếu chưa -> tạo mới, gán MdiParent = this và Show().
        /// </summary>
        private T OpenOrActivateChild<T>() where T : Form, new()
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T existing)
                {
                    if (existing.WindowState == FormWindowState.Minimized)
                    {
                        existing.WindowState = FormWindowState.Normal;
                    }
                    existing.Activate();
                    return existing;
                }
            }

            var childForm = new T
            {
                MdiParent = this
            };
            childForm.Show();
            return childForm;
        }

        /// <summary>
        /// Cập nhật trạng thái và ProgressBar chung trên StatusStrip của Form Cha MDI an toàn đa luồng.
        /// </summary>
        public void UpdateProgressSafe(int percent, string statusText)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
            {
                return;
            }

            if (this.InvokeRequired)
            {
                try
                {
                    this.Invoke(new Action(() => UpdateProgressSafe(percent, statusText)));
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }
                return;
            }

            prgMainProgress.Value = Math.Clamp(percent, prgMainProgress.Minimum, prgMainProgress.Maximum);
            lblMainStatus.Text = statusText;
        }

        private void MnuQuanLySanPham_Click(object? sender, EventArgs e)
        {
            var form = OpenOrActivateChild<frmProductCatalog>();
            form.SetCatalogMode("Quản lý Sản phẩm Siêu thị");
        }

        private void MnuQuanLyNhapXuat_Click(object? sender, EventArgs e)
        {
            var form = OpenOrActivateChild<frmProductCatalog>();
            form.SetCatalogMode("Quản lý Nhập xuất Tồn kho Siêu thị");
        }

        private void MnuThongKeDoanhThu_Click(object? sender, EventArgs e)
        {
            OpenOrActivateChild<frmAsyncReport>();
        }

        private void MnuDangXuat_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc hiện tại?\nTất cả cửa sổ con đang mở sẽ được đóng lại.",
                "Đăng xuất hệ thống",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                foreach (Form child in this.MdiChildren.ToArray())
                {
                    child.Close();
                }

                lblLoggedInUser.Text = "Người dùng đăng nhập: (Chưa đăng nhập)";
                UpdateProgressSafe(0, "Trạng thái: Đã đăng xuất");

                var relogin = MessageBox.Show(
                    "Đã đăng xuất. Nhấn Yes để đăng nhập lại với tài khoản Đỗ Việt Hoàng, hoặc No để thoát.",
                    "Đăng xuất hoàn tất",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (relogin == DialogResult.Yes)
                {
                    lblLoggedInUser.Text = "Người dùng đăng nhập: Đỗ Việt Hoàng (MSV: 24810310199)";
                    UpdateProgressSafe(0, "Trạng thái: Sẵn sàng");
                }
                else
                {
                    Close();
                }
            }
        }

        private void MnuThoat_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát Hệ thống MDI Quản lý Siêu thị?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
