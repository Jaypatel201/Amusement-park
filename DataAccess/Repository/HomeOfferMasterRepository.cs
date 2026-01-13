using DataAccess.Entities;

namespace DataAccess.Repository
{
    public class HomeOfferMasterRepository : Repository<HomeOfferMaster>
    {
        private AppDbContext _context;
        public HomeOfferMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override HomeOfferMaster Update(HomeOfferMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
