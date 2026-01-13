using DataAccess;
using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite.Admin
{
    public partial class AddTestimonial : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                   

                    lblid.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));



                }
                else
                {
                    chk();
                }
                

            }

        }
        void BindData(int documentID)
        {

            DataAccess.Entities.Testimonial al = s.Testimonials.Get().Where(c => c.TestimonialId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTestimonialby.Text = al.TestimonialBy;
                DrpFileType.SelectedValue = al.TestimonialType;
                if (DrpFileType.SelectedValue == "Message")
                {
                  
                    test1.Style.Add("display", "none");
                    url.Style.Add("display", "none");
                    test.Style.Add("display", "block");
                    pic.Style.Add("display", "block");
                    RequiredFieldValidator6.Enabled = false;
                    RequiredFieldValidator1.Enabled = true;
                    txttc.Text = al.TestimonialMessage;

                }
                if (DrpFileType.SelectedValue == "Url")
                {
                    

                    test.Style.Add("display", "none");
                    pic.Style.Add("display", "none");
                    url.Style.Add("display", "block");
                    test1.Style.Add("display", "block");
                    RequiredFieldValidator1.Enabled = false;
                    RequiredFieldValidator6.Enabled = true;
                    txtUrl.Text = al.TestimonialVideoUrl;
                }

                chkd.Checked = Convert.ToBoolean(al.IsDisplay);
            }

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

        protected void DrpFileType_SelectedIndexChanged(object sender, EventArgs e)
        {

            chk();
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            DataAccess.Entities.Testimonial tm = new DataAccess.Entities.Testimonial();
            tm.TestimonialBy = txtTestimonialby.Text;
            tm.TestimonialType = DrpFileType.SelectedValue;
            tm.TestimonialMessage = txttc.Text;
            tm.TestimonialVideoUrl = txtUrl.Text;
            tm.IsDisplay = chkd.Checked;
            tm.IsActive = true;
            if (lblid.Text != null && lblid.Text != "")
            {
                DataAccess.Entities.Testimonial CCM = s.Testimonials.Get().Where(c => c.TestimonialVideoUrl == txtUrl.Text && c.TestimonialMessage == txttc.Text && c.TestimonialId != Convert.ToInt32(lblid.Text) && c.IsActive == true).FirstOrDefault();


                if (CCM != null)
                {
                    MsgBox("Record already exist !");

                }

                else
                {
                    tm.TestimonialId = Convert.ToInt32(lblid.Text);
                    s.Testimonials.Update(tm);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewTestimonial");
                }
            }
            else
            {
                DataAccess.Entities.Testimonial CCM = s.Testimonials.Get().Where(c => c.TestimonialVideoUrl == txtUrl.Text && c.TestimonialMessage == txttc.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    tm.IsAddedOn = DateTime.Now;
                    s.Testimonials.Add(tm);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewTestimonial");
                }
            }

        }
        void chk()
        {
            if (DrpFileType.SelectedValue == "Message")
            {
                //url.Visible = false;
                //img.Visible = true;
                test1.Style.Add("display", "none");
                url.Style.Add("display", "none");
                test.Style.Add("display", "block");
                pic.Style.Add("display", "block");
                RequiredFieldValidator6.Enabled = false;
                RequiredFieldValidator1.Enabled = true;

            }
            if (DrpFileType.SelectedValue == "Url")
            {
                //url.Visible = true;
                //img.Visible = false;

                test.Style.Add("display", "none");
                pic.Style.Add("display", "none");
                url.Style.Add("display", "block");
                test1.Style.Add("display", "block");
                RequiredFieldValidator6.Enabled = true;
                RequiredFieldValidator1.Enabled = false;
            }
            if (DrpFileType.SelectedValue == "0")
            {
                //url.Visible = false;
                //img.Visible = false;
                url.Style.Add("display", "none");
                pic.Style.Add("display", "none");
                test.Style.Add("display", "none");
                test1.Style.Add("display", "none");
            }
        }
    }
}