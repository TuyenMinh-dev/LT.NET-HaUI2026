USE MASTER
GO
if DB_ID('QuanLySinhVienDB') is not null
	DROP DATABASE QuanLySinhVienDB;
CREATE DATABASE QuanLySinhVienDB;
GO
USE QuanLySinhVienDB;
GO
CREATE TABLE KhoaTT(
	MaKhoa int primary key,
	TenKhoa nvarchar(50)
);
GO
INSERT INTO KhoaTT VALUES
	(1,N'Công nghệ thông tin'),
	(2,N'Ngoại ngữ'),
	(3,N'Cơ khí'),
	(4,N'Điện tử'); 
 
GO
CREATE TABLE SinhVien(
	MaSV int primary key,
	HoTen nvarchar(50),
	SoLanXS int,
	TienThuong float,
	MaKhoa int foreign key references KhoaTT(MaKhoa)
)
GO
INSERT INTO SinhVien VALUES
	(1,N'Lữ Bố',5,500000,1),
	(2,N'Lưu Bị',3,200000,2),
	(3,N'Quan Vũ',4,200000,3),
	(4,N'Trương Phi',2,200000,4),
	(5,N'Khổng Minh',1,0,1),
	(6,N'Điêu Thuyền',2,200000,1);