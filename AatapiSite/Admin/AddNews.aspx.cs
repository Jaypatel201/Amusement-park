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
    public partial class AddNews : System.Web.UI.Page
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
            News al = s.News.Get().Where(c => c.NewsId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.Title;
                Date1.Text = al.PostedDate;
                RequiredFieldValidator4.Enabled = false;
                ViewState["FUimage"] = al.Image;
                img.ImageUrl = "../" + al.Image;
                img.Visible = true;
                txtDescription.Text = al.Description;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            News objNews = new News();
            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/News/" + filename1.Trim()));
                objNews.Image = "Upload/News/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    objNews.Image = ViewState["FUimage"].ToString();
                }
                else
                {
                    objNews.Image = "";
                }
            }

            objNews.Description = txtDescription.Text;
            objNews.PostedDate = Date1.Text;
            objNews.Title = txtTitle.Text;
            objNews.IsActive = true;
            objNews.IsDisplay = chkisdisplay.Checked;

            if (lblId.Text != null && lblId.Text != "")
            {
                News CCM = s.News.Get().Where(c => c.Title == txtTitle.Text && c.NewsId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objNews.IsUpdatedOn = DateTime.Now;

                    objNews.NewsId = Convert.ToInt32(lblId.Text);
                    s.News.Update(objNews);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewNews");
                }
            }
            else
            {
                News CCM = s.News.Get().Where(c => c.Title == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objNews.IsAddedOn = DateTime.Now;

                    s.News.Add(objNews);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewNews");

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