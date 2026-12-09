drop table if exists [dbo].PowerPrices
create table [PowerPrices]
(
[TimeDK] datetime Primary KEY,
[PriceArea] nvarchar (255),
[DayAheadPriceDKK] decimal


)