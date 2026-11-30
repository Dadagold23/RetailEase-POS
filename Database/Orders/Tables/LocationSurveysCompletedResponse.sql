/****** Object:  Table [dbo].[LocationSurveysCompletedResponse]    Script Date: 1/13/2023 3:52:19 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[LocationSurveysCompletedResponse](
	[CompletedSurveyResponseId] [int] IDENTITY(1,1) NOT NULL,
	[CompletedSurveyId] [int] NOT NULL,
	[IsRatedQuestion] [bit] NOT NULL,
	[QuestionNumber] [int] NOT NULL,
	[Rating] [int] NOT NULL,
	[Comments] [varchar](250) NULL,
 CONSTRAINT [PK_LocationSurveysCompletedResponse] PRIMARY KEY CLUSTERED 
(
	[CompletedSurveyResponseId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO


