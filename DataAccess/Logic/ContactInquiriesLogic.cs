using DataAccess.Entities;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{
    
    public class ContactInquiriesLogic : ContactDetailsInquiryRepository
    {
        private AppDbContext _context;
        public ContactInquiriesLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
    }
}
