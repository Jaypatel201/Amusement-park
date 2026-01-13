using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{

    public class NotificationsMasterRepository : Repository<NotificationsMaster>
    {
        private AppDbContext _context;
        public NotificationsMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override NotificationsMaster Update(NotificationsMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }

}
