SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[OrderProcess_GetAllOrderProcessByCompanyIdAndLocationIds]
    @companyId uniqueidentifier,
    @themeId uniqueidentifier = NULL,
    @locationIds IDListType  READONLY
AS

BEGIN

WITH CTEGetAllOrderProcessByCompanyId
AS
(
SELECT op.[Name],
    '' AS 'ThemeName',
    op.OrderProcessId,
    op.IsSavedCopy,
    op2.[Name] AS 'Parent',
    IIF(
        op.CompanyId = @companyId
        AND op.IsSavedCopy = 0
        AND op.IsAbstract = 1
        AND opl.PendingChange = 1,
        1,
        0
    ) AS 'PendingChanges',
    opSaved.OrderProcessId AS 'SavedOrderProcessId',
    op.ParentOrderProcessId,
    opl.LocationId
FROM OrderProcess op
    LEFT JOIN OrderProcess op2 ON op.ParentOrderProcessId = op2.OrderProcessId
    LEFT JOIN OrderProcess opSaved ON opSaved.IsAbstract = 1
    AND opsaved.IsSavedCopy = 1
    AND ISNULL(
        opSaved.ParentOrderProcessId,
        '00000000-0000-0000-0000-000000000000'
    ) = ISNULL(
        op.ParentOrderProcessId,
        '00000000-0000-0000-0000-000000000000'
    )
    AND opSaved.CompanyId = op.CompanyId
    AND opSaved.ThemeId = op.ThemeId
    AND opSaved.[Name] = op.[Name]
    LEFT JOIN OrderProcessLocations opl ON opl.OrderProcessId = op.OrderProcessId
WHERE op.CompanyId = @companyId
    AND op.IsSavedCopy = 0
    AND op.IsAbstract = 1 --AND (@themeId is NULL OR op.ThemeId = @themeId)
    AND (opl.LocationId IS NULL OR op.OrderProcessId IN (SELECT OrderProcessId FROM OrderProcessLocations WHERE LocationId IN (SELECT ID FROM @locationIds)))
)
    
SELECT DISTINCT c.[Name],
    c.ThemeName,
    c.OrderProcessId,
    c.IsSavedCopy,
    c.Parent,
    x.PendingChanges,
    c.SavedOrderProcessId,
    c.ParentOrderProcessId,
    x.[LocationCount]
FROM CTEGetAllOrderProcessByCompanyId c
    Left JOIN (
        SELECT OrderProcessId,
            COUNT(LocationId) AS [LocationCount],
			MAX(PendingChanges) as [PendingChanges]
        FROM CTEGetAllOrderProcessByCompanyId
        GROUP BY OrderProcessId
    ) x ON c.OrderProcessId = x.OrderProcessId
ORDER BY ThemeName

END