SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Create table [CustomerNotificationLocations]
IF NOT EXISTS (SELECT * FROM [dbo].[sysobjects] WHERE [id] = OBJECT_ID(N'[dbo].[CustomerNotificationLocations]'))
BEGIN
	CREATE TABLE [dbo].[CustomerNotificationLocations](
		[CustomerNotificationId] [int] NOT NULL,
		[LocationId] [uniqueidentifier] NOT NULL
	) ON [PRIMARY]

	ALTER TABLE [dbo].[CustomerNotificationLocations]  WITH CHECK ADD  CONSTRAINT [FK_CustomerNotificationLocations_CustomerNotifications] FOREIGN KEY([CustomerNotificationId])
	REFERENCES [dbo].[CustomerNotifications] ([NotificationId])

	ALTER TABLE [dbo].[CustomerNotificationLocations] CHECK CONSTRAINT [FK_CustomerNotificationLocations_CustomerNotifications]

	ALTER TABLE [dbo].[CustomerNotificationLocations]  WITH CHECK ADD  CONSTRAINT [FK_CustomerNotificationLocations_Locations] FOREIGN KEY([LocationId])
	REFERENCES [dbo].[Locations] ([LocationId])

	ALTER TABLE [dbo].[CustomerNotificationLocations] CHECK CONSTRAINT [FK_CustomerNotificationLocations_Locations]
END
ELSE
BEGIN
	PRINT 'Table [dbo].[CustomerNotificationLocations] exists.'
END
GO