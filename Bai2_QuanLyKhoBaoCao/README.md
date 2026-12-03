# BÀI 2: PHẦN MỀM QUẢN LÝ KHO VÀ XUẤT BÁO CÁO TỔNG HỢP (SYSTEM DIALOGS)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Chủ đề:** System Dialogs (`MessageBox`, `OpenFileDialog`, `SaveFileDialog`), `MenuStrip`, `ToolStrip` (Icon), `StatusStrip` thời gian thực & Đọc/Ghi CSV kết hợp quản lý ảnh sản phẩm

---

## 1. Cấu trúc Solution 3-Tier

```text
Bai2_QuanLyKhoBaoCao/
├── Bai2_QuanLyKhoBaoCao.sln
├── Database/
│   └── ScriptDB.sql                       # Script tạo CSDL InventoryReportDB & dữ liệu mẫu
├── DTO/
│   └── InventoryProductDTO.cs             # Thực thể kho (INotifyPropertyChanged, TotalValue, ImageDisplayName)
├── DAL/
│   └── InventoryDAL.cs                    # Quản lý danh sách kho & sinh mã KH001..
├── BUS/
│   └── InventoryBUS.cs                    # Nghiệp vụ CRUD, Export CSV (UTF-8 BOM), Import CSV
├── GUI/
│   ├── Program.cs
│   ├── frmInventoryManager.Designer.cs    # MenuStrip, ToolStrip, StatusStrip, PictureBox & DataGridView
│   └── frmInventoryManager.cs             # OpenFileDialog, SaveFileDialog, Timer đồng hồ thực & xác nhận thoát
├── Images/                                # 4 ảnh chụp màn hình chức năng
└── README.md
```

---

## 2. Chức năng đã triển khai

1. **Thanh điều khiển chuẩn (`MenuStrip`, `ToolStrip`, `StatusStrip`):**
   - `MenuStrip`: `System` (`Open File`, `Save Report`, `Exit`), `Tools` (`Import CSV`, `Export CSV`).
   - `ToolStrip`: Các nút thao tác nhanh kèm biểu tượng Icon trực quan.
   - `StatusStrip`: Hiển thị tự động **Tổng số lượng sản phẩm**, **Tổng giá trị kho hàng (VNĐ)** và **đồng hồ thời gian thực** (cập nhật mỗi giây bằng `Timer`).
2. **Xử lý hình ảnh (`OpenFileDialog` + `PictureBox`):**
   - Nút **[Chọn ảnh]** mở `OpenFileDialog` lọc `*.jpg;*.jpeg;*.png;*.bmp`, nạp ảnh lên `picProductImage` (`SizeMode = Zoom`) và lưu đường dẫn ảnh vào thuộc tính đối tượng.
   - `DataGridView` chỉ hiển thị tên tệp ảnh (`ImageDisplayName`), không nạp đối tượng `Image` vào từng dòng để tối ưu hiệu năng.
3. **Xuất / Nhập dữ liệu CSV (`SaveFileDialog` & `OpenFileDialog`):**
   - **Export CSV:** Chọn vị trí lưu tệp `.csv` chuẩn UTF-8 BOM, xuất đầy đủ toàn bộ danh sách sản phẩm và thành tiền.
   - **Import CSV:** Chọn tệp `.csv`, parse từng dòng thành `InventoryProductDTO` và nạp lại vào `BindingList<T>`, tự động tính lại tổng số lượng và tổng giá trị kho trên `StatusStrip`.
4. **Xác nhận thoát ứng dụng (`MessageBox` Yes/No):**
   - Khi nhấn `Exit` hoặc nút đóng cửa sổ, hiển thị `MessageBox.Show` kiểu `Yes/No` xác nhận trước khi đóng.

---

## 3. Ảnh chụp màn hình chức năng

1. **Giao diện chính `frmInventoryManager` (`MenuStrip`, `ToolStrip`, `StatusStrip` thời gian thực):**

   ![Giao diện chính Bài 2](Images/01_inventory_main.png)

2. **Chọn & hiển thị ảnh sản phẩm lên `picProductImage` (Grid chỉ hiển thị tên tệp ảnh):**

   ![Chọn ảnh sản phẩm](Images/02_choose_image_preview.png)

3. **Sau khi Export & Import CSV — nạp lại `BindingList<T>` và tự động cập nhật `StatusStrip`:**

   ![Export và Import CSV](Images/03_export_import_csv.png)

4. **Hộp thoại xác nhận thoát ứng dụng (`MessageBox` Yes/No — Icon `Question`):**

   ![Xác nhận thoát ứng dụng](Images/04_exit_confirm_dialog.png)

---

## 4. Hướng dẫn chạy

```powershell
dotnet run --project GUI/InventoryManager.GUI.csproj
```
