drop table if exists [dbo].DailyPriceSummaries
create table [DailyPriceSummaries]
(
[Id] int,
[DailyAverage] decimal,
[CurrentPrice] decimal,
[Difference] decimal,
[Date] datetime
primary key (Id)

)