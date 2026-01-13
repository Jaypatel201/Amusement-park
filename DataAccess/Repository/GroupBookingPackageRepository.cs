using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class GroupBookingPackageRepository : Repository<GroupBookingPackage>
    {
        private AppDbContext _context;
        public GroupBookingPackageRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
      
    }
}
