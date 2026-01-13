using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Repository
{
    public class ContactDetailsInquiryRepository : Repository<ContactDetailsInquiry>
    {
        private AppDbContext _context;
        public ContactDetailsInquiryRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public override ContactDetailsInquiry Update(ContactDetailsInquiry obj)
        {
            // obj.UpdatedOn = ServerDate.Now();
            return base.Update(obj);
        }
    }
}
