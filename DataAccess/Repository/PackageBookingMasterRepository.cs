using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class PackageBookingMasterRepository : Repository<PackageBookingMaster>
    {
        private AppDbContext _context;
        public PackageBookingMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override PackageBookingMaster Update(PackageBookingMaster obj)
        {
           // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
