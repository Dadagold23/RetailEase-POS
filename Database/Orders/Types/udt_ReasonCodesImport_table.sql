/****** Object:  UserDefinedTableType [dbo].[udt_ReasonCodesImport_table]    Script Date: 11/12/2022 12:28:11 PM ******/
-- =============================================
-- Author:      Clyde Gao
-- Create Date: 16/11/2022
-- Description: Use to import reasoncode batch data

-- =============================================
CREATE TYPE [dbo].[udt_ReasonCodesImport_table] AS TABLE(
	[LocalTypeId] [INT] NOT NULL,
	[Code] [varchar](50) NOT NULL,
	[Text] [varchar](256) NOT NULL,
	[UserId] [UNIQUEIDENTIFIER] NOT NULL
)
GO



