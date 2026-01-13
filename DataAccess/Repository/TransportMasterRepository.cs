using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
   
        public class TransportMasterRepository : Repository<TransportMaster>
        {
            private AppDbContext _context;
            public TransportMasterRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override TransportMaster Update(TransportMaster obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
   
}
