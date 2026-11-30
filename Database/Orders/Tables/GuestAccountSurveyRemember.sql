/****** Object:  Table [dbo].[GuestAccountSurveyRemember]    Script Date: 1/13/2023 2:26:45 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[GuestAccountSurveyRemember](
	[GuestAccountId] [int] NOT NULL,
	[SurveyId] [uniqueidentifier] NOT NULL,
	[InsertDate] [datetime] NOT NULL
) ON [PRIMARY]
GO


