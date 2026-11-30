SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[LocationSurveys_Delete]
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveys_Delete]
(
    @SurveyId uniqueidentifier
)
AS
BEGIN
    DELETE FROM [dbo].[LocationSurveys]
    WHERE [SurveyId] = @SurveyId
END