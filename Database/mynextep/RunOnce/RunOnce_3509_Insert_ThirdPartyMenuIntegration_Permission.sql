USE [dev_mynextep]
GO

INSERT INTO [dbo].[Permission]
           ([PermissionId]
           ,[RoleId]
           ,[Description]
           ,[DisplayName]
           ,[AvailableRights])
     VALUES
           (623
           ,'17B0CFC2-B6AF-494A-AC4B-1AAB8B2EA337'
           ,'Allow Access to Third Party Menu Sync Options'
           ,'Third Party Menu Integration'
           ,1)
GO