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
    public partial class ManageDownload : System.Web.UI.Page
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
            Download al = s.Download.Get().Where(c => c.DownloadId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.DownloadTitle;
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.DownloadFile;
                //img.ImageUrl = "../" + al.DownloadFile;
                //img.Visible = true;
                txtDescription.Text = al.Description;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            Download objD = new Download();
            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/Downloads/" + filename1.Trim()));
                objD.DownloadFile = "Upload/Downloads/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    objD.DownloadFile = ViewState["FUimage"].ToString();
                }
                else
                {
                    objD.DownloadFile = "";
                }
            }

            objD.Description = txtDescription.Text;

            objD.DownloadTitle = txtTitle.Text;
            objD.IsActive = true;
            objD.IsDisplay = chkDisplay.Checked;

            if (lblId.Text != null && lblId.Text != "")
            {

                Download CCM = s.Download.Get().Where(c => c.DownloadTitle == txtTitle.Text && c.DownloadId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objD.IsUpdatedOn = DateTime.Now;

                    objD.DownloadId = Convert.ToInt32(lblId.Text);
                     s.Download.Update(objD);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewDownloads");
                }
            }
            else
            {
                Download CCM = s.Download.Get().Where(c => c.DownloadTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objD.IsAddedOn = DateTime.Now;

                    s.Download.Add(objD);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewDownloads");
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