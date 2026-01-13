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
    public class RideGalleryLogic : RideGalleryRepository
    {
        private AppDbContext _context;
        public RideGalleryLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public List<RidesGallerySubModel> GetRidesGallerySubModels()
        {
            List<RidesGallerySubModel> CSM = (from p in _context.RidesMasters.Where(q => q.IsActive == true)
                                           join r in _context.RidesGalleries.Where(t => t.IsActive == true) on p.RideId equals
                                               r.RideId

                                           select new RidesGallerySubModel { RM = p, RG = r }).ToList();
            return CSM;
        }

    }
}
