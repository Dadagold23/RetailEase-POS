IF NOT EXISTS (SELECT 1 FROM sys. types WHERE name = 'PosidList')
Create Type PosidList as Table
(
posid Varchar(50) NOT NULL
);