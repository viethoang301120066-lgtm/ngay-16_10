namespace DeviceManager.GUI
{
    partial class frmDeviceManager
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTitle = null!;
        private Label lblStudent = null!;

        private TableLayoutPanel tlpMain = null!;
        private GroupBox grpInput = null!;
        private TableLayoutPanel tlpInput = null!;
        private Label lblDeviceId = null!;
        private TextBox txtDeviceId = null!;
        private Label lblDeviceName = null!;
        private TextBox txtDeviceName = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblPrice = null!;
        private TextBox txtPrice = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;

        private TableLayoutPanel tlpButtons = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;

        private GroupBox grpDevices = null!;
        private DataGridView dgvDevices = null!;

        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblCount = null!;
        private ToolStripStatusLabel lblInfo = null!;

        private ErrorProvider errorProvider = null!;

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
            tlpHeader = new TableLayoutPanel();
            lblTitle = new Label();
            lblStudent = new Label();

            tlpMain = new TableLayoutPanel();
            grpInput = new GroupBox();
            tlpInput = new TableLayoutPanel();
            lblDeviceId = new Label();
            txtDeviceId = new TextBox();
            lblDeviceName = new Label();
            txtDeviceName = new TextBox();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            tlpButtons = new TableLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();

            grpDevices = new GroupBox();
            dgvDevices = new DataGridView();

            statusStrip = new StatusStrip();
            lblCount = new ToolStripStatusLabel();
            lblInfo = new ToolStripStatusLabel();

            errorProvider = new ErrorProvider(components);

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            tlpMain.SuspendLayout();
            grpInput.SuspendLayout();
            tlpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            tlpButtons.SuspendLayout();
            grpDevices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();
            statusStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();

            // errorProvider
            errorProvider.ContainerControl = this;
            errorProvider.BlinkStyle = ErrorBlinkStyle.AlwaysBlink;

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(10, 8, 10, 8);
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpHeader
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.ColumnCount = 1;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Margin = new Padding(0, 0, 0, 8);
            tlpHeader.RowCount = 2;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Margin = new Padding(0, 0, 0, 2);
            lblTitle.Text = "QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ (DATA BINDING 2 CHIỀU)";
            lblTitle.UseMnemonic = false;
            tlpHeader.Controls.Add(lblTitle, 0, 0);

            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 9F);
            lblStudent.Margin = new Padding(0);
            lblStudent.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | BindingSource + BindingList<T> + ErrorProvider";
            lblStudent.UseMnemonic = false;
            tlpHeader.Controls.Add(lblStudent, 0, 1);

            tlpRoot.Controls.Add(tlpHeader, 0, 0);

            // tlpMain (35% Input / 65% DataGridView)
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Margin = new Padding(0);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // grpInput
            grpInput.Dock = DockStyle.Fill;
            grpInput.Margin = new Padding(0, 0, 6, 0);
            grpInput.Padding = new Padding(10, 8, 10, 10);
            grpInput.Text = "Thông tin thiết bị điện tử";

            tlpInput.AutoSize = true;
            tlpInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpInput.ColumnCount = 1;
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInput.Dock = DockStyle.Top;
            tlpInput.RowCount = 11;
            for (int i = 0; i < 11; i++)
            {
                tlpInput.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            lblDeviceId.AutoSize = true;
            lblDeviceId.Margin = new Padding(0, 1, 0, 1);
            lblDeviceId.Text = "Mã thiết bị (tự động tạo):";
            tlpInput.Controls.Add(lblDeviceId, 0, 0);

            txtDeviceId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDeviceId.Margin = new Padding(0, 0, 24, 4);
            txtDeviceId.Name = "txtDeviceId";
            txtDeviceId.ReadOnly = true;
            tlpInput.Controls.Add(txtDeviceId, 0, 1);

            lblDeviceName.AutoSize = true;
            lblDeviceName.Margin = new Padding(0, 1, 0, 1);
            lblDeviceName.Text = "Tên thiết bị:";
            tlpInput.Controls.Add(lblDeviceName, 0, 2);

            txtDeviceName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDeviceName.Margin = new Padding(0, 0, 24, 4);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.PlaceholderText = "Nhập tên thiết bị điện tử...";
            tlpInput.Controls.Add(txtDeviceName, 0, 3);

            lblCategory.AutoSize = true;
            lblCategory.Margin = new Padding(0, 1, 0, 1);
            lblCategory.Text = "Loại thiết bị:";
            tlpInput.Controls.Add(lblCategory, 0, 4);

            cboCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Margin = new Padding(0, 0, 24, 4);
            cboCategory.Name = "cboCategory";
            tlpInput.Controls.Add(cboCategory, 0, 5);

            lblPrice.AutoSize = true;
            lblPrice.Margin = new Padding(0, 1, 0, 1);
            lblPrice.Text = "Đơn giá (VNĐ):";
            tlpInput.Controls.Add(lblPrice, 0, 6);

            txtPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPrice.Margin = new Padding(0, 0, 24, 4);
            txtPrice.Name = "txtPrice";
            txtPrice.PlaceholderText = "VD: 15000000";
            tlpInput.Controls.Add(txtPrice, 0, 7);

            lblQuantity.AutoSize = true;
            lblQuantity.Margin = new Padding(0, 1, 0, 1);
            lblQuantity.Text = "Số lượng tồn:";
            tlpInput.Controls.Add(lblQuantity, 0, 8);

            numQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numQuantity.Margin = new Padding(0, 0, 24, 8);
            numQuantity.Maximum = 100000;
            numQuantity.Minimum = 0;
            numQuantity.Name = "numQuantity";
            numQuantity.ThousandsSeparator = true;
            tlpInput.Controls.Add(numQuantity, 0, 9);

            // Buttons 2x2
            tlpButtons.AutoSize = true;
            tlpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpButtons.ColumnCount = 2;
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpButtons.Dock = DockStyle.Fill;
            tlpButtons.Margin = new Padding(0, 0, 24, 0);
            tlpButtons.RowCount = 2;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Height = 32;
            btnAdd.Margin = new Padding(0, 0, 4, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Text = "Thêm mới";
            btnAdd.Click += BtnAdd_Click;
            tlpButtons.Controls.Add(btnAdd, 0, 0);

            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Height = 32;
            btnUpdate.Margin = new Padding(4, 0, 0, 5);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Click += BtnUpdate_Click;
            tlpButtons.Controls.Add(btnUpdate, 1, 0);

            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Height = 32;
            btnDelete.Margin = new Padding(0, 0, 4, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Text = "Xóa";
            btnDelete.Click += BtnDelete_Click;
            tlpButtons.Controls.Add(btnDelete, 0, 1);

            btnClear.Dock = DockStyle.Fill;
            btnClear.Height = 32;
            btnClear.Margin = new Padding(4, 0, 0, 0);
            btnClear.Name = "btnClear";
            btnClear.Text = "Làm mới / Hủy";
            btnClear.Click += BtnClear_Click;
            tlpButtons.Controls.Add(btnClear, 1, 1);

            tlpInput.Controls.Add(tlpButtons, 0, 10);
            grpInput.Controls.Add(tlpInput);
            tlpMain.Controls.Add(grpInput, 0, 0);

            // grpDevices
            grpDevices.Dock = DockStyle.Fill;
            grpDevices.Margin = new Padding(6, 0, 0, 0);
            grpDevices.Padding = new Padding(8);
            grpDevices.Text = "Danh sách Thiết bị Điện tử";

            dgvDevices.AllowUserToAddRows = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDevices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDevices.Dock = DockStyle.Fill;
            dgvDevices.MultiSelect = false;
            dgvDevices.Name = "dgvDevices";
            dgvDevices.ReadOnly = true;
            dgvDevices.RowHeadersVisible = false;
            dgvDevices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDevices.SelectionChanged += DgvDevices_SelectionChanged;
            dgvDevices.CellClick += DgvDevices_CellClick;
            grpDevices.Controls.Add(dgvDevices);

            tlpMain.Controls.Add(grpDevices, 1, 0);
            tlpRoot.Controls.Add(tlpMain, 0, 1);

            // statusStrip
            statusStrip.Font = new Font("Segoe UI", 9F);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblCount, lblInfo });

            lblCount.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblCount.Text = "Tổng số thiết bị: 0";

            lblInfo.Spring = true;
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            lblInfo.Text = "Bài 1 - Đỗ Việt Hoàng (24810310199)";

            // frmDeviceManager
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 620);
            Controls.Add(tlpRoot);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(820, 500);
            Name = "frmDeviceManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 1: Quản lý Danh mục Thiết bị Điện tử - Đỗ Việt Hoàng (24810310199)";
            Load += FrmDeviceManager_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tlpMain.ResumeLayout(false);
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            tlpInput.ResumeLayout(false);
            tlpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            tlpButtons.ResumeLayout(false);
            grpDevices.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
