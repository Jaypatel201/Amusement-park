using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class PackageRepository : Repository<Package>
    {
        private AppDbContext _context;
        public PackageRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Package Update(Package obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
