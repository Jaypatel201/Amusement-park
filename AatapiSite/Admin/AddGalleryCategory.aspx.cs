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
    public partial class AddGalleryCategory : System.Web.UI.Page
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
            GalleryCategory al = s.GalleryCategory.Get().Where(c => c.GalleryCategoryId == documentID).FirstOrDefault();
            if (al != null)
            {
               
                TxtGC1.Text = al.GalleryCategoryTitle;
                RequiredFieldValidator1.Enabled = false;
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.GalleryCategoryImage;
                img.ImageUrl = "../" + al.GalleryCategoryImage;
                img.Visible = true;
                chkDisplay.Checked = (bool)al.IsDisplay;

            }
           
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            GalleryCategory objGallery = new GalleryCategory();
            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath("~/upload/GalleryCategory/" + filename1.Trim()));
                objGallery.GalleryCategoryImage = "upload/GalleryCategory/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    objGallery.GalleryCategoryImage = ViewState["FUimage"].ToString();
                }
                else
                {
                    objGallery.GalleryCategoryImage = "";
                }
            }
            objGallery.GalleryCategoryTitle = TxtGC1.Text;
            objGallery.IsDisplay = true;
            objGallery.IsActive = true;
            if (lblId.Text != null && lblId.Text != "")
            {
                GalleryCategory CCM = s.GalleryCategory.Get().Where(c => c.GalleryCategoryTitle == TxtGC1.Text && c.GalleryCategoryId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objGallery.IsUpdatedOn = DateTime.Now;

                    objGallery.GalleryCategoryId = Convert.ToInt32(lblId.Text);
                     s.GalleryCategory.Update(objGallery);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewGalleryCategory");
                }
            }
            else
            {

                GalleryCategory CCM = s.GalleryCategory.Get().Where(c => c.GalleryCategoryTitle == TxtGC1.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {

                    objGallery.IsAddedOn = DateTime.Now;

                     s.GalleryCategory.Add(objGallery);
                    MsgThenRedirectTo(" Data Inserted Successfully", "ViewGalleryCategory");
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
