using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    public class RidesGallerySubModel
    {

        public RidesMaster RM { get; set; }
        public RidesGallery RG { get; set; }
        public RidesGallerySubModel()
        {
            RM = new RidesMaster();
            RG = new RidesGallery();
        }
    }
}
