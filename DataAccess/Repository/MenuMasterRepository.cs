using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class MenuMasterRepository : Repository<MenuMaster>
    {
        private AppDbContext _context;
        public MenuMasterRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override MenuMaster Update(MenuMaster obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
