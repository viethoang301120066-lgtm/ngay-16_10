-- =============================================
-- BÀI 2: PHẦN MỀM QUẢN LÝ KHO VÀ XUẤT BÁO CÁO TỔNG HỢP
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- =============================================

CREATE DATABASE InventoryReportDB;
GO

USE InventoryReportDB;
GO

CREATE TABLE InventoryProducts (
    ProductId NVARCHAR(20) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    UnitPrice DECIMAL(18, 0) NOT NULL CHECK (UnitPrice >= 0),
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    ImagePath NVARCHAR(500) NULL
);
GO

INSERT INTO InventoryProducts (ProductId, ProductName, CategoryName, UnitPrice, Quantity, ImagePath)
VALUES
(N'KH001', N'Laptop Dell Latitude 5440', N'Laptop', 22500000, 12, NULL),
(N'KH002', N'Màn hình LG UltraWide 29 inch', N'Màn hình', 6490000, 18, NULL),
(N'KH003', N'Ổ cứng SSD Samsung 990 PRO 1TB', N'Linh kiện', 2950000, 35, NULL),
(N'KH004', N'Máy in Laser HP Neverstop 1000w', N'Thiết bị văn phòng', 4350000, 8, NULL),
(N'KH005', N'Tai nghe Bluetooth JBL Tune 770NC', N'Phụ kiện', 2190000, 25, NULL);
GO
