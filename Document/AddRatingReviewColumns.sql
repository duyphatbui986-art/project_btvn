USE [project_btvn];
GO

IF COL_LENGTH('dbo.Rating', 'CustomerId') IS NULL
    ALTER TABLE dbo.Rating ADD CustomerId int NULL;
GO

IF COL_LENGTH('dbo.Rating', 'Comment') IS NULL
    ALTER TABLE dbo.Rating ADD Comment nvarchar(500) NULL;
GO

IF COL_LENGTH('dbo.Rating', 'Created') IS NULL
    ALTER TABLE dbo.Rating ADD Created datetime2 NULL;
GO

UPDATE dbo.Rating
SET Created = GETDATE()
WHERE Created IS NULL;
GO
