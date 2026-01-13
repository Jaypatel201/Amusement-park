using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class CareerMasterRepository : Repository<CareerMaster>
    {
        private AppDbContext _context;
        public CareerMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override CareerMaster Update(CareerMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
