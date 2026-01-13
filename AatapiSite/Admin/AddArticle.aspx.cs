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
    public partial class AddArticle : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindArticle(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    
                }
            }
        }

        void BindArticle(int documentID)
        {

            Article al = s.Article.Get().Where(c => c.ArticleId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.Title;
                txtPostDate.Text = al.PostedDate;
                RequiredFieldValidator3.Enabled = false;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                ViewState["FUimage"] = al.Image;
                img.ImageUrl = "../" + al.Image;
                img.Visible = true;
                txtDescription.Text = al.Description;
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
           
                Article objArticle = new Article();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/Article/" + filename1.Trim()));
                    objArticle.Image = "Upload/Article/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        objArticle.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        objArticle.Image = "";
                    }
                }

                objArticle.Description = txtDescription.Text;
                objArticle.PostedDate = txtPostDate.Text;
                objArticle.Title = txtTitle.Text;
                objArticle.IsActive = true;
                objArticle.IsDisplay = chkisdisplay.Checked;

                if (lblId.Text != null && lblId.Text != "")
                {
                    Article CCM = s.Article.Get().Where(c => c.Title == txtTitle.Text && c.ArticleId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        objArticle.IsUpdatedOn = DateTime.Now;
                        objArticle.ArticleId = Convert.ToInt32(lblId.Text);
                         s.Article.Update(objArticle);
                        MsgThenRedirectTo("Data Updated Successfully", "ViewArticle");

                    }

                }
                else
                {
                    Article CCM = s.Article.Get().Where(c => c.Title == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        objArticle.IsAddedOn = DateTime.Now;
                         s.Article.Add(objArticle);
                        MsgThenRedirectTo("Data Inserted Successfully", "ViewArticle");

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
