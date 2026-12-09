using static System.Net.WebRequestMethods;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Sem3Exam_REST.Models;
using Microsoft.OpenApi.MicrosoftExtensions;
namespace Sem3Exam_REST.Services
{
    public class PowerPriceRepo
    {
        static HttpClient client = new();
        static PowerPriceRepo()
        {
            client.BaseAddress = new Uri("https://api.energidataservice.dk/");
        }

        public List<PowerPrice> Read (DateTime day,string area)
        {
            List<PowerPrice> prices = GetFromApi().Result.ToList<PowerPrice>();
            EFCPowerPriceRepo repo = new();
            repo.SavePrice(prices[0]);
            return prices.Where(price => price.TimeDK.Date == day.Date && price.PriceArea == area).ToList();

        }
        private ApiResponse apiResponse;
        private DateTime lastApiCall =DateTime.UnixEpoch;
        public async Task<PowerPrice[]> GetFromApi()
        {
            const int ApiCallRateMinute = 30;
            TimeSpan lastCall = DateTime.Now.Subtract(lastApiCall);
            if (lastCall.TotalMinutes>ApiCallRateMinute)
            {
                DateTime pickedTime = DateTime.Now - TimeSpan.FromDays(1);
                string dateString = pickedTime.ToString("yyyy-MM-dd");
                Console.WriteLine(dateString);
                string path = $"dataset/DayAheadPrices?offset=0&start={dateString}T00:00&filter=%7B%22PriceArea%22:[%22dk1%22,%22dk2%22]%7D&sort=TimeDK%20DESC";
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
 

   
}
