using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class DishTypeRepository : Repository<Dishtype>
    {
        private AppDbContext _context;
        public DishTypeRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Dishtype Update(Dishtype obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
