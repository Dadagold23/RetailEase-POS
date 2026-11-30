SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- ========================================================
-- Author:		J. LeBlanc 
-- Create date: 2022-09-12
-- Description:	Gets the location from the sync settings id
-- ========================================================
CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSync_GetLocation]	
	@ThirdPartyMenuSyncSettingsId int,
	@LocationId uniqueidentifier output
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SET	@LocationId = 
	(SELECT LocationId 
	FROM ThirdPartyMenuSyncSettings 
	WHERE ThirdPartyMenuSyncSettingsID = @ThirdPartyMenuSyncSettingsId)
END
