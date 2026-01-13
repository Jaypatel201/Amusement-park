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
    public partial class AddFAQ : System.Web.UI.Page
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
            FAQ al = s.FAQ.Get().Where(c => c.FaqId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.Title;
                txtDescription.Text = al.Description;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            FAQ objF = new FAQ();

            objF.Description = txtDescription.Text;
            objF.Title = txtTitle.Text;
            objF.IsActive = true;
            objF.IsDisplay = chkisdisplay.Checked;

            if (lblId.Text != null && lblId.Text != "")
            {
                FAQ CCM = s.FAQ.Get().Where(c => c.Title == txtTitle.Text && c.FaqId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objF.IsUpdatedOn = DateTime.Now;

                    objF.FaqId = Convert.ToInt32(lblId.Text);
                     s.FAQ.Update(objF);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewFAQ");
                }
            }
            else
            {
                FAQ CCM = s.FAQ.Get().Where(c => c.Title == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objF.IsAddedOn = DateTime.Now;

                    s.FAQ.Add(objF);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewFAQ");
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