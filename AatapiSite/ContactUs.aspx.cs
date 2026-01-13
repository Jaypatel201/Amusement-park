using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Entities;
using DataAccess.Logic;
namespace AatapiSite
{
    public partial class ContactUs : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindCMSContent();
            }
        }
        void BindCMSContent()
        {

            CMSMaster objCMS = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == 18).FirstOrDefault();
            if (objCMS != null)
            {
                ltrlContent.Text = objCMS.CmsContent;
            }
            else
            {
                ltrlContent.Text = "";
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
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtEmail1.Text!="")
                {
                    MsgBox("Nice Try !");
                }
                else
                {
                    ContactDetailsInquiry CDI = new ContactDetailsInquiry();
                    CDI.Name = txtName.Text;
                    CDI.Email = txtEmail.Text;
                    CDI.Message = txtMessage.Text;
                    CDI.IsActive = true;
                    CDI.IsAddedOn = DateTime.Now;
                    CDI.IsUpdatedOn = DateTime.Now;
                    ContactDetailsInquiry CD = s.ContactDetailsInquiry.Add(CDI);
                    txtEmail.Text = "";
                    txtMessage.Text = "";
                    txtName.Text = "";
                    MsgThenRedirectTo("Inquiry Sent Successfully, Our Executive will contact you soon through given email", "Default");
                }
               
            }
            catch (Exception ex)
            {
                Response.Redirect("Default.aspx");
            }
        }
    }
}