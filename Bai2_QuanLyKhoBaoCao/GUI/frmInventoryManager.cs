using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Globalization;
using InventoryManager.BUS;
using InventoryManager.DTO;

namespace InventoryManager.GUI
{
    public partial class frmInventoryManager : Form
    {
        private readonly InventoryBUS _inventoryBus = new();
        private readonly BindingSource _bindingSource = new();
        private BindingList<InventoryProductDTO> _inventoryList = new();
        private string? _selectedImagePath;
        private bool _isLoadingSelection;

        public frmInventoryManager()
        {
            InitializeComponent();
        }

        private void FrmInventoryManager_Load(object? sender, EventArgs e)
        {
            AssignToolbarIcons();
            LoadCategories();
            ConfigureGridColumnsManually();
            InitializeDataBinding();
            UpdateClockLabel();
            clockTimer.Start();
        }

        private void AssignToolbarIcons()
        {
            tsbOpenFile.Image = CreateGlyphIcon("O");
            tsbSaveReport.Image = CreateGlyphIcon("S");
            tsbImportCsv.Image = CreateGlyphIcon("I");
            tsbExportCsv.Image = CreateGlyphIcon("E");
            tsbChooseImage.Image = CreateGlyphIcon("P");
            tsbExit.Image = CreateGlyphIcon("X");
        }

        private static Bitmap CreateGlyphIcon(string symbol)
        {
            var bmp = new Bitmap(16, 16);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var pen = new Pen(Color.FromArgb(60, 60, 60), 1.3F);
            g.DrawRectangle(pen, 1, 1, 13, 13);
            using var font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(symbol, font, Brushes.Black, new RectangleF(1, 1, 14, 14), sf);
            return bmp;
        }

        private void LoadCategories()
        {
            cboCategory.DataSource = _inventoryBus.GetCategories();
            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }
        }

        private void ConfigureGridColumnsManually()
        {
            dgvInventory.AutoGenerateColumns = false;
            dgvInventory.Columns.Clear();

            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductId",
                HeaderText = "Mã SP",
                FillWeight = 10,
                MinimumWidth = 72
            });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên sản phẩm",
                FillWeight = 28,
                MinimumWidth = 150
            });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CategoryName",
                HeaderText = "Loại",
                FillWeight = 13,
                MinimumWidth = 90
            });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn giá",
                FillWeight = 16,
                MinimumWidth = 115,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'VNĐ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Quantity",
                HeaderText = "SL",
                FillWeight = 8,
                MinimumWidth = 55,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalValue",
                HeaderText = "Thành tiền",
                FillWeight = 18,
                MinimumWidth = 128,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'VNĐ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvInventory.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ImageDisplayName",
                HeaderText = "Tệp ảnh",
                FillWeight = 16,
                MinimumWidth = 105
            });
        }

        private void InitializeDataBinding()
        {
            _inventoryList = new BindingList<InventoryProductDTO>(_inventoryBus.GetAllProducts());
            _inventoryList.ListChanged += (_, _) => UpdateStatusSummary();

            _bindingSource.DataSource = _inventoryList;
            dgvInventory.DataSource = _bindingSource;

            UpdateStatusSummary();
            if (_inventoryList.Count > 0)
            {
                LoadProductToInputs(_inventoryList[0]);
            }
            else
            {
                ResetInputs();
            }
        }

        private void UpdateStatusSummary()
        {
            int totalQty = _inventoryList.Sum(p => p.Quantity);
            decimal totalVal = _inventoryList.Sum(p => p.TotalValue);
            lblTotalQuantity.Text = $"Tổng số lượng sản phẩm: {totalQty:N0} ({_inventoryList.Count} mã hàng)";
            lblTotalInventoryValue.Text = $"Tổng giá trị kho hàng: {totalVal.ToString("#,##0", CultureInfo.InvariantCulture)} VNĐ";
        }

        private void ClockTimer_Tick(object? sender, EventArgs e)
        {
            UpdateClockLabel();
        }

        private void UpdateClockLabel()
        {
            lblRealTimeClock.Text = $"Đỗ Việt Hoàng (24810310199) | {DateTime.Now:HH:mm:ss dd/MM/yyyy}";
        }

        private void DgvInventory_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingSelection)
            {
                return;
            }

            if (dgvInventory.CurrentRow?.DataBoundItem is InventoryProductDTO product)
            {
                LoadProductToInputs(product);
            }
        }

        private void DgvInventory_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvInventory.Rows[e.RowIndex].DataBoundItem is InventoryProductDTO product)
            {
                LoadProductToInputs(product);
            }
        }

        private void LoadProductToInputs(InventoryProductDTO product)
        {
            errorProvider.Clear();
            txtProductId.Text = product.ProductId;
            txtProductName.Text = product.ProductName;
            int idx = cboCategory.FindStringExact(product.CategoryName);
            cboCategory.SelectedIndex = idx >= 0 ? idx : 0;
            txtPrice.Text = product.UnitPrice.ToString("0", CultureInfo.InvariantCulture);
            numQuantity.Value = Math.Clamp(product.Quantity, (int)numQuantity.Minimum, (int)numQuantity.Maximum);
            _selectedImagePath = product.ImagePath;
            DisplayProductImage(_selectedImagePath);
        }

        private void ResetInputs()
        {
            errorProvider.Clear();
            txtProductId.Text = _inventoryBus.GetNextProductIdPreview();
            txtProductName.Clear();
            cboCategory.SelectedIndex = 0;
            txtPrice.Clear();
            numQuantity.Value = 1;
            _selectedImagePath = null;
            DisplayProductImage(null);
            txtProductName.Focus();
        }

        private void DisplayProductImage(string? imagePath)
        {
            if (picProductImage.Image != null)
            {
                var old = picProductImage.Image;
                picProductImage.Image = null;
                old.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(imagePath) && File.Exists(imagePath))
            {
                try
                {
                    using var fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    using var tempImg = Image.FromStream(fs);
                    picProductImage.Image = new Bitmap(tempImg);
                    lblImagePath.Text = Path.GetFileName(imagePath);
                }
                catch (Exception ex)
                {
                    lblImagePath.Text = "(Lỗi đọc tệp ảnh)";
                    MessageBox.Show($"Không thể hiển thị ảnh: {ex.Message}", "Lỗi ảnh",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                lblImagePath.Text = "(Chưa chọn ảnh sản phẩm)";
            }
        }

        private bool ValidateInputs(out decimal price)
        {
            errorProvider.Clear();
            bool isValid = true;
            price = 0m;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider.SetError(txtProductName, "Tên sản phẩm không được để trống!");
                isValid = false;
            }

            string cat = cboCategory.SelectedItem?.ToString() ?? string.Empty;
            if (cboCategory.SelectedIndex <= 0 || cat.StartsWith("--"))
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại sản phẩm!");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Trim().Replace(",", string.Empty).Replace(".", string.Empty);
            if (!decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ >= 0!");
                isValid = false;
            }

            return isValid;
        }

        private void BtnChooseImage_Click(object? sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Chọn ảnh đại diện sản phẩm kho",
                Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                _selectedImagePath = openFileDialog.FileName;
                DisplayProductImage(_selectedImagePath);
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price))
            {
                return;
            }

            string category = cboCategory.SelectedItem?.ToString() ?? string.Empty;
            var result = _inventoryBus.AddProduct(txtProductName.Text, category, price, (int)numQuantity.Value, _selectedImagePath);
            if (!result.Success || result.Created == null)
            {
                MessageBox.Show(result.Message, "Nhập kho sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isLoadingSelection = true;
            try
            {
                _inventoryList.Add(result.Created);
                _bindingSource.Position = _inventoryList.Count - 1;
                LoadProductToInputs(result.Created);
            }
            finally
            {
                _isLoadingSelection = false;
            }

            UpdateStatusSummary();
            MessageBox.Show(result.Message, "Nhập kho sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not InventoryProductDTO current)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần cập nhật.", "Cập nhật kho",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal price))
            {
                return;
            }

            string category = cboCategory.SelectedItem?.ToString() ?? string.Empty;
            var result = _inventoryBus.UpdateProduct(current, txtProductName.Text, category, price, (int)numQuantity.Value, _selectedImagePath);
            if (result.Success)
            {
                _bindingSource.ResetCurrentItem();
                UpdateStatusSummary();
                MessageBox.Show(result.Message, "Cập nhật kho", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not InventoryProductDTO current)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Xóa sản phẩm",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sản phẩm [{current.ProductId}] \"{current.ProductName}\" khỏi kho?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            if (_inventoryBus.DeleteProduct(current.ProductId))
            {
                _inventoryList.Remove(current);
                UpdateStatusSummary();
                if (_inventoryList.Count == 0)
                {
                    ResetInputs();
                }
                else if (_bindingSource.Current is InventoryProductDTO next)
                {
                    LoadProductToInputs(next);
                }
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ResetInputs();
        }

        private void ActionExportCsv_Click(object? sender, EventArgs e)
        {
            using var saveDialog = new SaveFileDialog
            {
                Title = "Xuất báo cáo kho hàng ra tệp CSV",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                FileName = $"BaoCaoKho_{DateTime.Now:yyyyMMdd}.csv",
                DefaultExt = "csv"
            };

            if (saveDialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    _inventoryBus.ExportToCsv(_inventoryList, saveDialog.FileName);
                    MessageBox.Show(
                        $"Đã xuất báo cáo tổng hợp ({_inventoryList.Count} sản phẩm) thành công!\nTệp: {saveDialog.FileName}",
                        "Xuất báo cáo CSV",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xuất CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ActionImportCsv_Click(object? sender, EventArgs e)
        {
            using var openDialog = new OpenFileDialog
            {
                Title = "Chọn tệp CSV dữ liệu kho hàng để Import",
                Filter = "CSV files (*.csv)|*.csv|Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Multiselect = false
            };

            if (openDialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    var imported = _inventoryBus.ImportFromCsv(openDialog.FileName);
                    if (imported.Count == 0)
                    {
                        MessageBox.Show("Không đọc được bản ghi hợp lệ nào từ tệp CSV.", "Import CSV",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    _isLoadingSelection = true;
                    try
                    {
                        _inventoryList.Clear();
                        foreach (var item in imported)
                        {
                            _inventoryList.Add(item);
                        }
                        if (_inventoryList.Count > 0)
                        {
                            _bindingSource.Position = 0;
                            LoadProductToInputs(_inventoryList[0]);
                        }
                    }
                    finally
                    {
                        _isLoadingSelection = false;
                    }

                    UpdateStatusSummary();
                    MessageBox.Show($"Đã nạp thành công {imported.Count} sản phẩm từ tệp CSV!", "Import CSV",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi đọc tệp CSV: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ActionExit_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void FrmInventoryManager_FormClosing(object? sender, FormClosingEventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát Phần mềm Quản lý Kho & Xuất Báo cáo không?",
                "Xác nhận thoát ứng dụng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}
