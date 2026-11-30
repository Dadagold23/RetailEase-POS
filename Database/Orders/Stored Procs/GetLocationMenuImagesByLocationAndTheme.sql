SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[GetLocationMenuImagesByLocationAndTheme]
	@locationId uniqueidentifier,
	@themeId varchar(50)
AS
	SELECT top 1 [LocationId], [ThemeId], [PreviewInMobileApp], [PreviewInOnlineOrdering], [ImagesXml], [SaveDate], [UserId] FROM [dbo].[LocationMenuImages]
		WHERE LocationId = @locationId and ThemeId = @themeId
RETURN
GO