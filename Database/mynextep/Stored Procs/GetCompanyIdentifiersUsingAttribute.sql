SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		J.LeBlanc/N.Luft
-- Create date: 10/18/22 
-- Description:	
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[GetCompanyIdentifiersUsingAttribute] 	
	
AS
BEGIN
	SELECT C.CompanyIdentifier, L.[Name], L.LocationIdentifier as LocationNumber, L.IsApproved
	FROM LocationAttribute LA
	JOIN Locations L ON L.LocationId = LA.LocationId
	JOIN Company C ON C.CompanyId = L.CompanyId
	WHERE LA.[Name] = 'CompassDataSharing' AND LA.[Value] = 'true'
END