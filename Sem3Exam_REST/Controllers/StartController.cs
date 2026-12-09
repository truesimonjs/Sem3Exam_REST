using Microsoft.AspNetCore.Mvc;
using Sem3Exam_REST.Models;
using Sem3Exam_REST.Services;
using static System.Runtime.InteropServices.JavaScript.JSType;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sem3Exam_REST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StartController : ControllerBase
    {
        private readonly PowerPriceRepo repo;
        private readonly DailyPriceSummaryRepo summaryRepo;

        public StartController(PowerPriceRepo repo, DailyPriceSummaryRepo summaryRepo)
        {
            this.repo = repo;
            this.summaryRepo = summaryRepo;
        }
        [HttpGet]
        public List<DailyPriceSummary> Get()
        {
            return summaryRepo.GetAll();
        }

        // POST api/<StartController>
        [HttpPost]
        public IActionResult Post([FromBody] DateTime date, string area)
        {
            List<PowerPrice> prices = repo.Read(date, area);

            decimal dailyAverage = GetDailyAverage(prices);
            decimal currentPrice = GetCurrentPrice(prices);
            decimal difference = currentPrice - dailyAverage;
            DailyPriceSummary summary = new()
            {
                DailyAverage = dailyAverage,
                CurrentPrice = currentPrice,
                Difference = difference,
                Date = date
            };

            summaryRepo.Create(summary);

            Console.WriteLine($"Daily average: {dailyAverage:F3} DKK/MWh");
            Console.WriteLine($"Current price: {currentPrice:F3} DKK/MWh");
            Console.WriteLine($"Difference: {difference:F3} DKK/MWh");
            Console.WriteLine(date);

            return Ok(summary);
        }

        private decimal GetDailyAverage(List<PowerPrice> prices)
        {
            return prices.Average(p => p.DayAheadPriceDKK);
        }

        private decimal GetCurrentPrice(List<PowerPrice> prices)
        {
            DateTime now = DateTime.Now;
            int minute = (now.Minute / 15) * 15;

            return prices.First(p =>
                p.TimeDK.Date == now.Date &&
                p.TimeDK.Hour == now.Hour &&
                p.TimeDK.Minute == minute
            ).DayAheadPriceDKK;
        }
    }
}
