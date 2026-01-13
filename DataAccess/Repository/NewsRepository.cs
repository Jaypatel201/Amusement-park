using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class NewsRepository : Repository<News>
    {
        private AppDbContext _context;
        public NewsRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override News Update(News obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
