/****** Object:  Table [dbo].[LocationSurveysQuestionLookup]    Script Date: 1/13/2023 3:53:41 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[LocationSurveysQuestionLookup](
	[SurveyQuestionLookupId] [int] IDENTITY(1,1) NOT NULL,
	[SurveyId] [uniqueidentifier] NOT NULL,
	[IsRatedQuestion] [bit] NOT NULL,
	[QuestionNumber] [int] NOT NULL,
	[QuestionTitle] [varchar](250) NOT NULL,
	[ModifiedVersion] [bit] NOT NULL,
	[DateCreated] [datetime] NOT NULL,
 CONSTRAINT [PK_LocationSurveysQuestionLookup] PRIMARY KEY CLUSTERED 
(
	[SurveyQuestionLookupId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[LocationSurveysQuestionLookup] ADD  DEFAULT ((0)) FOR [ModifiedVersion]
GO


