using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess.Entities;
using DataAccess.Logic;
using DataAccess;

namespace AatapiSite
{
    public partial class PhotoGallery : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    BindGalleryCategory();
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("PhotoGallery.aspx");
            }
        }
        void BindGalleryCategory()
        {
            try
            {
                List<GalleryCategory> GC = s.GalleryCategory.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderByDescending(c => c.GalleryCategoryId).ToList();
                if (GC.Count > 0)
                {
                    rptrGalleryCategory.DataSource = GC;
                    rptrGalleryCategory.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("PhotoGallery.aspx");
            }
        }
    }
}