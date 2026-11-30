/****** Object:  StoredProcedure [dbo].[ThirdPartyMenuSyncRun_GetDetails]    Script Date: 5/26/2023 8:19:07 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Alice Griffin
-- Create date: August 18, 2022
-- Description:	Retrieve ThirdPartyMenuSyncRun history details
-- Modified on: October 4, 2022 by J. LeBlanc
-- N. Luft 1-30-23 Added UPC field type to case statement.
-- N. Luft 3-13-23 Added Button Image field type.
-- M. Grady 5-25-23 Added Recipe Item Id field type.
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSyncRun_GetDetails] 	
	@RunId int
AS
BEGIN
	SELECT  RR.ThirdPartyMenuSyncRunId as runId,
			RR.ThirdPartyMenuSyncRunResultsId as runResultsId,
			CASE WHEN RR.FieldType = 9 AND TRIM(ISNULL(RR.OriginalValue,'')) != '' THEN FORMAT(CAST(RR.OriginalValue AS float), 'N')
			ELSE RR.OriginalValue END as originalValue,
			CASE WHEN RR.FieldType = 9 AND TRIM(ISNULL(RR.NewValue,'')) != '' THEN FORMAT(CAST(RR.NewValue AS float), 'N')
			ELSE RR.NewValue END as newValue,
			CASE WHEN RR.FieldType = 1 THEN 'ButtonText'
			WHEN RR.FieldType = 2 THEN 'Description'
			WHEN RR.FieldType = 3 THEN 'Kitchen Text'
			WHEN RR.FieldType = 4 THEN 'Menu Board Description'
			WHEN RR.FieldType = 5 THEN 'Menu Board Text'
			WHEN RR.FieldType = 6 THEN 'POS Text'
			WHEN RR.FieldType = 7 THEN 'Receipt Text'
			WHEN RR.FieldType = 8 THEN 'Is Enabled'
			WHEN RR.FieldType = 9 THEN 'Item Price'
			WHEN RR.FieldType = 10 THEN 'Undefined'
			WHEN RR.FieldType = 11 THEN 'Item Type'
			WHEN RR.FieldType = 12 THEN 'Calories Per Serving'
			WHEN RR.FieldType = 13 THEN 'Cholesterol' 
			WHEN RR.FieldType = 14 THEN 'Fiber'
			WHEN RR.FieldType = 15 THEN 'Protein'
			WHEN RR.FieldType = 16 THEN 'Saturated Fat'
			WHEN RR.FieldType = 17 THEN 'Serving Size'
			WHEN RR.FieldType = 18 THEN 'Sodium'
			WHEN RR.FieldType = 19 THEN 'Sugar'
			WHEN RR.FieldType = 20 THEN 'Total Carbohydrates'
			WHEN RR.FieldType = 21 THEN 'Total Fat'
			WHEN RR.FieldType = 22 THEN 'Trans Fat'
			WHEN RR.FieldType = 23 THEN 'Wellness' 
			WHEN RR.FieldType = 24 THEN 'UPC'
			WHEN RR.FieldType = 25 THEN 'Button Image'
			WHEN RR.FieldType = 26 THEN 'Recipe Item Id' END
			as fieldType,
			RR.POSID as posId,
			M.ButtonText as item
	FROM  
	[dbo].[ThirdPartyMenuSyncRunResults] RR
	JOIN ThirdPartyMenuSyncRun TR ON RR.ThirdPartyMenuSyncRunId = TR.ThirdPartyMenuSyncRunId 
	JOIN ThirdPartyMenuSyncSettings TS on TS.ThirdPartyMenuSyncSettingsId = TR.ThirdPartyMenuSyncSettingsId
	JOIN MenuItemsView M ON M.LocationId = TS.LocationId AND M.POSID = RR.POSID
	WHERE RR.ThirdPartyMenuSyncRunId = @RunId
END
GO


