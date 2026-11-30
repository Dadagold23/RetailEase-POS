-- =============================================
-- Author:		Don Swope
-- Create date: 2017-02-11
-- Description: Gets GuestAccountLocalId from AccountNumber and LocalTypeName
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[GuestAccountLocal_GetByAccountAndType]
	@AccountNumber varchar(128),
	@typeName varchar(128),
	@GuestAccountLocalUsageType int = 2,
	@GuestAccountLocalId int output
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
SET @GuestAccountLocalId = (SELECT gal.GuestAccountLocalId
  FROM [dbo].[GuestAccountLocal] gal
  JOIN	GuestAccountLocalType galt ON gal.LocalTypeId = galt.LocalTypeId
  WHERE gal.AccountNumber = @AccountNumber 
  and
	galt.Name = @typeName 
	and galt.UsageType = @GuestAccountLocalUsageType
	and gal.Status <> 2)
END
