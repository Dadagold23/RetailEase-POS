SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[LocationMenuImages_Save] 
	@locationId uniqueidentifier,
	@themeId varchar(50),
	@previewInMobileApp bit,
	@previewInOnlineOrdering bit,
	@imagesXml xml,
	@userId uniqueidentifier
AS

	IF (EXISTS (SELECT * FROM [dbo].[LocationMenuImages] WITH ( UPDLOCK, HOLDLOCK ) WHERE [LocationId] = @locationId and [ThemeId] = @themeId))
		BEGIN	
			UPDATE [dbo].[LocationMenuImages]
			SET [PreviewInMobileApp] = @previewInMobileApp,
				[PreviewInOnlineOrdering] = @previewInOnlineOrdering,
			    [ImagesXml] = @imagesXml,
				[UserId] = @userId,
				[SaveDate] = getdate()
			WHERE [LocationId] = @locationId and [ThemeId] = @themeId
		END
	ELSE
		BEGIN
			INSERT INTO [dbo].[LocationMenuImages] 
			VALUES(@locationId, @themeId, @previewInMobileApp, @imagesXml, getdate(), @userId, @previewInOnlineOrdering)
		END
GO