using DataAccess.Entities;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{
    public class PackagePriceLogic : PackagePriceRepository
    {
        private AppDbContext _context;
        public PackagePriceLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
    }
}
