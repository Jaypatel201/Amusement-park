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
    public partial class AddDepartmentMaster : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Request.QueryString["II"] != null)
                {
                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
            }
        }

        void BindMasterRecord(int documentID)
        {
            DepartmentMaster al = s.DepartmentMaster.Get().Where(C => C.IsActive == true && C.DepartmentId == documentID).FirstOrDefault();
            if (al!=null)
            {
             
                txtdepartmentname.Text = al.Name;
                ChkBoxiscreaterights.Checked = Convert.ToBoolean(al.CreateRights);
                ChkBoxiseditrights.Checked = Convert.ToBoolean(al.EditRights);
                ChkBoxisdeleterights.Checked = Convert.ToBoolean(al.DeleteRights);
                ChkBoxisviewrights.Checked = Convert.ToBoolean(al.ViewRights);
                ChkBoxisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
               
               


            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            DepartmentMaster CL = new DepartmentMaster();
            CL.Name = txtdepartmentname.Text;
            CL.CreateRights = ChkBoxiscreaterights.Checked;
            CL.EditRights = ChkBoxiseditrights.Checked;
            CL.DeleteRights = ChkBoxisdeleterights.Checked;
            CL.ViewRights = ChkBoxisviewrights.Checked;
            CL.IsDisplay = ChkBoxisdisplay.Checked;
            CL.IsActive = true;
           

            if (btnid.Text != null && btnid.Text != "")
            {
                CL.IsUpdatedOn = DateTime.Now;
                CL.DepartmentId = Convert.ToInt32(btnid.Text);
                DepartmentMaster CLS = s.DepartmentMaster.Update(CL);

                MsgThenRedirectTo("Data Updated Successfully", "ViewDepartmentMaster");
            }
            else
            {
                CL.IsAddedOn = DateTime.Now;
                DepartmentMaster CLS = s.DepartmentMaster.Add(CL);

                MsgThenRedirectTo("Data Inserted Successfully", "ViewDepartmentMaster");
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
    }
}