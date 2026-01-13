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
    public partial class AddEventType : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblid.Text = Request.QueryString["II"].ToString();

                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
            }
        }

        void BindData(int documemntId)
        {
            EventTypeMaster CIM = s.EventType.Get(documemntId);
            EventTypeMaster al = s.EventType.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.EventTypeId== documemntId).FirstOrDefault();
            if (al!=null)
            {
                txtTitle.Text = al.EventTypeName;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            EventTypeMaster CL = new EventTypeMaster();
           
          
            CL.EventTypeName = txtTitle.Text;
            CL.IsDisplay = chkDisplay.Checked;
            CL.IsActive = true;


            if (lblid.Text != null && lblid.Text != "")
            {

                EventTypeMaster CCM = s.EventType.Get().Where(c => c.EventTypeName == txtTitle.Text && c.EventTypeId != Convert.ToInt32(lblid.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsUpdatedOn = DateTime.Now;
                    CL.EventTypeId = Convert.ToInt32(lblid.Text);
                    s.EventType.Update(CL);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewEventType");
                }
            }
            else
            {
                EventTypeMaster CCM = s.EventType.Get().Where(c => c.EventTypeName == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsAddedOn = DateTime.Now;
                    EventTypeMaster CLS = s.EventType.Add(CL);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewEventType");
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