If not exists(Select 1 from INFORMATION_SCHEMA.columns where table_name = 'ThirdPartyMenuSyncSettings' and column_name = 'ShowPriceFlag')
ALTER TABLE dbo.ThirdPartyMenuSyncSettings
ADD
ShowPriceFlag BIT
go