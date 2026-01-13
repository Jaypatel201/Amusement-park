using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class PackageBookingDetailRepository : Repository<PackageBookingDetail>
    {
        private AppDbContext _context;
        public PackageBookingDetailRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override PackageBookingDetail Update(PackageBookingDetail obj)
        {
           // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
