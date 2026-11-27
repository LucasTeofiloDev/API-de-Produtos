CREATE TABLE dbo.product (
  [id] bigint NOT NULL IDENTITY,
  [name] varchar(80) NOT NULL,
  [price] decimal NOT NULL,
  [category] varchar(100) NOT NULL,
  PRIMARY KEY ([id])
)



