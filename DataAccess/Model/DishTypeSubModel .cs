using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class DishTypeSubModel
    {
        public Restaurant RC { get; set; }
        public Dishtype DT { get; set; }
        public DishTypeSubModel()
        {
            RC = new Restaurant();
            DT = new Dishtype();
        }
    }
}
