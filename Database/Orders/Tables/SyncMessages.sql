SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF NOT EXISTS (SELECT * FROM [dbo].[sysobjects] WHERE [id] = OBJECT_ID(N'[dbo].[SyncMessages]'))
BEGIN
CREATE TABLE [dbo].[SyncMessages](
	[SyncMessageId] [int] NOT NULL IDENTITY,
	[Message] [nvarchar](MAX) NOT NULL,
	[SyncMessageType] tinyint NOT NULL,
	[DateReceived] datetime NOT NULL,
	[DateProcessed] datetime NULL
	CONSTRAINT [PK_SyncMessages] PRIMARY KEY CLUSTERED 
		(
			[SyncMessageId] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	) ON [PRIMARY]
END
ELSE
BEGIN
	PRINT 'Table [dbo].[SyncMessages] exists.'
END
GO