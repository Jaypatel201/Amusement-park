using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class AttractionGalleryRepository : Repository<AttractionGallery>
    {
        private AppDbContext _context;
        public AttractionGalleryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override AttractionGallery Update(AttractionGallery obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
