/****** Object:  StoredProcedure [dbo].[LocationSurveys_SetGuestAccountExcluded]    Script Date: 1/12/2023 12:31:26 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Alice Griffin
-- Create date: 2023-01-12
-- Description:	excludes the guest from a specific survey
--2023-01-12 MSG - added comments
-- =============================================

-- Create or Alter Stored Proc dbo.[LocationSurveys_GuestAccountExcluded]
CREATE  PROCEDURE [dbo].[LocationSurveys_SetGuestAccountExcluded]
(
	@GuestAccountId int,
    @SurveyId uniqueidentifier
)
AS
BEGIN
    INSERT INTO dbo.GuestAccountSurveyRemember
	VALUES (@GuestAccountId, @SurveyId, GETDATE())
END
GO


