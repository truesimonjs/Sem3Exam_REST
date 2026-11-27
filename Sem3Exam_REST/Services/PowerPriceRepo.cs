using static System.Net.WebRequestMethods;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Sem3Exam_REST.Models;
namespace Sem3Exam_REST.Services
{
    public class PowerPriceRepo
    {
        static HttpClient client = new();

        public List<PowerPrice> Read (DateTime day,PriceArea area)
        {
            List<PowerPrice> prices = GetFromApi().Result.ToList<PowerPrice>();
            //
            List<PowerPrice> sortedPrices = new();
            foreach (PowerPrice price in prices)
            {
                if (price.TimeDK.Date == day.Date)
                {
                    sortedPrices.Add(price);
                }
            }
            Console.WriteLine(area.ToString());
            return prices.Where(price => price.TimeDK.Date == day.Date && price.PriceArea == area.ToString()).ToList();
            return sortedPrices;
            //
        }
        private ApiResponse apiResponse;
        private DateTime lastApiCall =DateTime.UnixEpoch;
        public async Task<PowerPrice[]> GetFromApi()
        {
            const int ApiCallRateMinute = 30;
            TimeSpan lastCall = DateTime.Now.Subtract(lastApiCall);
            if (lastCall.TotalMinutes>ApiCallRateMinute)
            {
                client.BaseAddress = new Uri("https://api.energidataservice.dk/");
                string path = "dataset/DayAheadPrices?offset=0&filter=%7B%22PriceArea%22:[%22dk1%22,%22dk2%22]%7D&sort=TimeUTC%20DESC";
                HttpResponseMessage response = await client.GetAsync(path);

                apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>();
                lastApiCall = DateTime.Now;
            }
            return apiResponse?.Records ?? Array.Empty<PowerPrice>();
        }
    }

    public class ApiResponse
    {
        public int Total { get; set; }
        public string Filters { get; set; }
        public string Sort { get; set; }
        public string Dataset { get; set; }
        public PowerPrice[] Records { get; set; }
    }
    public enum PriceArea
    {
        DK1,DK2
            
    }

   
}
