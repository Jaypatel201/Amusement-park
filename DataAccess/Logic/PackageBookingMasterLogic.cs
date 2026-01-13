using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Entities;
using DataAccess.Repository;
using DataAccess.Model;
namespace DataAccess.Logic
{
    public class PackageBookingMasterLogic : PackageBookingMasterRepository
    {
        private AppDbContext _context;
        public PackageBookingMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
        public List<PackageBookingSubModel> getPackageBookingSubModel()
        {
            List<PackageBookingSubModel> USM = (from p in _context.PackageBookingMasters.Where(q => q.IsActive == true)
                                                join r in _context.PackageBookingDetails.Where(t => t.IsActive == true) on p.PackageBookingId equals
                                                  r.PackageBookingId

                                                select new PackageBookingSubModel { PBM = p, PBD = r }).ToList();
            return USM;
        }
    }
}
