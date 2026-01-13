using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess.Repository
{
    public class RideGalleryRepository : Repository<RidesGallery>
    {
        private AppDbContext _context;
        public RideGalleryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override RidesGallery Update(RidesGallery obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
