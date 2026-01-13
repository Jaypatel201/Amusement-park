using DataAccess;
using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite.Admin
{
    public partial class AddHomeGallery : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindHomeGallery(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    
                }
            }
        }

        void BindHomeGallery(int documentID)
        {

            HomeGallery al = s.HomeGallery.Get().Where(c => c.Id == documentID).FirstOrDefault();
            if (al != null)
            {
                RequiredFieldValidator2.Enabled = false;

                ViewState["FileUpload1"] = al.ImagePath;
                img.ImageUrl = "../" + al.ImagePath;
                img.Visible = true;
                txtName.Text = al.Name;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
               
               
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            HomeGallery objG = new HomeGallery();


            if (FileUpload1.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Upload/HomeGallery/" + filename1.Trim()));
                objG.ImagePath = "Upload/HomeGallery/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FileUpload1"] != null)
                {
                    objG.ImagePath = ViewState["FileUpload1"].ToString();
                }
                else
                {
                    objG.ImagePath = "";
                }
            }

            objG.Name = txtName.Text;
            objG.IsActive = true;
            objG.IsDisplay = chkisdisplay.Checked;

                if (lblId.Text != null && lblId.Text != "")
                {
                    HomeGallery CCM = s.HomeGallery.Get().Where(c => c.Name == txtName.Text && c.Id != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                    objG.IsUpdatedOn = DateTime.Now;
                    objG.Id = Convert.ToInt32(lblId.Text);
                    HomeGallery CLS = s.HomeGallery.Update(objG);
                        MsgThenRedirectTo("Data Updated Successfully", "ViewHomeGallery");

                    }

                }
                else
                {
                    HomeGallery CCM = s.HomeGallery.Get().Where(c => c.Name == txtName.Text && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                    objG.IsAddedOn = DateTime.Now;
                        HomeGallery CLS = s.HomeGallery.Add(objG);
                        MsgThenRedirectTo("Data Inserted Successfully", "ViewHomeGallery");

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
