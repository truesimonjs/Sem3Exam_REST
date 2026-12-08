using Microsoft.EntityFrameworkCore;
using Sem3Exam_REST.Models;

namespace Sem3Exam_REST.Services
{
    public class EFCPowerPriceRepo
    {
        public virtual DateTime Create(PowerPrice entity)
        {
            using simonjs_dk_db_PrimaryContext context = new();
            DbSet<PowerPrice> dbSet = context.Set<PowerPrice>();
            
            dbSet.Add(entity);
            //context.Update(entity);
            int changes = context.SaveChanges();
            return entity.TimeDK;

        }
        public virtual List<PowerPrice> Read(DateTime day, string area)
        {
            using simonjs_dk_db_PrimaryContext context = new();
            IQueryable<PowerPrice> query = context.Set<PowerPrice>();
            List<PowerPrice> prices = query.ToList();

            return prices.Where(price => price.TimeDK.Date == day.Date && price.PriceArea == area).ToList();
            

        }
    }
    
}
