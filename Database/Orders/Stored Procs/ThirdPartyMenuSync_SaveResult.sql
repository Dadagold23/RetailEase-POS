SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSync_SaveResult] (
@ThirdPartyMenuSyncRunId INT,
@CompletionDate DATETIME,
@Result INT
) 

AS 
BEGIN
	UPDATE dbo.ThirdPartyMenuSyncRun 
	SET CompletionDate = @CompletionDate,
		Result = @Result
	WHERE ThirdPartyMenuSyncRunId = @ThirdPartyMenuSyncRunId
END
GO