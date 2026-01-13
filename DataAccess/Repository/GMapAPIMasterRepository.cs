using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{

    public class GMapAPIMasterRepository : Repository<GMapAPIMaster>
    {
        private AppDbContext _context;
        public GMapAPIMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override GMapAPIMaster Update(GMapAPIMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
    
}
