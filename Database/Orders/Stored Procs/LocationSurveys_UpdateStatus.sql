SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[LocationSurveys_UpdateStatus]
CREATE OR ALTER PROCEDURE [dbo].[LocationSurveys_UpdateStatus]
(
    @SurveyId uniqueidentifier,
    @IsEnabled bit,
    @SaveDate DateTime,
    @UserId uniqueidentifier
)
AS
BEGIN
    UPDATE [dbo].[LocationSurveys]
    SET [IsEnabled] = @IsEnabled,
        [SaveDate] = @SaveDate,
        [UserId] = @UserId
    WHERE [SurveyId] = @SurveyId
END