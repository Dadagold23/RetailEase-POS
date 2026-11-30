SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Create table [LockingClaimLockUser]
IF NOT EXISTS (SELECT * FROM [dbo].[sysobjects] WHERE [id] = OBJECT_ID(N'[dbo].[LockingClaimLockUser]'))
BEGIN
	CREATE TABLE [dbo].[LockingClaimLockUser](
		[LockingId] [uniqueidentifier] NOT NULL UNIQUE,
		[UserId] [uniqueidentifier] NOT NULL
	) ON [PRIMARY]
END
ELSE
BEGIN
	PRINT 'Table [dbo].[LockingClaimLockUser] exists.'
END
GO