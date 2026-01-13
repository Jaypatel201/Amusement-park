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
    public partial class AddMapGroup : System.Web.UI.Page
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


            MapGroupMaster al = s.MapGroupMaster.Get().Where(c => c.MapGroupId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.MapGroupName;
               

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            MapGroupMaster CL = new MapGroupMaster();
           
            CL.MapGroupName = txtTitle.Text;
         
            CL.IsActive = true;
            if (lblId.Text != null && lblId.Text != "")
            {
                MapGroupMaster CCM = s.MapGroupMaster.Get().Where(c => c.MapGroupName == txtTitle.Text && c.MapGroupId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                  
                    CL.MapGroupId = Convert.ToInt32(lblId.Text);
                   s.MapGroupMaster.Update(CL);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewMapGroup");

                }

            }

            else
            {
                MapGroupMaster CCM = s.MapGroupMaster.Get().Where(c => c.MapGroupName == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                   
                    s.MapGroupMaster.Add(CL);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewMapGroup");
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