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
    public partial class AddBanner : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));



                }
            }
        }

        void BindData(int documentID)
        {


            Banner al = s.Banner.Get().Where(c => c.BannerId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.BannerTitle;
                txtbct.Text = al.BannerSubTitle;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                RequiredFieldValidator1.Enabled = false;
                ViewState["FileUpload1"] = al.BannerImage;
                img.ImageUrl = "../" + al.BannerImage;
                img.Visible = true;

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            Banner CL = new Banner();
            if (FileUpload1.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Upload/Banner/" + filename1.Trim()));
                CL.BannerImage = "Upload/Banner/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FileUpload1"] != null)
                {
                    CL.BannerImage = ViewState["FileUpload1"].ToString();
                }
                else
                {
                    CL.BannerImage = "";
                }
            }
               CL.IsDisplay = chkDisplay.Checked;
            CL.BannerTitle = txtTitle.Text;
            CL.BannerSubTitle = txtbct.Text;
            CL.IsActive = true;
            if (lblId.Text != null && lblId.Text != "")
            {
                Banner CCM = s.Banner.Get().Where(c => c.BannerTitle == txtTitle.Text && c.BannerId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsUpdatedOn = DateTime.Now;
                    CL.BannerId = Convert.ToInt32(lblId.Text);
                    s.Banner.Update(CL);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewBanner");

                }

            }

            else
            {
                Banner CCM = s.Banner.Get().Where(c => c.BannerTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsAddedOn = DateTime.Now;
                    s.Banner.Add(CL);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewBanner");
                }
               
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

        public void MsgBox(string message)
        {
            Page page = HttpContext.Current.Handler as Page;
            if (page != null)
            {
                message = message.Replace("'", "'");
                ScriptManager.RegisterStartupScript(page, page.GetType(), "Message", "alert('" + message + "')", true);
            }
        }

    }
}