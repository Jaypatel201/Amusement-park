using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class OfferBookingPackageRepository : Repository<OfferBookingPackage>
    {
        private AppDbContext _context;
        public OfferBookingPackageRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

    }
}
