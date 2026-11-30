SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[LockingUnlockRequest_Delete]
CREATE OR ALTER PROCEDURE [dbo].[LockingUnlockRequest_Delete]
(
    @LockingId uniqueidentifier
)
AS
BEGIN
	DELETE FROM  [dbo].[LockingUnlockRequest]
	WHERE [LockingId] = @LockingId OR [InsertTime] < DATEADD(MI,-1,GETDATE())
END
GO