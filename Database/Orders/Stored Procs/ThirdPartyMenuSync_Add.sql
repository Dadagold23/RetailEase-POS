SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSync_Add] (
@ThirdPartyMenuSyncSettingsId INT,
@Source INT,
@InsertDate DATETIME,
@UserId UNIQUEIDENTIFIER = NULL,
@ThirdPartyMenuSyncRunId INT OUTPUT
) 

AS 
BEGIN
   INSERT INTO dbo.ThirdPartyMenuSyncRun(
	   ThirdPartyMenuSyncSettingsId,
	   UserId,
	   InsertDate,
	   [Source]
   )
   VALUES (
	   @ThirdPartyMenuSyncSettingsId,
	   @UserId,
	   @InsertDate,
	   @Source
   )
   SET @ThirdPartyMenuSyncRunId = SCOPE_IDENTITY()
END
GO