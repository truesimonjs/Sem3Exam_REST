using Sem3Exam_REST.Models;

namespace Sem3Exam_REST.Services
{
    public class DailyPriceSummaryRepo :EFCRepositoryBase<DailyPriceSummary,simonjs_dk_db_PrimaryContext>
    {
        //private readonly List<DailyPriceSummary> summaries = new();

        /*public int Create(DailyPriceSummary summary)
        {
            summary.Id = summaries
                .Select(item => item.Id)
                .DefaultIfEmpty(0)
                .Max() + 1;

            summaries.Add(summary);

            return summary.Id;
        }*/

       /* public List<DailyPriceSummary> GetAll()
        {
            return summaries.ToList();
        }*/
       /*
        public DailyPriceSummary Read(int id)
        {
            return summaries.FirstOrDefault(summary => summary.Id == id);
        }*/
    }
}