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
    public class MarqueeLogic : MarqueeRepository
    {
        private AppDbContext _context;
        public MarqueeLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
      
    }
}
