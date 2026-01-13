using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class CMSMasterRepository : Repository<CMSMaster>
    {
        private AppDbContext _context;
        public CMSMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override CMSMaster Update(CMSMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
