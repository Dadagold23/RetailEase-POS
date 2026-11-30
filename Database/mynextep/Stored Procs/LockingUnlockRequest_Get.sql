SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc [dbo].[LockingUnlockRequest_Get]
CREATE OR ALTER PROCEDURE [dbo].[LockingUnlockRequest_Get]
(
	@LockingId uniqueidentifier = NULL
)
AS
BEGIN
	SELECT [UnlockRequestUser]
	FROM [dbo].[LockingUnlockRequest]
	WHERE [LockingId] = @LockingId
END
GO