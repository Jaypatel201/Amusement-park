using DataAccess.Entities;

namespace DataAccess.Repository
{
    public class MarqueeRepository : Repository<Marquee>
    {
        private AppDbContext _context;
        public MarqueeRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Marquee Update(Marquee obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
