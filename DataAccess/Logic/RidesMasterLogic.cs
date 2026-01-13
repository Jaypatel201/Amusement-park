using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Entities;
using DataAccess.Repository;
namespace DataAccess.Logic
{
    public class RidesMasterLogic : RideMasterRepository
    {
        private AppDbContext _context;
        public RidesMasterLogic(AppDbContext context)
            : base(context)
        {
            _context = context;
        }
    }
}
