namespace btap2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuTools = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuImport = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbAdd = new System.Windows.Forms.ToolStripButton();
            this.tsbUpdate = new System.Windows.Forms.ToolStripButton();
            this.tsbDelete = new System.Windows.Forms.ToolStripButton();
            this.tsbClear = new System.Windows.Forms.ToolStripButton();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.lblTotalQuantity = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTotalValue = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.btnChooseImage = new System.Windows.Forms.Button();
            this.picProductImage = new System.Windows.Forms.PictureBox();
            this.txtImagePath = new System.Windows.Forms.TextBox();
            this.numQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.cboCategory = new System.Windows.Forms.ComboBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtProductId = new System.Windows.Forms.TextBox();
            this.lblId = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.tmrClock = new System.Windows.Forms.Timer(this.components);

            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuTools, this.mnuSystem });
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(884, 28);

            // mnuSystem
            this.mnuSystem.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.mnuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuExit });
            this.mnuSystem.Name = "mnuSystem";
            this.mnuSystem.Text = "Hệ thống";

            // mnuExit
            this.mnuExit.Name = "mnuExit";
            this.mnuExit.Text = "Thoát";
            this.mnuExit.Click += new System.EventHandler(this.mnuExit_Click);

            // mnuTools
            this.mnuTools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnuImport, this.mnuExport });
            this.mnuTools.Name = "mnuTools";
            this.mnuTools.Text = "Công cụ";

            // mnuImport & mnuExport
            this.mnuImport.Name = "mnuImport";
            this.mnuImport.Text = "Nhập file CSV";
            this.mnuImport.Click += new System.EventHandler(this.mnuImport_Click);
            this.mnuExport.Name = "mnuExport";
            this.mnuExport.Text = "Xuất file CSV";
            this.mnuExport.Click += new System.EventHandler(this.mnuExport_Click);

            // toolStrip1
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.tsbAdd, this.tsbUpdate, this.tsbDelete, this.tsbClear });
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(884, 27);

            // ToolStrip Buttons
            this.tsbAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAdd.Name = "tsbAdd"; this.tsbAdd.Text = "Thêm"; this.tsbAdd.Click += new System.EventHandler(this.tsbAdd_Click);

            this.tsbUpdate.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbUpdate.Name = "tsbUpdate"; this.tsbUpdate.Text = "Cập nhật"; this.tsbUpdate.Click += new System.EventHandler(this.tsbUpdate_Click);

            this.tsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbDelete.Name = "tsbDelete"; this.tsbDelete.Text = "Xóa"; this.tsbDelete.Click += new System.EventHandler(this.tsbDelete_Click);

            this.tsbClear.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbClear.Name = "tsbClear"; this.tsbClear.Text = "Làm mới"; this.tsbClear.Click += new System.EventHandler(this.tsbClear_Click);

            // statusStrip1
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblTotalQuantity, this.lblTotalValue, this.lblTime });
            this.statusStrip1.Location = new System.Drawing.Point(0, 535);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(884, 26);

            // Status Labels
            this.lblTotalQuantity.Name = "lblTotalQuantity"; this.lblTotalQuantity.Text = "Tổng SP: 0"; this.lblTotalQuantity.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblTotalValue.Name = "lblTotalValue"; this.lblTotalValue.Text = "Tổng Giá Trị Kho: 0 VNĐ"; this.lblTotalValue.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblTime.Name = "lblTime"; this.lblTime.Text = "Thời gian:";

            // grpInput
            this.grpInput.Controls.Add(this.btnChooseImage); this.grpInput.Controls.Add(this.picProductImage); this.grpInput.Controls.Add(this.txtImagePath); this.grpInput.Controls.Add(this.numQuantity); this.grpInput.Controls.Add(this.lblQuantity); this.grpInput.Controls.Add(this.txtPrice); this.grpInput.Controls.Add(this.lblPrice); this.grpInput.Controls.Add(this.cboCategory); this.grpInput.Controls.Add(this.lblCategory); this.grpInput.Controls.Add(this.txtProductName); this.grpInput.Controls.Add(this.lblName); this.grpInput.Controls.Add(this.txtProductId); this.grpInput.Controls.Add(this.lblId);
            this.grpInput.Location = new System.Drawing.Point(12, 65); this.grpInput.Name = "grpInput"; this.grpInput.Size = new System.Drawing.Size(860, 180); this.grpInput.Text = "Thông tin sản phẩm";

            // Controls Inside GroupBox
            this.lblId.Location = new System.Drawing.Point(20, 30); this.lblId.Name = "lblId"; this.lblId.Text = "Mã SP:"; this.lblId.AutoSize = true;
            this.txtProductId.Location = new System.Drawing.Point(90, 27); this.txtProductId.Name = "txtProductId"; this.txtProductId.ReadOnly = true; this.txtProductId.Size = new System.Drawing.Size(180, 22);

            this.lblName.Location = new System.Drawing.Point(290, 30); this.lblName.Name = "lblName"; this.lblName.Text = "Tên SP:"; this.lblName.AutoSize = true;
            this.txtProductName.Location = new System.Drawing.Point(360, 27); this.txtProductName.Name = "txtProductName"; this.txtProductName.Size = new System.Drawing.Size(200, 22);

            this.lblCategory.Location = new System.Drawing.Point(20, 70); this.lblCategory.Name = "lblCategory"; this.lblCategory.Text = "Loại:"; this.lblCategory.AutoSize = true;
            this.cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cboCategory.Location = new System.Drawing.Point(90, 67); this.cboCategory.Name = "cboCategory"; this.cboCategory.Size = new System.Drawing.Size(180, 24);

            this.lblPrice.Location = new System.Drawing.Point(290, 70); this.lblPrice.Name = "lblPrice"; this.lblPrice.Text = "Đơn giá:"; this.lblPrice.AutoSize = true;
            this.txtPrice.Location = new System.Drawing.Point(360, 67); this.txtPrice.Name = "txtPrice"; this.txtPrice.Size = new System.Drawing.Size(200, 22);

            this.lblQuantity.Location = new System.Drawing.Point(20, 110); this.lblQuantity.Name = "lblQuantity"; this.lblQuantity.Text = "SL Tồn:"; this.lblQuantity.AutoSize = true;
            this.numQuantity.Location = new System.Drawing.Point(90, 107); this.numQuantity.Name = "numQuantity"; this.numQuantity.Size = new System.Drawing.Size(120, 22);

            this.txtImagePath.Location = new System.Drawing.Point(290, 107); this.txtImagePath.Name = "txtImagePath"; this.txtImagePath.ReadOnly = true; this.txtImagePath.Size = new System.Drawing.Size(180, 22);
            this.btnChooseImage.Location = new System.Drawing.Point(480, 105); this.btnChooseImage.Name = "btnChooseImage"; this.btnChooseImage.Size = new System.Drawing.Size(80, 26); this.btnChooseImage.Text = "Chọn ảnh"; this.btnChooseImage.Click += new System.EventHandler(this.btnChooseImage_Click);

            this.picProductImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.picProductImage.Location = new System.Drawing.Point(600, 25); this.picProductImage.Name = "picProductImage"; this.picProductImage.Size = new System.Drawing.Size(140, 140); this.picProductImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            // dgvProducts
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Location = new System.Drawing.Point(12, 260);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(860, 260);
            this.dgvProducts.SelectionChanged += new System.EventHandler(this.dgvProducts_SelectionChanged);

            // tmrClock
            this.tmrClock.Enabled = true;
            this.tmrClock.Interval = 1000;
            this.tmrClock.Tick += new System.EventHandler(this.tmrClock_Tick);

            // Form1
            this.ClientSize = new System.Drawing.Size(884, 561);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Phần mềm Quản lý Kho & Báo cáo";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProductImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuSystem, mnuExit, mnuTools, mnuImport, mnuExport;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbAdd, tsbUpdate, tsbDelete, tsbClear;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalQuantity, lblTotalValue, lblTime;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.TextBox txtProductId, txtProductName, txtPrice, txtImagePath;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblId, lblName, lblCategory, lblPrice, lblQuantity;
        private System.Windows.Forms.PictureBox picProductImage;
        private System.Windows.Forms.Button btnChooseImage;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.Timer tmrClock;
    }
}