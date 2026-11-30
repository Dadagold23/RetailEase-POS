SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
  
CREATE OR ALTER    PROCEDURE [dbo].[CalculateTotals_GetXMLs]  
--          
-- =============================================        
-- Author:  Ash        
-- Create date: June 3, 2022        
-- Description: API Optimization_based ... to return subset of ItemsXML.. for faster processing       
-- =============================================        
 @LocationId uniqueidentifier  ,       
 @posids PosidList  Readonly      
AS        
        
SET NOCOUNT ON       
BEGIN        
  
-- check for the rowcount  
  
Declare  @str varchar(max) = '', @strSelect varchar(max) = ''  
Select @str = @str + '@posid="' + posid +  '" or '  From @posids  
  
Select @str = Substring(@str,1, len(@str) - 3)  
Set @strSelect = 'Select lm.daypartsXml, itemsXml=  
 [itemsXml].query(''<ITEMS>{/ITEMS/ITEM[' +@str + ']}</ITEMS>'')  
from  LocationMenus lm   
 WHERE lm.IsActive = 1  
 AND lm.LocationId = ''' + cast(@LocationId as varchar(50)) + ''''  
   
--Select @strSelect  
Exec(@strSelect)   
  
  
 END  
