using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class FAQRepository : Repository<FAQ>
    {
        private AppDbContext _context;
        public FAQRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override FAQ Update(FAQ obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
