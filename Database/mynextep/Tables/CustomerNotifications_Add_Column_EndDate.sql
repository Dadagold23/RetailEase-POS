SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Add column EndDate to table [dbo].[CustomerNotifications]
IF NOT EXISTS (SELECT * FROM [dbo].[syscolumns] WHERE [id] = OBJECT_ID('CustomerNotifications') AND [name] = 'EndDate')
BEGIN
	ALTER TABLE [dbo].[CustomerNotifications] ADD EndDate [datetime] NOT NULL DEFAULT GETDATE()
END
ELSE
BEGIN
	PRINT 'Column [EndDate] exists in the table [dbo].[CustomerNotifications].'
END
GO