/*
Add a new column to estRecHist to store notes
made by developers and the system.
*/

IF NOT EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.establishmentRecommendationHistory')
      AND name = 'systemNote'
)
BEGIN
  ALTER TABLE dbo.establishmentRecommendationHistory
  ADD systemNote NVARCHAR(50) NULL;
END
ELSE
BEGIN
    ALTER TABLE dbo.establishmentRecommendationHistory
    ALTER COLUMN systemNote NVARCHAR(50) NULL;
END;
