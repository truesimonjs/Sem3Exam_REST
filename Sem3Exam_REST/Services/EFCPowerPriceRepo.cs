using Microsoft.EntityFrameworkCore;
using Sem3Exam_REST.Models;

namespace Sem3Exam_REST.Services
{
    public class EFCPowerPriceRepo
    {
        public virtual DateTime Create(PowerPrice entity)
        {
            using simonjs_dk_db_PrimaryContext context = new();
            context.Set<PowerPrice>().Add(entity);
           
            int changes = context.SaveChanges();
            return entity.TimeDK;

        }
    }
}
