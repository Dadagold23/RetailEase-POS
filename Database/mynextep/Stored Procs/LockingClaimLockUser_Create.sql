SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc LockingClaimLockUser_Create
CREATE OR ALTER PROCEDURE [dbo].[LockingClaimLockUser_Create]
(
    @LockingId uniqueidentifier,
    @UserId uniqueidentifier
)
AS
BEGIN
    INSERT INTO [dbo].[LockingClaimLockUser]
    VALUES(@LockingId, @UserId)
END
GO