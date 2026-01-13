using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class AdminLoginRepository : Repository<AdminLogin>
    {
        private AppDbContext _context;
        public AdminLoginRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override AdminLogin Update(AdminLogin obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
