using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
   
        public class HotelGalleryMasterRepository : Repository<HotelGalleryMaster>
        {
            private AppDbContext _context;
            public HotelGalleryMasterRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override HotelGalleryMaster Update(HotelGalleryMaster obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
   
}
