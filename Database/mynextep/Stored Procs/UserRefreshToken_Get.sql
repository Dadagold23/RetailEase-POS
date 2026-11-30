SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--2022-06-27 NL - Add procedure to retrieve UserRefreshToken record
CREATE OR ALTER PROCEDURE [dbo].[UserRefreshToken_Get]
	@UserId uniqueidentifier
AS
BEGIN
	SET NOCOUNT ON;

	SELECT RefreshToken, RefreshTokenExpirationTime
	FROM dbo.UserRefreshToken
	WHERE UserId = @UserId

END