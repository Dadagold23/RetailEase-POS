SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		FLEMOS 
-- Create date: 2022-06-29
-- Description:	Adds or Updates a record in the ThirdPartyMenuSyncSettings table
--
-- N. Luft 2-27-23 Added SyncImage column
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSync_AddSettings]
	@LocationId uniqueidentifier,
	@CompanyId uniqueidentifier,
	@SynchronizationType int,
	@EnableItemIntegration bit,
	@AllowNewItemsInMyNextep bit,
	@AutoPublish bit,
	@SyncPrices bit,
	@SyncItemOnOff bit,
	@SyncText bit,
	@SyncNutrition bit,
	@SyncImage bit,
	@EnableSchedule bit,
	@ScheduleJobId int,
	@LastChangedUserId uniqueidentifier
AS

	IF (EXISTS(SELECT * FROM dbo.ThirdPartyMenuSyncSettings WITH (UPDLOCK, HOLDLOCK) WHERE LocationId = @LocationId))
		BEGIN
			UPDATE dbo.ThirdPartyMenuSyncSettings
			SET [LocationId] = @LocationId,
				[CompanyId] = @CompanyId,
				[SynchronizationType] = @SynchronizationType,
				[EnableItemIntegration] = @EnableItemIntegration,
				[AllowNewItemsInMyNextep] = @AllowNewItemsInMyNextep,
				[AutoPublish] = @AutoPublish,
				[SyncPrices] = @SyncPrices,
				[SyncItemOnOff] = @SyncItemOnOff,
				[SyncText] = @SyncText,
				[SyncNutrition] = @SyncNutrition,
				[SyncImage] = @SyncImage,
				[EnableSchedule] = @EnableSchedule,
				[ScheduleJobId] = @ScheduleJobId,
				[LastChangedUserId] = @LastChangedUserId,
				[LastChangedDate] = GETDATE()
			WHERE LocationId = @LocationId
		END
	ELSE
		BEGIN
			INSERT INTO dbo.ThirdPartyMenuSyncSettings
						(LocationId,
						  CompanyId,
						  SynchronizationType,
						  EnableItemIntegration,
						  AllowNewItemsInMyNextep,
						  AutoPublish,
						  SyncPrices,
						  SyncItemOnOff,
						  SyncText,
						  SyncNutrition,
						  SyncImage,
						  EnableSchedule,
						  ScheduleJobId,
						  LastChangedUserId,
						  InsertDate)
				VALUES (@LocationId,
						  @CompanyId,
						  @SynchronizationType,
						  @EnableItemIntegration,
						  @AllowNewItemsInMyNextep,
						  @AutoPublish,
						  @SyncPrices,
						  @SyncItemOnOff,
						  @SyncText,
						  @SyncNutrition,
						  @SyncImage,
						  @EnableSchedule,
						  @ScheduleJobId,
						  @LastChangedUserId,
						  GETDATE())
		END