SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc [dbo].[LocationSurveys_GetByLocation]
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveys_GetByLocation]
(
	@LocationId uniqueidentifier = NULL
)
AS
BEGIN
	SELECT *
	FROM [dbo].[LocationSurveys]
	WHERE [LocationId] = @LocationId
END
GO