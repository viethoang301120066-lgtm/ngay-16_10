using System.ComponentModel;
using System.Globalization;
using Supermarket.BUS;
using Supermarket.DTO;

namespace Supermarket.GUI
{
    public partial class frmProductCatalog : Form
    {
        private readonly SupermarketProductBUS _bus = new();
        private readonly BindingSource _bindingSource = new();
        private BindingList<SupermarketProductDTO> _productList = new();
        private string? _selectedImagePath;
        private bool _isLoadingSelection;

        public frmProductCatalog()
        {
            InitializeComponent();
        }

        public void SetCatalogMode(string modeTitle)
        {
            Text = modeTitle;
            lblHeader.Text = modeTitle.ToUpperInvariant();
        }

        private void FrmProductCatalog_Load(object? sender, EventArgs e)
        {
            cboCategory.DataSource = _bus.GetCategories();
            cboCategory.SelectedIndex = 0;

            ConfigureGridColumns();
            _productList = new BindingList<SupermarketProductDTO>(_bus.GetAllProducts());
            _productList.ListChanged += (_, _) => UpdateSummary();
            _bindingSource.DataSource = _productList;
            dgvProducts.DataSource = _bindingSource;

            UpdateSummary();
            if (_productList.Count > 0)
            {
                LoadProductToInputs(_productList[0]);
            }
        }

        private void ConfigureGridColumns()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", FillWeight = 12, MinimumWidth = 65 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên sản phẩm", FillWeight = 34, MinimumWidth = 130 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CategoryName", HeaderText = "Ngành hàng", FillWeight = 18, MinimumWidth = 90 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn giá",
                FillWeight = 16,
                MinimumWidth = 95,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0 'VNĐ'", FormatProvider = CultureInfo.InvariantCulture, Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "Tồn kho",
                FillWeight = 11,
                MinimumWidth = 70,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0", FormatProvider = CultureInfo.InvariantCulture, Alignment = DataGridViewContentAlignment.MiddleRight }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ImageFileName", HeaderText = "Ảnh", FillWeight = 14, MinimumWidth = 80 });
        }

        private void UpdateSummary()
        {
            int totalQty = _productList.Sum(p => p.Quantity);
            decimal totalVal = _productList.Sum(p => p.TotalValue);
            lblSummary.Text = $"Tổng số lượng hàng: {totalQty:N0} ({_productList.Count} mã) | Tổng giá trị tồn kho: {totalVal.ToString("#,##0", CultureInfo.InvariantCulture)} VNĐ";
        }

        private void DgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingSelection) return;
            if (dgvProducts.CurrentRow?.DataBoundItem is SupermarketProductDTO item)
            {
                LoadProductToInputs(item);
            }
        }

        private void DgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem is SupermarketProductDTO item)
            {
                LoadProductToInputs(item);
            }
        }

        private void LoadProductToInputs(SupermarketProductDTO item)
        {
            errorProvider.Clear();
            txtProductId.Text = item.ProductId;
            txtProductName.Text = item.ProductName;
            int idx = cboCategory.FindStringExact(item.CategoryName);
            cboCategory.SelectedIndex = idx >= 0 ? idx : 0;
            txtPrice.Text = item.UnitPrice.ToString("0", CultureInfo.InvariantCulture);
            numQuantity.Value = Math.Clamp(item.Quantity, (int)numQuantity.Minimum, (int)numQuantity.Maximum);
            _selectedImagePath = item.ImagePath;
            DisplayImage(_selectedImagePath);
        }

        private void DisplayImage(string? path)
        {
            if (picProductImage.Image != null)
            {
                var old = picProductImage.Image;
                picProductImage.Image = null;
                old.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var temp = Image.FromStream(fs);
                    picProductImage.Image = new Bitmap(temp);
                    lblImageName.Text = Path.GetFileName(path);
                }
                catch
                {
                    lblImageName.Text = "(Lỗi đọc ảnh)";
                }
            }
            else
            {
                lblImageName.Text = "(Chưa chọn ảnh)";
            }
        }

        private bool ValidateInputs(out decimal price)
        {
            errorProvider.Clear();
            bool valid = true;
            price = 0;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider.SetError(txtProductName, "Tên sản phẩm không được để trống!");
                valid = false;
            }
            if (cboCategory.SelectedIndex <= 0)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn ngành hàng!");
                valid = false;
            }
            string rawPrice = txtPrice.Text.Trim().Replace(",", string.Empty).Replace(".", string.Empty);
            if (!decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá không hợp lệ!");
                valid = false;
            }

            return valid;
        }

        private void BtnChooseImage_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Chọn ảnh sản phẩm siêu thị",
                Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _selectedImagePath = dlg.FileName;
                DisplayImage(_selectedImagePath);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price)) return;
            var res = _bus.AddProduct(txtProductName.Text, cboCategory.SelectedItem?.ToString() ?? string.Empty, price, (int)numQuantity.Value, _selectedImagePath);
            if (!res.Success || res.Created == null) return;

            _isLoadingSelection = true;
            try
            {
                _productList.Add(res.Created);
                _bindingSource.Position = _productList.Count - 1;
                LoadProductToInputs(res.Created);
            }
            finally { _isLoadingSelection = false; }
            UpdateSummary();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not SupermarketProductDTO cur) return;
            if (!ValidateInputs(out decimal price)) return;
            var res = _bus.UpdateProduct(cur, txtProductName.Text, cboCategory.SelectedItem?.ToString() ?? string.Empty, price, (int)numQuantity.Value, _selectedImagePath);
            if (res.Success)
            {
                _bindingSource.ResetCurrentItem();
                UpdateSummary();
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not SupermarketProductDTO cur) return;
            if (MessageBox.Show($"Xóa sản phẩm [{cur.ProductId}] \"{cur.ProductName}\"?", "Xác nhận xóa",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            if (_bus.DeleteProduct(cur.ProductId))
            {
                _productList.Remove(cur);
                UpdateSummary();
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            errorProvider.Clear();
            txtProductId.Text = _bus.GetNextProductIdPreview();
            txtProductName.Clear();
            cboCategory.SelectedIndex = 0;
            txtPrice.Clear();
            numQuantity.Value = 1;
            _selectedImagePath = null;
            DisplayImage(null);
            txtProductName.Focus();
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Xuất danh sách sản phẩm siêu thị ra CSV",
                Filter = "CSV files (*.csv)|*.csv",
                FileName = $"SieuThi_SanPham_{DateTime.Now:yyyyMMdd}.csv"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                _bus.ExportToCsv(_productList, dlg.FileName);
                MessageBox.Show($"Đã xuất {_productList.Count} sản phẩm ra {dlg.FileName}", "Xuất CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
