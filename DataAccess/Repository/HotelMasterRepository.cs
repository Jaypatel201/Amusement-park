using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
   
        public class HotelMasterRepository : Repository<HotelMaster>
        {
            private AppDbContext _context;
        public HotelMasterRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override HotelMaster Update(HotelMaster obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
    
}
