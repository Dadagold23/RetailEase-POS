SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:      Clyde Gao
-- Create Date: 22/02/2023
-- Description: Gets all dietary for a guest account
-- =============================================
CREATE OR ALTER   PROCEDURE [dbo].[GuestAccount_GetDietary]
(
    @GuestAccountId int
)
AS
BEGIN
    SET NOCOUNT ON

    SELECT Dietary
	FROM GuestAccountDietary
	Where GuestAccountId = @GuestAccountId
END
