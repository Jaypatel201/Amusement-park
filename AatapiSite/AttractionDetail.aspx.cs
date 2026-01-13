using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess.Entities;
using DataAccess.Logic;
using DataAccess;
using DataAccess.Model;

namespace AatapiSite
{
    public partial class AttractionDetail : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["GI"] != null)
                    {
                        BindGallery(Convert.ToInt32(Request.QueryString["GI"].ToString()));
                    }

                }
            }
            catch (Exception ex)
            {
                Response.Redirect("AttractionDetail.aspx");
            }
        }
        void BindGallery(int GalleryId)
        {
            try
            {
                List<AttractionGallerySubModel> GC = s.AttractionGallery.getGallerySubModel().Where(c => c.G.IsActive == true && c.G.IsDisplay == true && c.G.AttractionGCId == GalleryId).OrderByDescending(c => c.G.AttractionGalleryId).ToList();
                if (GC.Count > 0)
                {
                    H1BC.InnerText = GC[0].GC.AttractionGCTitle + " Gallery";
                    SpanBC.InnerText = GC[0].GC.AttractionGCTitle;
                    ltrldesc.Text = GC[0].GC.AttractionGCDescription;
                    rptrGallery.DataSource = GC;
                    rptrGallery.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("AttractionDetail.aspx");
            }
        }
    }
}