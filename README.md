# BÀI TẬP LẬP TRÌNH .NET WINFORMS — NGÀY 16/10 (BÀI 1, BÀI 2 & BÀI 3)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Môn học:** Lập trình .NET (Windows Forms — Kiến trúc 3-Tier)

---

## Danh sách 3 bài tập

| STT | Thư mục | Tên bài tập | Trọng tâm kiến thức | Tài liệu chi tiết |
| :-: | :--- | :--- | :--- | :--- |
| **1** | `Bai1_QuanLyThietBiDienTu/` | **Bài 1:** Ứng dụng Quản lý Danh mục Thiết bị Điện tử | `DataGridView` cấu hình thủ công (`AutoGenerateColumns = false`), Data Binding 2 chiều (`BindingSource`, `BindingList<T>`, `INotifyPropertyChanged`), `ErrorProvider` | [Xem README Bài 1](Bai1_QuanLyThietBiDienTu/README.md) |
| **2** | `Bai2_QuanLyKhoBaoCao/` | **Bài 2:** Phần mềm Quản lý Kho và Xuất Báo cáo Tổng hợp | System Dialogs (`MessageBox`, `OpenFileDialog`, `SaveFileDialog`), `MenuStrip`, `ToolStrip` (Icon), `StatusStrip` (Tổng SL, Tổng giá trị kho, đồng hồ thực), `PictureBox`, Import/Export CSV | [Xem README Bài 2](Bai2_QuanLyKhoBaoCao/README.md) |
| **3** | `Bai3_HeThongMDI_SieuThi/` | **Bài 3:** Hệ thống MDI Quản lý Siêu thị & Đồng bộ Dữ liệu Bất đồng bộ | Kiến trúc MDI (`IsMdiContainer`, chống trùng Form con `Activate()`, `Cascade`/`Tile`), `async`/`await` + `Task.Run`, `ToolStripProgressBar`, Cross-Thread Safety (`InvokeRequired` / `this.Invoke`) | [Xem README Bài 3](Bai3_HeThongMDI_SieuThi/README.md) |

---

## Cấu trúc chuẩn 3-Tier của mỗi Solution

```text
ngay-16_10/
├── README.md
├── .gitignore
├── Bai1_QuanLyThietBiDienTu/      # Solution 3-Tier (Database, DTO, DAL, BUS, GUI, Images, README.md)
├── Bai2_QuanLyKhoBaoCao/          # Solution 3-Tier (Database, DTO, DAL, BUS, GUI, Images, README.md)
└── Bai3_HeThongMDI_SieuThi/       # Solution 3-Tier (Database, DTO, DAL, BUS, GUI, Images, README.md)
```

---

## Yêu cầu môi trường & Hướng dẫn chạy nhanh

- **SDK:** .NET 8.0 SDK (`net8.0-windows`)
- **IDE:** Visual Studio 2022 (hoặc .NET CLI)
- **Hệ điều hành:** Windows 10 / 11

```powershell
# Chạy Bài 1 - Quản lý Danh mục Thiết bị Điện tử
dotnet run --project Bai1_QuanLyThietBiDienTu/GUI/DeviceManager.GUI.csproj

# Chạy Bài 2 - Phần mềm Quản lý Kho & Xuất Báo cáo Tổng hợp
dotnet run --project Bai2_QuanLyKhoBaoCao/GUI/InventoryManager.GUI.csproj

# Chạy Bài 3 - Hệ thống MDI Quản lý Siêu thị & Đồng bộ Bất đồng bộ
dotnet run --project Bai3_HeThongMDI_SieuThi/GUI/Supermarket.GUI.csproj
```
