using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Logic;
using DataAccess.Entities;
using System.Drawing;
using DataAccess.Model;

namespace AatapiSite.Admin
{
    public partial class ManageDailyBookingRequest : System.Web.UI.Page
    {

        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.Cookies["UD"] != null && Request.Cookies["UN"] != null && Request.Cookies["UI"] != null)
                {
                    int DeptID = Convert.ToInt32(Request.Cookies["UD"].Value.ToString());
                    string type = CheckAccess(DeptID);
                    bindData();
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }



            }
        }
        void bindData()
        {
            try
            {
                List<PackageBookingMaster> CLS = s.PackageBookingMaster.Get().Where(c =>
                c.BookingDate >= DateTime.Now || c.BookingDate >= DateTime.Now.AddDays(1)).OrderByDescending(c => c.PackageBookingId).ToList();

                //List <PackageBookingMaster> CL = s.PackageBookingMaster.Get().Where(c =>
                //     (DateTime.ParseExact(c.BookingDate.ToString().Replace("-", "/"),
                //        "dd/MM/yyyy",
                //        System.Globalization.CultureInfo.InvariantCulture)
                //        >= 
                        
                        
                //        DateTime.ParseExact(DateTime.Now.ToString("dd/MM/yyyy").Replace("-", "/"),
                //        "dd/MM/yyyy", 
                //        System.Globalization.CultureInfo.InvariantCulture))



                //        || 
                //        (DateTime.ParseExact(c.BookingDate.ToString().Replace("-", "/"),
                //        "dd/MM/yyyy", 
                //        System.Globalization.CultureInfo.InvariantCulture) 
                //        >= 
                //        DateTime.ParseExact(DateTime.Now.AddDays(1).ToString("dd/MM/yyyy").Replace("-", "/"),
                //        "dd/MM/yyyy", 
                //        System.Globalization.CultureInfo.InvariantCulture))).OrderByDescending(c => c.PackageBookingId).ToList();
                   
                        rptr.DataSource = CLS;
                        rptr.DataBind();
                    
                
            }
            catch (Exception ex)
            {

            }
        }
        public string CheckAccess(int departmentid)
        {
            DepartmentMaster DM = s.DepartmentMaster.Get(departmentid);
         
            if (DM.ViewRights == true)
            {
             
                
                    DivViewOnlyAccess.Style.Add("display", "block");

                    return "ViewOnly";
                
            }
            else
            {
                return "NoView";
            }
            return "";
        }
        protected void rptr_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
                {
                    HiddenField HFPackageBookingId = e.Item.FindControl("HFPackageBookingId") as HiddenField;
                    Repeater rptrPackages = e.Item.FindControl("rptrPackages") as Repeater;
                    List<PackageBookingDetail> PBD = s.PackageBookingDetail.Get().Where(c => c.PackageBookingId == Convert.ToInt32(HFPackageBookingId.Value)).ToList();
                    if (PBD.Count > 0)
                    {
                        rptrPackages.DataSource = PBD;
                        rptrPackages.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("ManageDailyBookingRequest.aspx");
            }
        }
    }

}
