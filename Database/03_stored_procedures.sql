USE JobPortal_BTL;
GO

/* usp_he_thong_ping: kiem tra DAL goi duoc Stored Procedure */
CREATE OR ALTER PROCEDURE dbo.usp_he_thong_ping
AS
BEGIN
    SET NOCOUNT ON;
    SELECT DB_NAME()                       AS ten_database,
           SYSUTCDATETIME()                AS thoi_gian_sql,
           (SELECT COUNT(*) FROM sys.tables) AS so_bang;
END
GO