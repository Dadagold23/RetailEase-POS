SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.LocationSurveys_Update
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveys_Update]
(
    @SurveyId uniqueidentifier,
    @LocationId uniqueidentifier,
    @SurveyName varchar(100),
    @IsEnabled bit,
    @ActiveOnKiosk bit,
    @ActiveOnOnline bit,
    @ActiveOnMobile bit,
    @QuestionsForRatingXml xml,
    @QuestionsForFreeFormXml xml,
    @SaveDate DateTime,
    @UserId uniqueidentifier
)
AS
BEGIN
    UPDATE [dbo].[LocationSurveys]
    SET [LocationId] = @LocationId,
    [SurveyName] = @SurveyName,
    [IsEnabled] = @IsEnabled,
    [ActiveOnKiosk] = @ActiveOnKiosk,
    [ActiveOnOnline] = @ActiveOnOnline,
    [ActiveOnMobile] = @ActiveOnMobile,
    [QuestionsForRatingXml] = @QuestionsForRatingXml,
    [QuestionsForFreeFormXml] = @QuestionsForFreeFormXml,
    [SaveDate] = @SaveDate,
    [UserId] = @UserId
    WHERE [SurveyId] = @SurveyId
END