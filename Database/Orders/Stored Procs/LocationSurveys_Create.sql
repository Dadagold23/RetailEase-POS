SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc LocationSurveys_Create
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveys_Create]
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
    INSERT INTO [dbo].[LocationSurveys]
    VALUES(@SurveyId, @LocationId, @SurveyName, @IsEnabled, @ActiveOnKiosk, @ActiveOnOnline,
		@ActiveOnMobile, @QuestionsForRatingXml, @QuestionsForFreeFormXml, @SaveDate, @UserId)
END
GO