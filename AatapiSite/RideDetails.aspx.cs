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
    public partial class RideDetails : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            //try
            //{
                if (!IsPostBack)
                {
                    if (Request.QueryString["RI"] != null)
                    {
                        BindRides(Convert.ToInt32(Request.QueryString["RI"].ToString()));
                    }

                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("Attractions.aspx");
            //}
        }
        public void MsgBox(string message)
        {
            Page page = HttpContext.Current.Handler as Page;
            if (page != null)
            {
                message = message.Replace("'", "'");
                ScriptManager.RegisterStartupScript(page, page.GetType(), "Message", "alert('" + message + "')", true);
            }
        }

        public void MsgThenRedirectTo(string message, string pageName)
        {
            Page page = HttpContext.Current.Handler as Page;
            if (page != null)
            {
                message = message.Replace("'", "\'");
                ScriptManager.RegisterStartupScript(page, page.GetType(),
                    "MessageThenRedirect", "alert('" + message +
                    "');window.location='" + pageName + ".aspx';", true);
            }
        }
        void BindRides(int Id)
        {
            //try
            //{
                List<RidesMaster> RD = s.RidesMasters.Get().Where(c => c.RideId == Id && c.IsActive == true).ToList();
                if (RD.Count > 0)
                {
                    H1BC.InnerText = RD[0].ServiceTitle;
                    SpanBC.InnerText = RD[0].ServiceTitle;
                    ltrlDesc.Text = RD[0].ServiceDescription;
                    imgmain.Src = RD[0].ServiceImage;
                    rptrDetail.DataSource = RD;
                    rptrDetail.DataBind();

                    List<RidesGallery> RDD = s.RideGallery.Get().Where(c => c.RideId == Id && c.IsActive==true).ToList();
                    if (RDD.Count > 0)
                    {
                        rptrGalleryDetail.DataSource = RDD;
                        rptrGalleryDetail.DataBind();

                    }

                }
            else
            {
                MsgThenRedirectTo("Data not available","default");
            }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("Attractions.aspx");
            //}
        }
    }
   
}