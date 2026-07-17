-- =====================================================================
-- PM Attachments. Naka-link sa asset via ItemCode. Patakbuhin sa DB kung
-- saan naroon ang tbl_pm_schedule (cnMain = HPCommon; Dev_Ev_EngMS kung
-- nagte-test na naka-isDebug). Idempotent: ligtas ulitin.
-- =====================================================================

IF OBJECT_ID('dbo.tbl_pm_attachments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.tbl_pm_attachments (
        AttachmentID  INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ItemCode      VARCHAR(50)    NOT NULL,
        FileName      NVARCHAR(255)  NOT NULL,
        FileData      VARBINARY(MAX) NOT NULL,
        UploadedBy    VARCHAR(100)   NULL,
        UploadedDate  DATETIME       NOT NULL CONSTRAINT DF_pm_attachments_UploadedDate DEFAULT (GETDATE())
    );

    CREATE INDEX IX_pm_attachments_ItemCode ON dbo.tbl_pm_attachments (ItemCode);
END
