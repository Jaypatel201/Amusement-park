using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess.Entities;
using DataAccess.Logic;
using DataAccess;
using System.Web.UI.HtmlControls;
using System.Globalization;
namespace AatapiSite
{
    public partial class OfferBookingPackages : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPackage();
            }
        }

        void BindPackage()
        {


            List<OfferBookingPackage> objbl = s.OfferBookingPackage.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.OBPTo >= DateTime.Now).OrderByDescending(c => c.IsAddedOn).ToList();
            if (objbl.Count > 0)
            {
                rptrOffer.DataSource = objbl;
                rptrOffer.DataBind();
            }
            else
            {
                SecEmpty.Style.Remove("display");
            }



        }

        protected void rptrOffer_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HiddenField HFDtFrom = e.Item.FindControl("HFDtFrom") as HiddenField;
                HiddenField HFDtTo = e.Item.FindControl("HFDtTo") as HiddenField;
                HtmlAnchor AnchorOffer = e.Item.FindControl("AnchorOffer") as HtmlAnchor;
                DateTime DateFrom = Convert.ToDateTime(HFDtFrom.Value);
                DateTime DateTo = Convert.ToDateTime(HFDtTo.Value);
                if(DateFrom.Date>DateTime.Now.Date)
                {
                    AnchorOffer.HRef = "Packages.aspx?id=" + DateFrom.ToString("dd-MM-yyyy");
                }
                else if (DateFrom.Date == DateTime.Now.Date)
                {
                    AnchorOffer.HRef = "Packages.aspx?id=" + DateFrom.AddDays(1).ToString("dd-MM-yyyy");
                }
                else if (DateFrom.Date < DateTime.Now.Date)
                {
                    if (DateTo.Date > DateTime.Now.Date)
                    {
                        AnchorOffer.HRef = "Packages.aspx?id=" + DateTime.Now.AddDays(1).ToString("dd-MM-yyyy");
                    }
                    else if (DateTo.Date == DateTime.Now.Date)
                    {
                        AnchorOffer.HRef = "Packages.aspx?id=" + DateTo.AddDays(1).ToString("dd-MM-yyyy");
                    }
                }
                else
                {
                    AnchorOffer.HRef = "#";
                }
                //AnchorOffer.HRef = "Packages.aspx?id=" + FinalDate.ToString("dd-MM-yyyy");

            }
                
                
                
        }
    }
}