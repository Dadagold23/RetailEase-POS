CREATE TABLE dbo.ThirdPartyMenuSyncSettings
(
    ThirdPartyMenuSyncSettingsId int NOT NULL IDENTITY primary key,
    LocationId uniqueidentifier NOT NULL,
	CompanyId uniqueidentifier NOT NULL,
	SynchronizationType int NOT NULL,
	EnableItemIntegration bit NOT NULL,
	AllowNewItemsInMyNextep bit NOT NULL,
	AutoPublish bit NOT NULL,
	SyncPrices bit NOT NULL,
	SyncItemOnOff bit NOT NULL,	
	SyncText bit NOT NULL,
	SyncNutrition bit NOT NULL,
	EnableSchedule bit NOT NULL,
	ScheduleJobId int NULL,
	LastChangedUserId uniqueidentifier NOT NULL,
	InsertDate datetime NOT NULL,
	LastChangedDate datetime NULL
);

CREATE TABLE dbo.ThirdPartyMenuSyncRun
(
	ThirdPartyMenuSyncRunId int NOT NULL IDENTITY primary key,
	ThirdPartyMenuSyncSettingsId int FOREIGN KEY REFERENCES dbo.ThirdPartyMenuSyncSettings (ThirdPartyMenuSyncSettingsId),
	UserId uniqueidentifier NULL,
	InsertDate datetime NOT NULL,
	CompletionDate datetime NULL,
	ScheduledJobResultId int NULL,
	Source int NOT NULL,
	Result int NULL
);


CREATE TABLE dbo.ThirdPartyMenuSyncRunResults
(
	ThirdPartyMenuSyncRunResultsId int NOT NULL IDENTITY primary key,
	ThirdPartyMenuSyncRunId int FOREIGN KEY REFERENCES dbo.ThirdPartyMenuSyncRun (ThirdPartyMenuSyncRunId),
	FieldType int NOT NULL,
	OriginalValue NVARCHAR(1024) NULL,
	NewValue NVARCHAR(1024) NULL,
	POSID NVARCHAR(128) NULL
);