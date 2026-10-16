using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace btap3
{
    public class frmProductCatalog : Form
    {
        private BindingList<Product> productList;
        private BindingSource bindingSource;
        private ErrorProvider errorProvider;

        private ToolStrip toolStrip1;
        private ToolStripButton tsbAdd, tsbUpdate, tsbDelete, tsbClear;
        private GroupBox grpInput;
        private TextBox txtProductId, txtProductName, txtPrice, txtImagePath;
        private ComboBox cboCategory;
        private NumericUpDown numQuantity;
        private Label lblId, lblName, lblCategory, lblPrice, lblQuantity;
        private PictureBox picProductImage;
        private Button btnChooseImage;
        private DataGridView dgvProducts;
        private OpenFileDialog openFileDialog;

        public frmProductCatalog()
        {
            this.Text = "Quản lý Sản phẩm (Kế thừa Bài 1 & 2)";
            this.Size = new Size(880, 560);

            errorProvider = new ErrorProvider();

            // --- 1. ToolStrip (Thanh công cụ) ---
            toolStrip1 = new ToolStrip();
            tsbAdd = new ToolStripButton("Thêm mới") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            tsbUpdate = new ToolStripButton("Cập nhật") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            tsbDelete = new ToolStripButton("Xóa") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            tsbClear = new ToolStripButton("Làm mới") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            toolStrip1.Items.AddRange(new ToolStripItem[] { tsbAdd, tsbUpdate, tsbDelete, tsbClear });

            // --- 2. Khu vực Nhập liệu (GroupBox) ---
            grpInput = new GroupBox { Text = "Thông tin thiết bị", Location = new Point(12, 40), Size = new Size(840, 180) };

            lblId = new Label { Text = "Mã TB:", Location = new Point(20, 30), AutoSize = true };
            txtProductId = new TextBox { Location = new Point(90, 27), Size = new Size(180, 22), ReadOnly = true };

            lblName = new Label { Text = "Tên TB:", Location = new Point(290, 30), AutoSize = true };
            txtProductName = new TextBox { Location = new Point(360, 27), Size = new Size(200, 22) };

            lblCategory = new Label { Text = "Loại TB:", Location = new Point(20, 70), AutoSize = true };
            cboCategory = new ComboBox { Location = new Point(90, 67), Size = new Size(180, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            cboCategory.Items.AddRange(new string[] { "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện", "Smartwatch" });

            lblPrice = new Label { Text = "Đơn giá:", Location = new Point(290, 70), AutoSize = true };
            txtPrice = new TextBox { Location = new Point(360, 67), Size = new Size(200, 22) };

            lblQuantity = new Label { Text = "SL Tồn:", Location = new Point(20, 110), AutoSize = true };
            numQuantity = new NumericUpDown { Location = new Point(90, 107), Size = new Size(120, 22), Maximum = 10000 };

            txtImagePath = new TextBox { Location = new Point(290, 107), Size = new Size(180, 22), ReadOnly = true };
            btnChooseImage = new Button { Text = "Chọn ảnh", Location = new Point(480, 105), Size = new Size(80, 26) };
            picProductImage = new PictureBox { Location = new Point(600, 20), Size = new Size(140, 140), BorderStyle = BorderStyle.FixedSingle, SizeMode = PictureBoxSizeMode.Zoom };

            grpInput.Controls.AddRange(new Control[] { lblId, txtProductId, lblName, txtProductName, lblCategory, cboCategory, lblPrice, txtPrice, lblQuantity, numQuantity, txtImagePath, btnChooseImage, picProductImage });

            // --- 3. Bảng Dữ liệu (DataGridView) ---
            dgvProducts = new DataGridView { Location = new Point(12, 230), Size = new Size(840, 270), AllowUserToAddRows = false, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
            openFileDialog = new OpenFileDialog { Filter = "Image Files|*.jpg;*.png;*.bmp" };

            this.Controls.Add(dgvProducts);
            this.Controls.Add(grpInput);
            this.Controls.Add(toolStrip1);

            // --- 4. Gắn sự kiện (Events) ---
            tsbAdd.Click += TsbAdd_Click;
            tsbUpdate.Click += TsbUpdate_Click;
            tsbDelete.Click += TsbDelete_Click;
            tsbClear.Click += TsbClear_Click;
            btnChooseImage.Click += BtnChooseImage_Click;
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;

            // --- 5. Data Binding ---
            productList = new BindingList<Product>();
            bindingSource = new BindingSource { DataSource = productList };

            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.DataSource = bindingSource;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã TB", Width = 100 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Thiết Bị", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Loại Thiết Bị", Width = 130 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn Giá", Width = 120, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Số Lượng", Width = 90 });

            GenerateNewId();
        }

        // Kiểm tra hợp lệ dữ liệu (Validation - ErrorProvider)
        private bool ValidateInput()
        {
            bool isValid = true;
            errorProvider.Clear();
            if (string.IsNullOrWhiteSpace(txtProductName.Text)) { errorProvider.SetError(txtProductName, "Tên thiết bị không được để trống!"); isValid = false; }
            if (cboCategory.SelectedIndex == -1) { errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị!"); isValid = false; }
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0) { errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0!"); isValid = false; }
            return isValid;
        }

        private void GenerateNewId() => txtProductId.Text = "TB" + DateTime.Now.ToString("HHmmssfff");

        private void TsbAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            string id = string.IsNullOrWhiteSpace(txtProductId.Text) ? "TB" + DateTime.Now.ToString("HHmmssfff") : txtProductId.Text;

            productList.Add(new Product { ProductId = id, ProductName = txtProductName.Text, Category = cboCategory.SelectedItem.ToString(), Price = decimal.Parse(txtPrice.Text), Quantity = (int)numQuantity.Value, ImagePath = txtImagePath.Text });
            MessageBox.Show("Thêm thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TsbClear_Click(sender, e);
        }

        private void TsbUpdate_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current == null) { MessageBox.Show("Vui lòng chọn thiết bị!"); return; }
            if (!ValidateInput()) return;

            var p = (Product)bindingSource.Current;
            p.ProductName = txtProductName.Text; p.Category = cboCategory.SelectedItem.ToString(); p.Price = decimal.Parse(txtPrice.Text); p.Quantity = (int)numQuantity.Value; p.ImagePath = txtImagePath.Text;
            bindingSource.ResetCurrentItem();
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TsbDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current != null && MessageBox.Show("Xóa thiết bị này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                bindingSource.RemoveCurrent();
        }

        private void TsbClear_Click(object sender, EventArgs e)
        {
            bindingSource.SuspendBinding();
            GenerateNewId(); txtProductName.Clear(); cboCategory.SelectedIndex = -1; txtPrice.Clear(); numQuantity.Value = 0; txtImagePath.Clear(); picProductImage.Image = null; errorProvider.Clear();
            bindingSource.ResumeBinding();
        }

        private void BtnChooseImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtImagePath.Text = openFileDialog.FileName;
                picProductImage.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void DgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null && bindingSource.Current is Product p)
            {
                txtProductId.Text = p.ProductId; txtProductName.Text = p.ProductName; cboCategory.SelectedItem = p.Category; txtPrice.Text = p.Price.ToString("G"); numQuantity.Value = p.Quantity; txtImagePath.Text = p.ImagePath;
                try { picProductImage.Image = File.Exists(p.ImagePath) ? Image.FromFile(p.ImagePath) : null; } catch { picProductImage.Image = null; }
            }
        }
    }
}