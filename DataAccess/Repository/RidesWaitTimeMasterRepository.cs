using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{

    public class RidesWaitTimeMasterRepository : Repository<RidesWaitTimeMaster>
    {
        private AppDbContext _context;
        public RidesWaitTimeMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override RidesWaitTimeMaster Update(RidesWaitTimeMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }

}
