SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[LockingUnlockRequest_Create]
CREATE OR ALTER PROCEDURE [dbo].[LockingUnlockRequest_Create]
(
    @LockingId uniqueidentifier,
    @UnlockRequestUser nvarchar(100)
)
AS
BEGIN
    INSERT INTO [dbo].[LockingUnlockRequest]([LockingId], [UnlockRequestUser])
    VALUES(@LockingId, @UnlockRequestUser)
END
GO