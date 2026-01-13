using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class GalleryCategoryRepository : Repository<GalleryCategory>
    {
        private AppDbContext _context;
        public GalleryCategoryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override GalleryCategory Update(GalleryCategory obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
