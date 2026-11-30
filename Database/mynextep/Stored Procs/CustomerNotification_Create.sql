SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc CustomerNotification_Create
CREATE OR ALTER PROCEDURE [dbo].[CustomerNotification_Create]
(
    @startDate DateTime,
    @title varchar(100),
    @text varchar(500),
    @type varchar(15),
    @revenueCenters varchar(MAX),
    @canClose bit,
    @broadcastAll bit,
	@companyId varchar(50),
	@endDate DateTime
)
AS
BEGIN
    INSERT INTO [dbo].[CustomerNotifications]
    VALUES(@companyId, @startDate, @title, @text, @type, @revenueCenters, @canClose, @broadcastAll, 0, @endDate)
	
	DECLARE @Notification TABLE ([NotificationId] int)
	INSERT INTO @Notification VALUES(@@IDENTITY)

	INSERT INTO [dbo].[CustomerNotificationLocations]
	SELECT [NotificationId], [Item] FROM  @Notification
	CROSS JOIN [dbo].[udfSplit](@revenueCenters, ',')
END
GO