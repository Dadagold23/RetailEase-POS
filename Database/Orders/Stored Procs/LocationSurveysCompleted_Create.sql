/****** Object:  StoredProcedure [dbo].[LocationSurveysCompleted_Create]    Script Date: 1/13/2023 4:00:54 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO






-- Create or Alter Stored Proc dbo.[LocationSurveysCompleted_Create]
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveysCompleted_Create]
(
    @SurveyId uniqueidentifier,
	@LocationNumber varchar(8),
	@GuestAccountId int,
	@DeviceType int,
	@SurveySkipped bit,
	@CompletedSurveyId int output
)
AS
BEGIN
	DECLARE @Temp TABLE (
		CompletedId int
	)
	DECLARE @LocationId uniqueidentifier

	SELECT @LocationId=LocationId FROM Location WHERE LocationNumber=@LocationNumber
	
    INSERT INTO dbo.LocationSurveysCompleted (SurveyId, LocationId, GuestAccountId, DeviceType, SurveySkipped, DateCompleted)
	OUTPUT INSERTED.[CompletedSurveyId] INTO @Temp
	VALUES ( @SurveyId, @LocationId, @GuestAccountId, @DeviceType, @SurveySkipped, GETDATE())

	SELECT @CompletedSurveyId = CompletedId FROM @Temp
END
GO


