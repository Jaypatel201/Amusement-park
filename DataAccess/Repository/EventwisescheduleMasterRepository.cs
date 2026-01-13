using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class EventwisescheduleMasterRepository : Repository<EventwisescheduleMaster>
    {
        private AppDbContext _context;
        public EventwisescheduleMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override EventwisescheduleMaster Update(EventwisescheduleMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
