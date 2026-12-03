CREATE DATABASE KyTucXa_DB;
GO
USE KyTucXa_DB;
GO
-- 1. Bảng Tài khoản 
CREATE TABLE TaiKhoan (
    MaTK        INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhau     NVARCHAR(255) NOT NULL,
    VaiTro      NVARCHAR(20)  NOT NULL CHECK (VaiTro IN (N'Admin', N'NhanVien')),
    HoTen       NVARCHAR(100) NOT NULL,
    Email       NVARCHAR(100),
    TrangThai   BIT           NOT NULL DEFAULT 1
);
GO
-- 2. Bảng Tòa nhà 
CREATE TABLE ToaNha (
    MaTN   NVARCHAR(20)  PRIMARY KEY,
    TenTN  NVARCHAR(50)  NOT NULL,
    DiaChi NVARCHAR(200),
    SoTang INT           NOT NULL DEFAULT 1,
    GhiChu NVARCHAR(200)
);
GO
-- 3. Bảng Phòng 
CREATE TABLE Phong (
    MaPhong       NVARCHAR(20)  PRIMARY KEY,
    MaTN          NVARCHAR(20)  NOT NULL FOREIGN KEY REFERENCES ToaNha(MaTN),
    TenPhong      NVARCHAR(50)  NOT NULL,
    LoaiPhong     NVARCHAR(50)  NOT NULL,
    SoGiuong      INT           NOT NULL CHECK (SoGiuong > 0),
    SoGiuongTrong INT           NOT NULL CHECK (SoGiuongTrong >= 0),
    GiaThue       DECIMAL(18,2) NOT NULL CHECK (GiaThue >= 0),
    TrangThai     NVARCHAR(30)  NOT NULL DEFAULT N'Còn chỗ'
);
GO
-- 4. Bảng Sinh viên 
CREATE TABLE SinhVien (
    MaSV        NVARCHAR(20)  PRIMARY KEY,
    MaPhong     NVARCHAR(20)  NULL FOREIGN KEY REFERENCES Phong(MaPhong),
    HoTen       NVARCHAR(100) NOT NULL,
    CCCD        NVARCHAR(20)  NOT NULL UNIQUE,
    NgaySinh    DATE,
    GioiTinh    NVARCHAR(10),
    SDT         NVARCHAR(15),
    Email       NVARCHAR(100),
    Lop         NVARCHAR(50),
    NgayCheckIn DATE,
    TrangThai   NVARCHAR(30)  NOT NULL DEFAULT N'Chưa xếp phòng' -- Đang ở / Đã rời / Chưa xếp phòng
);
GO
-- 5. Bảng Hóa đơn & Điện Nước 
CREATE TABLE HoaDon (
    MaHD          INT IDENTITY(1,1) PRIMARY KEY,
    MaSV          NVARCHAR(20)  NOT NULL FOREIGN KEY REFERENCES SinhVien(MaSV),
    MaPhong       NVARCHAR(20)  NOT NULL FOREIGN KEY REFERENCES Phong(MaPhong),
    Thang         INT           NOT NULL CHECK (Thang BETWEEN 1 AND 12),
    Nam           INT           NOT NULL,
    ChiSoDien_Cu  DECIMAL(18,2) NOT NULL DEFAULT 0,
    ChiSoDien_Moi DECIMAL(18,2) NOT NULL DEFAULT 0,
    ChiSoNuoc_Cu  DECIMAL(18,2) NOT NULL DEFAULT 0,
    ChiSoNuoc_Moi DECIMAL(18,2) NOT NULL DEFAULT 0,
    DonGiaDien    DECIMAL(18,2) NOT NULL DEFAULT 3500,
    DonGiaNuoc    DECIMAL(18,2) NOT NULL DEFAULT 15000,
    TienPhong     DECIMAL(18,2) NOT NULL DEFAULT 0,
    TienDien      DECIMAL(18,2) NOT NULL DEFAULT 0,
    TienNuoc      DECIMAL(18,2) NOT NULL DEFAULT 0,
    TongTien      DECIMAL(18,2) NOT NULL DEFAULT 0,
    NgayLap       DATE          NOT NULL DEFAULT GETDATE(),
    TrangThaiTT   NVARCHAR(30)  NOT NULL DEFAULT N'Còn nợ', -- Đã thu / Còn nợ
    NgayThanhToan DATE          NULL
);
GO
-- ============================================================
-- DỮ LIỆU MẪU ĐỂ TEST 
-- ============================================================
-- Tài khoản (admin / admin, nhanvien / 123456 - mã hóa MD5)
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, HoTen, Email) VALUES
('admin',    '21232f297a57a5a743894a0e4a801fc3', N'Admin',    N'Quản trị viên KTX', 'admin@ktx.edu.vn'),
('nhanvien', 'e10adc3949ba59abbe56e057f20f883e', N'NhanVien', N'Phạm Hữu Hưng',     'hung@ktx.edu.vn');
GO
-- Tòa nhà
INSERT INTO ToaNha (MaTN, TenTN, DiaChi, SoTang) VALUES
('A', N'Tòa nhà A (Nam)', N'Khu Đông KTX', 4),
('B', N'Tòa nhà B (Nữ)',  N'Khu Tây KTX',  4);
GO
-- Phòng
INSERT INTO Phong (MaPhong, MaTN, TenPhong, LoaiPhong, SoGiuong, SoGiuongTrong, GiaThue, TrangThai) VALUES
('A101', 'A', N'Phòng A101', N'Phòng thường', 6, 4, 800000,  N'Còn chỗ'),
('A102', 'A', N'Phòng A102', N'Phòng thường', 6, 6, 800000,  N'Trống'),
('B201', 'B', N'Phòng B201', N'Phòng VIP',    4, 3, 1200000, N'Còn chỗ');
GO
-- Sinh viên
INSERT INTO SinhVien (MaSV, MaPhong, HoTen, CCCD, NgaySinh, GioiTinh, SDT, Lop, NgayCheckIn, TrangThai) VALUES
('SV001', 'A101', N'Nguyễn Văn An',  '001203000001', '2004-05-10', N'Nam', '0901111222', 'CNTT1', '2026-09-01', N'Đang ở'),
('SV002', 'A101', N'Lê Minh Tuấn',   '001203000002', '2004-07-15', N'Nam', '0901111333', 'CNTT2', '2026-09-01', N'Đang ở'),
('SV003', 'B201', N'Trần Thị Hoa',   '001203000003', '2004-03-20', N'Nữ',  '0902222444', 'KT1',   '2026-09-05', N'Đang ở'),
('SV004', NULL,   N'Phạm Minh Đức',  '001203000004', '2005-01-12', N'Nam', '0903333555', 'CNTT3', NULL,         N'Chưa xếp phòng');
GO
-- Hóa đơn mẫu tháng 11/2026
INSERT INTO HoaDon (MaSV, MaPhong, Thang, Nam, ChiSoDien_Cu, ChiSoDien_Moi, ChiSoNuoc_Cu, ChiSoNuoc_Moi, TienPhong, TienDien, TienNuoc, TongTien, TrangThaiTT, NgayThanhToan) VALUES
('SV001', 'A101', 11, 2026, 100, 150, 20, 23, 800000, 175000, 45000, 1020000, N'Đã thu', '2026-11-28'),
('SV002', 'A101', 11, 2026, 100, 150, 20, 23, 800000, 175000, 45000, 1020000, N'Còn nợ', NULL),
('SV003', 'B201', 11, 2026, 50,  90,  10, 12, 1200000, 140000, 30000, 1370000, N'Còn nợ', NULL);



