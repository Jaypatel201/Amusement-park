using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Entities;
using DataAccess.Logic;
namespace AatapiSite
{
    public partial class ClientMaster : System.Web.UI.MasterPage
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                BindCMSContent();
                if (Request.Cookies["SYS"] != null)
                {
                    string SYSId = Request.Cookies["SYS"].Value.ToString();

                    PackageBookingMaster PBM = s.PackageBookingMaster.Get().Where(c => c.BookingCode == SYSId && c.IsActive == true && c.IsDisplay == true).FirstOrDefault();
                    if (PBM != null)
                    {
                        int count = s.PackageBookingDetail.Get().Where(c => c.PackageBookingId == PBM.PackageBookingId && c.IsActive == true).ToList().Count;
                        if (count > 0)
                        {
                            AnchorCart.HRef = "ViewCart.aspx";
                            cartcounter.InnerText = count.ToString();
                        }
                        else
                        {
                            AnchorCart.HRef = "#";
                            cartcounter.InnerText = "0";
                        }
                    }
                    else
                    {
                        AnchorCart.HRef = "#";
                        cartcounter.InnerText = "0";
                    }
                }
                else
                {
                    string uuid = Guid.NewGuid().ToString("N").Substring(0, 8);
                    HttpCookie SYS = new HttpCookie("SYS");
                    string EULN = uuid;
                    SYS.Value = EULN;
                    HttpContext.Current.Response.Cookies.Add(SYS);
                }
            }
           

        }

        void BindCMSContent()
        {

            CMSMaster objCMS = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == 15).FirstOrDefault();
            if (objCMS != null)
            {
                ltrlParkTimings.Text = objCMS.CmsContent;
            }
            else
            {
                ltrlParkTimings.Text = "";
            }

            CMSMaster objCMSTime = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == 19).FirstOrDefault();
            if (objCMSTime != null)
            {
                ltrlMobileMenuTimings.Text = objCMSTime.CmsContent;
            }
            else
            {
                ltrlMobileMenuTimings.Text = "";
            }



            List<SocialIconmanage> objSIM = s.SocialIconmanage.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderByDescending(c => c.Id).ToList();
            if (objSIM.Count > 0)
            {
                rptrSocialIcons.DataSource = objSIM;
                rptrSocialIcons.DataBind();
            }


        }
    }
}