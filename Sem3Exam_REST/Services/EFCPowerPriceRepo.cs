using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Sem3Exam_REST.Models;

namespace Sem3Exam_REST.Services
{
    public class EFCPowerPriceRepo
    {
        static HttpClient client = new();
        public EFCPowerPriceRepo()
        {
            client.BaseAddress = new Uri("https://api.energidataservice.dk/");
        }
        public virtual DateTime SavePrice(PowerPrice entity)
        {
            using simonjs_dk_db_PrimaryContext context = new();
            DbSet<PowerPrice> dbSet = context.Set<PowerPrice>();
            PowerPrice unit = dbSet.Find(entity.TimeDK, entity.PriceArea);
            if(unit == null)
            {
                dbSet.Add(entity);
            } 
            else
            {
                unit.DayAheadPriceDKK = entity.DayAheadPriceDKK;
            }
            
            int changes = context.SaveChanges();
            return entity.TimeDK;

        }
        public virtual List<PowerPrice> Read(DateTime day, string area)
        {
           

            using simonjs_dk_db_PrimaryContext context = new();
            IQueryable<PowerPrice> query = context.Set<PowerPrice>();
            List<PowerPrice> prices = query.ToList();

            List<PowerPrice> sortedList = prices.Where(price => price.TimeDK.Date == day.Date && price.PriceArea == area).ToList();
           if (sortedList.Count() == 0)
            {
                Console.WriteLine("didn't find in our database, checking public api");
                 prices = GetFromApi(day).Result.ToList<PowerPrice>();
                sortedList = prices.Where(price => price.TimeDK.Date == day.Date && price.PriceArea == area).ToList();
              Task.Run( () => PutPricesInDB(prices) );
            }
           
            return sortedList;

        }
         private async void PutPricesInDB(List<PowerPrice> prices)
        {
           
            foreach (var item in prices)
            {
                SavePrice(item);
                
            }
            Console.WriteLine("finished putting prices in db");
        }
       
        private DateTime lastApiCall = DateTime.UnixEpoch;
        public async Task<PowerPrice[]> GetFromApi(DateTime startDate)
        {
            ApiResponse apiResponse;
            TimeSpan lastCall = DateTime.Now.Subtract(lastApiCall);
           
                
                string dateString = startDate.ToString("yyyy-MM-dd");
                Console.WriteLine(dateString);
                string path = $"dataset/DayAheadPrices?offset=0&start={dateString}T00:00&filter=%7B%22PriceArea%22:[%22dk1%22,%22dk2%22]%7D&sort=TimeDK%20DESC";
                HttpResponseMessage response = await client.GetAsync(path);
                if(response.ToString().Contains("429")) { Console.WriteLine("rate limited"); }
                apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>();
                lastApiCall = DateTime.Now;
            
            return apiResponse?.Records ?? Array.Empty<PowerPrice>();
        }
    }
    
}
