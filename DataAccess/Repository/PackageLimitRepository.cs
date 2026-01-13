using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class PackageLimitRepository : Repository<PackageLimitMaster>
    {
        private AppDbContext _context;
        public PackageLimitRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override PackageLimitMaster Update(PackageLimitMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
