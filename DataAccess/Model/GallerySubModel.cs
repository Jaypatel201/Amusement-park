using DataAccess.Entities;

namespace DataAccess.Model
{
    public class GallerySubModel
    {

        public GalleryCategory GC { get; set; }
        public Gallery G { get; set; }
        public GallerySubModel()
        {
            GC = new GalleryCategory();
            G = new Gallery();
        }
    }
}
