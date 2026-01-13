using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
   
        public class HospitalityDetailRepository : Repository<HospitalityDetailMaster>
        {
            private AppDbContext _context;
            public HospitalityDetailRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override HospitalityDetailMaster Update(HospitalityDetailMaster obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
    
}
