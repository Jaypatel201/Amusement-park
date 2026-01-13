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
    public partial class ManageCMSMaster : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindData();
            }
        }
        void bindData()
        {
            try
            {
                List<CMSMaster> CL = s.CMSMaster.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.CmsName).ToList();
                DrpGC.DataSource = CL;
                DrpGC.DataTextField = "CmsName";
                DrpGC.DataValueField = "CmsID";
                DrpGC.DataBind();
                DrpGC.Items.Insert(0, new ListItem("Select Page", "0"));
            }
            catch (Exception ex)
            {
               // Response.Redirect("ManageCMSMaster.aspx");
            }
        }

        protected void DrpGC_SelectedIndexChanged(object sender, EventArgs e)
        {
            CMSMaster al = s.CMSMaster.Get(Convert.ToInt32(DrpGC.SelectedValue));
             txtDescription.Text = al.CmsContent;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            CMSMaster CL = s.CMSMaster.Get(Convert.ToInt32(DrpGC.SelectedValue));
            CL.CmsContent = txtDescription.Text;
            CL.IsUpdatedOn = DateTime.Now;
            s.CMSMaster.Update(CL);
            MsgThenRedirectTo("Data Updated Successfully", "ManageCMSMaster");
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