using DataAccess.Entities;
using DataAccess.Model;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{
    public class AttractionGalleryLogic : AttractionGalleryRepository
    {
        private AppDbContext _context;
        public AttractionGalleryLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
        public List<AttractionGallerySubModel> getGallerySubModel()
        {
            List<AttractionGallerySubModel> CSM = (from p in _context.AttractionGalleryCategories.Where(q => q.IsActive == true)
                                                   join r in _context.AttractionGalleries.Where(t => t.IsActive == true) on p.AttractionGCId equals
                                                       r.AttractionGCId

                                                   select new AttractionGallerySubModel { GC = p, G = r }).ToList();
            return CSM;
        }
    }
}
