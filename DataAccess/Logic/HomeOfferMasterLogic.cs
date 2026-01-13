using DataAccess.Entities;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{
    public class HomeOfferMasterLogic : HomeOfferMasterRepository
    {
        private AppDbContext _context;
        public HomeOfferMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
    }
}
