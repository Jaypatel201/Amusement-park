using DataAccess.Entities;
using DataAccess.Model;
using DataAccess.Repository;
using System.Collections.Generic;
using System.Linq;

namespace DataAccess.Logic
{
    public class GalleryLogic : GalleryRepository
    {
        private AppDbContext _context;
        public GalleryLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
        public List<GallerySubModel> GetGallerySubModels()
        {
            List<GallerySubModel> CSM = (from p in _context.GalleryCategories.Where(q => q.IsActive == true)
                                         join r in _context.Galleries.Where(t => t.IsActive == true) on p.GalleryCategoryId equals
                                             r.GalleryCategoryId

                                         select new GallerySubModel { GC = p, G = r }).ToList();
            return CSM;
        }

    }
    
}
