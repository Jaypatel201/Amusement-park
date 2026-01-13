using DataAccess;
using DataAccess.Entities;
using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite.Admin
{
    public partial class AddRideToEmployee : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    bindRide();
                    bindEmployee();
                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
                else
                {
                    bindEmployee();
                    bindRide();
                }
            }

        }

        void bindEmployee()
        {
            List<AdminLogin> SOM = s.AdminLogin.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CanManageRide == true).ToList();
            if (SOM.Count > 0)
            {
                DrpGC.DataSource = SOM;
                DrpGC.DataValueField = "AdminLoginId";
                DrpGC.DataTextField = "Name";
                DrpGC.DataBind();
                DrpGC.Items.Insert(0, new ListItem("--Select Employee--", "0"));

            }
            else
            {
                DrpGC.Items.Insert(0, new ListItem("--Select Employee--", "0"));
            }


        }

        void bindRide()
        {
            List<RidesMaster> SOM = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                drpRides.DataSource = SOM;
                drpRides.DataValueField = "RideId";
                drpRides.DataTextField = "ServiceTitle";
                drpRides.DataBind();
                drpRides.Items.Insert(0, new ListItem("--Select Ride--", "0"));

            }
            else
            {
                drpRides.Items.Insert(0, new ListItem("--Select Ride--", "0"));
            }


        }

        void BindMasterRecord(int documentID)
        {
            RidesAllocationToEmp al = s.RideAllocationToEmp.Get().Where(c => c.IsActive == true && c.RideEmpId == documentID).FirstOrDefault();
            if (al!=null)
            {
               
                DrpGC.SelectedValue = Convert.ToString(al.EmployeeId);
                drpRides.SelectedValue = Convert.ToString(al.RideId);
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
               

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                RidesAllocationToEmp CL = new RidesAllocationToEmp();
               


                if (!chkDisplay.Checked)
                {
                    CL.IsDisplay = false;
                }
                else
                {
                    CL.IsDisplay = true;
                }
                CL.EmployeeId = Convert.ToInt32(DrpGC.SelectedValue);
                CL.RideId = Convert.ToInt32(drpRides.SelectedValue);
                CL.IsActive = true;
              


                if (btnid.Text != null && btnid.Text != "")
                {
                    RidesAllocationToEmp CCM = s.RideAllocationToEmp.Get().Where(c => c.RideId == Convert.ToInt32(drpRides.SelectedValue) && c.RideEmpId != Convert.ToInt32(btnid.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsUpdatedOn = DateTime.Now;
                        CL.RideEmpId = Convert.ToInt32(btnid.Text);
                        RidesAllocationToEmp CLS = s.RideAllocationToEmp.Update(CL);

                        MsgThenRedirectTo("Data  Updated Successfully", "ViewRideToEmployee");
                    }
                }
                else
                {
                    RidesAllocationToEmp CCM = s.RideAllocationToEmp.Get().Where(c => c.RideId == Convert.ToInt32(drpRides.SelectedValue)).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsAddedOn = DateTime.Now;
                        RidesAllocationToEmp CLS = s.RideAllocationToEmp.Add(CL);

                        MsgThenRedirectTo("Data Inserted Successfully", "ViewRideToEmployee");
                    }
                }
            }
            catch (Exception ex)
            {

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