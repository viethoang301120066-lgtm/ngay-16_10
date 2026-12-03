# BÀI 3: HỆ THỐNG MDI QUẢN LÝ SIÊU THỊ & ĐỒNG BỘ DỮ LIỆU BẤT ĐỒNG BỘ

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Chủ đề:** Kiến trúc MDI (`IsMdiContainer`), Lập trình Bất đồng bộ (`async`/`await` + `Task.Run`) & An toàn Đa luồng (**Cross-Thread Safety**: `InvokeRequired` / `this.Invoke`)

---

## 1. Cấu trúc Solution 3-Tier

```text
Bai3_HeThongMDI_SieuThi/
├── Bai3_HeThongMDI_SieuThi.sln
├── Database/
│   └── ScriptDB.sql                      # Script tạo CSDL SupermarketMdiDB & dữ liệu mẫu
├── DTO/
│   └── SupermarketModels.cs              # SupermarketProductDTO, RevenueReportRowDTO, ReportProgressDTO, LiveOrderSyncDTO
├── DAL/
│   └── SupermarketDAL.cs                 # SupermarketProductDAL & ReportDAL
├── BUS/
│   └── SupermarketBUS.cs                 # SupermarketProductBUS & RevenueReportBUS (Async/Await + Live Order Sync)
├── GUI/
│   ├── Program.cs
│   ├── frmMain.cs                        # Form Cha MDI (MenuStrip, StatusStrip + ToolStripProgressBar, Activate)
│   ├── frmProductCatalog.cs              # Form Con 1: Danh mục Sản phẩm & Kho Siêu thị (kế thừa Bài 1 & 2)
│   └── frmAsyncReport.cs                 # Form Con 2: Báo cáo Doanh thu Async & Đồng bộ Đơn hàng Cross-Thread
├── Images/                               # 5 ảnh chụp màn hình chức năng
└── README.md
```

---

## 2. Chức năng & Kịch bản kỹ thuật

### Scenario A: Kiến trúc Điều hướng MDI (`frmMain`)
- `IsMdiContainer = true`.
- `MenuStrip`: **Hệ thống** (`Đăng xuất`, `Thoát`), **Danh mục** (`Quản lý Sản phẩm`, `Quản lý Nhập xuất`), **Báo cáo** (`Thống kê Doanh thu`), **Cửa sổ** (`Cascade`, `Tile Horizontal`, `Tile Vertical`).
- `StatusStrip`: Hiển thị tên người dùng đang đăng nhập (`Đỗ Việt Hoàng - MSV: 24810310199`), trạng thái tác vụ và `ToolStripProgressBar` dùng chung.
- Chống mở trùng Form con qua `OpenOrActivateChild<T>()`: duyệt `this.MdiChildren`, nếu đã mở thì `Activate()` đưa lên trước, chưa mở thì khởi tạo mới với `MdiParent = this` và gọi `Show()`.

### Scenario B: Tải Báo cáo Doanh thu Bất đồng bộ (`async`/`await` + `Task.Run`)
- Tại Form Con 2 (`frmAsyncReport`), nút **[Tải Báo Cáo Doanh Thu]** chạy `await Task.Run(...)` kết hợp `Task.Delay` (~4 giây) để mô phỏng tổng hợp doanh thu toàn hệ thống chi nhánh siêu thị.
- Cập nhật tiến độ liên tục lên cả `ProgressBar` cục bộ lẫn `ToolStripProgressBar` trên Form Cha `frmMain`.
- Trong lúc đang tải, giao diện hoàn toàn phản hồi (có thể mở `frmProductCatalog`, xếp dọc `Tile Vertical`, di chuyển cửa sổ mượt mà không bị *Not Responding*).

### Scenario C: Đồng bộ Đơn hàng Thời gian thực — Cross-Thread Safety (`InvokeRequired` / `Invoke`)
- Nút **[Bắt đầu Đồng bộ Đơn hàng]** chạy vòng lặp ngầm định kỳ **2 giây/lần** trên Background Thread bằng `Task.Run`, thu thập số đơn hàng mới và doanh thu tức thời từ các quầy thu ngân POS.
- Mọi thao tác cập nhật lên `Label` và thêm dòng mới vào `dgvLiveOrders` đều bắt buộc đi qua kiểm tra `if (this.InvokeRequired)` và chuyển ngữ cảnh bằng `this.Invoke(new Action(...))`, tuyệt đối không truy cập trực tiếp UI Control từ Thread phụ.

---

## 3. Ảnh chụp màn hình chức năng (5 ảnh)

1. **Giao diện Form Cha MDI (`frmMain`), `MenuStrip` & `StatusStrip`:**

   ![Form Cha MDI](Images/01_mdi_main.png)

2. **Form Con 1 (`frmProductCatalog`) nhúng trong Form Cha MDI (Data Binding + Ảnh sản phẩm):**

   ![Form Con Danh mục Sản phẩm](Images/02_mdi_product_catalog.png)

3. **Form Con 2 (`frmAsyncReport`) — Đang tải Báo cáo Doanh thu Bất đồng bộ (`ToolStripProgressBar` Form Cha đang chạy) song song Đồng bộ Đơn hàng Thời gian thực (Cross-Thread):**

   ![Báo cáo Async và Đồng bộ thời gian thực](Images/03_async_report_and_sync_running.png)

4. **Sắp xếp 2 cửa sổ con MDI (`Tile Vertical`) trong lúc tiến trình Async & Background Sync đang hoạt động mượt mà:**

   ![Sắp xếp Tile Vertical MDI](Images/04_mdi_tile_vertical.png)

5. **Kết quả hoàn tất Báo cáo Doanh thu toàn hệ thống & Nhật ký các đợt đồng bộ đơn hàng thời gian thực:**

   ![Hoàn tất báo cáo và đồng bộ đơn hàng](Images/05_report_completed_and_live_orders.png)

---

## 4. Hướng dẫn chạy

```powershell
dotnet run --project GUI/Supermarket.GUI.csproj
```
