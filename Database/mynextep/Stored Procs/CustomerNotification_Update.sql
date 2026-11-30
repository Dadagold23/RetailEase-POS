SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.CustomerNotification_Update
CREATE OR ALTER PROCEDURE [dbo].[CustomerNotification_Update]
(
    @startDate DateTime,
    @title varchar(100),
    @text varchar(500),
    @type varchar(15),
    @revenueCenters varchar(MAX),
    @canClose bit,
    @broadcastAll bit,
    @notificationId int,
	@companyId varchar(50),
	@endDate DateTime
)
AS
BEGIN
    UPDATE dbo.CustomerNotifications
    SET StartDate = @startDate,
        Title = @title,
        NotificationText = @text,
        NotificationType = @type,
        RevenueCenters = @revenueCenters,
        CanClose = @canClose,
        BroadcastAll = @broadcastAll,
		CompanyId = @companyId,
		EndDate = @endDate
    WHERE NotificationId = @notificationId

	DECLARE @Notification TABLE ([NotificationId] int)
	INSERT INTO @Notification VALUES(@notificationId)

	DELETE FROM  [dbo].[CustomerNotificationLocations]
	WHERE [CustomerNotificationId] = @notificationId

	INSERT INTO [dbo].[CustomerNotificationLocations]
	SELECT [NotificationId], [Item] FROM @Notification
	CROSS JOIN [dbo].[udfSplit](@revenueCenters, ',')
END