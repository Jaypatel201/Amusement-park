using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class EventMasterRepository : Repository<EventMaster>
    {
        private AppDbContext _context;
        public EventMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override EventMaster Update(EventMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
