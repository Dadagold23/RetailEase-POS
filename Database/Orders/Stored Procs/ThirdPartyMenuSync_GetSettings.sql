SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Felipe Lemos
-- Create date: June 29, 2022
-- Description:	Retrieve Third Party Menu Sync Settings
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSync_GetSettings] 
	@CompanyId uniqueidentifier,	
	@LocationId uniqueidentifier
AS
BEGIN
    SELECT * FROM  
	dbo.ThirdPartyMenuSyncSettings 
	WHERE CompanyId = @CompanyId 
	AND LocationId = @LocationId
END