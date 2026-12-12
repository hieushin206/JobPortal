/* =====================================================================
   JobPortal - Stored Procedure cho tang DAL
   Chay SAU 01_schema.sql va 02_seed.sql:
     sqlcmd -S DESKTOP-CB7M8CK\SQLEXPRESS -E -I -f 65001 -i Database\03_stored_procedures.sql
   Dung CREATE OR ALTER nen chay lai nhieu lan an toan (SQL Server 2016 SP1 tro len).

   Quy uoc
     - Ten procedure: usp_<doi_tuong>_<hanh_dong>, tieng Viet khong dau
     - Ten tham so: trung ten cot, them tien to @
     - Procedure cap nhat/xoa tra ve so dong bi anh huong (SELECT @@ROWCOUNT AS so_dong),
       vi SET NOCOUNT ON lam ExecuteAsync cua Dapper tra -1
     - Procedure tim kiem tra 2 result set: (1) tong so ban ghi BIGINT, (2) du lieu cua trang
     - Bo loc tuy chon: tham so NULL = bo qua dieu kien do
     - @tu_khoa da duoc C# escape (% _ [ \) va boc dau %, dung kem ESCAPE '\'
   ===================================================================== */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE JobPortal_BTL;
GO

/* =====================================================================
   HE THONG
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.usp_he_thong_ping
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DB_NAME()                         AS ten_database,
           SYSUTCDATETIME()                  AS thoi_gian_sql,
           (SELECT COUNT(*) FROM sys.tables) AS so_bang;
END
GO

/* =====================================================================
   NGUOI_DUNG
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_tao
    @ma_nguoi_dung  VARCHAR(50),
    @ho_ten         NVARCHAR(150),
    @email          VARCHAR(150),
    @ten_dang_nhap  VARCHAR(50),
    @mat_khau       VARCHAR(100),
    @vai_tro        VARCHAR(30),
    @so_dien_thoai  VARCHAR(30)  = NULL,
    @duong_dan_anh  VARCHAR(300) = NULL,
    @dang_hoat_dong BIT          = 1
AS
BEGIN
    SET NOCOUNT ON;
    -- da_xoa va ngay_tao dung gia tri mac dinh cua bang
    INSERT INTO dbo.nguoi_dung (ma_nguoi_dung, ho_ten, email, ten_dang_nhap, mat_khau, vai_tro,
                                so_dien_thoai, duong_dan_anh, dang_hoat_dong)
    VALUES (@ma_nguoi_dung, @ho_ten, @email, @ten_dang_nhap, @mat_khau, @vai_tro,
            @so_dien_thoai, @duong_dan_anh, @dang_hoat_dong);
END
GO

/* Lay theo ten dang nhap HOAC email. Co tra mat_khau de BLL kiem tra dang nhap */
CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_lay_theo_dang_nhap
    @dang_nhap VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ma_nguoi_dung, ho_ten, email, ten_dang_nhap, mat_khau, vai_tro,
           so_dien_thoai, duong_dan_anh, dang_hoat_dong, ngay_tao
    FROM dbo.nguoi_dung
    WHERE da_xoa = 0 AND (ten_dang_nhap = @dang_nhap OR email = @dang_nhap);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_lay_theo_email
    @email VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ma_nguoi_dung, ho_ten, email, ten_dang_nhap, vai_tro,
           so_dien_thoai, duong_dan_anh, dang_hoat_dong, ngay_tao
    FROM dbo.nguoi_dung
    WHERE da_xoa = 0 AND email = @email;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_lay_theo_id
    @ma_nguoi_dung VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ma_nguoi_dung, ho_ten, email, ten_dang_nhap, vai_tro,
           so_dien_thoai, duong_dan_anh, dang_hoat_dong, ngay_tao
    FROM dbo.nguoi_dung
    WHERE da_xoa = 0 AND ma_nguoi_dung = @ma_nguoi_dung;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_cap_nhat_ho_so
    @ma_nguoi_dung VARCHAR(50),
    @ho_ten        NVARCHAR(150),
    @so_dien_thoai VARCHAR(30)  = NULL,
    @duong_dan_anh VARCHAR(300) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.nguoi_dung
    SET ho_ten = @ho_ten, so_dien_thoai = @so_dien_thoai, duong_dan_anh = @duong_dan_anh
    WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_doi_mat_khau
    @ma_nguoi_dung VARCHAR(50),
    @mat_khau      VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.nguoi_dung SET mat_khau = @mat_khau
    WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_dat_hoat_dong
    @ma_nguoi_dung  VARCHAR(50),
    @dang_hoat_dong BIT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.nguoi_dung SET dang_hoat_dong = @dang_hoat_dong
    WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_xoa_mem
    @ma_nguoi_dung VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.nguoi_dung SET da_xoa = 1, dang_hoat_dong = 0
    WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nguoi_dung_tim_kiem
    @tu_khoa NVARCHAR(MAX) = NULL,
    @vai_tro VARCHAR(30)   = NULL,
    @offset  INT,
    @size    INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.nguoi_dung
    WHERE da_xoa = 0
      AND (@tu_khoa IS NULL OR ho_ten LIKE @tu_khoa ESCAPE '\' OR email LIKE @tu_khoa ESCAPE '\'
                            OR ten_dang_nhap LIKE @tu_khoa ESCAPE '\')
      AND (@vai_tro IS NULL OR vai_tro = @vai_tro)
    OPTION (RECOMPILE);

    SELECT ma_nguoi_dung, ho_ten, email, ten_dang_nhap, vai_tro,
           so_dien_thoai, duong_dan_anh, dang_hoat_dong, ngay_tao
    FROM dbo.nguoi_dung
    WHERE da_xoa = 0
      AND (@tu_khoa IS NULL OR ho_ten LIKE @tu_khoa ESCAPE '\' OR email LIKE @tu_khoa ESCAPE '\'
                            OR ten_dang_nhap LIKE @tu_khoa ESCAPE '\')
      AND (@vai_tro IS NULL OR vai_tro = @vai_tro)
    ORDER BY ngay_tao DESC, ma_nguoi_dung
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
    OPTION (RECOMPILE);
END
GO

/* =====================================================================
   CONG_TY
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.usp_cong_ty_tao
    @ma_cong_ty     VARCHAR(50),
    @ma_chu_so_huu  VARCHAR(50),
    @ten_cong_ty    NVARCHAR(200),
    @mo_ta          NVARCHAR(MAX) = NULL,
    @website        VARCHAR(200)  = NULL,
    @dia_chi        NVARCHAR(250) = NULL,
    @duong_dan_logo VARCHAR(300)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.cong_ty (ma_cong_ty, ma_chu_so_huu, ten_cong_ty, mo_ta, website, dia_chi, duong_dan_logo)
    VALUES (@ma_cong_ty, @ma_chu_so_huu, @ten_cong_ty, @mo_ta, @website, @dia_chi, @duong_dan_logo);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_cong_ty_cap_nhat
    @ma_cong_ty     VARCHAR(50),
    @ten_cong_ty    NVARCHAR(200),
    @mo_ta          NVARCHAR(MAX) = NULL,
    @website        VARCHAR(200)  = NULL,
    @dia_chi        NVARCHAR(250) = NULL,
    @duong_dan_logo VARCHAR(300)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.cong_ty
    SET ten_cong_ty = @ten_cong_ty, mo_ta = @mo_ta, website = @website,
        dia_chi = @dia_chi, duong_dan_logo = @duong_dan_logo, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_cong_ty = @ma_cong_ty AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_cong_ty_lay_theo_id
    @ma_cong_ty VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ma_cong_ty, ma_chu_so_huu, ten_cong_ty, mo_ta, website, dia_chi, duong_dan_logo,
           ngay_tao, ngay_cap_nhat
    FROM dbo.cong_ty
    WHERE ma_cong_ty = @ma_cong_ty AND da_xoa = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_cong_ty_xoa_mem
    @ma_cong_ty VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.cong_ty SET da_xoa = 1, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_cong_ty = @ma_cong_ty AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_cong_ty_tim_kiem
    @tu_khoa       NVARCHAR(MAX) = NULL,
    @ma_chu_so_huu VARCHAR(50)   = NULL,
    @offset        INT,
    @size          INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.cong_ty
    WHERE da_xoa = 0
      AND (@tu_khoa IS NULL OR ten_cong_ty LIKE @tu_khoa ESCAPE '\' OR dia_chi LIKE @tu_khoa ESCAPE '\')
      AND (@ma_chu_so_huu IS NULL OR ma_chu_so_huu = @ma_chu_so_huu)
    OPTION (RECOMPILE);

    SELECT ma_cong_ty, ma_chu_so_huu, ten_cong_ty, mo_ta, website, dia_chi, duong_dan_logo,
           ngay_tao, ngay_cap_nhat
    FROM dbo.cong_ty
    WHERE da_xoa = 0
      AND (@tu_khoa IS NULL OR ten_cong_ty LIKE @tu_khoa ESCAPE '\' OR dia_chi LIKE @tu_khoa ESCAPE '\')
      AND (@ma_chu_so_huu IS NULL OR ma_chu_so_huu = @ma_chu_so_huu)
    ORDER BY ngay_tao DESC, ma_cong_ty
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
    OPTION (RECOMPILE);
END
GO

PRINT N'JobPortal: da tao/cap nhat Stored Procedure.';
GO
