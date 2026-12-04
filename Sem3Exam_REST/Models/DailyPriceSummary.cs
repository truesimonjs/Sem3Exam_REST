using Sem3Exam_REST.Interfaces;

namespace Sem3Exam_REST.Models
{
    public class DailyPriceSummary : IHasId
    {
        public int Id { get; set; }
        public decimal DailyAverage { get; set; }
        public decimal CurrentPrice { get; set; }
        public decimal Difference { get; set; }
        public DateTime Date { get; set; }
    }
}
