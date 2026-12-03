namespace InventoryManager.GUI
{
    partial class frmInventoryManager
    {
        private System.ComponentModel.IContainer components = null!;

        private MenuStrip menuStripMain = null!;
        private ToolStripMenuItem mnuSystem = null!;
        private ToolStripMenuItem mnuOpenFile = null!;
        private ToolStripMenuItem mnuSaveReport = null!;
        private ToolStripSeparator mnuSysSep = null!;
        private ToolStripMenuItem mnuExit = null!;

        private ToolStripMenuItem mnuTools = null!;
        private ToolStripMenuItem mnuImportCsv = null!;
        private ToolStripMenuItem mnuExportCsv = null!;

        private ToolStrip toolStripMain = null!;
        private ToolStripButton tsbOpenFile = null!;
        private ToolStripButton tsbSaveReport = null!;
        private ToolStripSeparator tssSep1 = null!;
        private ToolStripButton tsbImportCsv = null!;
        private ToolStripButton tsbExportCsv = null!;
        private ToolStripSeparator tssSep2 = null!;
        private ToolStripButton tsbChooseImage = null!;
        private ToolStripButton tsbExit = null!;

        private StatusStrip statusStripMain = null!;
        private ToolStripStatusLabel lblTotalQuantity = null!;
        private ToolStripStatusLabel lblTotalInventoryValue = null!;
        private ToolStripStatusLabel lblRealTimeClock = null!;

        private TableLayoutPanel tlpMain = null!;
        private GroupBox grpInput = null!;
        private Panel pnlInputScroll = null!;
        private TableLayoutPanel tlpInput = null!;
        private Label lblProductId = null!;
        private TextBox txtProductId = null!;
        private Label lblProductName = null!;
        private TextBox txtProductName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblPrice = null!;
        private TextBox txtPrice = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;
        private Label lblImageCaption = null!;
        private TableLayoutPanel tlpImage = null!;
        private PictureBox picProductImage = null!;
        private Button btnChooseImage = null!;
        private Label lblImagePath = null!;
        private TableLayoutPanel tlpButtons = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private GroupBox grpInventory = null!;
        private DataGridView dgvInventory = null!;

        private ErrorProvider errorProvider = null!;
        private System.Windows.Forms.Timer clockTimer = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (picProductImage?.Image != null)
                {
                    var oldImg = picProductImage.Image;
                    picProductImage.Image = null;
                    oldImg.Dispose();
                }
                clockTimer?.Stop();
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStripMain = new MenuStrip();
            mnuSystem = new ToolStripMenuItem();
            mnuOpenFile = new ToolStripMenuItem();
            mnuSaveReport = new ToolStripMenuItem();
            mnuSysSep = new ToolStripSeparator();
            mnuExit = new ToolStripMenuItem();
            mnuTools = new ToolStripMenuItem();
            mnuImportCsv = new ToolStripMenuItem();
            mnuExportCsv = new ToolStripMenuItem();

            toolStripMain = new ToolStrip();
            tsbOpenFile = new ToolStripButton();
            tsbSaveReport = new ToolStripButton();
            tssSep1 = new ToolStripSeparator();
            tsbImportCsv = new ToolStripButton();
            tsbExportCsv = new ToolStripButton();
            tssSep2 = new ToolStripSeparator();
            tsbChooseImage = new ToolStripButton();
            tsbExit = new ToolStripButton();

            statusStripMain = new StatusStrip();
            lblTotalQuantity = new ToolStripStatusLabel();
            lblTotalInventoryValue = new ToolStripStatusLabel();
            lblRealTimeClock = new ToolStripStatusLabel();

            tlpMain = new TableLayoutPanel();
            grpInput = new GroupBox();
            pnlInputScroll = new Panel();
            tlpInput = new TableLayoutPanel();
            lblProductId = new Label();
            txtProductId = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblImageCaption = new Label();
            tlpImage = new TableLayoutPanel();
            picProductImage = new PictureBox();
            btnChooseImage = new Button();
            lblImagePath = new Label();
            tlpButtons = new TableLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            grpInventory = new GroupBox();
            dgvInventory = new DataGridView();

            errorProvider = new ErrorProvider(components);
            clockTimer = new System.Windows.Forms.Timer(components);

            menuStripMain.SuspendLayout();
            toolStripMain.SuspendLayout();
            statusStripMain.SuspendLayout();
            tlpMain.SuspendLayout();
            grpInput.SuspendLayout();
            pnlInputScroll.SuspendLayout();
            tlpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            tlpImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            tlpButtons.SuspendLayout();
            grpInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();

            // errorProvider
            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.AlwaysBlink;

            // clockTimer
            clockTimer.Interval = 1000;
            clockTimer.Tick += ClockTimer_Tick;

            // menuStripMain
            menuStripMain.Font = new Font("Segoe UI", 9.5F);
            menuStripMain.Items.AddRange(new ToolStripItem[] { mnuSystem, mnuTools });

            mnuSystem.Text = "System";
            mnuSystem.DropDownItems.AddRange(new ToolStripItem[]
            {
                mnuOpenFile, mnuSaveReport, mnuSysSep, mnuExit
            });

            mnuOpenFile.Text = "Open File (CSV)...";
            mnuOpenFile.ShortcutKeys = Keys.Control | Keys.O;
            mnuOpenFile.Click += ActionImportCsv_Click;

            mnuSaveReport.Text = "Save Report (CSV)...";
            mnuSaveReport.ShortcutKeys = Keys.Control | Keys.S;
            mnuSaveReport.Click += ActionExportCsv_Click;

            mnuExit.Text = "Exit";
            mnuExit.ShortcutKeys = Keys.Alt | Keys.F4;
            mnuExit.Click += ActionExit_Click;

            mnuTools.Text = "Tools";
            mnuTools.DropDownItems.AddRange(new ToolStripItem[] { mnuImportCsv, mnuExportCsv });

            mnuImportCsv.Text = "Import CSV";
            mnuImportCsv.ShortcutKeys = Keys.Control | Keys.I;
            mnuImportCsv.Click += ActionImportCsv_Click;

            mnuExportCsv.Text = "Export CSV";
            mnuExportCsv.ShortcutKeys = Keys.Control | Keys.E;
            mnuExportCsv.Click += ActionExportCsv_Click;

            // toolStripMain
            toolStripMain.Font = new Font("Segoe UI", 9F);
            toolStripMain.GripStyle = ToolStripGripStyle.Hidden;
            toolStripMain.Items.AddRange(new ToolStripItem[]
            {
                tsbOpenFile, tsbSaveReport, tssSep1,
                tsbImportCsv, tsbExportCsv, tssSep2,
                tsbChooseImage, tsbExit
            });

            tsbOpenFile.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            tsbOpenFile.Text = "Open File";
            tsbOpenFile.Click += ActionImportCsv_Click;

            tsbSaveReport.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            tsbSaveReport.Text = "Save Report";
            tsbSaveReport.Click += ActionExportCsv_Click;

            tsbImportCsv.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            tsbImportCsv.Text = "Import CSV";
            tsbImportCsv.Click += ActionImportCsv_Click;

            tsbExportCsv.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            tsbExportCsv.Text = "Export CSV";
            tsbExportCsv.Click += ActionExportCsv_Click;

            tsbChooseImage.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            tsbChooseImage.Text = "Chọn ảnh";
            tsbChooseImage.Click += BtnChooseImage_Click;

            tsbExit.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            tsbExit.Text = "Exit";
            tsbExit.Click += ActionExit_Click;

            // statusStripMain
            statusStripMain.Font = new Font("Segoe UI", 9F);
            statusStripMain.Items.AddRange(new ToolStripItem[]
            {
                lblTotalQuantity,
                lblTotalInventoryValue,
                lblRealTimeClock
            });

            lblTotalQuantity.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblTotalQuantity.Text = "Tổng số lượng sản phẩm: 0";

            lblTotalInventoryValue.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblTotalInventoryValue.Text = "Tổng giá trị kho hàng: 0 VNĐ";

            lblRealTimeClock.Spring = true;
            lblRealTimeClock.TextAlign = ContentAlignment.MiddleRight;
            lblRealTimeClock.Text = "Đỗ Việt Hoàng (24810310199) | --:--:--";

            // tlpMain (34% Input / 66% Inventory Grid)
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Padding = new Padding(10, 8, 10, 8);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // grpInput
            grpInput.Dock = DockStyle.Fill;
            grpInput.Margin = new Padding(0, 0, 6, 0);
            grpInput.Padding = new Padding(8, 6, 8, 8);
            grpInput.Text = "Thông tin sản phẩm kho && Hình ảnh";

            pnlInputScroll.AutoScroll = true;
            pnlInputScroll.Dock = DockStyle.Fill;
            grpInput.Controls.Add(pnlInputScroll);

            tlpInput.AutoSize = true;
            tlpInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpInput.ColumnCount = 1;
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInput.Dock = DockStyle.Top;
            tlpInput.Padding = new Padding(2, 1, 4, 2);
            tlpInput.RowCount = 14;
            for (int i = 0; i < 14; i++)
            {
                tlpInput.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            lblProductId.AutoSize = true;
            lblProductId.Margin = new Padding(0, 1, 0, 1);
            lblProductId.Text = "Mã sản phẩm (tự động tạo):";
            tlpInput.Controls.Add(lblProductId, 0, 0);

            txtProductId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProductId.Margin = new Padding(0, 0, 24, 2);
            txtProductId.ReadOnly = true;
            tlpInput.Controls.Add(txtProductId, 0, 1);

            lblProductName.AutoSize = true;
            lblProductName.Margin = new Padding(0, 1, 0, 1);
            lblProductName.Text = "Tên sản phẩm:";
            tlpInput.Controls.Add(lblProductName, 0, 2);

            txtProductName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProductName.Margin = new Padding(0, 0, 24, 2);
            txtProductName.PlaceholderText = "Nhập tên sản phẩm kho...";
            tlpInput.Controls.Add(txtProductName, 0, 3);

            lblCategory.AutoSize = true;
            lblCategory.Margin = new Padding(0, 1, 0, 1);
            lblCategory.Text = "Loại sản phẩm:";
            tlpInput.Controls.Add(lblCategory, 0, 4);

            cboCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Margin = new Padding(0, 0, 24, 2);
            tlpInput.Controls.Add(cboCategory, 0, 5);

            lblPrice.AutoSize = true;
            lblPrice.Margin = new Padding(0, 1, 0, 1);
            lblPrice.Text = "Đơn giá (VNĐ):";
            tlpInput.Controls.Add(lblPrice, 0, 6);

            txtPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPrice.Margin = new Padding(0, 0, 24, 2);
            txtPrice.PlaceholderText = "VD: 5000000";
            tlpInput.Controls.Add(txtPrice, 0, 7);

            lblQuantity.AutoSize = true;
            lblQuantity.Margin = new Padding(0, 1, 0, 1);
            lblQuantity.Text = "Số lượng tồn kho:";
            tlpInput.Controls.Add(lblQuantity, 0, 8);

            numQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numQuantity.Margin = new Padding(0, 0, 24, 4);
            numQuantity.Maximum = 100000;
            numQuantity.Minimum = 0;
            numQuantity.ThousandsSeparator = true;
            tlpInput.Controls.Add(numQuantity, 0, 9);

            lblImageCaption.AutoSize = true;
            lblImageCaption.Margin = new Padding(0, 1, 0, 1);
            lblImageCaption.Text = "Ảnh đại diện sản phẩm:";
            tlpInput.Controls.Add(lblImageCaption, 0, 10);

            tlpImage.AutoSize = true;
            tlpImage.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpImage.ColumnCount = 2;
            tlpImage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpImage.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpImage.Dock = DockStyle.Fill;
            tlpImage.Margin = new Padding(0, 0, 0, 1);
            tlpImage.RowCount = 1;
            tlpImage.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.Dock = DockStyle.Fill;
            picProductImage.Height = 82;
            picProductImage.Margin = new Padding(0, 0, 8, 0);
            picProductImage.Name = "picProductImage";
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            tlpImage.Controls.Add(picProductImage, 0, 0);

            btnChooseImage.Anchor = AnchorStyles.Top;
            btnChooseImage.AutoSize = true;
            btnChooseImage.Margin = new Padding(0);
            btnChooseImage.MinimumSize = new Size(92, 28);
            btnChooseImage.Padding = new Padding(8, 2, 8, 2);
            btnChooseImage.Text = "Chọn ảnh";
            btnChooseImage.Click += BtnChooseImage_Click;
            tlpImage.Controls.Add(btnChooseImage, 1, 0);

            tlpInput.Controls.Add(tlpImage, 0, 11);

            lblImagePath.AutoEllipsis = true;
            lblImagePath.Dock = DockStyle.Fill;
            lblImagePath.Height = 20;
            lblImagePath.Margin = new Padding(0, 0, 0, 5);
            lblImagePath.Text = "(Chưa chọn ảnh sản phẩm)";
            tlpInput.Controls.Add(lblImagePath, 0, 12);

            tlpButtons.AutoSize = true;
            tlpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpButtons.ColumnCount = 2;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpButtons.Dock = DockStyle.Fill;
            tlpButtons.Margin = new Padding(0);
            tlpButtons.RowCount = 2;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Height = 30;
            btnAdd.Margin = new Padding(0, 0, 4, 4);
            btnAdd.Text = "Thêm mới";
            btnAdd.Click += BtnAdd_Click;
            tlpButtons.Controls.Add(btnAdd, 0, 0);

            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Height = 30;
            btnUpdate.Margin = new Padding(4, 0, 0, 4);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Click += BtnUpdate_Click;
            tlpButtons.Controls.Add(btnUpdate, 1, 0);

            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Height = 30;
            btnDelete.Margin = new Padding(0, 0, 4, 0);
            btnDelete.Text = "Xóa";
            btnDelete.Click += BtnDelete_Click;
            tlpButtons.Controls.Add(btnDelete, 0, 1);

            btnClear.Dock = DockStyle.Fill;
            btnClear.Height = 30;
            btnClear.Margin = new Padding(4, 0, 0, 0);
            btnClear.Text = "Làm mới";
            btnClear.Click += BtnClear_Click;
            tlpButtons.Controls.Add(btnClear, 1, 1);

            tlpInput.Controls.Add(tlpButtons, 0, 13);
            pnlInputScroll.Controls.Add(tlpInput);
            tlpMain.Controls.Add(grpInput, 0, 0);

            // grpInventory
            grpInventory.Dock = DockStyle.Fill;
            grpInventory.Margin = new Padding(6, 0, 0, 0);
            grpInventory.Padding = new Padding(8);
            grpInventory.Text = "Danh sách Sản phẩm Kho hàng (chỉ hiển thị tên tệp ảnh để tối ưu hiệu năng)";

            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.AutoGenerateColumns = false;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Dock = DockStyle.Fill;
            dgvInventory.MultiSelect = false;
            dgvInventory.ReadOnly = true;
            dgvInventory.RowHeadersVisible = false;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.SelectionChanged += DgvInventory_SelectionChanged;
            dgvInventory.CellClick += DgvInventory_CellClick;
            grpInventory.Controls.Add(dgvInventory);
            tlpMain.Controls.Add(grpInventory, 1, 0);

            // frmInventoryManager
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 720);
            Controls.Add(tlpMain);
            Controls.Add(statusStripMain);
            Controls.Add(toolStripMain);
            Controls.Add(menuStripMain);
            Font = new Font("Segoe UI", 9.5F);
            MainMenuStrip = menuStripMain;
            MinimumSize = new Size(900, 560);
            Name = "frmInventoryManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 2: Phần mềm Quản lý Kho & Xuất Báo cáo Tổng hợp - Đỗ Việt Hoàng (24810310199)";
            Load += FrmInventoryManager_Load;
            FormClosing += FrmInventoryManager_FormClosing;

            menuStripMain.ResumeLayout(false);
            menuStripMain.PerformLayout();
            toolStripMain.ResumeLayout(false);
            toolStripMain.PerformLayout();
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            tlpMain.ResumeLayout(false);
            grpInput.ResumeLayout(false);
            pnlInputScroll.ResumeLayout(false);
            pnlInputScroll.PerformLayout();
            tlpInput.ResumeLayout(false);
            tlpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            tlpImage.ResumeLayout(false);
            tlpImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            tlpButtons.ResumeLayout(false);
            grpInventory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
