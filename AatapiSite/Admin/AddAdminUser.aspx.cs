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
    public partial class AddAdminUser : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Request.QueryString["II"] != null)
                {
                    bindDepartment();
                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
                else
                {
                    bindDepartment();
                    string uuid = "PE-" + Guid.NewGuid().ToString("N").Substring(0, 10);
                    txtUUID.Text =  uuid;
                }
            }
        }

        void BindMasterRecord(int documentID)
        {
            AdminLogin RS = s.AdminLogin.Get().Where(C => C.AdminLoginId == documentID).FirstOrDefault();
            if (RS != null)
            {
                DrpDp.SelectedValue = Convert.ToString(RS.Department);
                txtName.Text = RS.Name;
                txtEmail.Text = RS.Email;
                txtMobile.Text = RS.Mobile;
                txtUUID.Text = RS.UUID;
                chkride.Checked = Convert.ToBoolean(RS.CanManageRide);
                chkisdisplay.Checked = Convert.ToBoolean(RS.IsDisplay);

            }
        }

        void bindDepartment()
        {
            List<DepartmentMaster> SOM = s.DepartmentMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                DrpDp.DataSource = SOM;
                DrpDp.DataValueField = "DepartmentId";
                DrpDp.DataTextField = "Name";
                DrpDp.DataBind();
                DrpDp.Items.Insert(0, new ListItem("--Select Department Name--", "0"));

            }
            else
            {
                DrpDp.Items.Insert(0, new ListItem("--Select Department Name--", "0"));
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            AdminLogin CL = new AdminLogin();
            CL.Department = DrpDp.SelectedValue;
            CL.Name = txtName.Text;
            CL.Mobile = txtMobile.Text;
            CL.Password = txtMobile.Text;
            CL.Email = txtEmail.Text;
            CL.UUID = txtUUID.Text;
            CL.UserName = txtUUID.Text;
            CL.CanManageRide = chkride.Checked;
            CL.IsDisplay = chkisdisplay.Checked;
            CL.IsActive = true;


            if (btnid.Text != null && btnid.Text != "")
            {
                CL.IsUpdatedOn = DateTime.Now;
                CL.AdminLoginId = Convert.ToInt32(btnid.Text);
                AdminLogin CLS = s.AdminLogin.Update(CL);

                MsgThenRedirectTo("Data Updated Successfully", "ViewAdminUser");
            }
            else
            {
                CL.IsAddedOn = DateTime.Now;
                AdminLogin CLS = s.AdminLogin.Add(CL);
                MsgThenRedirectTo("Data Inserted Successfully", "ViewAdminUser");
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