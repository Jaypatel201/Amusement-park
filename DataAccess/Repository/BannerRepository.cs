using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class BannerRepository : Repository<Banner>
    {
        private AppDbContext _context;
        public BannerRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Banner Update(Banner obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
