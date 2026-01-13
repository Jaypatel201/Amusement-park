using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class HomeVideoBlockRepository : Repository<HomeVideoBlock>
    {
        private AppDbContext _context;
        public HomeVideoBlockRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override HomeVideoBlock Update(HomeVideoBlock obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
