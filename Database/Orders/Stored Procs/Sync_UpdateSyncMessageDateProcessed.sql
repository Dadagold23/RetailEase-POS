SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.LocationSurveys_Update
CREATE OR ALTER PROCEDURE [dbo].[Sync_UpdateSyncMessageDateProcessed]
(
    @SyncMessageId int
)
AS
BEGIN
    UPDATE [dbo].[SyncMessages]
    SET DateProcessed = GETDATE()
    WHERE SyncMessageId = @SyncMessageId
END