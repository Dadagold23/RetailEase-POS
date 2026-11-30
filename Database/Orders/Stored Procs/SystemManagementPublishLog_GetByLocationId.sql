SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc dbo.[SystemManagementPublishLog_GetByLocationId]
CREATE OR ALTER PROCEDURE [dbo].[SystemManagementPublishLog_GetByLocationId]
(
    @LocationId uniqueidentifier
)
AS
BEGIN
    SELECT *
	FROM [dbo].[SystemManagementPublishLog]
    WHERE [LocationId] = @LocationId
END