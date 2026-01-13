using DataAccess.Entities;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{
    public class RestaurantLogic : RestaurantRepository
    {
        private AppDbContext _context;
        public RestaurantLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
    }
}
