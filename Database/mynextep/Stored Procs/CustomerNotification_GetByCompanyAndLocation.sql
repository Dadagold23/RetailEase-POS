SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc [dbo].[CustomerNotification_GetByCompanyAndLocation]
CREATE OR ALTER PROCEDURE [dbo].[CustomerNotification_GetByCompanyAndLocation]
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
	AND cn.IsExpired = 0
	AND (@currentDate BETWEEN cn.StartDate AND cn.EndDate OR cn.StartDate > @currentDate)
	AND cn.NotificationId in (SELECT [CustomerNotificationId] FROM [dbo].[CustomerNotificationLocations] WHERE LocationId = @LocationId)
	ORDER BY cn.StartDate DESC
END
GO