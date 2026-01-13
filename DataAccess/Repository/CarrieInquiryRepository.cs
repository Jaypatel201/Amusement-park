using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class CarrieInquiryRepository : Repository<CareerInquiry>
    {
        private AppDbContext _context;
        public CarrieInquiryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override CareerInquiry Update(CareerInquiry obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
