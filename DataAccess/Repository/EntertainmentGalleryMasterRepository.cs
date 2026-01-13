using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    
        public class EntertainmentGalleryMasterRepository : Repository<EntertainmentGalleryMaster>
        {
            private AppDbContext _context;
            public EntertainmentGalleryMasterRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override EntertainmentGalleryMaster Update(EntertainmentGalleryMaster obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
  
}
