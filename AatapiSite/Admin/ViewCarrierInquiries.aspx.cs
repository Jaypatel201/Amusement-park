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
    public partial class ViewCarrierInquiries : System.Web.UI.Page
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
          
                List<CareerInquiry> CL = s.CareerInquiry.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderByDescending(c => c.CareerInquiryId).ToList();
                rptr.DataSource = CL;
                rptr.DataBind();
          
        }

        protected void rptr_ItemCommand(object source, RepeaterCommandEventArgs e)
        {

            if (e.CommandName == "Edit")
            {
                Response.Redirect("ViewCarrierInquiries.aspx?" + "II=" + e.CommandArgument.ToString());

            }
            if (e.CommandName == "Delete")
            {
                CareerInquiry objC = s.CareerInquiry.Get(Convert.ToInt32(e.CommandArgument));

                objC.IsDeletedOn = DateTime.Now;
                objC.IsActive = false;
                s.CareerInquiry.Update(objC);

                MsgThenRedirectTo("Data Deleted Successfully", "ViewCarrierInquiries");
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