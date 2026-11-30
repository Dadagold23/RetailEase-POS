SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[UserRefreshToken](
	[UserRefreshTokenId] [int] NOT NULL IDENTITY,
	[UserId] [uniqueidentifier] NOT NULL,
	[RefreshToken] [nvarchar](128) NULL,
	[RefreshTokenExpirationTime] [datetime] NULL
 CONSTRAINT [PK_UserRefreshToken] PRIMARY KEY CLUSTERED 
(
	[UserRefreshTokenId] ASC
)WITH (STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[UserRefreshToken]  WITH CHECK ADD  CONSTRAINT [FK_UserRefreshToken_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
GO

ALTER TABLE [dbo].[UserRefreshToken] CHECK CONSTRAINT [FK_UserRefreshToken_Users]
GO
