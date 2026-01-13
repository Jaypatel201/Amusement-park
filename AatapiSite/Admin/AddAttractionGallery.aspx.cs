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
    public partial class AddAttractionGallery : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {


                if (Request.QueryString["II"] != null)
                {
                    bindAttractionGalleryCatagory();
                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
                else
                {
                    bindAttractionGalleryCatagory();
                }
            }
        }
        void bindAttractionGalleryCatagory()
        {
            List<AttractionGalleryCategory> SOM = s.AttractionGalleryCategory.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                DrpGC.DataSource = SOM;
                DrpGC.DataValueField = "AttractionGCId";
                DrpGC.DataTextField = "AttractionGCTitle";
                DrpGC.DataBind();
                DrpGC.Items.Insert(0, new ListItem("--Select Category--", "0"));

            }
            else
            {
                DrpGC.Items.Insert(0, new ListItem("--Select Category--", "0"));
            }
        }
        void BindMasterRecord(int documentID)
        {
            AttractionGallery al = s.AttractionGallery.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.AttractionGalleryId == documentID).FirstOrDefault();
            if (al != null)
            {

                DrpGC.SelectedValue = Convert.ToString(al.AttractionGCId);
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.AttractionGalleryImage;
                img.ImageUrl = "../" + al.AttractionGalleryImage;
                img.Visible = true;
               
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                AttractionGallerySubModel CL = new AttractionGallerySubModel();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/AttractionGallery/" + filename1.Trim()));
                    CL.G.AttractionGalleryImage = "Upload/AttractionGallery/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        CL.G.AttractionGalleryImage = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        CL.G.AttractionGalleryImage = "";
                    }
                }
                  CL.G.IsDisplay = chkDisplay.Checked;
                CL.G.AttractionGCId = Convert.ToInt32(DrpGC.SelectedValue);
                CL.G.IsActive = true;
                if (btnid.Text != null && btnid.Text != "")
                {
                    CL.G.IsUpdatedOn = DateTime.Now;
                    CL.G.AttractionGalleryId = Convert.ToInt32(btnid.Text);
                    s.AttractionGallery.Update(CL.G);

                    MsgThenRedirectTo("Data Updated Successfully", "ViewAttractionGallery");
                }
                else
                {
                    CL.G.IsAddedOn = DateTime.Now;
                    s.AttractionGallery.Add(CL.G);

                    MsgThenRedirectTo("Data Inserted Successfully", "ViewAttractionGallery");
                }
            }
            catch (Exception ex)
            {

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