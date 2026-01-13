using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Entities;
namespace DataAccess.Model
{
    public class RestaurantGallerySubModel
    {
        public Restaurant RC { get; set; }
        public RestaurantGallery RG { get; set; }
        public RestaurantGallerySubModel()
        {
            RC = new Restaurant();
            RG = new RestaurantGallery();
        }
    }
}
