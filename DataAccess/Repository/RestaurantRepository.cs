using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class RestaurantRepository : Repository<Restaurant>
    {
        private AppDbContext _context;
        public RestaurantRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Restaurant Update(Restaurant obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
