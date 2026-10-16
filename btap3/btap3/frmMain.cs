using System;
using System.Linq;
using System.Windows.Forms;

namespace btap3
{
    public class frmMain : Form
    {
        private MenuStrip menuStrip;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblUser;
        private ToolStripProgressBar pbMain;

        public frmMain()
        {
            // 1. Cấu hình Form Cha MDI
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Hệ thống Quản lý Siêu thị - MDI Architecture";

            // 2. Khởi tạo StatusStrip (Thanh trạng thái dưới đáy)
            statusStrip = new StatusStrip();
            lblUser = new ToolStripStatusLabel("Tài khoản đang đăng nhập: Admin | ");
            pbMain = new ToolStripProgressBar() { Visible = false, Width = 300 }; // Ẩn Progress Bar lúc đầu
            statusStrip.Items.AddRange(new ToolStripItem[] { lblUser, pbMain });

            // 3. Khởi tạo MenuStrip (Thanh điều hướng)
            menuStrip = new MenuStrip();

            // Menu: Hệ thống
            var mnuHeThong = new ToolStripMenuItem("Hệ thống");
            mnuHeThong.DropDownItems.Add("Đăng xuất", null, (s, e) => MessageBox.Show("Đã đăng xuất!"));
            mnuHeThong.DropDownItems.Add("Thoát", null, (s, e) => this.Close());

            // Menu: Danh mục
            var mnuDanhMuc = new ToolStripMenuItem("Danh mục");
            mnuDanhMuc.DropDownItems.Add("Quản lý Sản phẩm", null, OpenProductCatalog);

            // Menu: Báo cáo
            var mnuBaoCao = new ToolStripMenuItem("Báo cáo");
            mnuBaoCao.DropDownItems.Add("Thống kê Doanh thu & Đồng bộ (Async)", null, OpenAsyncReport);

            // Menu: Cửa sổ (Bố trí MDI)
            var mnuCuaSo = new ToolStripMenuItem("Cửa sổ");
            mnuCuaSo.DropDownItems.Add("Xếp chồng (Cascade)", null, (s, e) => this.LayoutMdi(MdiLayout.Cascade));
            mnuCuaSo.DropDownItems.Add("Xếp ngang (Tile Horizontal)", null, (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal));
            mnuCuaSo.DropDownItems.Add("Xếp dọc (Tile Vertical)", null, (s, e) => this.LayoutMdi(MdiLayout.TileVertical));

            menuStrip.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuBaoCao, mnuCuaSo });

            this.Controls.Add(statusStrip);
            this.Controls.Add(menuStrip);
            this.MainMenuStrip = menuStrip;
        }

        // --- KIẾN TRÚC ĐIỀU HƯỚNG MDI (Đảm bảo chỉ mở 1 Form) ---
        private void OpenProductCatalog(object sender, EventArgs e)
        {
            var frm = Application.OpenForms.OfType<frmProductCatalog>().FirstOrDefault();
            if (frm != null) frm.Activate(); // Đã mở -> Đưa lên trước
            else { frm = new frmProductCatalog { MdiParent = this }; frm.Show(); } // Chưa mở -> Tạo mới
        }

        private void OpenAsyncReport(object sender, EventArgs e)
        {
            var frm = Application.OpenForms.OfType<frmAsyncReport>().FirstOrDefault();
            if (frm != null) frm.Activate();
            else { frm = new frmAsyncReport { MdiParent = this }; frm.Show(); }
        }

        // --- HÀM HỖ TRỢ CẬP NHẬT PROGRESS BAR TỪ LUỒNG KHÁC (SAFE THREAD) ---
        public void ShowProgress(bool isVisible)
        {
            if (statusStrip.InvokeRequired) statusStrip.Invoke(new Action(() => pbMain.Visible = isVisible));
            else pbMain.Visible = isVisible;
        }

        public void UpdateProgress(int value)
        {
            if (statusStrip.InvokeRequired) statusStrip.Invoke(new Action(() => pbMain.Value = value));
            else pbMain.Value = value;
        }
    }
}