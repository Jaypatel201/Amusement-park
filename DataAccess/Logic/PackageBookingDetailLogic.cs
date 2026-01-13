using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Entities;
using DataAccess.Repository;
namespace DataAccess.Logic
{
    public class PackageBookingDetailLogic : PackageBookingDetailRepository
    {
        private AppDbContext _context;
        public PackageBookingDetailLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
    }
}
