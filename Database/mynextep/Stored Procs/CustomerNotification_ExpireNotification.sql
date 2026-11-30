SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[CustomerNotification_ExpireNotification]
CREATE OR ALTER PROCEDURE [dbo].[CustomerNotification_ExpireNotification]
(
    @notificationId int,
    @endDate DateTime
)
AS
BEGIN
    UPDATE dbo.CustomerNotifications
    SET IsExpired = 1,
		EndDate = @endDate
    WHERE NotificationId = @notificationId
END