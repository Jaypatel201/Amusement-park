using DataAccess;
using DataAccess.Entities;
using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite.Admin
{
    public partial class AddManageGallery : System.Web.UI.Page
    {

        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                BindGalleryCategory();
                if (Request.QueryString["II"] != null)
                {
                    BindGalleryCategory();


                    int documentID = Convert.ToInt32(Request.QueryString["II"].ToString());

                    lblId.Text = Convert.ToString(documentID);
                    BindMasterRecord(documentID);


                }
            }
          

        }

        void BindGalleryCategory()
        {
            List<GalleryCategory> SOM = s.GalleryCategory.Get().Where(c => c.IsActive == true && c.IsDisplay== true).ToList();
            if (SOM.Count > 0)
            {
                DrpDt.DataSource = SOM;
                DrpDt.DataValueField = "GalleryCategoryId";
                DrpDt.DataTextField = "GalleryCategoryTitle";
                DrpDt.DataBind();
                DrpDt.Items.Insert(0, new ListItem("--Select GalleryCategory--", "0"));

            }
            else
            {
                DrpDt.Items.Insert(0, new ListItem("--Select GalleryCategory--", "0"));
            }
        }
        void BindMasterRecord(int documentID)
        {
            Gallery DT = s.Gallery.Get().Where(c => c.IsActive == true && c.GalleryId == documentID).FirstOrDefault();
            if (DT!=null)
            {
                DrpDt.SelectedValue = Convert.ToString(DT.GalleryCategoryId);
                chkDisplay.Checked = Convert.ToBoolean(DT.IsDisplay);

                RequiredFieldValidator1.Enabled = false;
                ViewState["Image"] = DT.GalleryImage;
                img.ImageUrl = "../" + DT.GalleryImage;
                img.Visible = true;

                if (!chkDisplay.Checked)
                {
                    DT.IsDisplay = false;
                }
                else
                {
                    DT.IsDisplay = true;
                }


            }

        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                GallerySubModel CL = new GallerySubModel();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/Gallery/" + filename1.Trim()));
                    CL.G.GalleryImage = "/Upload/Gallery/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["Image"] != null)
                    {
                        CL.G.GalleryImage = ViewState["Image"].ToString();
                    }
                    else
                    {
                        CL.G.GalleryImage = "";
                    }
                }
                if (!chkDisplay.Checked)
                {
                    CL.G.IsDisplay = false;
                }
                else
                {
                    CL.G.IsDisplay = true;
                }
                    CL.G.GalleryCategoryId = Convert.ToInt32(DrpDt.SelectedValue);
                    
                    CL.G.IsActive = true;
                if (lblId.Text != null && lblId.Text != "")
                {
                    CL.G.IsUpdatedOn = DateTime.Now;
                    CL.G.GalleryId = Convert.ToInt32(lblId.Text);
                     s.Gallery.Update(CL.G);

                    MsgThenRedirectTo("Data Updated Successfully", "ViewGallery");
                }
                else
                {
                    CL.G.IsAddedOn = DateTime.Now;
                    
                    s.Gallery.Add(CL.G);

                    MsgThenRedirectTo("Data Inserted Successfully", "ViewGallery");
                }
            }
            catch (Exception ex)
            {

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

