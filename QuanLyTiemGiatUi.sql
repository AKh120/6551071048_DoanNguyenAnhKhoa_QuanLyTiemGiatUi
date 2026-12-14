IF DB_ID(N'QuanLyTiemGiat') IS NULL
    CREATE DATABASE QuanLyTiemGiat;
GO

USE QuanLyTiemGiat;
GO

IF OBJECT_ID('ChiTietDon', 'U') IS NOT NULL DROP TABLE ChiTietDon;
IF OBJECT_ID('DonHang',    'U') IS NOT NULL DROP TABLE DonHang;
IF OBJECT_ID('DichVu',     'U') IS NOT NULL DROP TABLE DichVu;
IF OBJECT_ID('KhachHang',  'U') IS NOT NULL DROP TABLE KhachHang;
IF OBJECT_ID('CauHinh',    'U') IS NOT NULL DROP TABLE CauHinh;
GO

CREATE TABLE KhachHang (
    MaKH    INT IDENTITY(1,1) CONSTRAINT PK_KhachHang PRIMARY KEY,
    TenKH   NVARCHAR(100) NOT NULL,
    SDT     VARCHAR(15)   NOT NULL CONSTRAINT UQ_KhachHang_SDT UNIQUE,
    DiaChi  NVARCHAR(200) NULL,
    GhiChu  NVARCHAR(500) NULL
);
GO

-- CachTinh: 'KG' = tính theo kg, 'MON' = tính theo món
CREATE TABLE DichVu (
    MaDV     INT IDENTITY(1,1) CONSTRAINT PK_DichVu PRIMARY KEY,
    TenDV    NVARCHAR(100) NOT NULL,
    CachTinh VARCHAR(3)    NOT NULL
             CONSTRAINT CK_DichVu_CachTinh CHECK (CachTinh IN ('KG', 'MON')),
    DonGia   DECIMAL(18,0) NOT NULL
             CONSTRAINT CK_DichVu_DonGia CHECK (DonGia >= 0),
    DangDung BIT NOT NULL CONSTRAINT DF_DichVu_DangDung DEFAULT 1
);
GO

-- LoaiGiat : 0 = Thường, 1 = Nhanh
-- TrangThai: 0 = Đã nhận, 1 = Đang giặt, 2 = Đang sấy/ủi, 3 = Đã xong, 4 = Đã trả, 5 = Hủy
CREATE TABLE DonHang (
    MaDon         INT IDENTITY(1,1) CONSTRAINT PK_DonHang PRIMARY KEY,
    MaPhieu       AS ('GD' + RIGHT('000000' + CAST(MaDon AS VARCHAR(10)), 6)) PERSISTED,
    MaKH          INT NOT NULL
                  CONSTRAINT FK_DonHang_KhachHang REFERENCES KhachHang(MaKH),
    NgayNhan      DATETIME NOT NULL CONSTRAINT DF_DonHang_NgayNhan DEFAULT GETDATE(),
    NgayHenTra    DATETIME NOT NULL,
    NgayTraThucTe DATETIME NULL,
    LoaiGiat      TINYINT NOT NULL CONSTRAINT DF_DonHang_LoaiGiat DEFAULT 0
                  CONSTRAINT CK_DonHang_LoaiGiat CHECK (LoaiGiat IN (0, 1)),
    TamTinh       DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TamTinh DEFAULT 0,
    PhuThu        DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_PhuThu  DEFAULT 0,
    GiamGia       DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_GiamGia DEFAULT 0,
    TongTien      DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TongTien DEFAULT 0,
    TienCoc       DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TienCoc DEFAULT 0,
    TrangThai     TINYINT NOT NULL CONSTRAINT DF_DonHang_TrangThai DEFAULT 0
                  CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai BETWEEN 0 AND 5),
    GhiChu        NVARCHAR(500) NULL,
    CONSTRAINT CK_DonHang_Ngay CHECK (NgayHenTra >= NgayNhan),
    CONSTRAINT CK_DonHang_Tien CHECK (TamTinh >= 0 AND PhuThu >= 0
                                      AND GiamGia >= 0 AND TienCoc >= 0)
);
GO

-- Món tính theo KG nhập SoKg, món tính theo MON nhập SoLuong
CREATE TABLE ChiTietDon (
    MaCT      INT IDENTITY(1,1) CONSTRAINT PK_ChiTietDon PRIMARY KEY,
    MaDon     INT NOT NULL
              CONSTRAINT FK_ChiTietDon_DonHang REFERENCES DonHang(MaDon)
              ON DELETE CASCADE,
    MaDV      INT NOT NULL
              CONSTRAINT FK_ChiTietDon_DichVu REFERENCES DichVu(MaDV),
    TenMon    NVARCHAR(100) NULL,
    SoLuong   INT           NOT NULL CONSTRAINT DF_CT_SoLuong DEFAULT 0
              CONSTRAINT CK_CT_SoLuong CHECK (SoLuong >= 0),
    SoKg      DECIMAL(10,2) NOT NULL CONSTRAINT DF_CT_SoKg DEFAULT 0
              CONSTRAINT CK_CT_SoKg CHECK (SoKg >= 0),
    DonGia    DECIMAL(18,0) NOT NULL CONSTRAINT CK_CT_DonGia CHECK (DonGia >= 0),
    ThanhTien DECIMAL(18,0) NOT NULL CONSTRAINT CK_CT_ThanhTien CHECK (ThanhTien >= 0),
    GhiChu    NVARCHAR(300) NULL
);
GO

CREATE TABLE CauHinh (
    Khoa    VARCHAR(50)   NOT NULL CONSTRAINT PK_CauHinh PRIMARY KEY,
    GiaTri  NVARCHAR(100) NOT NULL,
    MoTa    NVARCHAR(200) NULL
);
GO

CREATE INDEX IX_DonHang_MaKH       ON DonHang(MaKH);
CREATE INDEX IX_DonHang_TrangThai  ON DonHang(TrangThai);
CREATE INDEX IX_DonHang_NgayHenTra ON DonHang(NgayHenTra);
CREATE INDEX IX_ChiTietDon_MaDon   ON ChiTietDon(MaDon);
GO

INSERT INTO CauHinh (Khoa, GiaTri, MoTa) VALUES
('PhuThuGiatNhanh', N'30', N'Phụ thu giặt nhanh (% trên tạm tính)'),
('GioHenTraThuong', N'48', N'Số giờ hẹn trả mặc định - giặt thường'),
('GioHenTraNhanh',  N'12', N'Số giờ hẹn trả mặc định - giặt nhanh'),
('TenTiem',         N'Tiệm Giặt Ủi ABC', N'Tên tiệm in trên phiếu'),
('DiaChiTiem',      N'123 Đường ABC, TP.HCM', N'Địa chỉ in trên phiếu'),
('SDTTiem',         N'0900000000', N'SĐT tiệm in trên phiếu');
GO

INSERT INTO DichVu (TenDV, CachTinh, DonGia) VALUES
(N'Giặt sấy thường',  'KG',  25000),
(N'Giặt ủi',          'KG',  35000),
(N'Giặt hấp áo vest', 'MON', 80000),
(N'Giặt hấp áo dài',  'MON', 70000),
(N'Giặt chăn/mền',    'MON', 90000),
(N'Giặt giày',        'MON', 60000),
(N'Ủi quần áo',       'MON', 10000);
GO

INSERT INTO KhachHang (TenKH, SDT, DiaChi, GhiChu) VALUES
(N'Nguyễn Văn An',  '0901234567', N'Q.1, TP.HCM', NULL),
(N'Trần Thị Bình',  '0912345678', N'Q.3, TP.HCM', N'Khách quen'),
(N'Lê Hoàng Cường', '0987654321', N'Q.7, TP.HCM', NULL);
GO

INSERT INTO DonHang (MaKH, NgayNhan, NgayHenTra, LoaiGiat, TamTinh, PhuThu, GiamGia, TongTien, TienCoc, TrangThai, GhiChu)
VALUES (1, GETDATE(), DATEADD(HOUR, 48, GETDATE()), 0, 205000, 0, 0, 205000, 50000, 1, N'Giặt thường');

INSERT INTO ChiTietDon (MaDon, MaDV, TenMon, SoLuong, SoKg, DonGia, ThanhTien, GhiChu) VALUES
(1, 1, N'Quần áo thường', 0, 5.0, 25000, 125000, NULL),
(1, 3, N'Áo vest',        1, 0,   80000,  80000, N'Có vết bẩn ở tay áo');

INSERT INTO DonHang (MaKH, NgayNhan, NgayHenTra, LoaiGiat, TamTinh, PhuThu, GiamGia, TongTien, TienCoc, TrangThai, GhiChu)
VALUES (2, GETDATE(), DATEADD(HOUR, 12, GETDATE()), 1, 70000, 21000, 0, 91000, 0, 0, N'Giặt nhanh');

INSERT INTO ChiTietDon (MaDon, MaDV, TenMon, SoLuong, SoKg, DonGia, ThanhTien, GhiChu) VALUES
(2, 2, N'Đồ đi làm', 0, 2.0, 35000, 70000, NULL);
GO

SELECT d.MaPhieu, k.TenKH, k.SDT, d.NgayNhan, d.NgayHenTra,
       d.LoaiGiat, d.TongTien, d.TienCoc, d.TrangThai
FROM DonHang d
JOIN KhachHang k ON k.MaKH = d.MaKH;
GO
