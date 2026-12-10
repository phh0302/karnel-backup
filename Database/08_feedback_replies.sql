/* =====================================================================
   Karnel Travel Guide - replies to feedback
   Adds two columns to Feedbacks so staff can answer a customer from the
   admin Feedback page: ReplyMessage (what was emailed) and RepliedAt.
   Safe to run many times: a column is only added when it is missing.
   The site runs this script automatically on start-up (Data/DatabaseSetup.cs).
   ===================================================================== */
USE KarnelTravelDB;
GO

IF COL_LENGTH(N'dbo.Feedbacks', N'ReplyMessage') IS NULL
    ALTER TABLE Feedbacks ADD ReplyMessage NVARCHAR(2000) NULL;
GO

IF COL_LENGTH(N'dbo.Feedbacks', N'RepliedAt') IS NULL
    ALTER TABLE Feedbacks ADD RepliedAt DATETIME2 NULL;
GO
