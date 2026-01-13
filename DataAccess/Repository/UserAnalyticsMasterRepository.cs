using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class UserAnalyticsMasterRepository : Repository<UserAnalyticsMaster>
    {
        private AppDbContext _context;
        public UserAnalyticsMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override UserAnalyticsMaster Update(UserAnalyticsMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
