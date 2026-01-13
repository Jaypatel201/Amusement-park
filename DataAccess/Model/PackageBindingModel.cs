using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class PackageBindingModel
    {
       
       public Package PC { get; set; }
       public PackageLimitMaster PLM { get; set; }
       public PackageBindingModel()
       {
            PC = new Package();
            PLM = new PackageLimitMaster();
       }
    }
}
