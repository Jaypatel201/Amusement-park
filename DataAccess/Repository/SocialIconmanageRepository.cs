using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    
        public class SocialIconmanageRepository : Repository<SocialIconmanage>
        {
            private AppDbContext _context;
            public SocialIconmanageRepository(AppDbContext context)
                : base(context)
            {
                _context = context;
            }

            public override SocialIconmanage Update(SocialIconmanage obj)
            {
                // obj.UpdatedOn = ServerDate.Now();
                return base.Update(obj);
            }
        }
    
}
