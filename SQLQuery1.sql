create database QuanLyKhachSan_DB
go
create table Phong(
	MaPhong VARCHAR(10) primary key,
	TenPhong NVARCHAR(100),
	NgayCapNhat DATE,
	TinhTrang NVARCHAR(50),
	LoaiPhong NVARCHAR(50)

);

go
create or alter procedure tc_LayTatCaPhong	
as 
begin 
	SELECT* FROM Phong
end 
go

create or alter procedure tc_ThemPhong
	@MaPhong VARCHAR(10),
	@TenPhong NVARCHAR(100),
	@NgayCapNhat DATE,
	@TinhTrang NVARCHAR(50),
	@LoaiPhong NVARCHAR(50)
as 
begin 
	INSERT INTO Phong VALUES 
	(@MaPhong, @TenPhong, @NgayCapNhat, @TinhTrang, @LoaiPhong)
end 
go

create or alter procedure tc_XoaPhong
	@MaPhong VARCHAR(10)
as 
begin 
	DELETE Phong WHERE MaPhong = @MaPhong
end 
go

create or alter procedure tc_SuaPhong
	@MaPhong VARCHAR(10),
	@TenPhong NVARCHAR(100),
	@NgayCapNhat DATE,
	@TinhTrang NVARCHAR(50),
	@LoaiPhong NVARCHAR(50)
as 
begin 
	UPDATE Phong 
	SET TenPhong = @TenPhong, 
		NgayCapNhat = @NgayCapNhat,
		TinhTrang = @TinhTrang,
		LoaiPhong = @LoaiPhong
	WHERE MaPhong = @MaPhong
end 
go

create or alter procedure tc_TimKiemPhongTheoTen
	@TenPhong NVARCHAR(100)
as 
begin 
	SELECT * FROM Phong 
	WHERE TenPhong LIKE N'%' + @TenPhong + N'%'
end 
go

create or alter procedure tc_KiemTraTonTaiPhong
	@MaPhong VARCHAR(10)
as 
begin 
	SELECT * FROM Phong 
	WHERE MaPhong = @MaPhong
end 
go
