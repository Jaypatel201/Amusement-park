using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class MapGroupMasterRepository : Repository<MapGroupMaster>
    {
        private AppDbContext _context;
        public MapGroupMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override MapGroupMaster Update(MapGroupMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
