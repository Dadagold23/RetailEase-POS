SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[CustomerNotification_Delete]
CREATE OR ALTER PROCEDURE [dbo].[CustomerNotification_Delete]
(
    @notificationId int
)
AS
BEGIN
	BEGIN TRANSACTION

	DELETE FROM  [dbo].[CustomerNotificationLocations]
	WHERE [CustomerNotificationId] = @notificationId

    DELETE FROM [dbo].[CustomerNotifications]
    WHERE [NotificationId] = @notificationId

	IF @@ERROR <> 0
	BEGIN
		ROLLBACK TRANSACTION
	END
	ELSE
	BEGIN
		COMMIT TRANSACTION
	END
END