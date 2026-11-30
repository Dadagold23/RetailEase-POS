SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc [dbo].[CustomerNotification_GetActiveNotifications]
-- The notifications that will be displayed shall be limited to 3 ( 1 for warning, 1 for critical, and 1 for important)
CREATE OR ALTER PROCEDURE [dbo].[CustomerNotification_GetActiveNotifications]
(
	@CompanyId varchar(50),
	@LocationId uniqueidentifier = NULL,
	@CurrentDate DateTime
)
AS
BEGIN
	SELECT t.*
	FROM
	(
		SELECT cn.*, ROW_NUMBER() OVER(PARTITION BY cn.NotificationType ORDER BY cn.StartDate DESC) AS new_index
		FROM [dbo].[CustomerNotifications] cn
		WHERE cn.CompanyId = @CompanyId
			AND cn.IsExpired = 0
			AND @currentDate BETWEEN cn.StartDate AND cn.EndDate
			AND cn.NotificationId in (SELECT [CustomerNotificationId] FROM [dbo].[CustomerNotificationLocations] WHERE LocationId = @LocationId)
	) AS t
	WHERE t.new_index = 1
END
GO