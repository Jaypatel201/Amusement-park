using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Entities;
using DataAccess.Model;
using DataAccess.Repository;
namespace DataAccess.Logic
{
    public class PackageLogic : PackageRepository
    {
        private AppDbContext _context;
        public PackageLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }


        public List<PackageBindingModel> getPackageBindingModel()
        {
            List<PackageBindingModel> CSM = (from p in _context.Packages.Where(q => q.IsActive == true)
                                                   join r in _context.PackageLimitMasters.Where(t => t.IsActive == true) on p.PackageId equals
                                                       r.PackageID

                                             select new PackageBindingModel { PC = p, PLM = r }).ToList();
            return CSM;
        }
    }
}
