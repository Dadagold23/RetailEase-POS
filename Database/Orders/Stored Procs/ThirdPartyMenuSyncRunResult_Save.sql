SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		N. Luft
-- Create date: 8-19-2022
-- Description:	Adds records to ThirdPartyMenuSyncRunResult table
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[ThirdPartyMenuSyncRunResult_Save]
	@Results ThirdPartyMenuSyncRunResultType READONLY
AS

BEGIN
	INSERT INTO ThirdPartyMenuSyncRunResults (ThirdPartyMenuSyncRunId, FieldType, OriginalValue, NewValue, POSID)
	SELECT ThirdPartyMenuSyncRunId, FieldType, OriginalValue, NewValue, POSID
	FROM @Results
END