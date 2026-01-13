using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class RidesWaitTimeSubModel
    {
        public RidesMaster RC { get; set; }
        public RidesWaitTimeMaster DG { get; set; }
        public RidesWaitTimeSubModel()
        {
            RC = new RidesMaster();
            DG = new RidesWaitTimeMaster();
        }
    }
}
