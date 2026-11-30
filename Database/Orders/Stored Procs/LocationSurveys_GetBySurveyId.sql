SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc [dbo].[LocationSurveys_GetBySurveyId]
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveys_GetBySurveyId]
(
	@SurveyId uniqueidentifier = NULL
)
AS
BEGIN
	SELECT *
	FROM [dbo].[LocationSurveys]
	WHERE [SurveyId] = @SurveyId
END
GO