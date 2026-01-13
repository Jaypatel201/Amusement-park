using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class ArticleRepository : Repository<Article>
    {
        private AppDbContext _context;
        public ArticleRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override Article Update(Article obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
