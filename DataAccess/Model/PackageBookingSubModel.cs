using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class PackageBookingSubModel
    {
       
       public PackageBookingMaster PBM { get; set; }
       public PackageBookingDetail PBD { get; set; }
       public PackageBookingSubModel()
       {
           PBM = new PackageBookingMaster();
           PBD = new PackageBookingDetail();
       }
    }
}
