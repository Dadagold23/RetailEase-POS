/****** Object:  StoredProcedure [dbo].[LocationSurveys_GuestAccountExcluded]    Script Date: 1/12/2023 12:29:35 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Alice Griffin
-- Create date: 2023-01-12
-- Description:	returns true if a guest is excluded from taking a specific survey
--2023-01-12 MSG - added comments
-- =============================================

-- Create or Alter Stored Proc dbo.[LocationSurveys_GuestAccountExcluded]
CREATE   PROCEDURE [dbo].[LocationSurveys_GuestAccountExcluded]
(
	@GuestAccountId int,
    @SurveyId uniqueidentifier
)
AS
BEGIN
    SELECT
		[IsExcluded] = COUNT(GuestAccountId)
	FROM dbo.GuestAccountSurveyRemember
	WHERE
		GuestAccountId = @GuestAccountId AND SurveyId = @SurveyId
END
GO


