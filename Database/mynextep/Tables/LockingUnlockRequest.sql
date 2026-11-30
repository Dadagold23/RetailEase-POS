SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Create table [LockingUnlockRequest]
IF NOT EXISTS (SELECT * FROM [dbo].[sysobjects] WHERE [id] = OBJECT_ID(N'[dbo].[LockingUnlockRequest]'))
BEGIN
	CREATE TABLE [dbo].[LockingUnlockRequest](
		[LockingId] uniqueidentifier unique NOT NULL,
		[UnlockRequestUser] nvarchar(100) NOT NULL,
		[InsertTime] datetime default GetDate()
	) ON [PRIMARY]
END
ELSE
BEGIN
	PRINT 'Table [dbo].[LockingUnlockRequest] exists.'
END
GO