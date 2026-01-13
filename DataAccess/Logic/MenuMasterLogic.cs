using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Entities;
using DataAccess.Model;
using DataAccess.Repository;

namespace DataAccess.Logic
{
    public class MenuMasterLogic : MenuMasterRepository
    {
        private AppDbContext _context;
        public MenuMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
        public List<MenumasterSubModel> getMenumasterSubModel(string departid)
        {
            List<MenumasterSubModel> CSM = (from p in _context.RolesResposibilities.Where(q => q.IsActive == true && q.Department== departid)
                                          join r in _context.MenuMasters.Where(t => t.IsActive == true) on p.Menu equals
                                              r.MenuName

                                          select new MenumasterSubModel { RC = r, DT = p }).ToList();
            return CSM;
        }
    }
}
