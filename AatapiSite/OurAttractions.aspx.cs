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
    public partial class OurAttractions : System.Web.UI.Page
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
                Response.Redirect("OurAttractions.aspx");
            }
        }
        void BindGalleryCategory()
        {
            try
            {
                List<AttractionGalleryCategory> GC = s.AttractionGalleryCategory.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderByDescending(c => c.AttractionGCId).ToList();
                if (GC.Count > 0)
                {
                    rptrGalleryCategory.DataSource = GC;
                    rptrGalleryCategory.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("OurAttractions.aspx");
            }
        }
    }
}