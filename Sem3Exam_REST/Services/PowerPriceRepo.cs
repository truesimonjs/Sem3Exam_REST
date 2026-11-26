using static System.Net.WebRequestMethods;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
namespace Sem3Exam_REST.Services
{
    public class PowerPriceRepo
    {
        static HttpClient client = new();

        public PowerPrice[] Read (DateTime day)
        {
            PowerPrice[] prices = GetFromApi().Result;

        }
        public async Task<PowerPrice[]> GetFromApi()
        {
            client.BaseAddress = new Uri("https://api.energidataservice.dk/");
            string path = "dataset/DayAheadPrices?offset=0&start=2026-11-25T00:00&end=2026-11-25T23:59&filter=%7B%22PriceArea%22:[%22DK1%22]%7D&sort=TimeUTC%20DESC";
            HttpResponseMessage response = await client.GetAsync(path);
            
            var apiResponse = await response.Content.ReadFromJsonAsync<ApiResponse>();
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

    public class PowerPrice
    {
        public DateTime TimeUTC { get; set; }
        public DateTime TimeDK { get; set; }
        public string PriceArea { get; set; }
        public decimal DayAheadPriceEUR { get; set; }
        public decimal DayAheadPriceDKK { get; set; }
    }
}
