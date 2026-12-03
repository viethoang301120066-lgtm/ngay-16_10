namespace Supermarket.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null!;

        private MenuStrip menuStripMain = null!;
        private ToolStripMenuItem mnuHeThong = null!;
        private ToolStripMenuItem mnuDangXuat = null!;
        private ToolStripSeparator mnuSep1 = null!;
        private ToolStripMenuItem mnuThoat = null!;

        private ToolStripMenuItem mnuDanhMuc = null!;
        private ToolStripMenuItem mnuQuanLySanPham = null!;
        private ToolStripMenuItem mnuQuanLyNhapXuat = null!;

        private ToolStripMenuItem mnuBaoCao = null!;
        private ToolStripMenuItem mnuThongKeDoanhThu = null!;

        private ToolStripMenuItem mnuCuaSo = null!;
        private ToolStripMenuItem mnuCascade = null!;
        private ToolStripMenuItem mnuTileHorizontal = null!;
        private ToolStripMenuItem mnuTileVertical = null!;

        private StatusStrip statusStripMain = null!;
        private ToolStripStatusLabel lblLoggedInUser = null!;
        private ToolStripStatusLabel lblMainStatus = null!;
        private ToolStripProgressBar prgMainProgress = null!;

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
            menuStripMain = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuSep1 = new ToolStripSeparator();
            mnuThoat = new ToolStripMenuItem();

            mnuDanhMuc = new ToolStripMenuItem();
            mnuQuanLySanPham = new ToolStripMenuItem();
            mnuQuanLyNhapXuat = new ToolStripMenuItem();

            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKeDoanhThu = new ToolStripMenuItem();

            mnuCuaSo = new ToolStripMenuItem();
            mnuCascade = new ToolStripMenuItem();
            mnuTileHorizontal = new ToolStripMenuItem();
            mnuTileVertical = new ToolStripMenuItem();

            statusStripMain = new StatusStrip();
            lblLoggedInUser = new ToolStripStatusLabel();
            lblMainStatus = new ToolStripStatusLabel();
            prgMainProgress = new ToolStripProgressBar();

            menuStripMain.SuspendLayout();
            statusStripMain.SuspendLayout();
            SuspendLayout();

            // menuStripMain
            menuStripMain.Font = new Font("Segoe UI", 9.5F);
            menuStripMain.Items.AddRange(new ToolStripItem[]
            {
                mnuHeThong,
                mnuDanhMuc,
                mnuBaoCao,
                mnuCuaSo
            });
            menuStripMain.MdiWindowListItem = mnuCuaSo;

            // Hệ thống
            mnuHeThong.Text = "Hệ thống";
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangXuat, mnuSep1, mnuThoat });

            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += MnuDangXuat_Click;

            mnuThoat.Text = "Thoát";
            mnuThoat.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuThoat.Click += MnuThoat_Click;

            // Danh mục
            mnuDanhMuc.Text = "Danh mục";
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuQuanLySanPham, mnuQuanLyNhapXuat });

            mnuQuanLySanPham.Text = "Quản lý Sản phẩm";
            mnuQuanLySanPham.ShortcutKeys = Keys.Control | Keys.D1;
            mnuQuanLySanPham.Click += MnuQuanLySanPham_Click;

            mnuQuanLyNhapXuat.Text = "Quản lý Nhập xuất";
            mnuQuanLyNhapXuat.ShortcutKeys = Keys.Control | Keys.D2;
            mnuQuanLyNhapXuat.Click += MnuQuanLyNhapXuat_Click;

            // Báo cáo
            mnuBaoCao.Text = "Báo cáo";
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKeDoanhThu });

            mnuThongKeDoanhThu.Text = "Thống kê Doanh thu";
            mnuThongKeDoanhThu.ShortcutKeys = Keys.Control | Keys.D3;
            mnuThongKeDoanhThu.Click += MnuThongKeDoanhThu_Click;

            // Cửa sổ
            mnuCuaSo.Text = "Cửa sổ";
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuCascade,
                mnuTileHorizontal,
                mnuTileVertical
            });

            mnuCascade.Text = "Cascade (Xếp tầng)";
            mnuCascade.Click += (_, _) => LayoutMdi(MdiLayout.Cascade);

            mnuTileHorizontal.Text = "Tile Horizontal (Xếp ngang)";
            mnuTileHorizontal.Click += (_, _) => LayoutMdi(MdiLayout.TileHorizontal);

            mnuTileVertical.Text = "Tile Vertical (Xếp dọc)";
            mnuTileVertical.Click += (_, _) => LayoutMdi(MdiLayout.TileVertical);

            // statusStripMain
            statusStripMain.Font = new Font("Segoe UI", 9F);
            statusStripMain.Items.AddRange(new ToolStripItem[]
            {
                lblLoggedInUser,
                lblMainStatus,
                prgMainProgress
            });

            lblLoggedInUser.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblLoggedInUser.Text = "Người dùng đăng nhập: Đỗ Việt Hoàng (MSV: 24810310199)";

            lblMainStatus.Spring = true;
            lblMainStatus.TextAlign = ContentAlignment.MiddleRight;
            lblMainStatus.Text = "Trạng thái: Sẵn sàng";

            prgMainProgress.Maximum = 100;
            prgMainProgress.Minimum = 0;
            prgMainProgress.Size = new Size(210, 18);
            prgMainProgress.Style = ProgressBarStyle.Continuous;
            prgMainProgress.Value = 0;

            // frmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 740);
            Controls.Add(statusStripMain);
            Controls.Add(menuStripMain);
            IsMdiContainer = true;
            MainMenuStrip = menuStripMain;
            MinimumSize = new Size(920, 600);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 3: Hệ thống MDI Quản lý Siêu thị & Đồng bộ Bất đồng bộ - Đỗ Việt Hoàng (24810310199)";
            WindowState = FormWindowState.Maximized;

            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
