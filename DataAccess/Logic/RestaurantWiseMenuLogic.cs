using DataAccess.Entities;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Model;

namespace DataAccess.Logic
{

    public class RestaurantWiseMenuLogic : RestaurantWiseMenuRepository
    {
        private AppDbContext _context;
        public RestaurantWiseMenuLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public List<RestaurantWiseMenuSubModel> getRestaurantWiseMenuSubModel()
        {
            List<RestaurantWiseMenuSubModel> CSM = (from p in _context.RestaurantWiseMenuMasters.Where(q => q.IsActive == true)
                                                    join r in _context.DishGroupMasters.Where(t => t.IsActive == true) on p.DishGroup equals r.DGName
                                                    join s in _context.Dishtypes.Where(u => u.IsActive == true) on p.DishType equals s.Name
                                                    join w in _context.Restaurants.Where(u => u.IsActive == true) on p.RestaurantUUID equals w.RestaurantName
                                                    select new RestaurantWiseMenuSubModel { RM = p, DG = r, DT= s, RC= w }).ToList();
            return CSM;
        }
    }
}
