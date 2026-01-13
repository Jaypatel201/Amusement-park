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
    public partial class ManageContactInquiries : System.Web.UI.Page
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
                List<ContactDetailsInquiry> CL = s.ContactDetailsInquiry.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.CDId).ToList();
                rptr.DataSource = CL;
                rptr.DataBind();
            }
            catch (Exception ex)
            {
                Response.Redirect("ManageContactInquiries.aspx");
            }
        }

        protected void rptr_ItemCommand(object source, RepeaterCommandEventArgs e)
        {

            if (e.CommandName == "Edit")
            {
                Response.Redirect("ManageContactInquiries.aspx?" + "II=" + e.CommandArgument.ToString());

            }
            if (e.CommandName == "Delete")
            {
                ContactDetailsInquiry objC = s.ContactDetailsInquiry.Get(Convert.ToInt32(e.CommandArgument));

                objC.IsDeletedOn = DateTime.Now;
                objC.IsActive = false;
                s.ContactDetailsInquiry.Update(objC);

                MsgThenRedirectTo("Data Deleted Successfully", "ManageContactInquiries");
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