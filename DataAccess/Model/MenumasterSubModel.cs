using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class MenumasterSubModel
    {
        public MenuMaster RC { get; set; }
        public RolesResposibility DT { get; set; }
        public MenumasterSubModel()
        {
            RC = new MenuMaster();
            DT = new RolesResposibility();
        }
    }
}
