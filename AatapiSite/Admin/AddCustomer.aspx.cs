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
    public partial class AddCustomer : System.Web.UI.Page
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
                else
                {
                    string uuid = "PV-"+Guid.NewGuid().ToString("N").Substring(0, 8);
                    txtUUID.Text =  uuid;
                }
            }
            void BindData(int UserId)
            {
              
                UserMaster al = s.UserMasters.Get().Where(c => c.IsActive == true ).OrderByDescending(c => c.UserId == UserId).FirstOrDefault();
                if (al!=null)
                {
                    txtName.Text = al.Name;
                    txtEmail.Text = al.Email;
                   
                    txtMobile.Text = al.Mobile;
                    txtUUID.Text = al.UUID;
                    chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                }
            }


        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            //UserMaster objUser = new UserMaster();
            //objUser.Name = txtName.Text;
            //objUser.Email = txtEmail.Text;
            //objUser.Password = txtMobile.Text;
            //objUser.Mobile = txtMobile.Text;
            //objUser.UUID = txtUUID.Text;
            //objUser.UserType= "PV";
            //objUser.IsDisplay = chkisdisplay.Checked;
            //objUser.IsActive = true;
            //objUser.IsNormal = true;
            //objUser.IsEventGuest = false;
            //objUser.IsEventOwner = false;
            //objUser.IsAddedOn = DateTime.Now;

            //if (lblId.Text != null && lblId.Text != "")
            //{
            //    objUser.IsUpdatedOn = DateTime.Now;
            //    objUser.UserId = Convert.ToInt32(lblId.Text);
            //    UserMaster CLS = s.UserMasters.Update(objUser);
            //    MsgThenRedirectTo("Data Updated Successfully", "ViewCustomer");
            //}
            //else
            //{
            //    objUser.IsAddedOn = DateTime.Now;
            //    UserMaster CLS = s.UserMasters.Add(objUser);
            //    MsgThenRedirectTo(" Data Inserted Successfully", "ViewCustomer");
            //}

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