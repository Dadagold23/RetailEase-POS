SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[SystemManagementPublishLog_UpdateCompleteStatus]
CREATE OR ALTER PROCEDURE [dbo].[SystemManagementPublishLog_UpdateCompleteStatus]
(
    @LocationId uniqueidentifier,
    @IsPublishComplete bit
)
AS
BEGIN
    UPDATE [dbo].[SystemManagementPublishLog]
    SET [IsPublishComplete] = @IsPublishComplete
    WHERE [LocationId] = @LocationId
END