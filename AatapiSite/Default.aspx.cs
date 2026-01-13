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
    public partial class Default : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindBanner();
                BindMarquee();
                BindOffers();
                BindCMSContent();
                BindRides();

            }
        }

        void BindBanner()
        {
            List<Banner> objbanner = s.Banner.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderByDescending(c=>c.BannerId).ToList();
            if (objbanner.Count>0)
            {
                rptrBanner.DataSource = objbanner;
                rptrBanner.DataBind();
                

            }
        }

        void BindOffers()
        {
            HomeOfferMaster objHomeOffer = s.HomeOfferMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true).FirstOrDefault();
            if (objHomeOffer!=null)
            {
                secOffer.Style.Add("display","inherit");
                ImgOffer.Src = objHomeOffer.Image;
                H2Offer.InnerText= objHomeOffer.HomeOfferTitle;
                AnchorOffer.HRef = objHomeOffer.Url;

            }
            else
            {
                secOffer.Style.Add("display", "none");
                ImgOffer.Src = "";
                H2Offer.InnerText = "";
                AnchorOffer.HRef = "";
            }
        }
        void BindMarquee()
        {
            Marquee objMarquee = s.Marquee.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.MarqueeFor=="Home").FirstOrDefault();
            if (objMarquee!=null)
            {
                //DivMarquee.Style.Add("display", "inherit");
                SpanMarquee.InnerText = objMarquee.MarqueeText;
            }
            else
            {
                DivMarquee.Style.Add("display", "none");
            }
        }
        void BindCMSContent()
        {

            CMSMaster objCMS = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == 4).FirstOrDefault();
            if (objCMS != null)
            {
                ltrlHomeAboutContent.Text = objCMS.CmsContent;
            }
            else
            {
                ltrlHomeAboutContent.Text = "";
            }
            CMSMaster objHPAM = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == 13).FirstOrDefault();
            if (objHPAM != null)
            {
                ltrlHomePackagesandmap.Text = objHPAM.CmsContent;
            }
            else
            {
                ltrlHomePackagesandmap.Text = "";
            }
            CMSMaster objHC = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == 14).FirstOrDefault();
            if (objHC != null)
            {
                ltrlHomeCounter.Text = objHC.CmsContent;
            }
            else
            {
                ltrlHomeCounter.Text = "";
            }


            HomeVideoBlock objHVB = s.HomeVideoBlock.Get(1);
            if (objHVB != null)
            {
                secVideoBlock.Style.Add("background-image", objHVB.BackgroundImage);
                AnchorVideoUrl.HRef = objHVB.VideoUrl;
            }
            else
            {
                secVideoBlock.Style.Add("display", "none");
            }

            

        }

        void BindRides()
        {
            List<RidesMaster> objRidesMaster = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsDisplayHome==true).OrderByDescending(c => c.SortNum).ToList();
            if (objRidesMaster.Count > 0)
            {
                rptrRides.DataSource = objRidesMaster;
                rptrRides.DataBind();
            }
        }
        
    }
}