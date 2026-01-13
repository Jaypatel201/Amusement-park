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
    public partial class Testimonial : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindData();
            }
        }

        void BindData()
        {
            List<DataAccess.Entities.Testimonial> VG = s.Testimonials.Get().Where(c => c.IsActive == true && c.TestimonialType== "Message").OrderByDescending(c => c.TestimonialId).ToList();
            if (VG.Count > 0)
            {
                rptrText.DataSource = VG;
                rptrText.DataBind();
            }
            List<DataAccess.Entities.Testimonial> VG1 = s.Testimonials.Get().Where(c => c.IsActive == true && c.TestimonialType == "Url").OrderByDescending(c => c.TestimonialId).ToList();
            if (VG1.Count > 0)
            {
                rptrVideo.DataSource = VG1;
                rptrVideo.DataBind();
            }
            ClientScript.RegisterStartupScript(this.GetType(), "test", "JSCODe()", true);
            //rptrText
            //rptrVideo
        }
    }
}