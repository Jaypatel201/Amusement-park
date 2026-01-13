using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class TempFoodOrderMasterRepository : Repository<TempFoodOrderMaster>
    {
        private AppDbContext _context;
        public TempFoodOrderMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override TempFoodOrderMaster Update(TempFoodOrderMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
