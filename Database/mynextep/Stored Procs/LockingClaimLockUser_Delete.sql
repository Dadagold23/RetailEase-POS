SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[LockingClaimLockUser_Delete]
CREATE OR ALTER PROCEDURE [dbo].[LockingClaimLockUser_Delete]
(
    @LockingId uniqueidentifier
)
AS
BEGIN
	DELETE FROM  [dbo].[LockingClaimLockUser]
	WHERE [LockingId] = @LockingId
END
GO