using DataAccess.Entities;
using DataAccess.Repository;
using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{
    public class EventwisescheduleMasterLogic : EventwisescheduleMasterRepository
    {
        private AppDbContext _context;
        public EventwisescheduleMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public List<EventWiseScheduleSubModel> getEventWiseScheduleSubModel()
        {
            List<EventWiseScheduleSubModel> CSM = (from p in _context.EventwisescheduleMasters.Where(q => q.IsActive == true)
                                           join r in _context.EventMasters.Where(t => t.IsActive == true) on p.EventId equals
                                               r.EventId

                                           select new EventWiseScheduleSubModel { ES = p, ET = r }).ToList();
            return CSM;
        }
    }
}
