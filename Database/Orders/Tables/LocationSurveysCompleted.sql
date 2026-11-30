/****** Object:  Table [dbo].[LocationSurveysCompleted]    Script Date: 1/13/2023 2:29:18 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[LocationSurveysCompleted](
	[CompletedSurveyId] [int] IDENTITY(1,1) NOT NULL,
	[SurveyId] [uniqueidentifier] NOT NULL,
	[LocationId] [uniqueidentifier] NOT NULL,
	[GuestAccountId] [int] NOT NULL,
	[DeviceType] [int] NOT NULL,
	[SurveySkipped] [bit] NOT NULL,
	[DateCompleted] [datetime] NOT NULL,
 CONSTRAINT [PK_LocationSurveysCompleted] PRIMARY KEY CLUSTERED 
(
	[CompletedSurveyId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[LocationSurveysCompleted] ADD  DEFAULT ((0)) FOR [SurveySkipped]
GO


