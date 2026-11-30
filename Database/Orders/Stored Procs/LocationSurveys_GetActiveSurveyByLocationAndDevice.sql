/****** Object:  StoredProcedure [dbo].[LocationSurveys_GetActiveSurveyByLocationAndDevice]    Script Date: 1/13/2023 3:55:27 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO



-- Create or Alter Stored Proc [dbo].[LocationSurveys_GetActiveSurveyByLocationAndDevice]
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveys_GetActiveSurveyByLocationAndDevice]
(
	@LocationNumber varchar(8),
	@DeviceType int, -- Kiosk = 0, Online Ordering = 1, Mobile App = 2
	@GuestAccountNumber int,
	@DoesExist bit output
)
AS
BEGIN
	DECLARE @LocationId uniqueidentifier

	SELECT @LocationId=LocationId FROM Location WHERE LocationNumber=@LocationNumber

	IF (@DeviceType=0)
	BEGIN
			SELECT 
				surveyid, 
				surveyname, 
				QuestionsForRatingXml, 
				QuestionsForFreeFormXml
			FROM 
				[dbo].[LocationSurveys]
			WHERE 
				IsEnabled = 1
				AND ActiveOnKiosk = 1
				AND LocationId = @LocationId
			ORDER BY SaveDate DESC
	END
	ELSE IF (@DeviceType=1)
	BEGIN
			SELECT 
				surveyid, 
				surveyname, 
				QuestionsForRatingXml, 
				QuestionsForFreeFormXml
			FROM 
				[dbo].[LocationSurveys]
			WHERE 
				IsEnabled = 1
				AND ActiveOnOnline = 1
				AND LocationId = @LocationId
			ORDER BY SaveDate DESC
	END
	ELSE
	BEGIN
	Declare @surveyid uniqueidentifier
			SELECT 
				surveyid = @surveyid, 
				surveyname, 
				QuestionsForRatingXml, 
				QuestionsForFreeFormXml
			FROM 
				[dbo].[LocationSurveys]
			WHERE 
				IsEnabled = 1
				AND ActiveOnMobile = 1
				AND LocationId = @LocationId
			ORDER BY SaveDate DESC
	END

	DECLARE @Count1 int
	DECLARE @Count2 int

	SELECT @Count1 = COUNT(*)
	FROM dbo.GuestAccountSurveyRemember
	WHERE SurveyId = @surveyid
	AND GuestAccountId = @GuestAccountNumber

	SELECT @Count2 = COUNT(*)
	from dbo.LocationSurveysCompleted
	WHERE SurveyId = @surveyid
	AND GuestAccountId = @GuestAccountNumber

	IF ((@Count1 + @Count2) > 0)
	BEGIN
	SET @DoesExist = 1
	END
	ELSE
	BEGIN
	SET @DoesExist = 0
	END
END
GO


