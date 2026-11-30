SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--2022-06-27 NL - Add procedure to retrieve UserRefreshToken record
CREATE OR ALTER PROCEDURE [dbo].[UserRefreshToken_Save]
	@UserId uniqueidentifier,
	@RefreshToken nvarchar(128),
	@RefreshTokenExpirationTime datetime
AS
BEGIN
	SET NOCOUNT ON;

	MERGE INTO UserRefreshToken URT
	USING (
		SELECT @UserId AS UserId, @RefreshToken AS RefreshToken, @RefreshTokenExpirationTime AS RefreshTokenExpirationTime
	) R
	ON R.UserId = URT.UserId
	WHEN MATCHED THEN
		UPDATE SET URT.RefreshToken = R.RefreshToken, URT.RefreshTokenExpirationTime = R.RefreshTokenExpirationTime
	WHEN NOT MATCHED THEN
		INSERT (UserId, RefreshToken, RefreshTokenExpirationTime)
		VALUES (R.UserId, R.RefreshToken, R.RefreshTokenExpirationTime)
	;
END