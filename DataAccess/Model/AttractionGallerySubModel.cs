using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Model
{
    public class AttractionGallerySubModel
    {

        public AttractionGalleryCategory GC { get; set; }
        public AttractionGallery G { get; set; }
        public AttractionGallerySubModel()
        {
            GC = new AttractionGalleryCategory();
            G = new AttractionGallery();
        }
    }
}
