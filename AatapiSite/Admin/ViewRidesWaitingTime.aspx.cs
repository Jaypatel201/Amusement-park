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
    public partial class ViewRidesWaitingTime : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                bindDrp();
                bindData();



            }
        }

        void bindDrp()
        {
            List<RidesMaster> SOM = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                DrpRi.DataSource = SOM;
                DrpRi.DataValueField = "RideId";
                DrpRi.DataTextField = "ServiceTitle";
                DrpRi.DataBind();
                DrpRi.Items.Insert(0, new ListItem("--Select Ride--", "0"));

            }
            else
            {
                DrpRi.Items.Insert(0, new ListItem("--Select Ride--", "0"));
            }

            List<AdminLogin> UM = s.AdminLogin.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CanManageRide == true).ToList();
            if (SOM.Count > 0)
            {
                DrpEm.DataSource = UM;
                DrpEm.DataValueField = "AdminLoginId";
                DrpEm.DataTextField = "Name";
                DrpEm.DataBind();
                DrpEm.Items.Insert(0, new ListItem("--Select Employee--", "0"));

            }
            else
            {
                DrpRi.Items.Insert(0, new ListItem("--Select Employee--", "0"));
            }

        }


        void bindData()
        {
            DateTime Date = DateTime.Now;
            List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true ).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();

            rptr.DataSource = CL;
            rptr.DataBind();
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            bind();


        }

        void bind()
        {
            if (txtDate.Text == "" && DrpEm.SelectedValue == " 0" && DrpRi.SelectedValue == "0")
            {
                bindData();
            }
            else
            {
                if(txtDate.Text == "")
                {
                    if (DrpEm.SelectedValue == "0")
                    {
                        List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true && c.DG.RideId == Convert.ToInt32(DrpRi.SelectedValue)).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();

                        rptr.DataSource = CL;
                        rptr.DataBind();
                    }
                    else
                    {
                        if(DrpRi.SelectedValue == "0")
                        {
                            List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true && c.DG.EmployeeId == Convert.ToInt32(DrpEm.SelectedValue) ).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();

                            rptr.DataSource = CL;
                            rptr.DataBind();
                        }
                        else
                        {
                            List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true &&  c.DG.EmployeeId == Convert.ToInt32(DrpEm.SelectedValue) && c.DG.RideId == Convert.ToInt32(DrpRi.SelectedValue)).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();

                            rptr.DataSource = CL;
                            rptr.DataBind();
                        }

                    }
                }
                else
                {
                    if (DrpEm.SelectedValue == "0")
                    {
                        if (DrpRi.SelectedValue == "0")
                        {
                            List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true && c.DG.ApplicableDateTime == Convert.ToDateTime(txtDate.Text)).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();

                            rptr.DataSource = CL;
                            rptr.DataBind();
                        }
                        else
                        {
                            List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true && c.DG.ApplicableDateTime == Convert.ToDateTime(txtDate.Text) && c.DG.RideId == Convert.ToInt32(DrpRi.SelectedValue)).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();

                            rptr.DataSource = CL;
                            rptr.DataBind();
                        }
                    }
                    else
                    {
                        if (DrpRi.SelectedValue == "0")
                        {
                            List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true && c.DG.ApplicableDateTime == Convert.ToDateTime(txtDate.Text) && c.DG.EmployeeId == Convert.ToInt32(DrpEm.SelectedValue)).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();

                            rptr.DataSource = CL;
                            rptr.DataBind();
                        }
                        else
                        {
                            List<RidesWaitTimeSubModel> CL = s.RidesWaitTimeMaster.getRidesWaitTimeSubModel().Where(c => c.DG.IsCurrent == true && c.DG.ApplicableDateTime == Convert.ToDateTime(txtDate.Text) && c.DG.EmployeeId == Convert.ToInt32(DrpEm.SelectedValue) && c.DG.RideId == Convert.ToInt32(DrpRi.SelectedValue)).OrderByDescending(c => c.DG.RidesWaitTimeId).ToList();
                            
                            rptr.DataSource = CL;
                            rptr.DataBind();
                        }

                    }
                }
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