USE [project_btvn];
GO

-- Existing records were created before these fields were added.
UPDATE dbo.Products SET CategoryId = 0 WHERE CategoryId IS NULL;
UPDATE dbo.Products SET Hot = 0 WHERE Hot IS NULL;
UPDATE dbo.Products SET Price = 0 WHERE Price IS NULL;
UPDATE dbo.Products SET Discount = 0 WHERE Discount IS NULL;

-- Keep old ratings readable by the non-nullable application properties.
UPDATE dbo.Rating SET CustomerId = 0 WHERE CustomerId IS NULL;
UPDATE dbo.Rating SET Created = GETDATE() WHERE Created IS NULL;
UPDATE dbo.Rating SET Star = 0 WHERE Star IS NULL;
GO
