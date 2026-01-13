using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataAccess.Repository
{

    public class MapPointerMasterRepository : Repository<MapPointerMaster>
    {
        private AppDbContext _context;
        public MapPointerMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override MapPointerMaster Update(MapPointerMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }

    
}
