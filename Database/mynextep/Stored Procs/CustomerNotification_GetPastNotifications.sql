SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[CustomerNotification_GetPastNotifications]
CREATE OR ALTER PROCEDURE [dbo].[CustomerNotification_GetPastNotifications]
(
	@CompanyId varchar(50),
	@LocationId uniqueidentifier = NULL,
	@CurrentDate DateTime
)
AS
BEGIN
	SELECT cn.*
	FROM [dbo].[CustomerNotifications] cn
	WHERE cn.CompanyId = @CompanyId
	AND cn.EndDate < @CurrentDate
	AND cn.NotificationId in (SELECT [CustomerNotificationId] FROM [dbo].[CustomerNotificationLocations] WHERE LocationId = @LocationId)
	ORDER BY cn.StartDate DESC
END
GO