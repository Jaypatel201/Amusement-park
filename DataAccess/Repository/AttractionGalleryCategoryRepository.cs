using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class AttractionGalleryCategoryRepository : Repository<AttractionGalleryCategory>
    {
        private AppDbContext _context;
        public AttractionGalleryCategoryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override AttractionGalleryCategory Update(AttractionGalleryCategory obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
