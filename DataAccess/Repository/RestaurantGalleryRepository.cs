using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class RestaurantGalleryRepository : Repository<RestaurantGallery>
    {
        private AppDbContext _context;
        public RestaurantGalleryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override RestaurantGallery Update(RestaurantGallery obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
