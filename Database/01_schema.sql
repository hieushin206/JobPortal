
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF DB_ID(N'JobPortal_BTL') IS NULL
    CREATE DATABASE JobPortal_BTL;
GO

USE JobPortal_BTL;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

/* ---------- 1. nguoi_dung: tai khoan (Admin / Employer / Applicant) ---------- */
IF OBJECT_ID(N'dbo.nguoi_dung', N'U') IS NULL
CREATE TABLE dbo.nguoi_dung (
    ma_nguoi_dung   VARCHAR(50)    NOT NULL CONSTRAINT PK_nguoi_dung PRIMARY KEY,
    ho_ten          NVARCHAR(150)  NOT NULL,
    email           VARCHAR(150)   NOT NULL,
    ten_dang_nhap   VARCHAR(50)    NOT NULL,
    mat_khau        VARCHAR(100)   NOT NULL,            -- BCrypt hash
    vai_tro         VARCHAR(30)    NOT NULL CONSTRAINT CK_nguoi_dung_vai_tro CHECK (vai_tro IN ('Admin','Employer','Applicant')),
    so_dien_thoai   VARCHAR(30)    NULL,
    duong_dan_anh   VARCHAR(300)   NULL,
    dang_hoat_dong  BIT            NOT NULL CONSTRAINT DF_nguoi_dung_hoat_dong DEFAULT 1,
    da_xoa          BIT            NOT NULL CONSTRAINT DF_nguoi_dung_da_xoa DEFAULT 0,      -- xoa mem
    ngay_tao        DATETIME2(3)   NOT NULL CONSTRAINT DF_nguoi_dung_ngay_tao DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ux_nguoi_dung_ten_dang_nhap' AND object_id = OBJECT_ID('dbo.nguoi_dung'))
    CREATE UNIQUE INDEX ux_nguoi_dung_ten_dang_nhap ON dbo.nguoi_dung (ten_dang_nhap) WHERE da_xoa = 0;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ux_nguoi_dung_email' AND object_id = OBJECT_ID('dbo.nguoi_dung'))
    CREATE UNIQUE INDEX ux_nguoi_dung_email ON dbo.nguoi_dung (email) WHERE da_xoa = 0;
GO

/* ---------- 2. dat_lai_mat_khau: token dat lai mat khau (luu SHA-256 cua token) ---------- */
IF OBJECT_ID(N'dbo.dat_lai_mat_khau', N'U') IS NULL
CREATE TABLE dbo.dat_lai_mat_khau (
    ma_token_bam   VARCHAR(100)  NOT NULL CONSTRAINT PK_dat_lai_mat_khau PRIMARY KEY,
    ma_nguoi_dung  VARCHAR(50)   NOT NULL CONSTRAINT FK_dat_lai_mat_khau_nguoi_dung REFERENCES dbo.nguoi_dung(ma_nguoi_dung),
    het_han_luc    DATETIME2(3)  NOT NULL,
    da_su_dung     BIT           NOT NULL CONSTRAINT DF_dat_lai_mat_khau_da_su_dung DEFAULT 0
);
GO

/* ---------- 3. cong_ty ---------- */
IF OBJECT_ID(N'dbo.cong_ty', N'U') IS NULL
CREATE TABLE dbo.cong_ty (
    ma_cong_ty      VARCHAR(50)    NOT NULL CONSTRAINT PK_cong_ty PRIMARY KEY,
    ma_chu_so_huu   VARCHAR(50)    NOT NULL CONSTRAINT FK_cong_ty_chu_so_huu REFERENCES dbo.nguoi_dung(ma_nguoi_dung),
    ten_cong_ty     NVARCHAR(200)  NOT NULL,
    mo_ta           NVARCHAR(MAX)  NULL,
    website         VARCHAR(200)   NULL,
    dia_chi         NVARCHAR(250)  NULL,
    duong_dan_logo  VARCHAR(300)   NULL,
    da_xoa          BIT            NOT NULL CONSTRAINT DF_cong_ty_da_xoa DEFAULT 0,
    ngay_tao        DATETIME2(3)   NOT NULL CONSTRAINT DF_cong_ty_ngay_tao DEFAULT SYSUTCDATETIME(),
    ngay_cap_nhat   DATETIME2(3)   NOT NULL CONSTRAINT DF_cong_ty_ngay_cap_nhat DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_cong_ty_chu_so_huu' AND object_id = OBJECT_ID('dbo.cong_ty'))
    CREATE INDEX ix_cong_ty_chu_so_huu ON dbo.cong_ty (ma_chu_so_huu) WHERE da_xoa = 0;
GO

/* ---------- 4. tin_tuyen_dung ---------- */
IF OBJECT_ID(N'dbo.tin_tuyen_dung', N'U') IS NULL
CREATE TABLE dbo.tin_tuyen_dung (
    ma_tin           VARCHAR(50)    NOT NULL CONSTRAINT PK_tin_tuyen_dung PRIMARY KEY,
    ma_cong_ty       VARCHAR(50)    NOT NULL CONSTRAINT FK_tin_tuyen_dung_cong_ty REFERENCES dbo.cong_ty(ma_cong_ty),
    ma_nguoi_tao     VARCHAR(50)    NOT NULL CONSTRAINT FK_tin_tuyen_dung_nguoi_tao REFERENCES dbo.nguoi_dung(ma_nguoi_dung),
    tieu_de          NVARCHAR(200)  NOT NULL,
    mo_ta            NVARCHAR(MAX)  NOT NULL,
    yeu_cau          NVARCHAR(MAX)  NULL,
    ky_nang          NVARCHAR(500)  NULL,                 -- phan tach bang dau phay
    dia_diem         NVARCHAR(150)  NULL,
    loai_hinh        NVARCHAR(50)   NULL,
    luong_toi_thieu  DECIMAL(18,2)  NULL,
    luong_toi_da     DECIMAL(18,2)  NULL,
    trang_thai       VARCHAR(20)    NOT NULL CONSTRAINT CK_tin_tuyen_dung_trang_thai CHECK (trang_thai IN ('Draft','Pending','Published','Rejected','Closed')),
    ly_do_tu_choi    NVARCHAR(500)  NULL,
    han_nop          DATETIME2(3)   NULL,
    da_xoa           BIT            NOT NULL CONSTRAINT DF_tin_tuyen_dung_da_xoa DEFAULT 0,
    ngay_tao         DATETIME2(3)   NOT NULL CONSTRAINT DF_tin_tuyen_dung_ngay_tao DEFAULT SYSUTCDATETIME(),
    ngay_cap_nhat    DATETIME2(3)   NOT NULL CONSTRAINT DF_tin_tuyen_dung_ngay_cap_nhat DEFAULT SYSUTCDATETIME(),
    ngay_dang        DATETIME2(3)   NULL
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_tin_trang_thai' AND object_id = OBJECT_ID('dbo.tin_tuyen_dung'))
    CREATE INDEX ix_tin_trang_thai ON dbo.tin_tuyen_dung (trang_thai, ngay_dang DESC) WHERE da_xoa = 0;
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_tin_cong_ty' AND object_id = OBJECT_ID('dbo.tin_tuyen_dung'))
    CREATE INDEX ix_tin_cong_ty ON dbo.tin_tuyen_dung (ma_cong_ty);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_tin_nguoi_tao' AND object_id = OBJECT_ID('dbo.tin_tuyen_dung'))
    CREATE INDEX ix_tin_nguoi_tao ON dbo.tin_tuyen_dung (ma_nguoi_tao);
GO

/* ---------- 5. ung_vien: ho so ung vien (1-1 voi nguoi_dung vai tro Applicant) ---------- */
IF OBJECT_ID(N'dbo.ung_vien', N'U') IS NULL
CREATE TABLE dbo.ung_vien (
    ma_ung_vien         VARCHAR(50)    NOT NULL CONSTRAINT PK_ung_vien PRIMARY KEY,
    ma_nguoi_dung       VARCHAR(50)    NOT NULL CONSTRAINT FK_ung_vien_nguoi_dung REFERENCES dbo.nguoi_dung(ma_nguoi_dung),
    ho_ten              NVARCHAR(150)  NOT NULL,
    so_dien_thoai       VARCHAR(30)    NULL,
    dia_chi             NVARCHAR(250)  NULL,
    tieu_de_ho_so       NVARCHAR(200)  NULL,
    ky_nang             NVARCHAR(500)  NULL,
    so_nam_kinh_nghiem  INT            NOT NULL CONSTRAINT DF_ung_vien_kinh_nghiem DEFAULT 0,
    dia_diem_mong_muon  NVARCHAR(150)  NULL,
    luong_mong_muon     DECIMAL(18,2)  NULL,
    gioi_thieu          NVARCHAR(MAX)  NULL,
    ngay_tao            DATETIME2(3)   NOT NULL CONSTRAINT DF_ung_vien_ngay_tao DEFAULT SYSUTCDATETIME(),
    ngay_cap_nhat       DATETIME2(3)   NOT NULL CONSTRAINT DF_ung_vien_ngay_cap_nhat DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ux_ung_vien_nguoi_dung' AND object_id = OBJECT_ID('dbo.ung_vien'))
    CREATE UNIQUE INDEX ux_ung_vien_nguoi_dung ON dbo.ung_vien (ma_nguoi_dung);
GO

/* ---------- 6. ho_so_cv: thong tin file CV (file luu ngoai wwwroot, ten file la GUID) ---------- */
IF OBJECT_ID(N'dbo.ho_so_cv', N'U') IS NULL
CREATE TABLE dbo.ho_so_cv (
    ma_cv           VARCHAR(50)    NOT NULL CONSTRAINT PK_ho_so_cv PRIMARY KEY,
    ma_ung_vien     VARCHAR(50)    NOT NULL CONSTRAINT FK_ho_so_cv_ung_vien REFERENCES dbo.ung_vien(ma_ung_vien),
    ten_cv          NVARCHAR(200)  NOT NULL,
    ten_file_goc    NVARCHAR(260)  NOT NULL,
    ten_file_luu    VARCHAR(100)   NOT NULL,
    loai_noi_dung   VARCHAR(100)   NOT NULL,
    dung_luong      BIGINT         NOT NULL,
    da_xoa          BIT            NOT NULL CONSTRAINT DF_ho_so_cv_da_xoa DEFAULT 0,
    ngay_tao        DATETIME2(3)   NOT NULL CONSTRAINT DF_ho_so_cv_ngay_tao DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_ho_so_cv_ung_vien' AND object_id = OBJECT_ID('dbo.ho_so_cv'))
    CREATE INDEX ix_ho_so_cv_ung_vien ON dbo.ho_so_cv (ma_ung_vien) WHERE da_xoa = 0;
GO

/* ---------- 7. don_ung_tuyen: bang trung tam cua quy trinh tuyen ---------- */
IF OBJECT_ID(N'dbo.don_ung_tuyen', N'U') IS NULL
CREATE TABLE dbo.don_ung_tuyen (
    ma_don                  VARCHAR(50)    NOT NULL CONSTRAINT PK_don_ung_tuyen PRIMARY KEY,
    ma_tin                  VARCHAR(50)    NOT NULL CONSTRAINT FK_don_ung_tuyen_tin REFERENCES dbo.tin_tuyen_dung(ma_tin),
    ma_ung_vien             VARCHAR(50)    NOT NULL CONSTRAINT FK_don_ung_tuyen_ung_vien REFERENCES dbo.ung_vien(ma_ung_vien),
    ma_cv                   VARCHAR(50)    NULL     CONSTRAINT FK_don_ung_tuyen_cv REFERENCES dbo.ho_so_cv(ma_cv),
    thu_xin_viec            NVARCHAR(MAX)  NULL,
    trang_thai              VARCHAR(20)    NOT NULL CONSTRAINT CK_don_ung_tuyen_trang_thai
                            CHECK (trang_thai IN ('Applied','Screening','Interview','Offer','Hired','Rejected','Withdrawn')),
    ghi_chu_nha_tuyen_dung  NVARCHAR(1000) NULL,
    ngay_nop                DATETIME2(3)   NOT NULL CONSTRAINT DF_don_ung_tuyen_ngay_nop DEFAULT SYSUTCDATETIME(),
    ngay_cap_nhat           DATETIME2(3)   NOT NULL CONSTRAINT DF_don_ung_tuyen_ngay_cap_nhat DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ux_don_tin_ung_vien' AND object_id = OBJECT_ID('dbo.don_ung_tuyen'))
    CREATE UNIQUE INDEX ux_don_tin_ung_vien ON dbo.don_ung_tuyen (ma_tin, ma_ung_vien);   -- moi ung vien chi nop 1 lan/tin
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_don_ung_vien' AND object_id = OBJECT_ID('dbo.don_ung_tuyen'))
    CREATE INDEX ix_don_ung_vien ON dbo.don_ung_tuyen (ma_ung_vien);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_don_trang_thai' AND object_id = OBJECT_ID('dbo.don_ung_tuyen'))
    CREATE INDEX ix_don_trang_thai ON dbo.don_ung_tuyen (trang_thai);
GO

/* ---------- 8. phong_van ---------- */
IF OBJECT_ID(N'dbo.phong_van', N'U') IS NULL
CREATE TABLE dbo.phong_van (
    ma_phong_van     VARCHAR(50)    NOT NULL CONSTRAINT PK_phong_van PRIMARY KEY,
    ma_don           VARCHAR(50)    NOT NULL CONSTRAINT FK_phong_van_don REFERENCES dbo.don_ung_tuyen(ma_don),
    thoi_gian_hen    DATETIME2(3)   NOT NULL,
    thoi_luong_phut  INT            NOT NULL CONSTRAINT DF_phong_van_thoi_luong DEFAULT 60,
    hinh_thuc        VARCHAR(20)    NOT NULL CONSTRAINT CK_phong_van_hinh_thuc CHECK (hinh_thuc IN ('Online','Onsite')),
    dia_diem         NVARCHAR(250)  NULL,
    nguoi_phong_van  NVARCHAR(150)  NULL,
    trang_thai       VARCHAR(20)    NOT NULL CONSTRAINT CK_phong_van_trang_thai CHECK (trang_thai IN ('Scheduled','Completed','Cancelled')),
    ket_qua          VARCHAR(20)    NULL     CONSTRAINT CK_phong_van_ket_qua CHECK (ket_qua IN ('Passed','Failed')),
    nhan_xet         NVARCHAR(1000) NULL,
    ma_nguoi_tao     VARCHAR(50)    NOT NULL CONSTRAINT FK_phong_van_nguoi_tao REFERENCES dbo.nguoi_dung(ma_nguoi_dung),
    ngay_tao         DATETIME2(3)   NOT NULL CONSTRAINT DF_phong_van_ngay_tao DEFAULT SYSUTCDATETIME(),
    ngay_cap_nhat    DATETIME2(3)   NOT NULL CONSTRAINT DF_phong_van_ngay_cap_nhat DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_phong_van_don' AND object_id = OBJECT_ID('dbo.phong_van'))
    CREATE INDEX ix_phong_van_don ON dbo.phong_van (ma_don);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_phong_van_nguoi_tao' AND object_id = OBJECT_ID('dbo.phong_van'))
    CREATE INDEX ix_phong_van_nguoi_tao ON dbo.phong_van (ma_nguoi_tao, thoi_gian_hen);
GO

/* ---------- 9. thu_moi_lam_viec (offer) ---------- */
IF OBJECT_ID(N'dbo.thu_moi_lam_viec', N'U') IS NULL
CREATE TABLE dbo.thu_moi_lam_viec (
    ma_thu_moi     VARCHAR(50)    NOT NULL CONSTRAINT PK_thu_moi_lam_viec PRIMARY KEY,
    ma_don         VARCHAR(50)    NOT NULL CONSTRAINT FK_thu_moi_lam_viec_don REFERENCES dbo.don_ung_tuyen(ma_don),
    muc_luong      DECIMAL(18,2)  NOT NULL,
    ngay_bat_dau   DATETIME2(3)   NULL,
    han_phan_hoi   DATETIME2(3)   NULL,
    trang_thai     VARCHAR(20)    NOT NULL CONSTRAINT CK_thu_moi_lam_viec_trang_thai CHECK (trang_thai IN ('Sent','Accepted','Rejected','Withdrawn')),
    ghi_chu        NVARCHAR(1000) NULL,
    ma_nguoi_tao   VARCHAR(50)    NOT NULL CONSTRAINT FK_thu_moi_lam_viec_nguoi_tao REFERENCES dbo.nguoi_dung(ma_nguoi_dung),
    ngay_tao       DATETIME2(3)   NOT NULL CONSTRAINT DF_thu_moi_lam_viec_ngay_tao DEFAULT SYSUTCDATETIME(),
    ngay_cap_nhat  DATETIME2(3)   NOT NULL CONSTRAINT DF_thu_moi_lam_viec_ngay_cap_nhat DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_thu_moi_don' AND object_id = OBJECT_ID('dbo.thu_moi_lam_viec'))
    CREATE INDEX ix_thu_moi_don ON dbo.thu_moi_lam_viec (ma_don);
GO

/* ---------- 10. thong_bao (trong ung dung) ---------- */
IF OBJECT_ID(N'dbo.thong_bao', N'U') IS NULL
CREATE TABLE dbo.thong_bao (
    ma_thong_bao   VARCHAR(50)    NOT NULL CONSTRAINT PK_thong_bao PRIMARY KEY,
    ma_nguoi_dung  VARCHAR(50)    NOT NULL CONSTRAINT FK_thong_bao_nguoi_dung REFERENCES dbo.nguoi_dung(ma_nguoi_dung),
    tieu_de        NVARCHAR(200)  NOT NULL,
    noi_dung       NVARCHAR(1000) NOT NULL,
    loai           VARCHAR(30)    NOT NULL,               -- account, job, application, interview, offer (BLL kiem tra)
    ma_tham_chieu  VARCHAR(50)    NULL,                   -- tham chieu mem, khong co khoa ngoai
    da_doc         BIT            NOT NULL CONSTRAINT DF_thong_bao_da_doc DEFAULT 0,
    ngay_tao       DATETIME2(3)   NOT NULL CONSTRAINT DF_thong_bao_ngay_tao DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_thong_bao_nguoi_dung' AND object_id = OBJECT_ID('dbo.thong_bao'))
    CREATE INDEX ix_thong_bao_nguoi_dung ON dbo.thong_bao (ma_nguoi_dung, da_doc, ngay_tao DESC);
GO

/* ---------- 11. nhat_ky_kiem_toan: ai lam gi, luc nao ---------- */
IF OBJECT_ID(N'dbo.nhat_ky_kiem_toan', N'U') IS NULL
CREATE TABLE dbo.nhat_ky_kiem_toan (
    ma_nhat_ky     BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_nhat_ky_kiem_toan PRIMARY KEY,
    ma_nguoi_dung  VARCHAR(50)    NULL,                   -- tham chieu mem: giu lich su ke ca khi tai khoan bi xoa mem
    hanh_dong      VARCHAR(50)    NOT NULL,
    doi_tuong      VARCHAR(50)    NOT NULL,
    ma_doi_tuong   VARCHAR(50)    NULL,
    chi_tiet       NVARCHAR(MAX)  NULL,
    dia_chi_ip     VARCHAR(50)    NULL,
    ngay_tao       DATETIME2(3)   NOT NULL CONSTRAINT DF_nhat_ky_ngay_tao DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_nhat_ky_doi_tuong' AND object_id = OBJECT_ID('dbo.nhat_ky_kiem_toan'))
    CREATE INDEX ix_nhat_ky_doi_tuong ON dbo.nhat_ky_kiem_toan (doi_tuong, ma_doi_tuong, ngay_tao DESC);
GO

/* ---------- 12. lich_su_phien_ban: lich su ban ghi nhay cam (tin tuyen dung, offer) ---------- */
IF OBJECT_ID(N'dbo.lich_su_phien_ban', N'U') IS NULL
CREATE TABLE dbo.lich_su_phien_ban (
    ma_phien_ban  BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_lich_su_phien_ban PRIMARY KEY,
    doi_tuong     VARCHAR(50)    NOT NULL,
    ma_doi_tuong  VARCHAR(50)    NOT NULL,
    so_phien_ban  INT            NOT NULL,
    du_lieu_cu    NVARCHAR(MAX)  NULL,
    du_lieu_moi   NVARCHAR(MAX)  NULL,
    nguoi_sua     VARCHAR(50)    NULL,                    -- tham chieu mem
    ngay_sua      DATETIME2(3)   NOT NULL CONSTRAINT DF_phien_ban_ngay_sua DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ux_phien_ban_doi_tuong' AND object_id = OBJECT_ID('dbo.lich_su_phien_ban'))
    CREATE UNIQUE INDEX ux_phien_ban_doi_tuong ON dbo.lich_su_phien_ban (doi_tuong, ma_doi_tuong, so_phien_ban);
GO

PRINT N'JobPortal: tao luoc do xong (12 bang).';
GO
IF COL_LENGTH('dbo.thong_bao', 'email_trang_thai') IS NULL
BEGIN
    ALTER TABLE dbo.thong_bao ADD
        email_trang_thai VARCHAR(10)   NULL,
        email_so_lan     INT           NOT NULL CONSTRAINT DF_thong_bao_email_so_lan DEFAULT 0,
        email_lan_cuoi   DATETIME2(3)  NULL,
        email_loi        NVARCHAR(200) NULL;
END
GO
UPDATE dbo.thong_bao SET email_trang_thai = 'Skipped' WHERE email_trang_thai IS NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = 'DF_thong_bao_email_trang_thai')
    ALTER TABLE dbo.thong_bao ADD CONSTRAINT DF_thong_bao_email_trang_thai DEFAULT 'Pending' FOR email_trang_thai;
GO
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.thong_bao') AND name = 'email_trang_thai' AND is_nullable = 1)
    ALTER TABLE dbo.thong_bao ALTER COLUMN email_trang_thai VARCHAR(10) NOT NULL;
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_thong_bao_email_trang_thai')
    ALTER TABLE dbo.thong_bao ADD CONSTRAINT CK_thong_bao_email_trang_thai CHECK (email_trang_thai IN ('Pending','Sent','Failed','Skipped'));
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'ix_thong_bao_email_cho' AND object_id = OBJECT_ID('dbo.thong_bao'))
    CREATE INDEX ix_thong_bao_email_cho ON dbo.thong_bao (ngay_tao) WHERE email_trang_thai = 'Pending';
GO