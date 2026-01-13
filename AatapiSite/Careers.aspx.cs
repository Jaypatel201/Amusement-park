using DataAccess;
using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
namespace AatapiSite
{
    public partial class Careers : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CMSMaster objCMS = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == 10).FirstOrDefault();
                if (objCMS != null)
                {
                  
                    ltrlContent.Text = objCMS.CmsContent;
                }
                BindCareer();
            }
        }
        void BindCareer()
        {

            List<CareerMaster> objCMS = s.CareerMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderByDescending(c=>c.IsAddedOn).ToList();
            if (objCMS.Count>0)
            {
                rptrCareer.DataSource = objCMS;
                rptrCareer.DataBind();
            }
            else
            {
                rptrCareer.DataSource = null;
                rptrCareer.DataBind();
            }
           


        }

        protected void rptrCareer_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName== "Apply")
            {
                CareerMaster CM = s.CareerMaster.Get(Convert.ToInt32(e.CommandArgument));
                HFPositionID.Value = CM.CareerId.ToString();
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "myfunction", "ShowModal();", true);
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
        protected void btnSubmit_ServerClick(object sender, EventArgs e)
        {
            CareerInquiry CM = s.CareerInquiry.Get().Where(c=>c.Email==txtEmail.Text && c.CareerId== Convert.ToInt32(HFPositionID.Value) && c.IsActive==true).FirstOrDefault();
            if (CM!=null)
            {
                MsgBox("You've already applied for this position, please wait for response...");
            }
            else
            {
                CareerInquiry CI = new CareerInquiry();
                string filetype1 = System.IO.Path.GetExtension(this.FUResume.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUResume.PostedFile.FileName);
                FUResume.PostedFile.SaveAs(Server.MapPath("~/Upload/Career/" + filename1.Trim()));
                CI.Resumefile = "Upload/Career/" + filename1.Trim();

                
                CI.Name = txtName.Text;
                CI.Email = txtEmail.Text;
                CI.Mobile = txtMobile.Text;
                CI.IsDisplay = true;
                CI.CareerId = Convert.ToInt32(HFPositionID.Value);
                CI.AppliedonDate = DateTime.Now;
                CI.IsActive = true;
                CI.IsAddedOn = DateTime.Now;
                s.CareerInquiry.Add(CI);
                MsgThenRedirectTo("Career Inquiry Submitted, our Executive will contact you soon!", "default");
            }
            
        }
    }
}