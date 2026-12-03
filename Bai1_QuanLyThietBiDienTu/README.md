# BÀI 1: ỨNG DỤNG QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ (CƠ BẢN & DATA BINDING)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Chủ đề:** Cấu hình `DataGridView` thủ công (`AutoGenerateColumns = false`), Data Binding 2 chiều (`BindingSource`, `BindingList<T>`, `INotifyPropertyChanged`) & Validation với `ErrorProvider`

---

## 1. Cấu trúc Solution 3-Tier

```text
Bai1_QuanLyThietBiDienTu/
├── Bai1_QuanLyThietBiDienTu.sln
├── Database/
│   └── ScriptDB.sql                  # Script tạo CSDL ElectronicDeviceDB & dữ liệu mẫu
├── DTO/
│   └── DeviceModels.cs               # DeviceCategoryDTO, DeviceDTO (triển khai INotifyPropertyChanged)
├── DAL/
│   └── DeviceDAL.cs                  # Truy xuất danh sách thiết bị & sinh mã tự động TB001..
├── BUS/
│   └── DeviceBUS.cs                  # Kiểm tra hợp lệ dữ liệu & nghiệp vụ CRUD
├── GUI/
│   ├── Program.cs
│   ├── frmDeviceManager.Designer.cs  # Giao diện Responsive TableLayoutPanel 35%-65%
│   └── frmDeviceManager.cs           # Cấu hình cột thủ công, BindingSource/BindingList<T>, ErrorProvider
├── Images/                           # 4 ảnh chụp màn hình chức năng
└── README.md
```

---

## 2. Chức năng đã triển khai

1. **Cấu hình `DataGridView` (`dgvDevices`) hoàn toàn bằng code:**
   - `AutoGenerateColumns = false`, `SelectionMode = FullRowSelect`, `ReadOnly = true`.
   - Khai báo thủ công 5 cột (`Mã TB`, `Tên thiết bị`, `Loại thiết bị`, `Đơn giá` định dạng `#,##0 VNĐ`, `Số lượng tồn`).
2. **Kiểm soát dữ liệu đầu vào (`ErrorProvider`):**
   - Hiển thị icon cảnh báo đỏ ngay cạnh các ô vi phạm nếu: Tên thiết bị trống, chưa chọn loại thiết bị (`cboCategory`), hoặc Đơn giá không phải số hợp lệ / nhỏ hơn 0.
3. **Đồng bộ Data Binding 2 chiều (`BindingSource` + `BindingList<DeviceDTO>`):**
   - Click chọn dòng trên `dgvDevices` → tự động đổ ngược đầy đủ thông tin lên `txtDeviceId` (ReadOnly tự sinh), `txtDeviceName`, `cboCategory`, `txtPrice`, `numQuantity`.
   - Nhấn **Thêm mới** → thêm trực tiếp vào `BindingList<DeviceDTO>`, dòng mới xuất hiện ngay trên Grid không cần nạp lại dữ liệu.
   - Nhấn **Cập nhật** → cập nhật thuộc tính trên đối tượng đang bind (`INotifyPropertyChanged` + `ResetCurrentItem()`), Grid tự đồng bộ tức thì.
   - Nhấn **Xóa** → hiển thị `MessageBox` xác nhận Yes/No (icon `Question`), chọn `Yes` để xóa khỏi danh sách.

---

## 3. Ảnh chụp màn hình chức năng

1. **Giao diện chính `frmDeviceManager` & Data Binding 2 chiều:**

   ![Giao diện chính Bài 1](Images/01_main_databinding.png)

2. **Kiểm tra Validation bằng `ErrorProvider` (Tên trống, chưa chọn loại, đơn giá âm):**

   ![Validation ErrorProvider](Images/02_validation_errorprovider.png)

3. **Thêm mới trực tiếp vào `BindingList<T>` hiển thị tức thì trên `DataGridView`:**

   ![Thêm mới Data Binding](Images/03_add_update_live.png)

4. **Hộp thoại xác nhận Xóa thiết bị (`MessageBox` Yes/No — Icon `Question`):**

   ![Xác nhận xóa thiết bị](Images/04_delete_confirm.png)

---

## 4. Hướng dẫn chạy

```powershell
dotnet run --project GUI/DeviceManager.GUI.csproj
```
