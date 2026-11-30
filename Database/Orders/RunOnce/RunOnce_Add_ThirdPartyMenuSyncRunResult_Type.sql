IF NOT EXISTS (SELECT 1 FROM sys. types WHERE NAME = 'ThirdPartyMenuSyncRunResultType')
CREATE TYPE [dbo].[ThirdPartyMenuSyncRunResultType] AS TABLE
(
	ThirdPartyMenuSyncRunId INT NOT NULL,
	FieldType INT NOT NULL,
	OriginalValue NVARCHAR(1024),
	NewValue NVARCHAR(1024),
	POSID NVARCHAR(128)
);