SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ==========================================================
-- Author:		J. LeBlanc 
-- Create date: 2022-09-12
-- Description:	Updates the reference id field in ScheduleJob
-- ==========================================================
CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSync_UpdateReferenceId]
	@ScheduleJobId int,	
	@ThirdPartyMenuSyncSettingsId int
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	UPDATE dbo.ScheduleJob SET
		ReferenceId = @ThirdPartyMenuSyncSettingsId,
	    LastChangedDate = GETDATE()
	WHERE ScheduleJobId = @ScheduleJobId
END
