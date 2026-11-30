SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[LocationMenuImages](
	[LocationId] [uniqueidentifier] NOT NULL,
	[ThemeId] varchar(50) NOT NULL,
	[PreviewInMobileApp] [bit] NULL,
	[ImagesXml] [xml] NULL,
	[SaveDate] [datetime] NULL,
	[UserId] [uniqueidentifier] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[LocationMenuImages] ADD  CONSTRAINT [DF_LocationMenuImages_ImagesXml]  DEFAULT ('<MENUIMAGES></MENUIMAGES>') FOR [ImagesXml]
GO

ALTER TABLE [dbo].[LocationMenuImages] ADD  CONSTRAINT [DF_LocationMenuImages_PreviewInMobileApp]  DEFAULT ((0)) FOR [PreviewInMobileApp]
GO

ALTER TABLE [dbo].[LocationMenuImages] ADD  CONSTRAINT [DF_LocationMenuImages_SaveDate]  DEFAULT (getdate()) FOR [SaveDate]
GO