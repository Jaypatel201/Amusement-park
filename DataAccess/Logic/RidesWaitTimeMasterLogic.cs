using DataAccess.Entities;
using DataAccess.Model;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{

    public class RidesWaitTimeMasterLogic : RidesWaitTimeMasterRepository
    {
        private AppDbContext _context;
        public RidesWaitTimeMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }


        public List<RidesWaitTimeSubModel> getRidesWaitTimeSubModel()
        {
            List<RidesWaitTimeSubModel> CSM = (from p in _context.RidesMasters.Where(q => q.IsActive == true)
                                          join r in _context.RidesWaitTimeMasters.Where(t => t.IsCurrent == true) on p.RideId equals
                                              r.RideId

                                          select new RidesWaitTimeSubModel { RC = p, DG = r }).ToList();
            return CSM;
        }

    }

}
