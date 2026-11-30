SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Create table [SystemManagementPublishLog]
IF NOT EXISTS (SELECT * FROM [dbo].[sysobjects] WHERE [id] = OBJECT_ID(N'[dbo].[SystemManagementPublishLog]'))
BEGIN
	CREATE TABLE [dbo].[SystemManagementPublishLog](
		[LocationId] [uniqueidentifier] NOT NULL,
		[PublishId] [uniqueidentifier] NOT NULL,
		[RestartTm] [bit] NOT NULL,
		[IsPublishComplete] [bit] NOT NULL,
		[SchedulePublishDate] [datetime] NULL,
		[PublishNotes] [varchar](1000) NULL,
		[CreatedDate] [datetime] NULL,
		[CreatedUser] [varchar](50) NULL,
		[LastChangedDate] [datetime] NULL,
		[LastChangedUser] [varchar](50) NULL
	) ON [PRIMARY]
END
ELSE
BEGIN
	PRINT 'Table [dbo].[SystemManagementPublishLog] exists.'
END
GO