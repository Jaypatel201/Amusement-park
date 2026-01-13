using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class RestaurantReaviewRepository : Repository<RestaurantReview>
    {
        private AppDbContext _context;
        public RestaurantReaviewRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override RestaurantReview Update(RestaurantReview obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
