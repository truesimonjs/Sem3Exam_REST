using Sem3Exam_REST.Interfaces;
using Sem3Exam_REST.Services;

namespace Sem3Exam_REST.Models
{
    public class PowerPrice : IHasId
    {
         public int Id { get; set; }
        //public DateTime TimeUTC { get; set; }
        public DateTime TimeDK { get; set; }
        public string PriceArea { get; set; }
        //public decimal DayAheadPriceEUR { get; set; }
        public decimal DayAheadPriceDKK { get; set; }
      
    }
}
