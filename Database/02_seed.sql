/* =====================================================================
   JobPortal - Du lieu mau (seed) > 2.000 ban ghi (khoang 6.500)
   Chay SAU 01_schema.sql:
     sqlcmd -S DESKTOP-CB7M8CK\SQLEXPRESS -E -I -f 65001 -i Database\02_seed.sql
   Tai khoan demo (mat khau Admin: Admin@123, con lai: Password@123):
       admin / employer001 ... employer060 / applicant0001 ... applicant0800
   Mat khau luu dang BCrypt (cost 11), khong luu van ban thuong.
   Script chay lai nhieu lan khong loi: neu da co tai khoan admin thi bo qua.
   ===================================================================== */
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
GO

USE JobPortal_BTL;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;

IF EXISTS (SELECT 1 FROM dbo.nguoi_dung WHERE ten_dang_nhap = 'admin')
BEGIN
    PRINT N'Dữ liệu mẫu đã tồn tại – bỏ qua.';
    RETURN;
END

DECLARE @pwd   VARCHAR(100) = '$2b$11$oduLGLiSoj02r0LuG2oWcOLmlAQwM0zJoINzQQD/8m859OID5o072';
DECLARE @admin VARCHAR(100) = '$2b$11$5c3.2tKJEHOFZgn1vmKjNen0cdyHp6DAVwVH9M6ySBhyWoP.L8eZ6';
DECLARE @now   DATETIME2(3) = SYSUTCDATETIME();

/* ----- bảng số 1..3000 ----- */
IF OBJECT_ID('tempdb..#n') IS NOT NULL DROP TABLE #n;
SELECT TOP (3000) CAST(ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS INT) AS n
INTO #n FROM sys.all_objects a CROSS JOIN sys.all_objects b;

/* ----- danh mục dùng để sinh dữ liệu ----- */
IF OBJECT_ID('tempdb..#skills') IS NOT NULL DROP TABLE #skills;
CREATE TABLE #skills (id INT PRIMARY KEY, name NVARCHAR(50));
INSERT INTO #skills VALUES (0,N'C#'),(1,N'.NET'),(2,N'SQL Server'),(3,N'JavaScript'),(4,N'React'),(5,N'Angular'),
       (6,N'Java'),(7,N'Python'),(8,N'Docker'),(9,N'AWS'),(10,N'Node.js'),(11,N'Testing');

IF OBJECT_ID('tempdb..#cities') IS NOT NULL DROP TABLE #cities;
CREATE TABLE #cities (id INT PRIMARY KEY, name NVARCHAR(100));
INSERT INTO #cities VALUES (0,N'Hà Nội'),(1,N'TP. Hồ Chí Minh'),(2,N'Đà Nẵng'),(3,N'Hải Phòng'),
       (4,N'Cần Thơ'),(5,N'Huế'),(6,N'Nha Trang'),(7,N'Lạng Sơn');

IF OBJECT_ID('tempdb..#titles') IS NOT NULL DROP TABLE #titles;
CREATE TABLE #titles (id INT PRIMARY KEY, name NVARCHAR(100));
INSERT INTO #titles VALUES (0,N'Lập trình viên .NET'),(1,N'Lập trình viên Frontend'),(2,N'Kỹ sư kiểm thử phần mềm'),
       (3,N'Chuyên viên phân tích nghiệp vụ'),(4,N'Kỹ sư DevOps'),(5,N'Lập trình viên Java'),
       (6,N'Chuyên viên dữ liệu'),(7,N'Quản lý dự án phần mềm'),(8,N'Lập trình viên Mobile'),(9,N'Kỹ sư bảo mật');

/* ===== 1. nguoi_dung ===== */
INSERT INTO dbo.nguoi_dung (ma_nguoi_dung, ho_ten, email, ten_dang_nhap, mat_khau, vai_tro, so_dien_thoai, dang_hoat_dong, da_xoa, ngay_tao)
VALUES ('u-admin', N'Quản trị hệ thống', 'admin@jobportal.local', 'admin', @admin, 'Admin', '0900000000', 1, 0, @now);

INSERT INTO dbo.nguoi_dung (ma_nguoi_dung, ho_ten, email, ten_dang_nhap, mat_khau, vai_tro, so_dien_thoai, dang_hoat_dong, da_xoa, ngay_tao)
SELECT 'u-emp-' + RIGHT('000' + CAST(n AS VARCHAR(5)), 3),
       N'Nhà tuyển dụng ' + CAST(n AS NVARCHAR(5)),
       'employer' + RIGHT('000' + CAST(n AS VARCHAR(5)), 3) + '@jobportal.local',
       'employer' + RIGHT('000' + CAST(n AS VARCHAR(5)), 3),
       @pwd, 'Employer', '09' + RIGHT('00000000' + CAST(10000000 + n AS VARCHAR(10)), 8), 1, 0,
       DATEADD(DAY, -(n % 180), @now)
FROM #n WHERE n <= 60;

INSERT INTO dbo.nguoi_dung (ma_nguoi_dung, ho_ten, email, ten_dang_nhap, mat_khau, vai_tro, so_dien_thoai, dang_hoat_dong, da_xoa, ngay_tao)
SELECT 'u-app-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4),
       CHOOSE(n % 8 + 1, N'Nguyễn', N'Trần', N'Lê', N'Phạm', N'Hoàng', N'Vũ', N'Đặng', N'Bùi') + N' ' +
       CHOOSE(n % 2 + 1, N'Văn', N'Thị') + N' ' +
       CHOOSE(n % 10 + 1, N'An', N'Bình', N'Chi', N'Dũng', N'Hà', N'Hùng', N'Lan', N'Minh', N'Nam', N'Phương'),
       'applicant' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4) + '@jobportal.local',
       'applicant' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4),
       @pwd, 'Applicant', '08' + RIGHT('00000000' + CAST(10000000 + n AS VARCHAR(10)), 8), 1, 0,
       DATEADD(DAY, -(n % 180), @now)
FROM #n WHERE n <= 800;

/* ===== 2. cong_ty (mỗi nhà tuyển dụng 1 công ty) ===== */
INSERT INTO dbo.cong_ty (ma_cong_ty, ma_chu_so_huu, ten_cong_ty, mo_ta, website, dia_chi, da_xoa, ngay_tao, ngay_cap_nhat)
SELECT 'c-' + RIGHT('000' + CAST(n AS VARCHAR(5)), 3),
       'u-emp-' + RIGHT('000' + CAST(n AS VARCHAR(5)), 3),
       N'Công ty ' + CHOOSE(n % 6 + 1, N'Công nghệ', N'Giải pháp', N'Phần mềm', N'Dữ liệu', N'Số hoá', N'Hệ thống') +
       N' ' + CHOOSE(n % 5 + 1, N'Alpha', N'Beta', N'Gamma', N'Delta', N'Omega') + N' ' + CAST(n AS NVARCHAR(5)),
       N'Doanh nghiệp công nghệ hoạt động trong lĩnh vực phát triển phần mềm và chuyển đổi số.',
       'https://company' + CAST(n AS VARCHAR(5)) + '.example.com',
       (SELECT name FROM #cities WHERE id = n % 8),
       0, DATEADD(DAY, -(n % 180), @now), @now
FROM #n WHERE n <= 60;

/* ===== 3. tin_tuyen_dung (700 tin: 70% Published, còn lại Pending/Draft/Rejected) ===== */
INSERT INTO dbo.tin_tuyen_dung (ma_tin, ma_cong_ty, ma_nguoi_tao, tieu_de, mo_ta, yeu_cau, ky_nang, dia_diem, loai_hinh,
                      luong_toi_thieu, luong_toi_da, trang_thai, ly_do_tu_choi, han_nop, da_xoa, ngay_tao, ngay_cap_nhat, ngay_dang)
SELECT 'j-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4),
       'c-' + RIGHT('000' + CAST(((n - 1) % 60) + 1 AS VARCHAR(5)), 3),
       'u-emp-' + RIGHT('000' + CAST(((n - 1) % 60) + 1 AS VARCHAR(5)), 3),
       CHOOSE(n % 3 + 1, N'Junior ', N'Senior ', N'') + (SELECT name FROM #titles WHERE id = n % 10),
       N'Tham gia phát triển, vận hành và cải tiến sản phẩm; phối hợp với các nhóm kinh doanh và vận hành để giao tiếp yêu cầu và bàn giao kết quả đúng hạn.',
       N'Tối thiểu ' + CAST(n % 5 AS NVARCHAR(3)) + N' năm kinh nghiệm; tư duy giải quyết vấn đề; làm việc nhóm tốt.',
       (SELECT name FROM #skills WHERE id = n % 12) + N', ' +
       (SELECT name FROM #skills WHERE id = (n + 1 + (n / 12) % 5) % 12) + N', ' +
       (SELECT name FROM #skills WHERE id = (n + 2 + (n / 12) % 5 + 1 + (n / 60) % 5) % 12),
       (SELECT name FROM #cities WHERE id = n % 8),
       CHOOSE(n % 3 + 1, N'Full-time', N'Part-time', N'Remote'),
       8000000 + (n % 10) * 2000000,
       16000000 + (n % 10) * 2000000,
       CASE WHEN (n - 1) % 10 < 7 THEN 'Published' WHEN (n - 1) % 10 = 7 THEN 'Pending'
            WHEN (n - 1) % 10 = 8 THEN 'Draft' ELSE 'Rejected' END,
       CASE WHEN (n - 1) % 10 = 9 THEN N'Nội dung mô tả chưa rõ ràng, vui lòng bổ sung.' ELSE NULL END,
       DATEADD(DAY, 30 + n % 60, @now),
       0,
       DATEADD(DAY, -(n % 120), @now), DATEADD(DAY, -(n % 120), @now),
       CASE WHEN (n - 1) % 10 < 7 THEN DATEADD(DAY, -(n % 100), @now) ELSE NULL END
FROM #n WHERE n <= 700;

/* ===== 4. ung_vien + ho_so_cv ===== */
INSERT INTO dbo.ung_vien (ma_ung_vien, ma_nguoi_dung, ho_ten, so_dien_thoai, dia_chi, tieu_de_ho_so, ky_nang, so_nam_kinh_nghiem,
                            dia_diem_mong_muon, luong_mong_muon, gioi_thieu, ngay_tao, ngay_cap_nhat)
SELECT 'a-' + RIGHT('0000' + CAST(u.n AS VARCHAR(5)), 4),
       u.ma_nguoi_dung, u.ho_ten, u.so_dien_thoai, (SELECT name FROM #cities WHERE id = u.n % 8),
       N'Ứng viên ' + (SELECT name FROM #titles WHERE id = u.n % 10),
       (SELECT name FROM #skills WHERE id = (u.n * 3) % 12) + N', ' +
       (SELECT name FROM #skills WHERE id = (u.n * 3 + 1 + (u.n / 12) % 5) % 12) + N', ' +
       (SELECT name FROM #skills WHERE id = (u.n * 3 + 2 + (u.n / 12) % 5 + 1 + (u.n / 60) % 5) % 12),
       u.n % 8,
       (SELECT name FROM #cities WHERE id = (u.n + 1) % 8),
       10000000 + (u.n % 10) * 1500000,
       N'Mong muốn phát triển nghề nghiệp trong lĩnh vực công nghệ thông tin.',
       DATEADD(DAY, -(u.n % 150), @now), @now
FROM (SELECT n, 'u-app-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4) AS ma_nguoi_dung,
             (SELECT ho_ten FROM dbo.nguoi_dung WHERE ma_nguoi_dung = 'u-app-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4)) AS ho_ten,
             (SELECT so_dien_thoai FROM dbo.nguoi_dung WHERE ma_nguoi_dung = 'u-app-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4)) AS so_dien_thoai
      FROM #n WHERE n <= 800) u;

-- File CV mẫu dùng chung: App_Data/ho_so_cv/sample-cv.pdf (đã kèm trong thư mục API)
INSERT INTO dbo.ho_so_cv (ma_cv, ma_ung_vien, ten_cv, ten_file_goc, ten_file_luu, loai_noi_dung, dung_luong, da_xoa, ngay_tao)
SELECT 'r-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4),
       'a-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4),
       N'CV ứng viên ' + CAST(n AS NVARCHAR(5)),
       'cv-' + RIGHT('0000' + CAST(n AS VARCHAR(5)), 4) + '.pdf',
       'sample-cv.pdf', 'application/pdf', 1024, 0, DATEADD(DAY, -(n % 150), @now)
FROM #n WHERE n <= 800;

/* ===== 5. don_ung_tuyen (1.500) – chỉ ứng tuyển vào tin đang Published, không trùng (job, applicant) ===== */
INSERT INTO dbo.don_ung_tuyen (ma_don, ma_tin, ma_ung_vien, ma_cv, thu_xin_viec, trang_thai, ghi_chu_nha_tuyen_dung, ngay_nop, ngay_cap_nhat)
SELECT 'ap-' + RIGHT('00000' + CAST(n AS VARCHAR(5)), 5),
       'j-' + RIGHT('0000' + CAST(((k / 7) * 10) + (k % 7) + 1 AS VARCHAR(5)), 4),
       'a-' + RIGHT('0000' + CAST(((n - 1) % 800) + 1 AS VARCHAR(5)), 4),
       'r-' + RIGHT('0000' + CAST(((n - 1) % 800) + 1 AS VARCHAR(5)), 4),
       N'Tôi rất quan tâm đến vị trí này và mong có cơ hội trao đổi thêm.',
       CHOOSE(n % 7 + 1, 'Applied', 'Applied', 'Screening', 'Interview', 'Offer', 'Hired', 'Rejected'),
       NULL,
       DATEADD(HOUR, -(n % 2000), @now), DATEADD(HOUR, -(n % 1000), @now)
FROM (SELECT n, (n * 37 + ((n - 1) / 800) * 11) % 490 AS k FROM #n WHERE n <= 1500) x;

/* ===== 6. phong_van: cho hồ sơ ở trạng thái Interview / Offer / Hired ===== */
INSERT INTO dbo.phong_van (ma_phong_van, ma_don, thoi_gian_hen, thoi_luong_phut, hinh_thuc, dia_diem, nguoi_phong_van,
                            trang_thai, ket_qua, nhan_xet, ma_nguoi_tao, ngay_tao, ngay_cap_nhat)
SELECT 'i-' + RIGHT('00000' + CAST(ROW_NUMBER() OVER (ORDER BY a.ma_don) AS VARCHAR(8)), 5),
       a.ma_don,
       CASE WHEN a.trang_thai = 'Interview' THEN DATEADD(DAY, 1 + (ABS(CHECKSUM(a.ma_don)) % 14), @now)
            ELSE DATEADD(DAY, -(1 + (ABS(CHECKSUM(a.ma_don)) % 30)), @now) END,
       60,
       CASE WHEN ABS(CHECKSUM(a.ma_don)) % 2 = 0 THEN 'Online' ELSE 'Onsite' END,
       CASE WHEN ABS(CHECKSUM(a.ma_don)) % 2 = 0 THEN N'Google Meet' ELSE N'Văn phòng công ty' END,
       N'Hội đồng tuyển dụng',
       CASE WHEN a.trang_thai = 'Interview' THEN 'Scheduled' ELSE 'Completed' END,
       CASE WHEN a.trang_thai = 'Interview' THEN NULL ELSE 'Passed' END,
       CASE WHEN a.trang_thai = 'Interview' THEN NULL ELSE N'Ứng viên đạt yêu cầu về chuyên môn.' END,
       j.ma_nguoi_tao, @now, @now
FROM dbo.don_ung_tuyen a INNER JOIN dbo.tin_tuyen_dung j ON j.ma_tin = a.ma_tin
WHERE a.trang_thai IN ('Interview', 'Offer', 'Hired');

/* ===== 7. thu_moi_lam_viec: cho hồ sơ ở trạng thái Offer / Hired ===== */
INSERT INTO dbo.thu_moi_lam_viec (ma_thu_moi, ma_don, muc_luong, ngay_bat_dau, han_phan_hoi, trang_thai, ghi_chu, ma_nguoi_tao, ngay_tao, ngay_cap_nhat)
SELECT 'o-' + RIGHT('00000' + CAST(ROW_NUMBER() OVER (ORDER BY a.ma_don) AS VARCHAR(8)), 5),
       a.ma_don,
       15000000 + (ABS(CHECKSUM(a.ma_don)) % 10) * 2000000,
       DATEADD(DAY, 30, @now), DATEADD(DAY, 14, @now),
       CASE WHEN a.trang_thai = 'Hired' THEN 'Accepted' ELSE 'Sent' END,
       N'Chế độ đãi ngộ theo quy định của công ty.',
       j.ma_nguoi_tao, @now, @now
FROM dbo.don_ung_tuyen a INNER JOIN dbo.tin_tuyen_dung j ON j.ma_tin = a.ma_tin
WHERE a.trang_thai IN ('Offer', 'Hired');

/* ===== 8. thong_bao (500) ===== */
INSERT INTO dbo.thong_bao (ma_thong_bao, ma_nguoi_dung, tieu_de, noi_dung, loai, ma_tham_chieu, da_doc, ngay_tao)
SELECT 'n-' + RIGHT('00000' + CAST(n AS VARCHAR(5)), 5),
       'u-app-' + RIGHT('0000' + CAST((n % 800) + 1 AS VARCHAR(5)), 4),
       N'Cập nhật hồ sơ ứng tuyển',
       N'Hồ sơ ứng tuyển của bạn vừa được cập nhật trạng thái.',
       'application', 'ap-' + RIGHT('00000' + CAST((n % 1500) + 1 AS VARCHAR(5)), 5),
       CASE WHEN n % 3 = 0 THEN 1 ELSE 0 END,
       DATEADD(HOUR, -(n % 500), @now)
FROM #n WHERE n <= 500;

/* ===== 9. nhat_ky_kiem_toan (200) ===== */
INSERT INTO dbo.nhat_ky_kiem_toan (ma_nguoi_dung, hanh_dong, doi_tuong, ma_doi_tuong, chi_tiet, dia_chi_ip, ngay_tao)
SELECT 'u-emp-' + RIGHT('000' + CAST((n % 60) + 1 AS VARCHAR(5)), 3),
       CHOOSE(n % 3 + 1, 'create', 'update', 'submit'),
       'job', 'j-' + RIGHT('0000' + CAST((n % 700) + 1 AS VARCHAR(5)), 4),
       N'{"source":"seed"}', '127.0.0.1', DATEADD(HOUR, -(n % 900), @now)
FROM #n WHERE n <= 200;

DROP TABLE #n; DROP TABLE #skills; DROP TABLE #cities; DROP TABLE #titles;

SELECT N'nguoi_dung' AS bang, COUNT(*) AS so_ban_ghi FROM dbo.nguoi_dung
UNION ALL SELECT N'cong_ty', COUNT(*) FROM dbo.cong_ty
UNION ALL SELECT N'tin_tuyen_dung', COUNT(*) FROM dbo.tin_tuyen_dung
UNION ALL SELECT N'ung_vien', COUNT(*) FROM dbo.ung_vien
UNION ALL SELECT N'ho_so_cv', COUNT(*) FROM dbo.ho_so_cv
UNION ALL SELECT N'don_ung_tuyen', COUNT(*) FROM dbo.don_ung_tuyen
UNION ALL SELECT N'phong_van', COUNT(*) FROM dbo.phong_van
UNION ALL SELECT N'thu_moi_lam_viec', COUNT(*) FROM dbo.thu_moi_lam_viec
UNION ALL SELECT N'thong_bao', COUNT(*) FROM dbo.thong_bao
UNION ALL SELECT N'nhat_ky_kiem_toan', COUNT(*) FROM dbo.nhat_ky_kiem_toan
UNION ALL SELECT N'TỔNG', (SELECT COUNT(*) FROM dbo.nguoi_dung) + (SELECT COUNT(*) FROM dbo.cong_ty) + (SELECT COUNT(*) FROM dbo.tin_tuyen_dung)
  + (SELECT COUNT(*) FROM dbo.ung_vien) + (SELECT COUNT(*) FROM dbo.ho_so_cv) + (SELECT COUNT(*) FROM dbo.don_ung_tuyen)
  + (SELECT COUNT(*) FROM dbo.phong_van) + (SELECT COUNT(*) FROM dbo.thu_moi_lam_viec) + (SELECT COUNT(*) FROM dbo.thong_bao)
  + (SELECT COUNT(*) FROM dbo.nhat_ky_kiem_toan);
GO



/*Lệnh này xoá hết dữ liệu mẫu, đừng chạy khi bạn đã nhập dữ liệu thật:*/
/*USE JobPortal;
DELETE FROM dbo.thu_moi_lam_viec;
DELETE FROM dbo.phong_van;
DELETE FROM dbo.don_ung_tuyen;
DELETE FROM dbo.ho_so_cv;
DELETE FROM dbo.ung_vien;
DELETE FROM dbo.tin_tuyen_dung;
DELETE FROM dbo.cong_ty;
DELETE FROM dbo.thong_bao;
DELETE FROM dbo.nhat_ky_kiem_toan;
DELETE FROM dbo.dat_lai_mat_khau;
DELETE FROM dbo.lich_su_phien_ban;
DELETE FROM dbo.nguoi_dung;*/