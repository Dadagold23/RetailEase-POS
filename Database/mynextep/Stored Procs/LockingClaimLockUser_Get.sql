SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc [dbo].[LockingClaimLockUser_Get]
CREATE OR ALTER PROCEDURE [dbo].[LockingClaimLockUser_Get]
(
	@LockingId uniqueidentifier = NULL
)
AS
BEGIN
	SELECT lcu.*, u.UserName
	FROM [dbo].[LockingClaimLockUser] lcu
	LEFT JOIN [dbo].[Users] u ON lcu.UserId = u.UserId
	WHERE lcu.LockingId = @LockingId
END
GO