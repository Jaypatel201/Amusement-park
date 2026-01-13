using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class DishGroupSubModel
    {
        public Restaurant RC { get; set; }
        public DishGroupMaster DG { get; set; }
        public DishGroupSubModel()
        {
            RC = new Restaurant();
            DG = new DishGroupMaster();
        }
    }
}
