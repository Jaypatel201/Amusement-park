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
    public partial class VideoGallery : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            //try
            //{
                if (!IsPostBack)
                {
                    BindVideo();
                    bindTestimonial();
                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("Default.aspx");
            //}
        }
        void BindVideo()
        {
            //try
            //{
                List<DataAccess.Entities.VideoGallery> VG = s.VideoGallery.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.VideoId).ToList();
                if (VG.Count > 0)
                {
                    rptrVideo.DataSource = VG;
                    rptrVideo.DataBind();
                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("VideoGallery.aspx");
            //}
        }
        void bindTestimonial()
        {
            //try
            //{
                //List<DataAccess.Entities.Testimonial> CL = s.Testimonials.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.TestimonialId).ToList();
                //if (CL.Count > 0)
                //{
                //    rptrTestimonial.DataSource = CL;
                //    rptrTestimonial.DataBind();
                //    DivTestimonial.Style.Add("display", "block");
                //}
                //else
                //{
                //    DivTestimonial.Style.Add("display", "none");
                //}
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("VideoGallery.aspx");
            //}
        }
    }
}