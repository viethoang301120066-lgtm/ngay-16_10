using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace btap1
{
    public partial class Form1 : Form
    {
        // Sử dụng BindingList và BindingSource để tự động đồng bộ UI
        private BindingList<Device> deviceList;
        private BindingSource deviceBindingSource;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 1. Khởi tạo dữ liệu ComboBox
            cboCategory.Items.AddRange(new string[] { "Điện thoại", "Laptop", "Máy tính bảng", "Phụ kiện", "Smartwatch" });

            // 2. Khởi tạo BindingSource và BindingList
            deviceList = new BindingList<Device>();
            deviceBindingSource = new BindingSource();
            deviceBindingSource.DataSource = deviceList;

            // 3. Cấu hình DataGridView (hoàn toàn bằng code)
            dgvDevices.AutoGenerateColumns = false;
            dgvDevices.DataSource = deviceBindingSource;

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeviceId", HeaderText = "Mã TB", Width = 100 });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DeviceName", HeaderText = "Tên Thiết Bị", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Category", HeaderText = "Loại Thiết Bị", Width = 130 });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Đơn Giá",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "C0" } // Định dạng tiền tệ
            });
            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "Số Lượng", Width = 90 });

            // 4. Thiết lập Data Binding 2 chiều từ Grid lên Controls nhập liệu
            txtDeviceId.DataBindings.Add("Text", deviceBindingSource, "DeviceId", true, DataSourceUpdateMode.Never);
            txtDeviceName.DataBindings.Add("Text", deviceBindingSource, "DeviceName", true, DataSourceUpdateMode.Never);
            cboCategory.DataBindings.Add("SelectedItem", deviceBindingSource, "Category", true, DataSourceUpdateMode.Never);
            txtPrice.DataBindings.Add("Text", deviceBindingSource, "Price", true, DataSourceUpdateMode.Never, "", "N0");
            numQuantity.DataBindings.Add("Value", deviceBindingSource, "Quantity", true, DataSourceUpdateMode.Never);

            GenerateNewId();
        }

        // Xử lý Validation (Kiểm tra dữ liệu)
        private bool ValidateInput()
        {
            bool isValid = true;
            errorProvider.Clear(); // Xóa lỗi cũ

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider.SetError(txtDeviceName, "Tên thiết bị không được để trống!");
                isValid = false;
            }

            if (cboCategory.SelectedIndex == -1)
            {
                errorProvider.SetError(cboCategory, "Vui lòng chọn loại thiết bị!");
                isValid = false;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                errorProvider.SetError(txtPrice, "Đơn giá phải là số hợp lệ và >= 0!");
                isValid = false;
            }

            return isValid;
        }

        private void GenerateNewId()
        {
            // Tự động tạo mã dựa trên thời gian thực
            txtDeviceId.Text = "TB" + DateTime.Now.ToString("HHmmssfff");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            // Xử lý tạo mã tự động ngay lúc thêm để tránh việc DataBinding làm rỗng TextBox
            string generatedId = string.IsNullOrWhiteSpace(txtDeviceId.Text)
                                 ? "TB" + DateTime.Now.ToString("HHmmssfff")
                                 : txtDeviceId.Text;

            // Lấy thông tin tạo mới
            Device newDevice = new Device
            {
                DeviceId = generatedId, // Sử dụng mã vừa sinh
                DeviceName = txtDeviceName.Text,
                Category = cboCategory.SelectedItem.ToString(),
                Price = decimal.Parse(txtPrice.Text),
                Quantity = (int)numQuantity.Value
            };

            // BindingList tự động đồng bộ (Push) dữ liệu hiển thị lên DataGridView
            deviceList.Add(newDevice);

            MessageBox.Show("Thêm thiết bị thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnClear_Click(sender, e);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (deviceBindingSource.Current == null)
            {
                MessageBox.Show("Vui lòng chọn thiết bị để cập nhật!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput()) return;

            // Cập nhật đối tượng
            Device currentDevice = (Device)deviceBindingSource.Current;
            currentDevice.DeviceName = txtDeviceName.Text;
            currentDevice.Category = cboCategory.SelectedItem.ToString();
            currentDevice.Price = decimal.Parse(txtPrice.Text);
            currentDevice.Quantity = (int)numQuantity.Value;

            // Đồng bộ lại Grid
            deviceBindingSource.ResetCurrentItem();

            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (deviceBindingSource.Current == null) return;

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa thiết bị này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                deviceBindingSource.RemoveCurrent();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Tạm dừng DataBinding để clear form không ảnh hưởng đến Item đang chọn dưới Grid
            deviceBindingSource.SuspendBinding();

            GenerateNewId();
            txtDeviceName.Clear();
            cboCategory.SelectedIndex = -1;
            txtPrice.Clear();
            numQuantity.Value = 0;
            errorProvider.Clear();

            deviceBindingSource.ResumeBinding();
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}