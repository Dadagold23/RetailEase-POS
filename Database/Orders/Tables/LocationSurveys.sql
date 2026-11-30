SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Create table [LocationSurveys]
IF NOT EXISTS (SELECT * FROM [dbo].[sysobjects] WHERE [id] = OBJECT_ID(N'[dbo].[LocationSurveys]'))
BEGIN
	CREATE TABLE [dbo].[LocationSurveys](
	    [SurveyId] [uniqueidentifier] NOT NULL,
		[LocationId] [uniqueidentifier] NOT NULL,
		[SurveyName] [varchar](100) NOT NULL,
		[IsEnabled] [bit] NOT NULL,
		[ActiveOnKiosk] [bit] NOT NULL,
		[ActiveOnOnline] [bit] NOT NULL,
		[ActiveOnMobile] [bit] NOT NULL,
		[QuestionsForRatingXml] [xml] NULL,
		[QuestionsForFreeFormXml] [xml] NULL,
		[SaveDate] [datetime] NULL,
		[UserId] [uniqueidentifier] NULL,
		CONSTRAINT [PK_LocationSurveys] PRIMARY KEY CLUSTERED 
		(
			[SurveyId] ASC
		)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	) ON [PRIMARY]

	ALTER TABLE [dbo].[LocationSurveys]  WITH CHECK ADD CONSTRAINT [FK_LocationSurveys_Locations] FOREIGN KEY([LocationId])
	REFERENCES [dbo].[Location] ([LocationId])

	ALTER TABLE [dbo].[LocationSurveys] CHECK CONSTRAINT [FK_LocationSurveys_Locations]
END
ELSE
BEGIN
	PRINT 'Table [dbo].[LocationSurveys] exists.'
END
GO