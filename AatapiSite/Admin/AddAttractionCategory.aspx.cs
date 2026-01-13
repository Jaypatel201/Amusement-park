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
    public partial class AddAttractionCategory : System.Web.UI.Page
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
        void BindData(int Id)
        {
          
           AttractionGalleryCategory al = s.AttractionGalleryCategory.Get().Where(c => c.IsActive == true ).OrderByDescending(c => c.AttractionGCId == Id).FirstOrDefault();
            if (al!= null)
            {
                txtTitle.Text = al.AttractionGCTitle;
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.AttractionGCImage;
                img.ImageUrl = "../" + al.AttractionGCImage;
                img.Visible = true;
                txtDescription.Text = al.AttractionGCDescription;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            AttractionGalleryCategory CL = new AttractionGalleryCategory();
            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/AttractionGallaryCatagory/" + filename1.Trim()));
                CL.AttractionGCImage = "Upload/AttractionGallaryCatagory/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    CL.AttractionGCImage = ViewState["FUimage"].ToString();
                }
                else
                {
                    CL.AttractionGCImage = "";
                }
            }
                CL.IsDisplay = chkDisplay.Checked;
            CL.AttractionGCTitle = txtTitle.Text;
            CL.AttractionGCDescription = txtDescription.Text;
            CL.IsActive = true;


            if (lblId.Text != null && lblId.Text != "")
            {
                AttractionGalleryCategory CCM = s.AttractionGalleryCategory.Get().Where(c => c.AttractionGCTitle == txtTitle.Text && c.AttractionGCId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsUpdatedOn = DateTime.Now;
                    CL.AttractionGCId = Convert.ToInt32(lblId.Text);
                    s.AttractionGalleryCategory.Update(CL);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewAttractionCatagory");
                }
            }
            else
            {
                AttractionGalleryCategory CCM = s.AttractionGalleryCategory.Get().Where(c => c.AttractionGCTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {

                    CL.IsAddedOn = DateTime.Now;
                    s.AttractionGalleryCategory.Add(CL);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewAttractionCatagory");
                }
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
    }

}