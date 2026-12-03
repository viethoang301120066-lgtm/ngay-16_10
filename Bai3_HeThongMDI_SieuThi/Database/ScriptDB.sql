-- =============================================
-- BÀI 3: HỆ THỐNG MDI QUẢN LÝ SIÊU THỊ & ĐỒNG BỘ DỮ LIỆU BẤT ĐỒNG BỘ
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- =============================================

CREATE DATABASE SupermarketMdiDB;
GO

USE SupermarketMdiDB;
GO

CREATE TABLE SupermarketProducts (
    ProductId NVARCHAR(20) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    UnitPrice DECIMAL(18, 0) NOT NULL CHECK (UnitPrice >= 0),
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    ImagePath NVARCHAR(500) NULL
);
GO

CREATE TABLE RevenueReports (
    ReportId INT IDENTITY(1,1) PRIMARY KEY,
    BranchName NVARCHAR(150) NOT NULL,
    CategoryName NVARCHAR(100) NOT NULL,
    OrderCount INT NOT NULL,
    Revenue DECIMAL(18, 0) NOT NULL,
    GrowthPercent DECIMAL(5, 2) NOT NULL
);
GO

CREATE TABLE LiveOrderSyncLogs (
    SyncId INT IDENTITY(1,1) PRIMARY KEY,
    SyncedAt DATETIME NOT NULL DEFAULT GETDATE(),
    CounterName NVARCHAR(100) NOT NULL,
    NewOrders INT NOT NULL,
    OrderRevenue DECIMAL(18, 0) NOT NULL,
    Note NVARCHAR(250) NOT NULL
);
GO

INSERT INTO SupermarketProducts (ProductId, ProductName, CategoryName, UnitPrice, Quantity, ImagePath)
VALUES
(N'ST001', N'Sữa tươi tiệt trùng Vinamilk 1L (Thùng 12 hộp)', N'Thực phẩm & Đồ uống', 395000, 45, NULL),
(N'ST002', N'Gạo ST25 Ông Cua túi 5kg', N'Lương thực', 215000, 60, NULL),
(N'ST003', N'Nước giặt OMO Matic 3.6kg', N'Hóa mỹ phẩm', 198000, 38, NULL),
(N'ST004', N'Nồi chiên không dầu Philips 4.1L', N'Điện gia dụng', 2490000, 14, NULL),
(N'ST005', N'Bình giữ nhiệt Lock&Lock 800ml', N'Đồ gia dụng', 365000, 28, NULL);
GO
