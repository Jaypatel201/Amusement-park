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
    public class DishTypeLogic : DishTypeRepository
    {
        private AppDbContext _context;
        public DishTypeLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        //public List<DishTypeSubModel> getDishTypeSubModel()
        //{
        //    List<DishTypeSubModel> CSM = (from p in _context.Restaurants.Where(q => q.IsActive == true)
        //                                   join r in _context.Dishtypes.Where(t => t.IsActive == true) on p.RestaurantId equals
        //                                       r.RestaurantId

        //                                   select new DishTypeSubModel { RC = p, DT = r }).ToList();
        //    return CSM;
        //}
    }
}
