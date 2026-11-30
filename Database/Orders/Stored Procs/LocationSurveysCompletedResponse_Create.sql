/****** Object:  StoredProcedure [dbo].[LocationSurveysCompletedResponse_Create]    Script Date: 1/13/2023 4:02:01 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO






-- Create or Alter Stored Proc dbo.[LocationSurveysCompletedResponse_Create]
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveysCompletedResponse_Create]
(
    @CompletedSurveyId int,
	@IsRatedQuestion bit,
	@QuestionNumber int,
	@QuestionTitle varchar(250),
	@Rating int,
	@Comments varchar(250)
)
AS
BEGIN
	
    INSERT INTO dbo.LocationSurveysCompletedResponse
	VALUES (@CompletedSurveyId, @IsRatedQuestion, @QuestionNumber, @Rating, @Comments)

	DECLARE @SurveyId uniqueidentifier

	SELECT @SurveyId=SurveyId FROM LocationSurveysCompleted WHERE CompletedSurveyId=@CompletedSurveyId

	IF NOT EXISTS (SELECT 1 FROM LocationSurveysQuestionLookup WHERE SurveyId=@SurveyId 
					AND IsRatedQuestion=@IsRatedQuestion 
					AND QuestionNumber=@QuestionNumber 
				  )
	BEGIN
		EXEC [dbo].[LocationSurveysQuestionLookup_Create] @SurveyId, @IsRatedQuestion, @QuestionNumber, @QuestionTitle, 0
	END

	ELSE
	BEGIN
		IF NOT EXISTS (SELECT 1 FROM LocationSurveysQuestionLookup WHERE SurveyId=@SurveyId 
					AND IsRatedQuestion=@IsRatedQuestion 
					AND QuestionNumber=@QuestionNumber 
					AND QuestionTitle=@QuestionTitle
				  )
		BEGIN
			EXEC [dbo].[LocationSurveysQuestionLookup_Create] @SurveyId, @IsRatedQuestion, @QuestionNumber, @QuestionTitle, 1
		END
	END
END
GO


