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
    public partial class ViewDiningGallery : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    if (Request.QueryString["DID"] != null)
                    {
                        BindGallery(Convert.ToInt32(Request.QueryString["DID"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("OurDining.aspx");
            }
        }
        void BindGallery(int GalleryId)
        {
            try
            {
                List<RestaurantGallerySubModel> GC = s.RestaurantGallery.getGallerySubModel().Where(c => c.RG.IsActive == true && c.RG.IsDisplay == true && c.RG.RestaurantId == GalleryId).OrderByDescending(c => c.RG.RestaurantGalleryId).ToList();
                if (GC.Count > 0)
                {
                    H1BC.InnerText = GC[0].RC.RestaurantName + " Gallery";
                    SpanBC.InnerText = GC[0].RC.RestaurantName;
                    PDesc.InnerHtml = GC[0].RC.Description;
                    PSpecials.InnerHtml= "<b>Specials : </b>" + GC[0].RC.Specials;
                    rptrGallery.DataSource = GC;
                    rptrGallery.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("OurDining.aspx");
            }
        }
    }
}