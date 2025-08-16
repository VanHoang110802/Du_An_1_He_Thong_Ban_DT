-- Tạo database
CREATE DATABASE PhoneShopDB;
GO

USE PhoneShopDB;
GO

-- Bảng tài khoản người dùng
CREATE TABLE TaiKhoan (
    TaiKhoanId INT PRIMARY KEY IDENTITY(1,1),
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100),
    Email NVARCHAR(100),
    LoaiNguoiDung NVARCHAR(20) CHECK (LoaiNguoiDung IN ('KhachHang', 'NhanVien', 'Admin')) NOT NULL,
    TinhTrang NVARCHAR(20) DEFAULT N'Đang hoạt động'
        CHECK (TinhTrang IN (N'Đang hoạt động', N'Ngừng hoạt động'))
);

-- Dữ liệu mẫu tài khoản
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, Email, LoaiNguoiDung, TinhTrang)
VALUES 
('khach1', 'khach123', N'Nguyễn Văn A', 'abcxyz1@gmail.com', 'KhachHang', N'Đang hoạt động'),
('nhanvien1', 'nhanvien123', N'Lê Thị B', 'abcxyz2@gmail.com', 'NhanVien', N'Đang hoạt động'),
('admin1', 'admin123', N'Trần Văn C', 'abcxyz3@gmail.com', 'Admin', N'Đang hoạt động');


-- Bảng sản phẩm
CREATE TABLE SanPham (
    SanPhamId INT PRIMARY KEY IDENTITY(1,1),
    TenSanPham NVARCHAR(255) NOT NULL,
    Hang NVARCHAR(100),
    Gia INT NOT NULL,
    BoNho NVARCHAR(50),
    SoLuongTon INT NOT NULL DEFAULT 0
);

-- Dữ liệu mẫu sản phẩm
INSERT INTO SanPham (TenSanPham, Hang, Gia, BoNho, SoLuongTon)
VALUES 
(N'iPhone 15', N'Apple', 25000000, '128GB', 13),
(N'Samsung Galaxy S24', N'Samsung', 20000000, '256GB', 69),
('Galaxy S23', 'Samsung', 18000000, '128GB', 50),
('iPhone 14 Pro', 'Apple', 25000000, '256GB', 30),
('Xiaomi 13', 'Xiaomi', 15000000, '128GB', 40),
('Oppo Reno8', 'Oppo', 12000000, '128GB', 35),
('Vivo V27', 'Vivo', 11000000, '128GB', 25),
('Realme GT Neo 5', 'Realme', 13000000, '256GB', 20),
('Asus ROG Phone 6', 'Asus', 22000000, '512GB', 15),
('Nokia G22', 'Nokia', 5000000, '64GB', 60),
('Sony Xperia 1 V', 'Sony', 27000000, '256GB', 10),
('Huawei P50 Pro', 'Huawei', 20000000, '256GB', 18);


-- Bảng chi tiết sản phẩm
CREATE TABLE ChiTietSanPham (
    ChiTietId INT PRIMARY KEY IDENTITY(1,1),
    SanPhamId INT FOREIGN KEY REFERENCES SanPham(SanPhamId),
    IMEI VARCHAR(15) UNIQUE NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Chưa bán'
);

-- Bảng giỏ hàng
CREATE TABLE GioHang (
    GioHangId INT PRIMARY KEY IDENTITY(1,1),
    TaiKhoanId INT NOT NULL,
    SanPhamId INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    NgayThem DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (TaiKhoanId) REFERENCES TaiKhoan(TaiKhoanId),
    FOREIGN KEY (SanPhamId) REFERENCES SanPham(SanPhamId)
);

-- Bảng đơn hàng
CREATE TABLE DonHang (
    DonHangId INT PRIMARY KEY IDENTITY(1,1),
    TaiKhoanId INT NOT NULL,
    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien INT NOT NULL,
    TrangThai NVARCHAR(50) DEFAULT N'Chờ duyệt' 
        CHECK (TrangThai IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối')),

    FOREIGN KEY (TaiKhoanId) REFERENCES TaiKhoan(TaiKhoanId)
);

-- Bảng chi tiết đơn hàng
CREATE TABLE ChiTietDonHang (
    ChiTietId INT PRIMARY KEY IDENTITY(1,1),
    DonHangId INT NOT NULL,
    SanPhamId INT NOT NULL,
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    GiaLucMua INT NOT NULL,

    FOREIGN KEY (DonHangId) REFERENCES DonHang(DonHangId),
    FOREIGN KEY (SanPhamId) REFERENCES SanPham(SanPhamId)
);

-- Bảng voucher
CREATE TABLE Voucher (
    Ma VARCHAR(10) PRIMARY KEY,
    TenVoucher NVARCHAR(100),
    LoaiGiamGia NVARCHAR(10),         -- 'PhanTram' hoặc 'TienMat'
    GiaTri INT,
    DieuKienToiThieu INT,
    NgayBatDau DATETIME,
    NgayHetHan DATETIME,
    SoLanSuDung INT,
    SoLanDaSuDung INT DEFAULT 0,
    TrangThai BIT DEFAULT 1
);

-- Bảng sử dụng voucher
CREATE TABLE SuDungVoucher (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TaiKhoanId INT FOREIGN KEY REFERENCES TaiKhoan(TaiKhoanId),
    MaVoucher VARCHAR(10),
    NgaySuDung DATETIME DEFAULT GETDATE()
);

-- Dữ liệu mẫu voucher
INSERT INTO Voucher (Ma, TenVoucher, LoaiGiamGia, GiaTri, DieuKienToiThieu, NgayBatDau, NgayHetHan, SoLanSuDung, SoLanDaSuDung, TrangThai)
VALUES 
('VC200k', N'Giảm 200,000đ cho đơn từ 500k', 'TienMat', 200000, 500000, '2025-05-11', '2025-09-15', 100, 0, 1),
('VC50K', N'Giảm 50,000đ cho đơn từ 300k', 'TienMat', 50000, 300000, '2025-05-11', '2025-09-10', 50, 0, 1);

-- Bảng quản lý tài khoản (nếu dùng riêng cho admin)
CREATE TABLE QuanLyTaiKhoan (
    QLTK_Id INT PRIMARY KEY IDENTITY,
    Ten NVARCHAR(100),
    Email NVARCHAR(100),
    MatKhau NVARCHAR(100),
    VaiTro NVARCHAR(20),
    TrangThai NVARCHAR(20),
    NgayTao DATETIME DEFAULT GETDATE()
);

GO

CREATE PROCEDURE ThongKeSanPham
    @TuNgay DATE,
    @DenNgay DATE,
    @Hang NVARCHAR(100),
    @TenSanPham NVARCHAR(100)
AS
BEGIN
    SELECT 
        sp.SanPhamId,
        sp.TenSanPham,
        sp.Hang,
        SUM(ctdh.SoLuong) AS TongSoLuongBan,
        SUM(ctdh.SoLuong * ctdh.GiaLucMua) AS TongDoanhThu,
        AVG(ctdh.GiaLucMua) AS GiaTrungBinh,
        MAX(dh.NgayDat) AS LanCuoiBan
    FROM DonHang dh
    JOIN ChiTietDonHang ctdh ON dh.DonHangId = ctdh.DonHangId
    JOIN SanPham sp ON ctdh.SanPhamId = sp.SanPhamId
    WHERE dh.TrangThai = N'Đã duyệt'
      AND dh.NgayDat BETWEEN @TuNgay AND @DenNgay
      AND (@Hang = N'Tất cả' OR sp.Hang = @Hang)
      AND sp.TenSanPham LIKE @TenSanPham
    GROUP BY sp.SanPhamId, sp.TenSanPham, sp.Hang
    HAVING SUM(ctdh.SoLuong) > 0
    ORDER BY TongDoanhThu DESC
END;

SELECT * FROM DonHang WHERE TrangThai = N'Đã duyệt';

DROP PROCEDURE IF EXISTS ThongKeSanPham;
GO

EXEC ThongKeSanPham 
    @TuNgay = '2025-08-01',
    @DenNgay = '2025-08-31',
    @Hang = N'Tất cả',
    @TenSanPham = N'%';