

-- =============================================
-- Author:		Joe Maslanka
-- Create date: 2009-01-23
-- Description:	returns true for each column where the saved copy does not match the actual data
--2009-10-26 JMM - removed templatesxml and menuboardtemplatesxml from the database
--2011-05-07 JMM - added ddmdXml and eosmenusXml. removed udfxml, mediaxml and systemxml since mynextep doesn't care about those for menu publishing
--2015-08-05 JMM - Added a parameter @locationMenuId 
--2022-07-06 JMM - updated varchar to nvarchar to support unicode
-- =============================================

--exec LocationMenuSaves_GetSavedCopyChanges 3324, '7FD35D44-D58D-4F60-9864-FADB35D4D032';
CREATE OR ALTER PROCEDURE [dbo].[LocationMenuSaves_GetSavedCopyChanges] 
	@LocationMenuId int,
	@LocationId uniqueidentifier
AS

	SELECT 
	CASE WHEN cast(c.menusXml as nvarchar(max)) = cast(a.menusXml as nvarchar(max)) THEN 0 ELSE 1 END AS menusXml
	,CASE WHEN cast(c.itemsXml.query('/ITEMS/ITEM') as nvarchar(max)) = cast(a.itemsXml.query('/ITEMS/ITEM') as nvarchar(max)) THEN 0 ELSE 1 END AS itemsXml
	,CASE WHEN cast(c.daypartsXml as nvarchar(max)) = cast(a.daypartsXml as nvarchar(max)) THEN 0 ELSE 1 END AS daypartsXml
	,CASE WHEN cast(c.menuboardsXml as nvarchar(max)) = '' OR cast(c.menuboardsXml as nvarchar(max)) = cast(a.menuboardsXml as nvarchar(max)) THEN 0 ELSE 1 END AS menuboardsXml
	,CASE WHEN cast(c.eosmenusXml as nvarchar(max)) = '' OR cast(c.eosmenusXml as nvarchar(max)) = cast(a.eosmenusXml as nvarchar(max)) THEN 0 ELSE 1 END AS eosmenusXml
	,CASE WHEN cast(c.ddmdXml as nvarchar(max)) = '' OR cast(c.ddmdXml as nvarchar(max)) = cast(a.ddmdXml as nvarchar(max)) THEN 0 ELSE 1 END AS ddmdXml
	FROM LocationMenus a
	JOIN  LocationMenuSaves c ON a.locationid = c.locationid
	WHERE a.locationid = @LocationId 
	AND c.LocationMenuId = @LocationMenuId

