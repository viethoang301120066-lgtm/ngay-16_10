using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace btap2
{
    public partial class Form1 : Form
    {
        private BindingList<Product> productList;
        private BindingSource bindingSource;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Nạp dữ liệu ComboBox
            cboCategory.Items.AddRange(new string[] { "Điện tử", "Đồ gia dụng", "Thời trang", "Thực phẩm" });

            // Khởi tạo Binding
            productList = new BindingList<Product>();
            bindingSource = new BindingSource { DataSource = productList };

            // Cập nhật StatusStrip mỗi khi danh sách thay đổi
            productList.ListChanged += (s, ev) => UpdateStatusStrip();

            // Cấu hình Grid
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.DataSource = bindingSource;

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Loại", Width = 100 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Đơn Giá", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 60 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ImagePath", HeaderText = "Đường dẫn ảnh", Width = 150 });

            GenerateNewId();
        }

        private void GenerateNewId() => txtProductId.Text = "SP" + DateTime.Now.ToString("HHmmssfff");

        private void UpdateStatusStrip()
        {
            int totalQty = productList.Sum(p => p.Quantity);
            decimal totalVal = productList.Sum(p => p.Quantity * p.Price);
            lblTotalQuantity.Text = $"Tổng SP: {totalQty}";
            lblTotalValue.Text = $"Tổng Giá Trị Kho: {totalVal:N0} VNĐ";
        }

        private void tmrClock_Tick(object sender, EventArgs e)
        {
            lblTime.Text = "Thời gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
        }

        // ================= CRUD CƠ BẢN =================
        private void tsbAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) || cboCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng nhập Tên và Loại sản phẩm!"); return;
            }

            string id = string.IsNullOrWhiteSpace(txtProductId.Text) ? "SP" + DateTime.Now.ToString("HHmmssfff") : txtProductId.Text;

            productList.Add(new Product
            {
                ProductId = id,
                ProductName = txtProductName.Text,
                Category = cboCategory.SelectedItem.ToString(),
                Price = decimal.TryParse(txtPrice.Text, out decimal p) ? p : 0,
                Quantity = (int)numQuantity.Value,
                ImagePath = txtImagePath.Text
            });

            tsbClear_Click(sender, e);
        }

        private void tsbUpdate_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current is Product p)
            {
                p.ProductName = txtProductName.Text;
                p.Category = cboCategory.SelectedItem?.ToString();
                p.Price = decimal.TryParse(txtPrice.Text, out decimal price) ? price : 0;
                p.Quantity = (int)numQuantity.Value;
                p.ImagePath = txtImagePath.Text;

                bindingSource.ResetCurrentItem();
                UpdateStatusStrip();
            }
        }

        private void tsbDelete_Click(object sender, EventArgs e)
        {
            if (bindingSource.Current != null && MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                bindingSource.RemoveCurrent();
            }
        }

        private void tsbClear_Click(object sender, EventArgs e)
        {
            GenerateNewId();
            txtProductName.Clear(); cboCategory.SelectedIndex = -1;
            txtPrice.Clear(); numQuantity.Value = 0;
            txtImagePath.Clear(); picProductImage.Image = null;
        }

        // ================= XỬ LÝ HÌNH ẢNH & FILE =================
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            openFileDialog.Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtImagePath.Text = openFileDialog.FileName;
                picProductImage.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow != null && bindingSource.Current is Product p)
            {
                txtProductId.Text = p.ProductId;
                txtProductName.Text = p.ProductName;
                cboCategory.SelectedItem = p.Category;
                txtPrice.Text = p.Price.ToString("G");
                numQuantity.Value = p.Quantity;
                txtImagePath.Text = p.ImagePath;

                try
                {
                    if (!string.IsNullOrEmpty(p.ImagePath) && File.Exists(p.ImagePath))
                        picProductImage.Image = Image.FromFile(p.ImagePath);
                    else
                        picProductImage.Image = null;
                }
                catch { picProductImage.Image = null; }
            }
        }

        private void mnuExport_Click(object sender, EventArgs e)
        {
            saveFileDialog.Filter = "CSV File (*.csv)|*.csv";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName))
                    {
                        sw.WriteLine("Mã SP,Tên Sản Phẩm,Loại,Đơn Giá,Số Lượng,Đường Dẫn Ảnh");
                        foreach (var item in productList)
                        {
                            sw.WriteLine($"{item.ProductId},{item.ProductName},{item.Category},{item.Price},{item.Quantity},{item.ImagePath}");
                        }
                    }
                    MessageBox.Show("Xuất báo cáo thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi xuất file: " + ex.Message); }
            }
        }

        private void mnuImport_Click(object sender, EventArgs e)
        {
            openFileDialog.Filter = "CSV File (*.csv)|*.csv";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var lines = File.ReadAllLines(openFileDialog.FileName);
                    productList.Clear();
                    for (int i = 1; i < lines.Length; i++)
                    {
                        var data = lines[i].Split(',');
                        if (data.Length >= 6)
                        {
                            productList.Add(new Product
                            {
                                ProductId = data[0],
                                ProductName = data[1],
                                Category = data[2],
                                Price = decimal.Parse(data[3]),
                                Quantity = int.Parse(data[4]),
                                ImagePath = data[5]
                            });
                        }
                    }
                    MessageBox.Show("Nhập dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi định dạng file: " + ex.Message); }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                e.Cancel = true;
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}