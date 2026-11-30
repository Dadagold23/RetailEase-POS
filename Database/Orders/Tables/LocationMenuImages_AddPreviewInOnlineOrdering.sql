ALTER TABLE [dbo].[LocationMenuImages]
	ADD PreviewInOnlineOrdering BIT 
	CONSTRAINT DF_LocationMenuImages_PreviewInOnlineOrdering DEFAULT 0 WITH VALUES