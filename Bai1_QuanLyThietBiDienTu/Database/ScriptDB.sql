-- =============================================
-- BÀI 1: ỨNG DỤNG QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ (DATA BINDING)
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- =============================================

CREATE DATABASE ElectronicDeviceDB;
GO

USE ElectronicDeviceDB;
GO

CREATE TABLE DeviceCategories (
    CategoryId INT PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Devices (
    DeviceId NVARCHAR(20) PRIMARY KEY,
    DeviceName NVARCHAR(200) NOT NULL,
    CategoryId INT NOT NULL FOREIGN KEY REFERENCES DeviceCategories(CategoryId),
    Price DECIMAL(18, 0) NOT NULL CHECK (Price >= 0),
    Quantity INT NOT NULL CHECK (Quantity >= 0)
);
GO

INSERT INTO DeviceCategories (CategoryId, CategoryName)
VALUES
(1, N'Điện thoại'),
(2, N'Laptop'),
(3, N'Máy tính bảng'),
(4, N'Thiết bị mạng'),
(5, N'Phụ kiện');
GO

INSERT INTO Devices (DeviceId, DeviceName, CategoryId, Price, Quantity)
VALUES
(N'TB001', N'iPhone 16 Pro 256GB', 1, 28990000, 14),
(N'TB002', N'Laptop ASUS Zenbook 14 OLED', 2, 24500000, 9),
(N'TB003', N'iPad Air M2 11 inch', 3, 16990000, 12),
(N'TB004', N'Router Wi-Fi 6 TP-Link Archer AX73', 4, 2650000, 22),
(N'TB005', N'Bàn phím cơ Keychron K2 Pro', 5, 2390000, 18);
GO
