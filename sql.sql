USE master;
GO

-- Tự động xóa Database cũ nếu đã tồn tại
IF DB_ID(N'2500011789') IS NOT NULL
BEGIN
    ALTER DATABASE [2500011789] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [2500011789];
END
GO

-- Tạo mới Database theo MSSV
CREATE DATABASE [2500011789];
GO

USE [2500011789];
GO

-- 1. Bảng Tài khoản (dùng cho màn hình Login)
CREATE TABLE Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    Password NVARCHAR(100) NOT NULL,
    FullName NVARCHAR(100)
);
GO

-- 2. Bảng Sản phẩm (Trà sữa)
CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) PRIMARY KEY,
    ProductName NVARCHAR(150) NOT NULL,
    Price DECIMAL(18, 0) NOT NULL,
    Description NVARCHAR(MAX)
);
GO

-- 3. Bảng Hóa đơn
CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT FOREIGN KEY REFERENCES Users(UserId),
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount DECIMAL(18, 0) NOT NULL
);
GO

-- 4. Bảng Chi tiết hóa đơn
CREATE TABLE OrderDetails (
    OrderDetailId INT IDENTITY(1,1) PRIMARY KEY,
    OrderId INT FOREIGN KEY REFERENCES Orders(OrderId),
    ProductId INT FOREIGN KEY REFERENCES Products(ProductId),
    Quantity INT NOT NULL,
    Price DECIMAL(18, 0) NOT NULL
);
GO

-- Thêm 2 tài khoản mẫu để test đăng nhập
INSERT INTO Users (Username, Password, FullName) VALUES 
(N'admin', N'123456', N'Nguyễn Văn A'),
(N'sinhvien', N'123456', N'Trần Thị B');
GO

-- Thêm 6 món trà sữa phổ biến
INSERT INTO Products (ProductName, Price, Description) VALUES
(N'Trà Sữa Trân Châu Đường Đen', 35000, N'Sữa tươi thanh trùng kết hợp cùng trân châu đen nấu đường nâu Đài Loan dẻo mềm, vị ngọt thanh và thơm béo.'),
(N'Trà Sữa Truyền Thống', 28000, N'Hương vị hồng trà ủ đậm kết hợp bột sữa béo ngậy, công thức quen thuộc dễ uống, phù hợp với mọi lứa tuổi.'),
(N'Trà Sữa Matcha Kem Cheese', 42000, N'Bột trà xanh Matcha Nhật Bản thơm chát nhẹ, phủ thêm lớp kem phô mai mặn béo mịn màng bên trên.'),
(N'Trà Sữa Oolong Nướng', 36000, N'Trà Oolong rang kỹ tạo hương khói đặc trưng, hậu vị đậm đà hòa quyện cùng lớp sữa thơm nhẹ không bị ngấy.'),
(N'Trà Sữa Khoai Môn Tươi', 38000, N'Cốt trà sữa kết hợp khoai môn tươi nghiền nhuyễn bùi béo, màu tím tự nhiên bắt mắt.'),
(N'Trà Sữa Thái Xanh', 30000, N'Trà Thái xanh pha chế chuẩn vị, hương thơm thảo mộc mát lạnh, kết hợp cùng sữa đặc ngọt dịu.');
GO