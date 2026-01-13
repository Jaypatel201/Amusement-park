using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
   
        public class HospitalityRepository : Repository<HospitalityMaster>
        {
            private AppDbContext _context;
            public HospitalityRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override HospitalityMaster Update(HospitalityMaster obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
    
}
