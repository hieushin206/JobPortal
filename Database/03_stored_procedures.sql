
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

/* =====================================================================
   TIN_TUYEN_DUNG
   ===================================================================== */
CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_tao
    @ma_tin          VARCHAR(50),
    @ma_cong_ty      VARCHAR(50),
    @ma_nguoi_tao    VARCHAR(50),
    @tieu_de         NVARCHAR(200),
    @mo_ta           NVARCHAR(MAX),
    @yeu_cau         NVARCHAR(MAX)  = NULL,
    @ky_nang         NVARCHAR(500)  = NULL,
    @dia_diem        NVARCHAR(150)  = NULL,
    @loai_hinh       NVARCHAR(50)   = NULL,
    @luong_toi_thieu DECIMAL(18,2)  = NULL,
    @luong_toi_da    DECIMAL(18,2)  = NULL,
    @trang_thai      VARCHAR(20),
    @han_nop         DATETIME2(3)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- ly_do_tu_choi, ngay_dang de NULL; da_xoa, ngay_tao, ngay_cap_nhat dung gia tri mac dinh
    INSERT INTO dbo.tin_tuyen_dung (ma_tin, ma_cong_ty, ma_nguoi_tao, tieu_de, mo_ta, yeu_cau, ky_nang,
                                    dia_diem, loai_hinh, luong_toi_thieu, luong_toi_da, trang_thai, han_nop)
    VALUES (@ma_tin, @ma_cong_ty, @ma_nguoi_tao, @tieu_de, @mo_ta, @yeu_cau, @ky_nang,
            @dia_diem, @loai_hinh, @luong_toi_thieu, @luong_toi_da, @trang_thai, @han_nop);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_cap_nhat
    @ma_tin          VARCHAR(50),
    @ma_cong_ty      VARCHAR(50),
    @tieu_de         NVARCHAR(200),
    @mo_ta           NVARCHAR(MAX),
    @yeu_cau         NVARCHAR(MAX)  = NULL,
    @ky_nang         NVARCHAR(500)  = NULL,
    @dia_diem        NVARCHAR(150)  = NULL,
    @loai_hinh       NVARCHAR(50)   = NULL,
    @luong_toi_thieu DECIMAL(18,2)  = NULL,
    @luong_toi_da    DECIMAL(18,2)  = NULL,
    @han_nop         DATETIME2(3)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.tin_tuyen_dung
    SET ma_cong_ty = @ma_cong_ty, tieu_de = @tieu_de, mo_ta = @mo_ta, yeu_cau = @yeu_cau,
        ky_nang = @ky_nang, dia_diem = @dia_diem, loai_hinh = @loai_hinh,
        luong_toi_thieu = @luong_toi_thieu, luong_toi_da = @luong_toi_da,
        han_nop = @han_nop,
        -- Sửa tin đang đăng thì phải được duyệt lại. Quyết định ngay trong câu UPDATE
        -- để không ghi đè nếu Admin vừa đổi trạng thái giữa lúc đọc và lúc ghi.
        trang_thai = CASE WHEN trang_thai = 'Published' THEN 'Pending' ELSE trang_thai END,
        ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_tin = @ma_tin AND da_xoa = 0 AND trang_thai <> 'Closed';
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_chuyen_trang_thai
    @ma_tin         VARCHAR(50),
    @tu_trang_thai  VARCHAR(20),
    @den_trang_thai VARCHAR(20),
    @ly_do_tu_choi  NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.tin_tuyen_dung
    SET trang_thai    = @den_trang_thai,
        ly_do_tu_choi = CASE WHEN @den_trang_thai = 'Rejected' THEN @ly_do_tu_choi ELSE NULL END,
        -- ngay_dang là ngày đăng lần đầu, các lần duyệt lại không đổi
        ngay_dang     = CASE WHEN @den_trang_thai = 'Published' THEN ISNULL(ngay_dang, SYSUTCDATETIME()) ELSE ngay_dang END,
        ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_tin = @ma_tin AND da_xoa = 0 AND trang_thai = @tu_trang_thai;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_lay_theo_id
    @ma_tin VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT t.ma_tin, t.ma_cong_ty, c.ten_cong_ty, t.ma_nguoi_tao, t.tieu_de, t.mo_ta, t.yeu_cau, t.ky_nang,
           t.dia_diem, t.loai_hinh, t.luong_toi_thieu, t.luong_toi_da, t.trang_thai, t.ly_do_tu_choi,
           t.han_nop, t.ngay_tao, t.ngay_cap_nhat, t.ngay_dang
    FROM dbo.tin_tuyen_dung t
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    WHERE t.ma_tin = @ma_tin AND t.da_xoa = 0;
END
GO

/* Doi trang thai tin. Khi duyet (Published) thi ghi ngay_dang. Quy tac chuyen buoc do BLL kiem tra. */
CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_dat_trang_thai
    @ma_tin        VARCHAR(50),
    @trang_thai    VARCHAR(20),
    @ly_do_tu_choi NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.tin_tuyen_dung
    SET trang_thai = @trang_thai,
        ly_do_tu_choi = @ly_do_tu_choi,
        ngay_dang = CASE WHEN @trang_thai = 'Published' THEN SYSUTCDATETIME() ELSE ngay_dang END,
        ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_tin = @ma_tin AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_xoa_mem
    @ma_tin VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.tin_tuyen_dung SET da_xoa = 1, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_tin = @ma_tin AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

/* Tim tin dung chung cho hai man hinh:
   - Cong khai (@chi_cong_khai = 1): chi tin Published, con han, cong ty chua bi xoa;
     sap xep mac dinh ngay_dang giam dan.
   - Quan ly (@chi_cong_khai = 0): loc theo chu tin (@ma_nguoi_tao) va trang thai (@trang_thai);
     sap xep mac dinh ngay_tao giam dan.
   Sap xep theo DANH SACH TRANG: ngay_tao, ngay_dang, tieu_de, luong_toi_da, han_nop.
   Gia tri ngoai danh sach bi bo qua (dung thu tu mac dinh), khong bao gio ghep vao cau SQL. */
CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_tim_kiem
    @chi_cong_khai   BIT,
    @ma_nguoi_tao    VARCHAR(50)   = NULL,
    @trang_thai      VARCHAR(20)   = NULL,
    @tu_khoa         NVARCHAR(MAX) = NULL,
    @ky_nang         NVARCHAR(MAX) = NULL,
    @dia_diem        NVARCHAR(MAX) = NULL,
    @loai_hinh       NVARCHAR(50)  = NULL,
    @ma_cong_ty      VARCHAR(50)   = NULL,
    @luong_toi_thieu DECIMAL(18,2) = NULL,
    @sap_xep_theo    VARCHAR(50)   = NULL,
    @chieu_sap_xep   VARCHAR(10)   = NULL,
    @offset          INT,
    @size            INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @cot VARCHAR(50) = LOWER(LTRIM(RTRIM(ISNULL(@sap_xep_theo, ''))));
    IF @cot NOT IN ('ngay_tao', 'ngay_dang', 'tieu_de', 'luong_toi_da', 'han_nop') SET @cot = '';
    DECLARE @tang BIT = CASE WHEN LOWER(ISNULL(@chieu_sap_xep, '')) = 'asc' THEN 1 ELSE 0 END;
    DECLARE @bay_gio DATETIME2(3) = SYSUTCDATETIME();

    -- Bang 1: tong so ban ghi khop dieu kien
    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.tin_tuyen_dung t
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    WHERE t.da_xoa = 0
      AND (@chi_cong_khai = 0 OR (c.da_xoa = 0 AND t.trang_thai = 'Published'
                                  AND (t.han_nop IS NULL OR t.han_nop >= @bay_gio)))
      AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
      AND (@chi_cong_khai = 1 OR @trang_thai IS NULL OR t.trang_thai = @trang_thai)
      AND (@tu_khoa IS NULL OR t.tieu_de LIKE @tu_khoa ESCAPE '\' OR t.ky_nang LIKE @tu_khoa ESCAPE '\'
                            OR t.mo_ta LIKE @tu_khoa ESCAPE '\' OR c.ten_cong_ty LIKE @tu_khoa ESCAPE '\')
      AND (@ky_nang IS NULL OR EXISTS (
            SELECT 1 FROM STRING_SPLIT(@ky_nang, ',') s
            WHERE LTRIM(RTRIM(s.value)) <> ''
              AND EXISTS (SELECT 1 FROM STRING_SPLIT(t.ky_nang, ',') k
                          WHERE LTRIM(RTRIM(k.value)) = LTRIM(RTRIM(s.value)))))
      AND (@dia_diem IS NULL OR t.dia_diem LIKE @dia_diem ESCAPE '\')
      AND (@loai_hinh IS NULL OR t.loai_hinh = @loai_hinh)
      AND (@ma_cong_ty IS NULL OR t.ma_cong_ty = @ma_cong_ty)
      AND (@luong_toi_thieu IS NULL OR t.luong_toi_da IS NULL OR t.luong_toi_da >= @luong_toi_thieu)
    OPTION (RECOMPILE);

    -- Bang 2: du lieu cua trang
    SELECT t.ma_tin, t.ma_cong_ty, c.ten_cong_ty, t.ma_nguoi_tao, t.tieu_de, t.mo_ta, t.yeu_cau, t.ky_nang,
           t.dia_diem, t.loai_hinh, t.luong_toi_thieu, t.luong_toi_da, t.trang_thai, t.ly_do_tu_choi,
           t.han_nop, t.ngay_tao, t.ngay_cap_nhat, t.ngay_dang
    FROM dbo.tin_tuyen_dung t
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    WHERE t.da_xoa = 0
      AND (@chi_cong_khai = 0 OR (c.da_xoa = 0 AND t.trang_thai = 'Published'
                                  AND (t.han_nop IS NULL OR t.han_nop >= @bay_gio)))
      AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
      AND (@chi_cong_khai = 1 OR @trang_thai IS NULL OR t.trang_thai = @trang_thai)
      AND (@tu_khoa IS NULL OR t.tieu_de LIKE @tu_khoa ESCAPE '\' OR t.ky_nang LIKE @tu_khoa ESCAPE '\'
                            OR t.mo_ta LIKE @tu_khoa ESCAPE '\' OR c.ten_cong_ty LIKE @tu_khoa ESCAPE '\')
      AND (@ky_nang IS NULL OR EXISTS (
            SELECT 1 FROM STRING_SPLIT(@ky_nang, ',') s
            WHERE LTRIM(RTRIM(s.value)) <> ''
              AND EXISTS (SELECT 1 FROM STRING_SPLIT(t.ky_nang, ',') k
                          WHERE LTRIM(RTRIM(k.value)) = LTRIM(RTRIM(s.value)))))
      AND (@dia_diem IS NULL OR t.dia_diem LIKE @dia_diem ESCAPE '\')
      AND (@loai_hinh IS NULL OR t.loai_hinh = @loai_hinh)
      AND (@ma_cong_ty IS NULL OR t.ma_cong_ty = @ma_cong_ty)
      AND (@luong_toi_thieu IS NULL OR t.luong_toi_da IS NULL OR t.luong_toi_da >= @luong_toi_thieu)
    ORDER BY
        CASE WHEN @cot = 'ngay_tao'     AND @tang = 1 THEN t.ngay_tao     END ASC,
        CASE WHEN @cot = 'ngay_tao'     AND @tang = 0 THEN t.ngay_tao     END DESC,
        CASE WHEN @cot = 'ngay_dang'    AND @tang = 1 THEN t.ngay_dang    END ASC,
        CASE WHEN @cot = 'ngay_dang'    AND @tang = 0 THEN t.ngay_dang    END DESC,
        CASE WHEN @cot = 'tieu_de'      AND @tang = 1 THEN t.tieu_de      END ASC,
        CASE WHEN @cot = 'tieu_de'      AND @tang = 0 THEN t.tieu_de      END DESC,
        CASE WHEN @cot = 'luong_toi_da' AND @tang = 1 THEN t.luong_toi_da END ASC,
        CASE WHEN @cot = 'luong_toi_da' AND @tang = 0 THEN t.luong_toi_da END DESC,
        CASE WHEN @cot = 'han_nop'      AND @tang = 1 THEN t.han_nop      END ASC,
        CASE WHEN @cot = 'han_nop'      AND @tang = 0 THEN t.han_nop      END DESC,
        CASE WHEN @cot = '' AND @chi_cong_khai = 1 THEN t.ngay_dang END DESC,
        CASE WHEN @cot = ''                        THEN t.ngay_tao  END DESC,
        t.ma_tin
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
    OPTION (RECOMPILE);
END
GO

PRINT N'JobPortal: da tao/cap nhat Stored Procedure.';
GO

/* ============================================================
   VIEC 9.3: QUEN MAT KHAU / DAT LAI MAT KHAU
   Bang dat_lai_mat_khau luu SHA-256 cua token (khong luu token goc).
   ============================================================ */
/* Tao token dat lai. Huy cac token cu chua dung cua cung nguoi dung, roi them token moi. */
CREATE OR ALTER PROCEDURE dbo.usp_dat_lai_mat_khau_tao
    @ma_token_bam  VARCHAR(100),
    @ma_nguoi_dung VARCHAR(50),
    @so_phut       INT = 30
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRAN;
        UPDATE dbo.dat_lai_mat_khau
        SET da_su_dung = 1
        WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_su_dung = 0;

        INSERT INTO dbo.dat_lai_mat_khau (ma_token_bam, ma_nguoi_dung, het_han_luc, da_su_dung)
        VALUES (@ma_token_bam, @ma_nguoi_dung, DATEADD(MINUTE, @so_phut, SYSUTCDATETIME()), 0);
    COMMIT;
END
GO

/* Hoan tat dat lai: danh dau token da dung VA doi mat khau trong CUNG MOT transaction.
   Tra so_dong = 1 neu thanh cong; 0 neu token sai, het han, da dung hoac khong con nguoi dung. */
CREATE OR ALTER PROCEDURE dbo.usp_dat_lai_mat_khau_hoan_tat
    @ma_token_bam VARCHAR(100),
    @mat_khau     VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ma_nguoi_dung VARCHAR(50) = NULL;
    DECLARE @so_dong INT = 0;

    BEGIN TRAN;
        -- Buoc 1: "chiem" token. Chi mot yeu cau duy nhat chiem duoc (chong dung lai, chong goi dong thoi).
        UPDATE dbo.dat_lai_mat_khau
        SET da_su_dung = 1,
            @ma_nguoi_dung = ma_nguoi_dung
        WHERE ma_token_bam = @ma_token_bam
          AND da_su_dung = 0
          AND het_han_luc > SYSUTCDATETIME();

        IF @ma_nguoi_dung IS NOT NULL
        BEGIN
            -- Buoc 2: doi mat khau
            UPDATE dbo.nguoi_dung
            SET mat_khau = @mat_khau
            WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_xoa = 0;
            SET @so_dong = @@ROWCOUNT;

            -- Buoc 3: huy not cac token con lai cua nguoi dung nay
            UPDATE dbo.dat_lai_mat_khau
            SET da_su_dung = 1
            WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_su_dung = 0;
        END

        IF @so_dong = 1
        BEGIN
            COMMIT;
        END
        ELSE
        BEGIN
            ROLLBACK;
        END

    SELECT @so_dong AS so_dong;
END
GO
/* ===== Việc 12.2: hồ sơ ứng viên và CV ===== */

CREATE OR ALTER PROCEDURE dbo.usp_ung_vien_lay_theo_nguoi_dung
    @ma_nguoi_dung VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ma_ung_vien, ma_nguoi_dung, ho_ten, so_dien_thoai, dia_chi, tieu_de_ho_so, ky_nang,
           so_nam_kinh_nghiem, dia_diem_mong_muon, luong_mong_muon, gioi_thieu, ngay_tao, ngay_cap_nhat
    FROM dbo.ung_vien
    WHERE ma_nguoi_dung = @ma_nguoi_dung;
END
GO

/* Tạo mới hoặc cập nhật hồ sơ của một người dùng (mỗi người dùng một hồ sơ). */
CREATE OR ALTER PROCEDURE dbo.usp_ung_vien_luu
    @ma_ung_vien        VARCHAR(50),
    @ma_nguoi_dung      VARCHAR(50),
    @ho_ten             NVARCHAR(150),
    @so_dien_thoai      VARCHAR(30)    = NULL,
    @dia_chi            NVARCHAR(250)  = NULL,
    @tieu_de_ho_so      NVARCHAR(200)  = NULL,
    @ky_nang            NVARCHAR(500)  = NULL,
    @so_nam_kinh_nghiem INT            = 0,
    @dia_diem_mong_muon NVARCHAR(150)  = NULL,
    @luong_mong_muon    DECIMAL(18,2)  = NULL,
    @gioi_thieu         NVARCHAR(MAX)  = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    -- UPDLOCK + HOLDLOCK: hai lần lưu đồng thời của cùng một người không cùng chèn trùng
    UPDATE dbo.ung_vien WITH (UPDLOCK, HOLDLOCK)
    SET ho_ten = @ho_ten, so_dien_thoai = @so_dien_thoai, dia_chi = @dia_chi,
        tieu_de_ho_so = @tieu_de_ho_so, ky_nang = @ky_nang, so_nam_kinh_nghiem = @so_nam_kinh_nghiem,
        dia_diem_mong_muon = @dia_diem_mong_muon, luong_mong_muon = @luong_mong_muon,
        gioi_thieu = @gioi_thieu, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_nguoi_dung = @ma_nguoi_dung;

    IF @@ROWCOUNT = 0
        INSERT INTO dbo.ung_vien (ma_ung_vien, ma_nguoi_dung, ho_ten, so_dien_thoai, dia_chi, tieu_de_ho_so,
                                  ky_nang, so_nam_kinh_nghiem, dia_diem_mong_muon, luong_mong_muon, gioi_thieu)
        VALUES (@ma_ung_vien, @ma_nguoi_dung, @ho_ten, @so_dien_thoai, @dia_chi, @tieu_de_ho_so,
                @ky_nang, @so_nam_kinh_nghiem, @dia_diem_mong_muon, @luong_mong_muon, @gioi_thieu);

    COMMIT TRAN;
END
GO

/* Tạo CV, kiểm tra giới hạn số CV ngay trong giao dịch. Trả 1 nếu đã tạo, 0 nếu đã đủ số lượng tối đa. */
CREATE OR ALTER PROCEDURE dbo.usp_ho_so_cv_tao
    @ma_cv         VARCHAR(50),
    @ma_ung_vien   VARCHAR(50),
    @ten_cv        NVARCHAR(200),
    @ten_file_goc  NVARCHAR(260),
    @ten_file_luu  VARCHAR(100),
    @loai_noi_dung VARCHAR(100),
    @dung_luong    BIGINT,
    @toi_da        INT = 10
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    -- Khoá dòng ứng viên để hai lần tải đồng thời không cùng vượt giới hạn
    DECLARE @khoa VARCHAR(50);
    SELECT @khoa = ma_ung_vien FROM dbo.ung_vien WITH (UPDLOCK, HOLDLOCK) WHERE ma_ung_vien = @ma_ung_vien;

    IF (SELECT COUNT(*) FROM dbo.ho_so_cv WHERE ma_ung_vien = @ma_ung_vien AND da_xoa = 0) >= @toi_da
    BEGIN
        ROLLBACK TRAN;
        SELECT CAST(0 AS INT) AS da_tao;
        RETURN;
    END

    INSERT INTO dbo.ho_so_cv (ma_cv, ma_ung_vien, ten_cv, ten_file_goc, ten_file_luu, loai_noi_dung, dung_luong)
    VALUES (@ma_cv, @ma_ung_vien, @ten_cv, @ten_file_goc, @ten_file_luu, @loai_noi_dung, @dung_luong);

    COMMIT TRAN;
    SELECT CAST(1 AS INT) AS da_tao;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ho_so_cv_dem
    @ma_ung_vien VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(*) AS so_cv FROM dbo.ho_so_cv WHERE ma_ung_vien = @ma_ung_vien AND da_xoa = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_ho_so_cv_liet_ke
    @ma_ung_vien VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ma_cv, ma_ung_vien, ten_cv, ten_file_goc, loai_noi_dung, dung_luong, ngay_tao
    FROM dbo.ho_so_cv
    WHERE ma_ung_vien = @ma_ung_vien AND da_xoa = 0
    ORDER BY ngay_tao DESC;
END
GO

/* Lấy một CV kèm mã người dùng sở hữu và cờ da_xoa, để tầng BLL kiểm tra quyền tải. */
CREATE OR ALTER PROCEDURE dbo.usp_ho_so_cv_lay_theo_id
    @ma_cv VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT c.ma_cv, c.ma_ung_vien, c.ten_cv, c.ten_file_goc, c.ten_file_luu, c.loai_noi_dung,
           c.dung_luong, c.da_xoa, c.ngay_tao, u.ma_nguoi_dung
    FROM dbo.ho_so_cv c
    JOIN dbo.ung_vien u ON u.ma_ung_vien = c.ma_ung_vien
    WHERE c.ma_cv = @ma_cv;
END
GO

/* Xoá mềm: tệp vẫn được giữ vì CV có thể đang gắn với đơn ứng tuyển. */
CREATE OR ALTER PROCEDURE dbo.usp_ho_so_cv_xoa_mem
    @ma_cv VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.ho_so_cv SET da_xoa = 1 WHERE ma_cv = @ma_cv AND da_xoa = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

/* Nhà tuyển dụng chỉ xem được CV được nộp kèm đơn ứng tuyển vào tin của chính mình. */
CREATE OR ALTER PROCEDURE dbo.usp_ho_so_cv_nha_tuyen_dung_xem_duoc
    @ma_cv         VARCHAR(50),
    @ma_nguoi_dung VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CASE WHEN EXISTS (
        SELECT 1
        FROM dbo.don_ung_tuyen d
        JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
        WHERE d.ma_cv = @ma_cv AND t.ma_nguoi_tao = @ma_nguoi_dung AND t.da_xoa = 0
    ) THEN 1 ELSE 0 END AS co_quyen;
END
GO
/* ===== Việc 13.1: nộp đơn ứng tuyển ===== */

/* Nộp đơn. Toàn bộ kiểm tra cuối cùng và việc ghi đơn, ghi thông báo nằm trong MỘT giao dịch.
   Trả về một cột ket_qua: OK, TIN_KHONG_NHAN, CV_KHONG_HOP_LE hoặc DA_NOP. */
CREATE OR ALTER PROCEDURE dbo.usp_don_ung_tuyen_nop
    @ma_don             VARCHAR(50),
    @ma_tin             VARCHAR(50),
    @ma_ung_vien        VARCHAR(50),
    @ma_cv              VARCHAR(50),
    @thu_xin_viec       NVARCHAR(MAX)  = NULL,
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @bay_gio DATETIME2(3) = SYSUTCDATETIME();
    DECLARE @ma_nguoi_nhan VARCHAR(50);

    BEGIN TRAN;

    -- 1. Tin phải đang Published, còn hạn, chưa xoá, công ty còn hoạt động.
    --    HOLDLOCK giữ khoá đọc đến hết giao dịch nên tin không bị đóng giữa chừng.
    SELECT @ma_nguoi_nhan = t.ma_nguoi_tao
    FROM dbo.tin_tuyen_dung t WITH (HOLDLOCK)
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    WHERE t.ma_tin = @ma_tin AND t.da_xoa = 0 AND c.da_xoa = 0
      AND t.trang_thai = 'Published'
      AND (t.han_nop IS NULL OR t.han_nop >= @bay_gio);

    IF @ma_nguoi_nhan IS NULL
    BEGIN
        ROLLBACK TRAN;
        SELECT 'TIN_KHONG_NHAN' AS ket_qua;
        RETURN;
    END

    -- 2. CV phải thuộc về chính ứng viên này và chưa bị xoá
    IF NOT EXISTS (SELECT 1 FROM dbo.ho_so_cv WITH (HOLDLOCK)
                   WHERE ma_cv = @ma_cv AND ma_ung_vien = @ma_ung_vien AND da_xoa = 0)
    BEGIN
        ROLLBACK TRAN;
        SELECT 'CV_KHONG_HOP_LE' AS ket_qua;
        RETURN;
    END

    -- 3. Chống nộp trùng: UPDLOCK + HOLDLOCK khoá cả khoảng khoá của chỉ mục duy nhất ux_don_tin_ung_vien,
    --    nên hai lần nộp đồng thời của cùng một người vào cùng một tin không thể cùng qua bước này.
    IF EXISTS (SELECT 1 FROM dbo.don_ung_tuyen WITH (UPDLOCK, HOLDLOCK)
               WHERE ma_tin = @ma_tin AND ma_ung_vien = @ma_ung_vien)
    BEGIN
        ROLLBACK TRAN;
        SELECT 'DA_NOP' AS ket_qua;
        RETURN;
    END

    INSERT INTO dbo.don_ung_tuyen (ma_don, ma_tin, ma_ung_vien, ma_cv, thu_xin_viec, trang_thai)
    VALUES (@ma_don, @ma_tin, @ma_ung_vien, @ma_cv, @thu_xin_viec, 'Applied');

    INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
    VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'application', @ma_don);

    COMMIT TRAN;
    SELECT 'OK' AS ket_qua;
END
GO

/* Chi tiết một đơn, kèm mã người dùng của ứng viên và của chủ tin để BLL kiểm tra quyền xem.
   Không lọc da_xoa của tin: ứng viên vẫn xem được đơn cũ dù tin đã bị xoá. */
CREATE OR ALTER PROCEDURE dbo.usp_don_ung_tuyen_lay_theo_id
    @ma_don VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.ma_don, d.ma_tin, t.tieu_de, c.ten_cong_ty,
           t.ma_nguoi_tao AS ma_nguoi_tao_tin,
           d.ma_ung_vien, u.ma_nguoi_dung AS ma_nguoi_dung_ung_vien, u.ho_ten AS ho_ten_ung_vien,
           d.ma_cv, v.ten_cv, d.thu_xin_viec, d.trang_thai, d.ghi_chu_nha_tuyen_dung,
           d.ngay_nop, d.ngay_cap_nhat
    FROM dbo.don_ung_tuyen d
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    LEFT JOIN dbo.ho_so_cv v ON v.ma_cv = d.ma_cv
    WHERE d.ma_don = @ma_don;
END
GO

/* Đơn của chính ứng viên. Hai bảng kết quả: (1) tổng số, (2) dữ liệu của trang. */
CREATE OR ALTER PROCEDURE dbo.usp_don_ung_tuyen_tim_kiem_cua_toi
    @ma_ung_vien VARCHAR(50),
    @trang_thai  VARCHAR(20) = NULL,
    @offset      INT,
    @size        INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.don_ung_tuyen d
    WHERE d.ma_ung_vien = @ma_ung_vien
      AND (@trang_thai IS NULL OR d.trang_thai = @trang_thai);

    SELECT d.ma_don, d.ma_tin, t.tieu_de, c.ten_cong_ty, d.ma_cv, v.ten_cv,
           d.trang_thai, d.ngay_nop, d.ngay_cap_nhat
    FROM dbo.don_ung_tuyen d
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    LEFT JOIN dbo.ho_so_cv v ON v.ma_cv = d.ma_cv
    WHERE d.ma_ung_vien = @ma_ung_vien
      AND (@trang_thai IS NULL OR d.trang_thai = @trang_thai)
    ORDER BY d.ngay_nop DESC, d.ma_don
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY;
END
GO

/* Đơn vào các tin của nhà tuyển dụng. @ma_nguoi_tao = NULL nghĩa là Admin, xem tất cả. */
CREATE OR ALTER PROCEDURE dbo.usp_don_ung_tuyen_tim_kiem_quan_ly
    @ma_nguoi_tao VARCHAR(50)   = NULL,
    @ma_tin       VARCHAR(50)   = NULL,
    @trang_thai   VARCHAR(20)   = NULL,
    @tu_khoa      NVARCHAR(MAX) = NULL,
    @offset       INT,
    @size         INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.don_ung_tuyen d
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    WHERE (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
      AND (@ma_tin IS NULL OR d.ma_tin = @ma_tin)
      AND (@trang_thai IS NULL OR d.trang_thai = @trang_thai)
      AND (@tu_khoa IS NULL OR u.ho_ten LIKE @tu_khoa ESCAPE '\' OR t.tieu_de LIKE @tu_khoa ESCAPE '\')
    OPTION (RECOMPILE);

    SELECT d.ma_don, d.ma_tin, t.tieu_de, c.ten_cong_ty, d.ma_ung_vien, u.ho_ten AS ho_ten_ung_vien,
           d.ma_cv, v.ten_cv, d.trang_thai, d.ngay_nop, d.ngay_cap_nhat
    FROM dbo.don_ung_tuyen d
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    LEFT JOIN dbo.ho_so_cv v ON v.ma_cv = d.ma_cv
    WHERE (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
      AND (@ma_tin IS NULL OR d.ma_tin = @ma_tin)
      AND (@trang_thai IS NULL OR d.trang_thai = @trang_thai)
      AND (@tu_khoa IS NULL OR u.ho_ten LIKE @tu_khoa ESCAPE '\' OR t.tieu_de LIKE @tu_khoa ESCAPE '\')
    ORDER BY d.ngay_nop DESC, d.ma_don
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
    OPTION (RECOMPILE);
END
GO

/* Chuyển trạng thái đơn theo kiểu "so sánh rồi đổi": chỉ đổi khi trạng thái hiện tại đúng bằng @tu_trang_thai.
   Nếu hai người cùng đổi một đơn, người đến sau nhận so_dong = 0 và BLL trả 409.
   Việc đổi trạng thái và ghi thông báo nằm trong cùng một giao dịch. */
CREATE OR ALTER PROCEDURE dbo.usp_don_ung_tuyen_chuyen_trang_thai
    @ma_don             VARCHAR(50),
    @tu_trang_thai      VARCHAR(20),
    @den_trang_thai     VARCHAR(20),
    @ghi_chu            NVARCHAR(1000) = NULL,
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    UPDATE dbo.don_ung_tuyen
    SET trang_thai = @den_trang_thai,
        ghi_chu_nha_tuyen_dung = COALESCE(@ghi_chu, ghi_chu_nha_tuyen_dung),
        ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_don = @ma_don AND trang_thai = @tu_trang_thai;

    DECLARE @so_dong INT = @@ROWCOUNT;

    IF @so_dong = 1
        INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
        VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'application', @ma_don);

    COMMIT TRAN;
    SELECT @so_dong AS so_dong;
END
GO
/* ===== Việc 13.2: lịch phỏng vấn ===== */

CREATE OR ALTER PROCEDURE dbo.usp_phong_van_dat_lich
    @ma_phong_van       VARCHAR(50),
    @ma_don             VARCHAR(50),
    @thoi_gian_hen      DATETIME2(3),
    @thoi_luong_phut    INT,
    @hinh_thuc          VARCHAR(20),
    @dia_diem           NVARCHAR(250)  = NULL,
    @nguoi_phong_van    NVARCHAR(150)  = NULL,
    @ma_nguoi_tao       VARCHAR(50),
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ket_thuc DATETIME2(3) = DATEADD(MINUTE, @thoi_luong_phut, @thoi_gian_hen);

    BEGIN TRAN;

    -- 1. Đơn phải đang ở bước Sàng lọc hoặc Phỏng vấn (khoá để không bị đổi trạng thái giữa chừng)
    IF NOT EXISTS (SELECT 1 FROM dbo.don_ung_tuyen WITH (UPDLOCK, HOLDLOCK)
                   WHERE ma_don = @ma_don AND trang_thai IN ('Screening', 'Interview'))
    BEGIN
        ROLLBACK TRAN;
        SELECT 'DON_KHONG_HOP_LE' AS ket_qua;
        RETURN;
    END

    -- 2. Chống trùng lịch: hai khoảng chồng nhau khi A.bắt_đầu < B.kết_thúc và A.kết_thúc > B.bắt_đầu.
    --    Hai buổi nối đuôi nhau KHÔNG bị tính là trùng.
    --    UPDLOCK + HOLDLOCK khoá cả khoảng khoá của nhà tuyển dụng này, nên hai lần đặt đồng thời
    --    của cùng một người không thể cùng qua bước kiểm tra.
    IF EXISTS (SELECT 1 FROM dbo.phong_van WITH (UPDLOCK, HOLDLOCK)
               WHERE ma_nguoi_tao = @ma_nguoi_tao AND trang_thai = 'Scheduled'
                 AND thoi_gian_hen < @ket_thuc
                 AND DATEADD(MINUTE, thoi_luong_phut, thoi_gian_hen) > @thoi_gian_hen)
    BEGIN
        ROLLBACK TRAN;
        SELECT 'TRUNG_LICH' AS ket_qua;
        RETURN;
    END

    INSERT INTO dbo.phong_van (ma_phong_van, ma_don, thoi_gian_hen, thoi_luong_phut, hinh_thuc, dia_diem,
                               nguoi_phong_van, trang_thai, ma_nguoi_tao)
    VALUES (@ma_phong_van, @ma_don, @thoi_gian_hen, @thoi_luong_phut, @hinh_thuc, @dia_diem,
            @nguoi_phong_van, 'Scheduled', @ma_nguoi_tao);

    -- Đơn đang Sàng lọc thì tự chuyển sang Phỏng vấn
    UPDATE dbo.don_ung_tuyen
    SET trang_thai = 'Interview', ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_don = @ma_don AND trang_thai = 'Screening';

    INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
    VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'interview', @ma_phong_van);

    COMMIT TRAN;
    SELECT 'OK' AS ket_qua;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_phong_van_doi_lich
    @ma_phong_van       VARCHAR(50),
    @thoi_gian_hen      DATETIME2(3),
    @thoi_luong_phut    INT,
    @hinh_thuc          VARCHAR(20),
    @dia_diem           NVARCHAR(250)  = NULL,
    @nguoi_phong_van    NVARCHAR(150)  = NULL,
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @ket_thuc DATETIME2(3) = DATEADD(MINUTE, @thoi_luong_phut, @thoi_gian_hen);
    DECLARE @ma_nguoi_tao VARCHAR(50);

    BEGIN TRAN;

    SELECT @ma_nguoi_tao = ma_nguoi_tao
    FROM dbo.phong_van WITH (UPDLOCK, HOLDLOCK)
    WHERE ma_phong_van = @ma_phong_van AND trang_thai = 'Scheduled';

    IF @ma_nguoi_tao IS NULL
    BEGIN
        ROLLBACK TRAN;
        SELECT 'KHONG_CON_HEN' AS ket_qua;
        RETURN;
    END

    -- Bỏ qua chính buổi đang đổi khi kiểm tra trùng
    IF EXISTS (SELECT 1 FROM dbo.phong_van WITH (UPDLOCK, HOLDLOCK)
               WHERE ma_nguoi_tao = @ma_nguoi_tao AND trang_thai = 'Scheduled'
                 AND ma_phong_van <> @ma_phong_van
                 AND thoi_gian_hen < @ket_thuc
                 AND DATEADD(MINUTE, thoi_luong_phut, thoi_gian_hen) > @thoi_gian_hen)
    BEGIN
        ROLLBACK TRAN;
        SELECT 'TRUNG_LICH' AS ket_qua;
        RETURN;
    END

    UPDATE dbo.phong_van
    SET thoi_gian_hen = @thoi_gian_hen, thoi_luong_phut = @thoi_luong_phut, hinh_thuc = @hinh_thuc,
        dia_diem = @dia_diem, nguoi_phong_van = @nguoi_phong_van, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_phong_van = @ma_phong_van;

    INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
    VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'interview', @ma_phong_van);

    COMMIT TRAN;
    SELECT 'OK' AS ket_qua;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_phong_van_ghi_ket_qua
    @ma_phong_van       VARCHAR(50),
    @ket_qua            VARCHAR(20),
    @nhan_xet           NVARCHAR(1000) = NULL,
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    UPDATE dbo.phong_van
    SET trang_thai = 'Completed', ket_qua = @ket_qua, nhan_xet = @nhan_xet, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_phong_van = @ma_phong_van AND trang_thai = 'Scheduled';

    DECLARE @so_dong INT = @@ROWCOUNT;

    IF @so_dong = 1
        INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
        VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'interview', @ma_phong_van);

    COMMIT TRAN;
    SELECT @so_dong AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_phong_van_huy
    @ma_phong_van       VARCHAR(50),
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    UPDATE dbo.phong_van
    SET trang_thai = 'Cancelled', ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_phong_van = @ma_phong_van AND trang_thai = 'Scheduled';

    DECLARE @so_dong INT = @@ROWCOUNT;

    IF @so_dong = 1
        INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
        VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'interview', @ma_phong_van);

    COMMIT TRAN;
    SELECT @so_dong AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_phong_van_lay_theo_id
    @ma_phong_van VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.ma_phong_van, p.ma_don, d.trang_thai AS trang_thai_don, t.tieu_de, c.ten_cong_ty,
           t.ma_nguoi_tao AS ma_nguoi_tao_tin,
           u.ma_nguoi_dung AS ma_nguoi_dung_ung_vien, u.ho_ten AS ho_ten_ung_vien,
           p.thoi_gian_hen, p.thoi_luong_phut, p.hinh_thuc, p.dia_diem, p.nguoi_phong_van,
           p.trang_thai, p.ket_qua, p.nhan_xet, p.ngay_tao, p.ngay_cap_nhat
    FROM dbo.phong_van p
    INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = p.ma_don
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    WHERE p.ma_phong_van = @ma_phong_van;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_phong_van_tim_kiem
    @ma_nguoi_tao_tin       VARCHAR(50) = NULL,
    @ma_nguoi_dung_ung_vien VARCHAR(50) = NULL,
    @ma_don                 VARCHAR(50) = NULL,
    @trang_thai             VARCHAR(20) = NULL,
    @tu_ngay                DATETIME2(3) = NULL,
    @den_ngay               DATETIME2(3) = NULL,
    @offset                 INT,
    @size                   INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.phong_van p
    INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = p.ma_don
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    WHERE (@ma_nguoi_tao_tin IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao_tin)
      AND (@ma_nguoi_dung_ung_vien IS NULL OR u.ma_nguoi_dung = @ma_nguoi_dung_ung_vien)
      AND (@ma_don IS NULL OR p.ma_don = @ma_don)
      AND (@trang_thai IS NULL OR p.trang_thai = @trang_thai)
      AND (@tu_ngay IS NULL OR p.thoi_gian_hen >= @tu_ngay)
      AND (@den_ngay IS NULL OR p.thoi_gian_hen <= @den_ngay)
    OPTION (RECOMPILE);

    SELECT p.ma_phong_van, p.ma_don, d.trang_thai AS trang_thai_don, t.tieu_de, c.ten_cong_ty,
           u.ho_ten AS ho_ten_ung_vien,
           p.thoi_gian_hen, p.thoi_luong_phut, p.hinh_thuc, p.dia_diem, p.nguoi_phong_van,
           p.trang_thai, p.ket_qua, p.nhan_xet, p.ngay_tao, p.ngay_cap_nhat
    FROM dbo.phong_van p
    INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = p.ma_don
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    WHERE (@ma_nguoi_tao_tin IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao_tin)
      AND (@ma_nguoi_dung_ung_vien IS NULL OR u.ma_nguoi_dung = @ma_nguoi_dung_ung_vien)
      AND (@ma_don IS NULL OR p.ma_don = @ma_don)
      AND (@trang_thai IS NULL OR p.trang_thai = @trang_thai)
      AND (@tu_ngay IS NULL OR p.thoi_gian_hen >= @tu_ngay)
      AND (@den_ngay IS NULL OR p.thoi_gian_hen <= @den_ngay)
    ORDER BY p.thoi_gian_hen, p.ma_phong_van
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
    OPTION (RECOMPILE);
END
GO
/* ===== Việc 13.3: thư mời làm việc (offer) ===== */

CREATE OR ALTER PROCEDURE dbo.usp_thu_moi_tao
    @ma_thu_moi         VARCHAR(50),
    @ma_don             VARCHAR(50),
    @muc_luong          DECIMAL(18,2),
    @ngay_bat_dau       DATETIME2(3)   = NULL,
    @han_phan_hoi       DATETIME2(3)   = NULL,
    @ghi_chu            NVARCHAR(1000) = NULL,
    @ma_nguoi_tao       VARCHAR(50),
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    IF NOT EXISTS (SELECT 1 FROM dbo.don_ung_tuyen WITH (UPDLOCK, HOLDLOCK)
                   WHERE ma_don = @ma_don AND trang_thai = 'Interview')
    BEGIN
        ROLLBACK TRAN;
        SELECT 'DON_KHONG_HOP_LE' AS ket_qua;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.thu_moi_lam_viec WITH (UPDLOCK, HOLDLOCK)
               WHERE ma_don = @ma_don AND trang_thai = 'Sent')
    BEGIN
        ROLLBACK TRAN;
        SELECT 'DA_CO_OFFER' AS ket_qua;
        RETURN;
    END

    INSERT INTO dbo.thu_moi_lam_viec (ma_thu_moi, ma_don, muc_luong, ngay_bat_dau, han_phan_hoi, trang_thai, ghi_chu, ma_nguoi_tao)
    VALUES (@ma_thu_moi, @ma_don, @muc_luong, @ngay_bat_dau, @han_phan_hoi, 'Sent', @ghi_chu, @ma_nguoi_tao);

    UPDATE dbo.don_ung_tuyen
    SET trang_thai = 'Offer', ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_don = @ma_don;

    INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
    VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'offer', @ma_thu_moi);

    COMMIT TRAN;
    SELECT 'OK' AS ket_qua;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thu_moi_cap_nhat
    @ma_thu_moi         VARCHAR(50),
    @muc_luong          DECIMAL(18,2),
    @ngay_bat_dau       DATETIME2(3)   = NULL,
    @han_phan_hoi       DATETIME2(3)   = NULL,
    @ghi_chu            NVARCHAR(1000) = NULL,
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    UPDATE dbo.thu_moi_lam_viec
    SET muc_luong = @muc_luong, ngay_bat_dau = @ngay_bat_dau, han_phan_hoi = @han_phan_hoi,
        ghi_chu = @ghi_chu, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_thu_moi = @ma_thu_moi AND trang_thai = 'Sent';

    DECLARE @so_dong INT = @@ROWCOUNT;

    IF @so_dong = 1
        INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
        VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'offer', @ma_thu_moi);

    COMMIT TRAN;
    SELECT @so_dong AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thu_moi_thu_hoi
    @ma_thu_moi         VARCHAR(50),
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    DECLARE @ma_don VARCHAR(50);
    SELECT @ma_don = ma_don
    FROM dbo.thu_moi_lam_viec WITH (UPDLOCK, HOLDLOCK)
    WHERE ma_thu_moi = @ma_thu_moi AND trang_thai = 'Sent';

    IF @ma_don IS NULL
    BEGIN
        ROLLBACK TRAN;
        SELECT 0 AS so_dong;
        RETURN;
    END

    UPDATE dbo.don_ung_tuyen
    SET trang_thai = 'Rejected', ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_don = @ma_don AND trang_thai = 'Offer';

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRAN;
        SELECT 0 AS so_dong;
        RETURN;
    END

    UPDATE dbo.thu_moi_lam_viec
    SET trang_thai = 'Withdrawn', ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_thu_moi = @ma_thu_moi;

    INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
    VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'offer', @ma_thu_moi);

    COMMIT TRAN;
    SELECT 1 AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thu_moi_phan_hoi
    @ma_thu_moi         VARCHAR(50),
    @trang_thai_thu_moi VARCHAR(20),
    @trang_thai_don     VARCHAR(20),
    @ma_nguoi_nhan      VARCHAR(50),
    @ma_thong_bao       VARCHAR(50),
    @tieu_de_thong_bao  NVARCHAR(200),
    @noi_dung_thong_bao NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    DECLARE @ma_don VARCHAR(50);
    SELECT @ma_don = ma_don
    FROM dbo.thu_moi_lam_viec WITH (UPDLOCK, HOLDLOCK)
    WHERE ma_thu_moi = @ma_thu_moi AND trang_thai = 'Sent'
      AND (han_phan_hoi IS NULL OR han_phan_hoi >= SYSUTCDATETIME());

    IF @ma_don IS NULL
    BEGIN
        ROLLBACK TRAN;
        SELECT 0 AS so_dong;
        RETURN;
    END

    UPDATE dbo.don_ung_tuyen
    SET trang_thai = @trang_thai_don, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_don = @ma_don AND trang_thai = 'Offer';

    IF @@ROWCOUNT = 0
    BEGIN
        ROLLBACK TRAN;
        SELECT 0 AS so_dong;
        RETURN;
    END

    UPDATE dbo.thu_moi_lam_viec
    SET trang_thai = @trang_thai_thu_moi, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_thu_moi = @ma_thu_moi;

    INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu)
    VALUES (@ma_thong_bao, @ma_nguoi_nhan, @tieu_de_thong_bao, @noi_dung_thong_bao, 'offer', @ma_thu_moi);

    COMMIT TRAN;
    SELECT 1 AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thu_moi_lay_theo_id
    @ma_thu_moi VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT m.ma_thu_moi, m.ma_don, d.trang_thai AS trang_thai_don, t.tieu_de, c.ten_cong_ty,
           t.ma_nguoi_tao AS ma_nguoi_tao_tin,
           u.ma_nguoi_dung AS ma_nguoi_dung_ung_vien, u.ho_ten AS ho_ten_ung_vien,
           m.muc_luong, m.ngay_bat_dau, m.han_phan_hoi, m.trang_thai, m.ghi_chu, m.ngay_tao, m.ngay_cap_nhat
    FROM dbo.thu_moi_lam_viec m
    INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = m.ma_don
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    WHERE m.ma_thu_moi = @ma_thu_moi;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thu_moi_tim_kiem
    @ma_nguoi_tao_tin       VARCHAR(50) = NULL,
    @ma_nguoi_dung_ung_vien VARCHAR(50) = NULL,
    @ma_don                 VARCHAR(50) = NULL,
    @trang_thai             VARCHAR(20) = NULL,
    @offset                 INT,
    @size                   INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.thu_moi_lam_viec m
    INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = m.ma_don
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    WHERE (@ma_nguoi_tao_tin IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao_tin)
      AND (@ma_nguoi_dung_ung_vien IS NULL OR u.ma_nguoi_dung = @ma_nguoi_dung_ung_vien)
      AND (@ma_don IS NULL OR m.ma_don = @ma_don)
      AND (@trang_thai IS NULL OR m.trang_thai = @trang_thai)
    OPTION (RECOMPILE);

    SELECT m.ma_thu_moi, m.ma_don, d.trang_thai AS trang_thai_don, t.tieu_de, c.ten_cong_ty,
           u.ho_ten AS ho_ten_ung_vien,
           m.muc_luong, m.ngay_bat_dau, m.han_phan_hoi, m.trang_thai, m.ghi_chu, m.ngay_tao, m.ngay_cap_nhat
    FROM dbo.thu_moi_lam_viec m
    INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = m.ma_don
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    WHERE (@ma_nguoi_tao_tin IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao_tin)
      AND (@ma_nguoi_dung_ung_vien IS NULL OR u.ma_nguoi_dung = @ma_nguoi_dung_ung_vien)
      AND (@ma_don IS NULL OR m.ma_don = @ma_don)
      AND (@trang_thai IS NULL OR m.trang_thai = @trang_thai)
    ORDER BY m.ngay_tao DESC, m.ma_thu_moi
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
    OPTION (RECOMPILE);
END
GO
/* ===== Việc 14.1: gợi ý việc làm ===== */

CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_goi_y
    @ma_ung_vien VARCHAR(50),
    @gioi_han    INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@gioi_han)
           t.ma_tin, t.ma_cong_ty, c.ten_cong_ty, t.tieu_de, t.ky_nang, t.dia_diem, t.loai_hinh,
           t.luong_toi_thieu, t.luong_toi_da, t.han_nop, t.ngay_dang
    FROM dbo.tin_tuyen_dung t
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    WHERE t.da_xoa = 0 AND c.da_xoa = 0 AND t.trang_thai = 'Published'
      AND (t.han_nop IS NULL OR t.han_nop >= SYSUTCDATETIME())
      AND NOT EXISTS (SELECT 1 FROM dbo.don_ung_tuyen d
                      WHERE d.ma_tin = t.ma_tin AND d.ma_ung_vien = @ma_ung_vien)
    ORDER BY t.ngay_dang DESC, t.ma_tin;
END
GO
/* ===== Việc 14.2: thông báo trong ứng dụng ===== */

CREATE OR ALTER PROCEDURE dbo.usp_thong_bao_tim_kiem
    @ma_nguoi_dung  VARCHAR(50),
    @chi_chua_doc   BIT         = 0,
    @loai           VARCHAR(30) = NULL,
    @offset         INT,
    @size           INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.thong_bao
    WHERE ma_nguoi_dung = @ma_nguoi_dung
      AND (@chi_chua_doc = 0 OR da_doc = 0)
      AND (@loai IS NULL OR loai = @loai);

    SELECT ma_thong_bao, tieu_de, noi_dung, loai, ma_tham_chieu, da_doc, ngay_tao
    FROM dbo.thong_bao
    WHERE ma_nguoi_dung = @ma_nguoi_dung
      AND (@chi_chua_doc = 0 OR da_doc = 0)
      AND (@loai IS NULL OR loai = @loai)
    ORDER BY ngay_tao DESC, ma_thong_bao
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thong_bao_dem_chua_doc
    @ma_nguoi_dung VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CAST(COUNT(*) AS INT)
    FROM dbo.thong_bao
    WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_doc = 0;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thong_bao_danh_dau_da_doc
    @ma_thong_bao  VARCHAR(50),
    @ma_nguoi_dung VARCHAR(50)
AS
BEGIN
    SET NOCOUNT OFF;
    UPDATE dbo.thong_bao
    SET da_doc = 1
    WHERE ma_thong_bao = @ma_thong_bao AND ma_nguoi_dung = @ma_nguoi_dung;
    SELECT @@ROWCOUNT AS so_dong;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thong_bao_danh_dau_tat_ca
    @ma_nguoi_dung VARCHAR(50)
AS
BEGIN
    SET NOCOUNT OFF;
    UPDATE dbo.thong_bao
    SET da_doc = 1
    WHERE ma_nguoi_dung = @ma_nguoi_dung AND da_doc = 0;
    SELECT @@ROWCOUNT AS so_dong;
END
GO
/* ===== Việc 15.1: nhật ký kiểm toán, phiên bản bản ghi, khôi phục tin đã xoá mềm ===== */

CREATE OR ALTER PROCEDURE dbo.usp_nhat_ky_ghi
    @ma_nguoi_dung VARCHAR(50)   = NULL,
    @hanh_dong     VARCHAR(50),
    @doi_tuong     VARCHAR(50),
    @ma_doi_tuong  VARCHAR(50)   = NULL,
    @chi_tiet      NVARCHAR(MAX) = NULL,
    @dia_chi_ip    VARCHAR(50)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.nhat_ky_kiem_toan (ma_nguoi_dung, hanh_dong, doi_tuong, ma_doi_tuong, chi_tiet, dia_chi_ip)
    VALUES (@ma_nguoi_dung, @hanh_dong, @doi_tuong, @ma_doi_tuong, @chi_tiet, @dia_chi_ip);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_nhat_ky_tim_kiem
    @ma_nguoi_dung VARCHAR(50)  = NULL,
    @hanh_dong     VARCHAR(50)  = NULL,
    @doi_tuong     VARCHAR(50)  = NULL,
    @ma_doi_tuong  VARCHAR(50)  = NULL,
    @tu_ngay       DATETIME2(3) = NULL,
    @den_ngay      DATETIME2(3) = NULL,
    @offset        INT,
    @size          INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(COUNT(*) AS BIGINT)
    FROM dbo.nhat_ky_kiem_toan n
    WHERE (@ma_nguoi_dung IS NULL OR n.ma_nguoi_dung = @ma_nguoi_dung)
      AND (@hanh_dong     IS NULL OR n.hanh_dong     = @hanh_dong)
      AND (@doi_tuong     IS NULL OR n.doi_tuong     = @doi_tuong)
      AND (@ma_doi_tuong  IS NULL OR n.ma_doi_tuong  = @ma_doi_tuong)
      AND (@tu_ngay       IS NULL OR n.ngay_tao >= @tu_ngay)
      AND (@den_ngay      IS NULL OR n.ngay_tao <= @den_ngay)
    OPTION (RECOMPILE);

    SELECT n.ma_nhat_ky, n.ma_nguoi_dung, u.ten_dang_nhap, n.hanh_dong, n.doi_tuong, n.ma_doi_tuong,
           n.chi_tiet, n.dia_chi_ip, n.ngay_tao
    FROM dbo.nhat_ky_kiem_toan n
    LEFT JOIN dbo.nguoi_dung u ON u.ma_nguoi_dung = n.ma_nguoi_dung
    WHERE (@ma_nguoi_dung IS NULL OR n.ma_nguoi_dung = @ma_nguoi_dung)
      AND (@hanh_dong     IS NULL OR n.hanh_dong     = @hanh_dong)
      AND (@doi_tuong     IS NULL OR n.doi_tuong     = @doi_tuong)
      AND (@ma_doi_tuong  IS NULL OR n.ma_doi_tuong  = @ma_doi_tuong)
      AND (@tu_ngay       IS NULL OR n.ngay_tao >= @tu_ngay)
      AND (@den_ngay      IS NULL OR n.ngay_tao <= @den_ngay)
    ORDER BY n.ma_nhat_ky DESC
    OFFSET @offset ROWS FETCH NEXT @size ROWS ONLY
    OPTION (RECOMPILE);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_phien_ban_ghi
    @doi_tuong    VARCHAR(50),
    @ma_doi_tuong VARCHAR(50),
    @du_lieu_cu   NVARCHAR(MAX) = NULL,
    @du_lieu_moi  NVARCHAR(MAX) = NULL,
    @nguoi_sua    VARCHAR(50)   = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRAN;

    DECLARE @so INT;
    SELECT @so = ISNULL(MAX(so_phien_ban), 0) + 1
    FROM dbo.lich_su_phien_ban WITH (UPDLOCK, HOLDLOCK)
    WHERE doi_tuong = @doi_tuong AND ma_doi_tuong = @ma_doi_tuong;

    INSERT INTO dbo.lich_su_phien_ban (doi_tuong, ma_doi_tuong, so_phien_ban, du_lieu_cu, du_lieu_moi, nguoi_sua)
    VALUES (@doi_tuong, @ma_doi_tuong, @so, @du_lieu_cu, @du_lieu_moi, @nguoi_sua);

    COMMIT TRAN;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_phien_ban_liet_ke
    @doi_tuong    VARCHAR(50),
    @ma_doi_tuong VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT p.so_phien_ban, p.du_lieu_cu, p.du_lieu_moi, p.nguoi_sua, u.ten_dang_nhap, p.ngay_sua
    FROM dbo.lich_su_phien_ban p
    LEFT JOIN dbo.nguoi_dung u ON u.ma_nguoi_dung = p.nguoi_sua
    WHERE p.doi_tuong = @doi_tuong AND p.ma_doi_tuong = @ma_doi_tuong
    ORDER BY p.so_phien_ban;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_khoi_phuc
    @ma_tin VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @da_xoa BIT, @cong_ty_da_xoa BIT;
    SELECT @da_xoa = t.da_xoa, @cong_ty_da_xoa = c.da_xoa
    FROM dbo.tin_tuyen_dung t
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    WHERE t.ma_tin = @ma_tin;

    IF @da_xoa IS NULL      BEGIN SELECT 'KHONG_THAY'     AS ket_qua; RETURN; END
    IF @da_xoa = 0          BEGIN SELECT 'CHUA_XOA'       AS ket_qua; RETURN; END
    IF @cong_ty_da_xoa = 1  BEGIN SELECT 'CONG_TY_DA_XOA' AS ket_qua; RETURN; END

    UPDATE dbo.tin_tuyen_dung SET da_xoa = 0, ngay_cap_nhat = SYSUTCDATETIME()
    WHERE ma_tin = @ma_tin AND da_xoa = 1;

    SELECT CASE WHEN @@ROWCOUNT = 1 THEN 'OK' ELSE 'CHUA_XOA' END AS ket_qua;
END
GO
/* ===== Việc 16.1: xuất Excel, CSV ===== */

CREATE OR ALTER PROCEDURE dbo.usp_tin_tuyen_dung_xuat
    @ma_nguoi_tao VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (50000)
           t.ma_tin, t.ma_cong_ty, c.ten_cong_ty, t.ma_nguoi_tao, t.tieu_de, t.mo_ta, t.yeu_cau, t.ky_nang,
           t.dia_diem, t.loai_hinh, t.luong_toi_thieu, t.luong_toi_da, t.trang_thai, t.ly_do_tu_choi,
           t.han_nop, t.ngay_tao, t.ngay_cap_nhat, t.ngay_dang
    FROM dbo.tin_tuyen_dung t
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    WHERE t.da_xoa = 0
      AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
    ORDER BY t.ngay_tao DESC, t.ma_tin;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_don_ung_tuyen_xuat
    @ma_nguoi_tao VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (50000)
           d.ma_don, t.tieu_de, c.ten_cong_ty, u.ho_ten AS ho_ten_ung_vien, n.email, u.so_dien_thoai,
           v.ten_cv, d.trang_thai, d.ngay_nop, d.ngay_cap_nhat
    FROM dbo.don_ung_tuyen d
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    INNER JOIN dbo.cong_ty c ON c.ma_cong_ty = t.ma_cong_ty
    INNER JOIN dbo.ung_vien u ON u.ma_ung_vien = d.ma_ung_vien
    INNER JOIN dbo.nguoi_dung n ON n.ma_nguoi_dung = u.ma_nguoi_dung
    LEFT JOIN dbo.ho_so_cv v ON v.ma_cv = d.ma_cv
    WHERE t.da_xoa = 0
      AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
    ORDER BY d.ngay_nop DESC, d.ma_don;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_bao_cao_tong_quan
    @ma_nguoi_tao VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        (SELECT COUNT(*) FROM dbo.tin_tuyen_dung t
          WHERE t.da_xoa = 0 AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS tong_tin,
        (SELECT COUNT(*) FROM dbo.tin_tuyen_dung t
          WHERE t.da_xoa = 0 AND t.trang_thai = 'Published' AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS tin_dang_dang,
        (SELECT COUNT(*) FROM dbo.tin_tuyen_dung t
          WHERE t.da_xoa = 0 AND t.trang_thai = 'Pending' AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS tin_cho_duyet,
        (SELECT COUNT(*) FROM dbo.cong_ty c
          WHERE c.da_xoa = 0 AND (@ma_nguoi_tao IS NULL OR c.ma_chu_so_huu = @ma_nguoi_tao)) AS tong_cong_ty,
        (SELECT COUNT(DISTINCT d.ma_ung_vien) FROM dbo.don_ung_tuyen d
          INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
          WHERE t.da_xoa = 0 AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS tong_ung_vien,
        (SELECT COUNT(*) FROM dbo.don_ung_tuyen d
          INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
          WHERE t.da_xoa = 0 AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS tong_don,
        (SELECT COUNT(*) FROM dbo.don_ung_tuyen d
          INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
          WHERE t.da_xoa = 0 AND d.trang_thai = 'Hired' AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS da_nhan_viec,
        (SELECT COUNT(*) FROM dbo.phong_van p
          INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = p.ma_don
          INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
          WHERE t.da_xoa = 0 AND p.trang_thai = 'Scheduled' AND p.thoi_gian_hen >= SYSUTCDATETIME()
            AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS phong_van_sap_toi,
        (SELECT COUNT(*) FROM dbo.thu_moi_lam_viec o
          INNER JOIN dbo.don_ung_tuyen d ON d.ma_don = o.ma_don
          INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
          WHERE t.da_xoa = 0 AND o.trang_thai = 'Sent' AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)) AS offer_cho_phan_hoi;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_bao_cao_pipeline
    @ma_nguoi_tao VARCHAR(50) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT d.trang_thai, COUNT(*) AS so_luong
    FROM dbo.don_ung_tuyen d
    INNER JOIN dbo.tin_tuyen_dung t ON t.ma_tin = d.ma_tin
    WHERE t.da_xoa = 0 AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
    GROUP BY d.trang_thai;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_bao_cao_theo_thang
    @ma_nguoi_tao VARCHAR(50) = NULL,
    @so_thang     INT = 6
AS
BEGIN
    SET NOCOUNT ON;
    IF @so_thang < 1  SET @so_thang = 1;
    IF @so_thang > 12 SET @so_thang = 12;

    SELECT CONVERT(CHAR(7), m.dau_thang, 120) AS thang,
           (SELECT COUNT(*) FROM dbo.tin_tuyen_dung t
             WHERE t.da_xoa = 0 AND (@ma_nguoi_tao IS NULL OR t.ma_nguoi_tao = @ma_nguoi_tao)
               AND t.ngay_tao >= m.dau_thang AND t.ngay_tao < DATEADD(MONTH, 1, m.dau_thang)) AS so_tin,
           (SELECT COUNT(*) FROM dbo.don_ung_tuyen d
             INNER JOIN dbo.tin_tuyen_dung t2 ON t2.ma_tin = d.ma_tin
             WHERE t2.da_xoa = 0 AND (@ma_nguoi_tao IS NULL OR t2.ma_nguoi_tao = @ma_nguoi_tao)
               AND d.ngay_nop >= m.dau_thang AND d.ngay_nop < DATEADD(MONTH, 1, m.dau_thang)) AS so_don
    FROM (SELECT DATEADD(MONTH, -v.n, DATEFROMPARTS(YEAR(SYSUTCDATETIME()), MONTH(SYSUTCDATETIME()), 1)) AS dau_thang
          FROM (VALUES (0),(1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11)) v(n)
          WHERE v.n < @so_thang) m
    ORDER BY m.dau_thang;
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_danh_muc_ky_nang
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 200
           MIN(LTRIM(RTRIM(s.value))) AS ten,
           COUNT(DISTINCT t.ma_tin)   AS so_tin
    FROM dbo.tin_tuyen_dung t
    CROSS APPLY STRING_SPLIT(t.ky_nang, ',') s
    WHERE t.da_xoa = 0 AND t.trang_thai = 'Published'
      AND (t.han_nop IS NULL OR t.han_nop >= SYSUTCDATETIME())
      AND t.ky_nang IS NOT NULL AND LTRIM(RTRIM(s.value)) <> N''
    GROUP BY LTRIM(RTRIM(s.value))
    ORDER BY COUNT(DISTINCT t.ma_tin) DESC, MIN(LTRIM(RTRIM(s.value)));
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_danh_muc_dia_diem
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 100
           LTRIM(RTRIM(t.dia_diem)) AS ten,
           COUNT(*)                 AS so_tin
    FROM dbo.tin_tuyen_dung t
    WHERE t.da_xoa = 0 AND t.trang_thai = 'Published'
      AND (t.han_nop IS NULL OR t.han_nop >= SYSUTCDATETIME())
      AND t.dia_diem IS NOT NULL AND LTRIM(RTRIM(t.dia_diem)) <> N''
    GROUP BY LTRIM(RTRIM(t.dia_diem))
    ORDER BY COUNT(*) DESC, LTRIM(RTRIM(t.dia_diem));
END
GO
CREATE OR ALTER PROCEDURE dbo.usp_thong_bao_lay_chua_gui_email
    @so_luong INT = 20
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@so_luong)
           tb.ma_thong_bao, tb.tieu_de, tb.noi_dung, tb.email_so_lan,
           nd.email, nd.ho_ten
    FROM dbo.thong_bao tb
    INNER JOIN dbo.nguoi_dung nd ON nd.ma_nguoi_dung = tb.ma_nguoi_dung
    WHERE tb.email_trang_thai = 'Pending'
      AND tb.email_so_lan < 3
      AND tb.ngay_tao >= DATEADD(HOUR, -24, SYSUTCDATETIME())
      AND (tb.email_lan_cuoi IS NULL OR tb.email_lan_cuoi <= DATEADD(SECOND, -30, SYSUTCDATETIME()))
      AND nd.da_xoa = 0 AND nd.dang_hoat_dong = 1
    ORDER BY tb.ngay_tao;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_thong_bao_danh_dau_email
    @ma_thong_bao VARCHAR(50),
    @trang_thai   VARCHAR(10),
    @loi          NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.thong_bao
    SET email_trang_thai = @trang_thai,
        email_so_lan     = email_so_lan + 1,
        email_lan_cuoi   = SYSUTCDATETIME(),
        email_loi        = @loi
    WHERE ma_thong_bao = @ma_thong_bao;
    SELECT @@ROWCOUNT AS so_dong;
END
GO