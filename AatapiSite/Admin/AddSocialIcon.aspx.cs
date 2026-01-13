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
    public partial class AddSocialIcon : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindSocialIcon(Convert.ToInt32(Request.QueryString["II"].ToString()));

                }
            }
        }
        void BindSocialIcon(int documentID)
        {
            SocialIconmanage al = s.SocialIconmanage.Get().Where(c => c.Id == documentID).FirstOrDefault();
            if (al != null)
            {
                txtName.Text = al.IconName;
                txtClass.Text = al.IconClass;
                TextUrl.Text = al.IconURL;
                ts3.Checked = Convert.ToBoolean(al.IsDisplay);
               
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {

            SocialIconmanage objS = new SocialIconmanage();

            objS.IconName = txtName.Text;
            objS.IconClass = txtClass.Text;
            objS.IconURL = TextUrl.Text;
            objS.IsActive = true;
            objS.IsDisplay = ts3.Checked;

            if (lblId.Text != null && lblId.Text != "")
            {
                SocialIconmanage CCM = s.SocialIconmanage.Get().Where(c => c.IconName == txtName.Text && c.Id != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objS.IsUpdatedOn = DateTime.Now;
                    objS.Id = Convert.ToInt32(lblId.Text);
                    SocialIconmanage CLS = s.SocialIconmanage.Update(objS);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewSocialIcon");

                }

            }
            else
            {
                SocialIconmanage CCM = s.SocialIconmanage.Get().Where(c => c.IconName == txtName.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objS.IsAddedOn = DateTime.Now;
                    SocialIconmanage CLS = s.SocialIconmanage.Add(objS);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewSocialIcon");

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