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
    public class DishGroupMasterLogic : DishGroupMasterRepository
    {
        private AppDbContext _context;
        public DishGroupMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }


        public List<DishGroupSubModel> getDishGroupSubModel()
        {
            List<DishGroupSubModel> CSM = (from p in _context.Restaurants.Where(q => q.IsActive == true)
                                                   join r in _context.DishGroupMasters.Where(t => t.IsActive == true) on p.RestaurantId equals
                                                       r.Restaurant

                                           select new DishGroupSubModel { RC = p, DG = r }).ToList();
            return CSM;
        }
    }
}
