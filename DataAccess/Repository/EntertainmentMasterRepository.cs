using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
   
        public class EntertainmentMasterRepository : Repository<EntertainmentMaster>
        {
            private AppDbContext _context;
            public EntertainmentMasterRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override EntertainmentMaster Update(EntertainmentMaster obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
    
}
