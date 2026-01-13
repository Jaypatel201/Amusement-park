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
    public partial class ManageHomeVideoBlock : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                HomeVideoBlock al = s.HomeVideoBlock.Get().Where(c => c.IsActive == true).FirstOrDefault();

                if (al != null)
                {
                    lblId.Text = Convert.ToString(al.Id);
                    txturl.Text = al.VideoUrl;
                    RequiredFieldValidator1.Enabled = false;
                    ViewState["FileUpload1"] = al.BackgroundImage;
                    Image1.ImageUrl = "../" + al.BackgroundImage;
                    Image1.Visible = true;
                    chkdoh.Checked = Convert.ToBoolean(al.DisplayOnHome);
                    chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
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

        protected void Button1_Click(object sender, EventArgs e)
        {
            HomeVideoBlock CL = new HomeVideoBlock();
            if (FileUpload1.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Upload/Home/" + filename1.Trim()));
                CL.BackgroundImage = "Upload/Home/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FileUpload1"] != null)
                {
                    CL.BackgroundImage = ViewState["FileUpload1"].ToString();
                }
                else
                {
                    CL.BackgroundImage = "";
                }
            }
            CL.IsDisplay = chkDisplay.Checked;
            CL.VideoUrl = txturl.Text;
            CL.DisplayOnHome = chkdoh.Checked;
            CL.IsActive = true;
            if (lblId.Text != null && lblId.Text != "")
            {
                CL.IsUpdatedOn = DateTime.Now;

                CL.Id = Convert.ToInt32(lblId.Text);
                HomeVideoBlock CLS = s.HomeVideoBlock.Update(CL);
                MsgThenRedirectTo("Data Updated Successfully", "ManageHomeVideoBlock");
            }

            else
            {
                CL.IsAddedOn = DateTime.Now;

                HomeVideoBlock CLS = s.HomeVideoBlock.Add(CL);
                MsgThenRedirectTo("Data Inserted Successfully", "ManageHomeVideoBlock");
            }
        }
    }
}