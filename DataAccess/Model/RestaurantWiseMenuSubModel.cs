using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class RestaurantWiseMenuSubModel
    {
        public RestaurantWiseMenuMaster RM { get; set; }
        public Restaurant RC { get; set; }
        public DishGroupMaster DG { get; set; }

        public Dishtype DT { get; set; }
        public RestaurantWiseMenuSubModel()
        {
            RM = new RestaurantWiseMenuMaster();
            RC = new Restaurant();
            DG = new DishGroupMaster();
            DT = new Dishtype();
        }
    }
}
