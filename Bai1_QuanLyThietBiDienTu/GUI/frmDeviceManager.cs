using System.ComponentModel;
using System.Globalization;
using DeviceManager.BUS;
using DeviceManager.DTO;

namespace DeviceManager.GUI
{
    public partial class frmDeviceManager : Form
    {
        private readonly DeviceBUS _deviceBus = new();
        private readonly BindingSource _bindingSource = new();
        private BindingList<DeviceDTO> _deviceList = new();
        private bool _isLoadingSelection;

        public frmDeviceManager()
        {
            InitializeComponent();
        }

        private void FrmDeviceManager_Load(object? sender, EventArgs e)
        {
            LoadCategories();
            ConfigureGridColumnsManually();
            InitializeDataBinding();
        }

        private void LoadCategories()
        {
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
            cboCategory.DataSource = _deviceBus.GetCategories();
            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Cấu hình cột thủ công cho DataGridView (dgvDevices) hoàn toàn bằng code.
        /// </summary>
        private void ConfigureGridColumnsManually()
        {
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.Columns.Clear();

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                DataPropertyName = "DeviceId",
                HeaderText = "Mã TB",
                FillWeight = 13,
                MinimumWidth = 75
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                DataPropertyName = "DeviceName",
                HeaderText = "Tên thiết bị",
                FillWeight = 36,
                MinimumWidth = 150
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategoryName",
                DataPropertyName = "CategoryName",
                HeaderText = "Loại thiết bị",
                FillWeight = 18,
                MinimumWidth = 100
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                DataPropertyName = "Price",
                HeaderText = "Đơn giá",
                FillWeight = 20,
                MinimumWidth = 115,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'VNĐ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                DataPropertyName = "Quantity",
                HeaderText = "Số lượng tồn",
                FillWeight = 15,
                MinimumWidth = 98,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        /// <summary>
        /// Thiết lập Data Binding 2 chiều qua BindingSource và BindingList&lt;DeviceDTO&gt;.
        /// </summary>
        private void InitializeDataBinding()
        {
            _deviceList = new BindingList<DeviceDTO>(_deviceBus.GetAllDevices());
            _deviceList.ListChanged += (_, _) => UpdateStatusBar();

            _bindingSource.DataSource = _deviceList;
            dgvDevices.DataSource = _bindingSource;

            UpdateStatusBar();
            if (_deviceList.Count > 0)
            {
                LoadDeviceToInputs(_deviceList[0]);
            }
            else
            {
                ResetInputsForNewEntry();
            }
        }

        private void UpdateStatusBar()
        {
            lblCount.Text = $"Tổng số thiết bị: {_deviceList.Count}";
        }

        private void DgvDevices_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isLoadingSelection)
            {
                return;
            }

            if (dgvDevices.CurrentRow?.DataBoundItem is DeviceDTO device)
            {
                LoadDeviceToInputs(device);
            }
        }

        private void DgvDevices_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDevices.Rows[e.RowIndex].DataBoundItem is DeviceDTO device)
            {
                LoadDeviceToInputs(device);
            }
        }

        private void LoadDeviceToInputs(DeviceDTO device)
        {
            errorProvider.Clear();
            txtDeviceId.Text = device.DeviceId;
            txtDeviceName.Text = device.DeviceName;
            cboCategory.SelectedValue = device.CategoryId;
            txtPrice.Text = device.Price.ToString("0", CultureInfo.InvariantCulture);
            numQuantity.Value = Math.Clamp(device.Quantity, (int)numQuantity.Minimum, (int)numQuantity.Maximum);
        }

        private void ResetInputsForNewEntry()
        {
            errorProvider.Clear();
            txtDeviceId.Text = _deviceBus.GetNextDeviceIdPreview();
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = 0;
            txtPrice.Clear();
            numQuantity.Value = 1;
            txtDeviceName.Focus();
        }

        private bool ValidateInputs(out decimal price)
        {
            errorProvider.Clear();
            bool isValid = true;
            price = 0m;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống!");
                isValid = false;
            }

            int categoryId = cboCategory.SelectedValue is int id ? id : 0;
            if (categoryId <= 0)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị!");
                isValid = false;
            }

            string rawPrice = txtPrice.Text.Trim().Replace(",", string.Empty).Replace(".", string.Empty);
            if (!decimal.TryParse(rawPrice, NumberStyles.Number, CultureInfo.InvariantCulture, out price) || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0!");
                isValid = false;
            }

            return isValid;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal price))
            {
                return;
            }

            int categoryId = cboCategory.SelectedValue is int id ? id : 0;
            int quantity = (int)numQuantity.Value;

            var result = _deviceBus.AddDevice(txtDeviceName.Text, categoryId, price, quantity);
            if (!result.Success || result.CreatedDevice == null)
            {
                MessageBox.Show(result.Message, "Thêm mới thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm trực tiếp vào BindingList<T> -> tự động hiển thị ngay trên DataGridView mà không cần nạp lại
            _isLoadingSelection = true;
            try
            {
                _deviceList.Add(result.CreatedDevice);
                int newIndex = _deviceList.Count - 1;
                _bindingSource.Position = newIndex;
                LoadDeviceToInputs(result.CreatedDevice);
            }
            finally
            {
                _isLoadingSelection = false;
            }

            MessageBox.Show(result.Message, "Thêm mới thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not DeviceDTO currentDevice)
            {
                MessageBox.Show("Vui lòng chọn một thiết bị trên bảng để cập nhật.", "Cập nhật thiết bị",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal price))
            {
                return;
            }

            int categoryId = cboCategory.SelectedValue is int id ? id : 0;
            int quantity = (int)numQuantity.Value;

            // Cập nhật trực tiếp đối tượng đang bind -> INotifyPropertyChanged + ResetCurrentItem tự đồng bộ Grid
            var result = _deviceBus.UpdateDevice(currentDevice, txtDeviceName.Text, categoryId, price, quantity);
            if (result.Success)
            {
                _bindingSource.ResetCurrentItem();
                MessageBox.Show(result.Message, "Cập nhật thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(result.Message, "Cập nhật thiết bị", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_bindingSource.Current is not DeviceDTO currentDevice)
            {
                MessageBox.Show("Vui lòng chọn thiết bị cần xóa.", "Xóa thiết bị",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa thiết bị [{currentDevice.DeviceId}] \"{currentDevice.DeviceName}\" không?",
                "Xác nhận xóa thiết bị",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            var result = _deviceBus.DeleteDevice(currentDevice.DeviceId);
            if (result.Success)
            {
                _deviceList.Remove(currentDevice);
                if (_deviceList.Count == 0)
                {
                    ResetInputsForNewEntry();
                }
                else if (_bindingSource.Current is DeviceDTO next)
                {
                    LoadDeviceToInputs(next);
                }
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ResetInputsForNewEntry();
        }
    }
}
