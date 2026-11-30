IF NOT EXISTS(SELECT 1 FROM sys.columns WHERE Name = N'SyncImage' AND Object_Id = Object_Id(N'dbo.ThirdPartyMenuSyncSettings'))
BEGIN
	ALTER TABLE [dbo].[ThirdPartyMenuSyncSettings] ADD SyncImage BIT NOT NULL DEFAULT (0)
END