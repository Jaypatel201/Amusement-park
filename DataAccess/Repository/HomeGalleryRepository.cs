using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class HomeGalleryRepository : Repository<HomeGallery>
    {
        private AppDbContext _context;
        public HomeGalleryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override HomeGallery Update(HomeGallery obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
