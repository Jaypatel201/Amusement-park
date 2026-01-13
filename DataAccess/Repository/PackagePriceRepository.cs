using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class PackagePriceRepository : Repository<PackagePriceMaster>
    {
        private AppDbContext _context;
        public PackagePriceRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override PackagePriceMaster Update(PackagePriceMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
