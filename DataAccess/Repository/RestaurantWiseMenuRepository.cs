using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class RestaurantWiseMenuRepository : Repository<RestaurantWiseMenuMaster>
    {
        private AppDbContext _context;
        public RestaurantWiseMenuRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }


        public override RestaurantWiseMenuMaster Update(RestaurantWiseMenuMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
