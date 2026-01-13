using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class DishGroupMasterRepository : Repository<DishGroupMaster>
    {
        private AppDbContext _context;
        public DishGroupMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override DishGroupMaster Update(DishGroupMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
