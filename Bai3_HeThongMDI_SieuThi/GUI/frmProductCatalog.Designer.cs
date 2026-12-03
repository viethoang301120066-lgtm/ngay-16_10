namespace Supermarket.GUI
{
    partial class frmProductCatalog
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpTop = null!;
        private Label lblHeader = null!;
        private Button btnExportCsv = null!;

        private TableLayoutPanel tlpMain = null!;
        private GroupBox grpInput = null!;
        private Panel pnlScroll = null!;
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
        private TableLayoutPanel tlpImage = null!;
        private PictureBox picProductImage = null!;
        private Button btnChooseImage = null!;
        private Label lblImageName = null!;
        private TableLayoutPanel tlpButtons = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private GroupBox grpProducts = null!;
        private DataGridView dgvProducts = null!;
        private Label lblSummary = null!;

        private ErrorProvider errorProvider = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (picProductImage?.Image != null)
                {
                    var old = picProductImage.Image;
                    picProductImage.Image = null;
                    old.Dispose();
                }
                components?.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlpRoot = new TableLayoutPanel();
            tlpTop = new TableLayoutPanel();
            lblHeader = new Label();
            btnExportCsv = new Button();

            tlpMain = new TableLayoutPanel();
            grpInput = new GroupBox();
            pnlScroll = new Panel();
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
            tlpImage = new TableLayoutPanel();
            picProductImage = new PictureBox();
            btnChooseImage = new Button();
            lblImageName = new Label();
            tlpButtons = new TableLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            grpProducts = new GroupBox();
            dgvProducts = new DataGridView();
            lblSummary = new Label();
            errorProvider = new ErrorProvider(components);

            tlpRoot.SuspendLayout();
            tlpTop.SuspendLayout();
            tlpMain.SuspendLayout();
            grpInput.SuspendLayout();
            pnlScroll.SuspendLayout();
            tlpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            tlpImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            tlpButtons.SuspendLayout();
            grpProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();

            errorProvider.ContainerControl = this;

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(8);
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // tlpTop
            tlpTop.AutoSize = true;
            tlpTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTop.ColumnCount = 2;
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTop.Dock = DockStyle.Fill;
            tlpTop.Margin = new Padding(0, 0, 0, 6);
            tlpTop.RowCount = 1;
            tlpTop.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblHeader.Anchor = AnchorStyles.Left;
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeader.Text = "DANH MỤC SẢN PHẨM & NHẬP XUẤT SIÊU THỊ";
            lblHeader.UseMnemonic = false;
            tlpTop.Controls.Add(lblHeader, 0, 0);

            btnExportCsv.AutoSize = true;
            btnExportCsv.MinimumSize = new Size(105, 28);
            btnExportCsv.Padding = new Padding(8, 0, 8, 0);
            btnExportCsv.Text = "Xuất CSV";
            btnExportCsv.Click += BtnExportCsv_Click;
            tlpTop.Controls.Add(btnExportCsv, 1, 0);
            tlpRoot.Controls.Add(tlpTop, 0, 0);

            // tlpMain
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Margin = new Padding(0, 0, 0, 4);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // grpInput
            grpInput.Dock = DockStyle.Fill;
            grpInput.Margin = new Padding(0, 0, 5, 0);
            grpInput.Padding = new Padding(8, 6, 8, 8);
            grpInput.Text = "Thông tin Sản phẩm";

            pnlScroll.AutoScroll = true;
            pnlScroll.Dock = DockStyle.Fill;
            grpInput.Controls.Add(pnlScroll);

            tlpInput.AutoSize = true;
            tlpInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpInput.ColumnCount = 1;
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInput.Dock = DockStyle.Top;
            tlpInput.RowCount = 13;
            for (int i = 0; i < 13; i++)
            {
                tlpInput.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            lblProductId.AutoSize = true;
            lblProductId.Text = "Mã SP:";
            tlpInput.Controls.Add(lblProductId, 0, 0);

            txtProductId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProductId.Margin = new Padding(0, 0, 22, 3);
            txtProductId.ReadOnly = true;
            tlpInput.Controls.Add(txtProductId, 0, 1);

            lblProductName.AutoSize = true;
            lblProductName.Text = "Tên sản phẩm:";
            tlpInput.Controls.Add(lblProductName, 0, 2);

            txtProductName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProductName.Margin = new Padding(0, 0, 22, 3);
            tlpInput.Controls.Add(txtProductName, 0, 3);

            lblCategory.AutoSize = true;
            lblCategory.Text = "Ngành hàng:";
            tlpInput.Controls.Add(lblCategory, 0, 4);

            cboCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Margin = new Padding(0, 0, 22, 3);
            tlpInput.Controls.Add(cboCategory, 0, 5);

            lblPrice.AutoSize = true;
            lblPrice.Text = "Đơn giá (VNĐ):";
            tlpInput.Controls.Add(lblPrice, 0, 6);

            txtPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPrice.Margin = new Padding(0, 0, 22, 3);
            tlpInput.Controls.Add(txtPrice, 0, 7);

            lblQuantity.AutoSize = true;
            lblQuantity.Text = "Số lượng tồn:";
            tlpInput.Controls.Add(lblQuantity, 0, 8);

            numQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numQuantity.Margin = new Padding(0, 0, 22, 5);
            numQuantity.Maximum = 100000;
            numQuantity.ThousandsSeparator = true;
            tlpInput.Controls.Add(numQuantity, 0, 9);

            tlpImage.AutoSize = true;
            tlpImage.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpImage.ColumnCount = 2;
            tlpImage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpImage.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpImage.Dock = DockStyle.Fill;
            tlpImage.RowCount = 1;
            tlpImage.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            picProductImage.BorderStyle = BorderStyle.FixedSingle;
            picProductImage.Dock = DockStyle.Fill;
            picProductImage.Height = 82;
            picProductImage.Margin = new Padding(0, 0, 6, 0);
            picProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            tlpImage.Controls.Add(picProductImage, 0, 0);

            btnChooseImage.Anchor = AnchorStyles.Top;
            btnChooseImage.AutoSize = true;
            btnChooseImage.MinimumSize = new Size(86, 28);
            btnChooseImage.Padding = new Padding(6, 2, 6, 2);
            btnChooseImage.Text = "Chọn ảnh";
            btnChooseImage.Click += BtnChooseImage_Click;
            tlpImage.Controls.Add(btnChooseImage, 1, 0);
            tlpInput.Controls.Add(tlpImage, 0, 10);

            lblImageName.AutoEllipsis = true;
            lblImageName.Dock = DockStyle.Fill;
            lblImageName.Height = 20;
            lblImageName.Margin = new Padding(0, 2, 0, 6);
            lblImageName.Text = "(Chưa chọn ảnh)";
            tlpInput.Controls.Add(lblImageName, 0, 11);

            tlpButtons.AutoSize = true;
            tlpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpButtons.ColumnCount = 2;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpButtons.Dock = DockStyle.Fill;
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

            tlpInput.Controls.Add(tlpButtons, 0, 12);
            pnlScroll.Controls.Add(tlpInput);
            tlpMain.Controls.Add(grpInput, 0, 0);

            // grpProducts
            grpProducts.Dock = DockStyle.Fill;
            grpProducts.Margin = new Padding(5, 0, 0, 0);
            grpProducts.Padding = new Padding(8);
            grpProducts.Text = "Danh sách Hàng hóa Siêu thị";

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            dgvProducts.CellClick += DgvProducts_CellClick;
            grpProducts.Controls.Add(dgvProducts);
            tlpMain.Controls.Add(grpProducts, 1, 0);

            tlpRoot.Controls.Add(tlpMain, 0, 1);

            lblSummary.AutoSize = true;
            lblSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSummary.Text = "Tổng số lượng hàng: 0 | Tổng giá trị tồn kho: 0 VNĐ";
            tlpRoot.Controls.Add(lblSummary, 0, 2);

            // frmProductCatalog
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 580);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(420, 320);
            Name = "frmProductCatalog";
            Text = "Quản lý Sản phẩm & Kho Siêu thị";
            Load += FrmProductCatalog_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpTop.ResumeLayout(false);
            tlpTop.PerformLayout();
            tlpMain.ResumeLayout(false);
            grpInput.ResumeLayout(false);
            pnlScroll.ResumeLayout(false);
            pnlScroll.PerformLayout();
            tlpInput.ResumeLayout(false);
            tlpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            tlpImage.ResumeLayout(false);
            tlpImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            tlpButtons.ResumeLayout(false);
            grpProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
        }
    }
}
