using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
   public class RideAllocationToEmpSubModel
    {
        public AdminLogin AM { get; set; }
        public RidesAllocationToEmp E { get; set; }
        public RidesMaster RM {get ; set;}


        public RideAllocationToEmpSubModel()
        {
            AM = new AdminLogin();
            E = new RidesAllocationToEmp();
            RM = new RidesMaster();

        }
    }
}
