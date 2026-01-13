using DataAccess;
using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite.Admin
{
    public partial class AddAssignEmployeeToRide : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindDepartment();
            }

        }

        void bindDepartment()
        {
            List<AdminLogin> SOM = s.AdminLogin.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CanManageRide==true).ToList();
            if (SOM.Count > 0)
            {
                Drpemp.DataSource = SOM;
                Drpemp.DataValueField = "AdminLoginId";
                Drpemp.DataTextField = "Name";
                Drpemp.DataBind();
                Drpemp.Items.Insert(0, new ListItem("--Select Employee Name--", "0"));

            }
            else
            {
                Drpemp.Items.Insert(0, new ListItem("--Select Employee Name--", "0"));
            }
        }

        protected void DrpDn_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<RidesMaster> parent = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true ).ToList();
          
            List<RidesAllocationToEmp> ridecheck = s.RideAllocationToEmp.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.EmployeeId == Convert.ToInt32(Drpemp.SelectedItem.Value)).ToList();
            if (ridecheck.Count > 0)
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < parent.Count; i++)
                {
                    RidesAllocationToEmp objrol = ridecheck.Where(c => c.RideId == Convert.ToInt32(parent[i].RideId) ).FirstOrDefault();
                    if (objrol != null)
                    {
                        sb.Append("<div class='form-group'><span class='filled-in'><input class='chkmain chk" + parent[i].ServiceTitle.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + parent[i].RideId + "' name='" + parent[i].ServiceTitle + "' value='" + parent[i].ServiceTitle + "' checked='checked' onchange='funcheck(this)'><label for='PR" + parent[i].RideId + "'>" + parent[i].ServiceTitle + "</label></span></div>");
                    }
                    else
                    {
                        sb.Append("<div class='form-group'><span class='filled-in'><input class='chkmain chk" + parent[i].ServiceTitle.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + parent[i].RideId + "' name='" + parent[i].ServiceTitle + "' value='" + parent[i].ServiceTitle + "' onchange='funcheck(this)'><label for='PR" + parent[i].RideId + "'>" + parent[i].ServiceTitle + "</label></span></div>");
                    }
                }

                ltrlChk.InnerHtml = sb.ToString();
                UpClients.Update();
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < parent.Count; i++)
                {
                    sb.Append("<div class='form-group'><span class='filled-in'><input class='chkmain chk" + parent[i].ServiceTitle.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + parent[i].RideId + "' name='" + parent[i].ServiceTitle + "' value='" + parent[i].ServiceTitle + "'  onchange='funcheck(this)'><label for='PR" + parent[i].RideId + "'>" + parent[i].ServiceTitle + "</label></span></div>");


                   
                }

                ltrlChk.InnerHtml = sb.ToString();
                UpClients.Update();
            }
            btnsubmit.Style.Add("display", "block");
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "checkstring();", true);
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            if (HFStringgg.Value != "")
            {
                SqlConnection connection2 = new SqlConnection(ConfigurationManager.ConnectionStrings["AppDbContext"].ConnectionString);
                connection2.Open();
                SqlCommand cmd2 = new SqlCommand("delete from RidesAllocationToEmp WHERE EmployeeId = '" + Convert.ToInt32( Drpemp.SelectedItem.Value) + "';", connection2);
                cmd2.ExecuteNonQuery();
                connection2.Close();


                string[] menuids = HFStringgg.Value.Split(',');
                List<RidesMaster> allmenu = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
                for (int i = 0; i < menuids.Length; i++)
                {
                    RidesAllocationToEmp objroles = new RidesAllocationToEmp();
                    RidesMaster objmenu = allmenu.Where(c => c.RideId == Convert.ToInt32(menuids[i])).FirstOrDefault();
                    if (objmenu != null)
                    {
                        objroles.RideId = Convert.ToInt32(objmenu.RideId);
                        objroles.EmployeeId = Convert.ToInt32(Drpemp.SelectedValue);
                        objroles.IsActive = true;
                        objroles.IsDisplay = true;
                        objroles.IsAddedOn = DateTime.Now;
                        objroles.IsUpdatedOn = DateTime.Now;
                        s.RideAllocationToEmp.Add(objroles);
                    }
                }
                MsgThenRedirectTo("Data Updated Successfully !", "ViewRideToEmployee");
            }
            else
            {
               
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