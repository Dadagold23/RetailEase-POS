SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		N.Luft
-- Create date: 2023-03-16
-- Description:	Used to save MENUDATA value used for Xenial specific rendering.
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[LocationMenus_SaveLocationMenuData]   
 @LocationId uniqueidentifier,  
 @menusXml xml,  
 @UserId uniqueidentifier = null,  
 @AuditHeaderId uniqueidentifier = null

AS  
 UPDATE dbo.LocationMenus  
 SET [menusXml] = @menusXml,  
     [SaveDate] = GETDATE(),  
     UserId = @UserId,  
     LastPublishAuditHeaderId = @AuditHeaderId  
 WHERE LocationId = @LocationId  

 UPDATE dbo.LocationMenuSaves
 SET [menusXml] = @menusXml,
     [SaveDate] = GETDATE()
 WHERE LocationId = @LocationId