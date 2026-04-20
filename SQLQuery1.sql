USE master;
GO

-- 1. Xóa Database nếu nó đang tồn tại để làm mới hoàn toàn
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QLCH')
BEGIN
    ALTER DATABASE [QLCH] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [QLCH];
END
GO

CREATE DATABASE QLCH;
GO

USE QLCH;
GO

-------------------------------------------------------
-- TẠO CẤU TRÚC BẢNG (Duy trì thứ tự để tránh lỗi khóa ngoại)
-------------------------------------------------------

-- 1. Bảng Sản phẩm
CREATE TABLE SanPham (
    MaSP VARCHAR(10) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    PhanLoai NVARCHAR(50), 
    GiaBan DECIMAL(18, 2),
    MoTa NVARCHAR(100)
);

-- 2. Bảng Chi tiết sản phẩm
CREATE TABLE ChiTietSanPham (
    MaCTSP VARCHAR(10) PRIMARY KEY,
    MaSP VARCHAR(10),
    Size INT,
    MauSac NVARCHAR(30),
    SoLuongTon INT DEFAULT 0,
    CONSTRAINT FK_CTSP_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP)
);

-- 3. Bảng Nhân viên
CREATE TABLE NhanVien (
    MaNV VARCHAR(10) PRIMARY KEY,
    HoLot NVARCHAR(100) NOT NULL,
    Ten NVARCHAR(20),
    NgaySinh DATE,
    SDT VARCHAR(15),
    QueQuan NVARCHAR(200)
);

-- 4. Bảng Quyền Hạn
CREATE TABLE QuyenHan (
    MaQuyen INT IDENTITY(1,1) PRIMARY KEY,
    TenQuyen NVARCHAR(50) NOT NULL
);

-- 5. Bảng Tài khoản
CREATE TABLE TaiKhoan (
    MaTK INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL,
    MaQuyen INT NOT NULL,
    MaNV VARCHAR(10) NOT NULL,
    TrangThai NVARCHAR(20) DEFAULT N'Hoạt động',
    CONSTRAINT FK_TK_QuyenHan FOREIGN KEY (MaQuyen) REFERENCES QuyenHan(MaQuyen),
    CONSTRAINT FK_TK_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT UC_TaiKhoan_NhanVien UNIQUE (MaNV)
);

-- 6. Bảng Khách hàng
CREATE TABLE KhachHang (
    MaKH VARCHAR(10) PRIMARY KEY,
    TenKH NVARCHAR(100),
    SDT VARCHAR(15),
    DiaChi NVARCHAR(100)
);

-- 7. Bảng Nhà cung cấp
CREATE TABLE NhaCungCap (
    MaNCC VARCHAR(10) PRIMARY KEY,
    TenNCC NVARCHAR(100),
    DiaChi NVARCHAR(200),
    SDT VARCHAR(15)
);

-- 8. Bảng Hóa đơn (MaHD để VARCHAR(100) theo yêu cầu của bạn)
CREATE TABLE HoaDon (
    MaHD VARCHAR(100) PRIMARY KEY,
    NgayLap DATETIME DEFAULT GETDATE(),
    MaKH VARCHAR(10),
    MaNV VARCHAR(10),
    TongTien DECIMAL(18, 2),
    CONSTRAINT FK_HD_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_HD_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- 9. Bảng Chi tiết hóa đơn
CREATE TABLE ChiTietHoaDon (
    MaHD VARCHAR(100),
    MaCTSP VARCHAR(10),
    SoLuong INT,
    DonGia DECIMAL(18, 2),
    PRIMARY KEY (MaHD, MaCTSP),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    CONSTRAINT FK_CTHD_CTSP FOREIGN KEY (MaCTSP) REFERENCES ChiTietSanPham(MaCTSP)
);

-- 10. Bảng Phiếu nhập
CREATE TABLE PhieuNhap (
    MaPN VARCHAR(10) PRIMARY KEY,
    NgayNhap DATETIME DEFAULT GETDATE(),
    MaNCC VARCHAR(10),
    MaNV VARCHAR(10),
    TongTien DECIMAL(18, 2),
    CONSTRAINT FK_PN_NCC FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PN_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);

-- 11. Bảng Chi tiết phiếu nhập
CREATE TABLE ChiTietPhieuNhap (
    MaPN VARCHAR(10),
    MaCTSP VARCHAR(10),
    SoLuongNhap INT,
    GiaNhap DECIMAL(18, 2),
    PRIMARY KEY (MaPN, MaCTSP),
    CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),
    CONSTRAINT FK_CTPN_CTSP FOREIGN KEY (MaCTSP) REFERENCES ChiTietSanPham(MaCTSP)
);
GO

-------------------------------------------------------
-- CHÈN DỮ LIỆU MẪU (Sắp xếp theo thứ tự ưu tiên khóa ngoại)
-------------------------------------------------------

-- 1. Quyền hạn
INSERT INTO QuyenHan (TenQuyen) VALUES (N'Admin'), (N'Staff');

-- 2. Nhân viên
INSERT INTO NhanVien (MaNV, HoLot, Ten, NgaySinh, SDT, QueQuan) VALUES 
('NV01', N'Nguyễn Văn', N'Anh', '1995-03-15', '0912345678', N'Hà Nội'),
('NV02', N'Trần Thị Thu', N'Thảo', '1998-11-20', '0987654321', N'Đà Nẵng');

-- 3. Tài khoản (Sửa lỗi: Phải dùng MaQuyen thay vì chữ 'Admin')
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, MaQuyen, MaNV, TrangThai) VALUES
('admin', '123', 1, 'NV01', N'Hoạt động'),
('staff', '123', 2, 'NV02', N'Hoạt động');
-- 6. Chèn Nhà cung cấp
INSERT INTO NhaCungCap (MaNCC, TenNCC, DiaChi, SDT) VALUES
('NCC01', N'Tổng kho Nike VN', N'TP.HCM', '19001001'),
('NCC02', N'Xưởng giày Bitis', N'Đồng Nai', '19002002');

-- 7. Chèn Phiếu nhập hàng (Nhập hàng vào kho)
INSERT INTO PhieuNhap (MaPN, NgayNhap, MaNCC, MaNV, TongTien) VALUES
('PN01', '2026-04-01', 'NCC01', 'NV01', 50000000);

-- 4. Sản phẩm & Chi tiết
INSERT INTO SanPham (MaSP, TenSP, PhanLoai, GiaBan, MoTa) VALUES
('SP01', N'Nike Air Force 1', N'Sneaker', 2500000, N'Giày trắng basic'),
('SP02', N'Adidas Ultraboost', N'Giày chạy bộ', 3200000, N'Đế cực êm cho chạy bộ'),
('SP03', N'Bitis Hunter', N'Sneaker', 850000, N'Hàng Việt Nam chất lượng cao'),
('SP04', N'Sandal Vento', N'Sandal', 450000, N'Thoáng mát mùa hè');


INSERT INTO ChiTietSanPham (MaCTSP, MaSP, Size, MauSac, SoLuongTon) VALUES
('CT01', 'SP01', 40, N'Trắng', 50);

-- 5. Khách hàng
INSERT INTO KhachHang (MaKH, TenKH, SDT, DiaChi) VALUES
('KH01', N'Khách Vãng Lai', '0999', N'TP.HCM');

-- 6. Hóa đơn mẫu
INSERT INTO HoaDon (MaHD, NgayLap, MaKH, MaNV, TongTien) VALUES
('HD05', GETDATE(), 'KH01', 'NV02', 2500000);

INSERT INTO ChiTietHoaDon (MaHD, MaCTSP, SoLuong, DonGia) VALUES
('HD05', 'CT01', 1, 2500000);
GO

-------------------------------------------------------
-- TRUY VẤN KIỂM TRA
-------------------------------------------------------
SELECT TK.TenDangNhap, NV.Ten AS TenNhanVien, QH.TenQuyen, TK.TrangThai
FROM TaiKhoan TK
JOIN QuyenHan QH ON TK.MaQuyen = QH.MaQuyen
JOIN NhanVien NV ON TK.MaNV = NV.MaNV;