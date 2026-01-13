using DataAccess.Entities;

namespace DataAccess.Repository
{
    public class GalleryRepository : Repository<Gallery>
    {
        private AppDbContext _context;
        public GalleryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Gallery Update(Gallery obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
