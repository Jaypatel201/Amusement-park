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
    public class RideAllocationToEmpLogic : RideAllocationToEmpRepository
    {
        private AppDbContext _context;
        public RideAllocationToEmpLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
        public List<RideAllocationToEmpSubModel> getRideAllocationToEmpSubModel()
        {
            List<RideAllocationToEmpSubModel> CSM = (from p in _context.RidesAllocationToEmps.Where(q => q.IsActive == true)
                                                     join r in _context.AdminLogins.Where(t => t.IsActive == true) on p.EmployeeId equals r.AdminLoginId
                                                     join s in _context.RidesMasters.Where(u => u.IsActive == true) on p.RideId equals s.RideId

                                                     select new RideAllocationToEmpSubModel { E = p, RM = s, AM = r }
                                                     ).ToList();
            return CSM;
        }
    }
}
