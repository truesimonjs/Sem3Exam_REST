drop table if exists [dbo].PowerPrices
create table [PowerPrices]
(
[TimeDK] datetime,
[PriceArea] nvarchar (255),
[DayAheadPriceDKK] decimal
primary key (TimeDK, PriceArea)

)