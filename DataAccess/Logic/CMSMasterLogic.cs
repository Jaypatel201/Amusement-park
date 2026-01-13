using DataAccess.Entities;
using DataAccess.Model;
using DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Logic
{
    public class CMSMasterLogic : CMSMasterRepository
    {
        private AppDbContext _context;
        public CMSMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

       
    }
}
