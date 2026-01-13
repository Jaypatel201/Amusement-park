using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class RolesResposibilityRepository : Repository<RolesResposibility>
    {
        private AppDbContext _context;
        public RolesResposibilityRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override RolesResposibility Update(RolesResposibility obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
