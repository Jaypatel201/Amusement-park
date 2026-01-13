using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
   
    
        public class RideAllocationToEmpRepository : Repository<RidesAllocationToEmp>
        {
            private AppDbContext _context;
            public RideAllocationToEmpRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override RidesAllocationToEmp Update(RidesAllocationToEmp obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
}

