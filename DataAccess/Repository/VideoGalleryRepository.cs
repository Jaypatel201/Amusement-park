using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class VideoGalleryRepository : Repository<VideoGallery>
    {
        private AppDbContext _context;
        public VideoGalleryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override VideoGallery Update(VideoGallery obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
