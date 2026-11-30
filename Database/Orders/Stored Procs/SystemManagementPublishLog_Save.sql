SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Create or Alter Stored Proc SystemManagementPublishLog_Save
CREATE OR ALTER PROCEDURE [dbo].[SystemManagementPublishLog_Save]
(
    @LocationId uniqueidentifier,
    @PublishId uniqueidentifier,
    @RestartTm bit,
    @SchedulePublishDate datetime,
    @PublishNotes varchar(1000),
    @CreatedUser varchar(50)
)
AS
BEGIN
	IF (EXISTS (SELECT * FROM [dbo].[SystemManagementPublishLog] WITH ( UPDLOCK, HOLDLOCK ) WHERE [LocationId] = @LocationId))
		UPDATE [dbo].[SystemManagementPublishLog]
		SET [PublishId] = @PublishId,
			[RestartTm] = @RestartTm,
			[SchedulePublishDate] = @SchedulePublishDate,
			[PublishNotes] = @PublishNotes,
			[IsPublishComplete] = 0,
			[CreatedDate] = GETDATE(),
			[CreatedUser] = @CreatedUser,
			[LastChangedDate] = NULL,
			[LastChangedUser] = NULL
		WHERE [LocationId] = @LocationId
	ELSE
		INSERT INTO [dbo].[SystemManagementPublishLog] ([LocationId],[PublishId],[RestartTm],[SchedulePublishDate],[PublishNotes],[IsPublishComplete],[CreatedDate],[CreatedUser])
		VALUES(@LocationId, @PublishId, @RestartTm, @SchedulePublishDate, @PublishNotes, 0, GETDATE(), @CreatedUser)
END
GO