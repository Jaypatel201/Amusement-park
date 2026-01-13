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

    public class RestaurantGalleryLogic : RestaurantGalleryRepository
    {
        private AppDbContext _context;
        public RestaurantGalleryLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public List<RestaurantGallerySubModel> getGallerySubModel()
        {
            List<RestaurantGallerySubModel> CSM = (from p in _context.Restaurants.Where(q => q.IsActive == true)
                                         join r in _context.RestaurantGalleries.Where(t => t.IsActive == true) on p.RestaurantId equals
                                             r.RestaurantId

                                         select new RestaurantGallerySubModel { RC = p, RG = r }).ToList();
            return CSM;
        }
    }
}
