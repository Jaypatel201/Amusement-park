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
using System.Text;
using System.IO;
using System.Globalization;


namespace AatapiSite.Admin
{
    public partial class ManageDailyBookingRequest1 : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    string day = Convert.ToDateTime(DateTime.Now).Day.ToString();
                    string month = Convert.ToDateTime(DateTime.Now).Month.ToString();
                    string year = Convert.ToDateTime(DateTime.Now).Year.ToString();
                    string date;
                    if (month == "10" || month == "11" || month == "12")
                    {
                        date = day + "-" + month + "-" + year;
                    }
                    else
                    {
                        date = day + "-0" + month + "-" + year;
                    }
                    //u.MsgBox(date);
                    bindData(date);
                   // bindData(DateTime.Now.ToString("dd/MM/yyyy"));
                    txtBFromDate.Text = date;
                }
                catch (Exception ex)
                {
                    Response.Redirect("ManageDailyBookingRequest1.aspx");
                }
            }
        }

        void bindData(string date)
        {
            try
            {
              
                List<PackageBookingSubModel> CL = s.PackageBookingMaster.getPackageBookingSubModel().Where(c => c.PBM.BookingDate == Convert.ToDateTime(date)).OrderByDescending(c => c.PBM.IsAddedOn).ToList();
                if (CL.Count > 0)
                {
                    //u.MsgBox(CL.Count.ToString());
                    rptr.DataSource = CL;
                    rptr.DataBind();
                }
                else
                {
                    MsgBox("no data available");

                    rptr.DataSource = CL;
                    rptr.DataBind();
                }
                //List<PackageBookingMaster> CL = s.PackageBookingMaster.Get().Where(c=>c.BookingDate== date).OrderByDescending(c => c.IsAddedOn).ToList();
                //if(CL.Count>0)
                //{
                //    rptr.DataSource = CL;
                //    rptr.DataBind();
                //}
            }
            catch (Exception ex)
            {
                Response.Redirect("ManageDailyBookingRequest1.aspx");
            }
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
                Response.Redirect("ManageDailyBookingRequest1.aspx");
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            try
            {
                string day = Convert.ToDateTime(txtBFromDate.Text).Day.ToString();
                string month = Convert.ToDateTime(txtBFromDate.Text).Month.ToString();
                string year = Convert.ToDateTime(txtBFromDate.Text).Year.ToString();
                //string day = DateTime.ParseExact(txtBFromDate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture).Day.ToString();
                //string month = DateTime.ParseExact(txtBFromDate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture).Month.ToString();
                //string year = DateTime.ParseExact(txtBFromDate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture).Year.ToString();

                string date;
                if (month == "10" || month == "11" || month == "12")
                {
                    if (Convert.ToInt32(day) >= 10)
                    {
                        date = day + "-" + month + "-" + year;
                    }
                    else
                    {
                        date = "0" + day + "-" + month + "-" + year;
                    }
                }
                else
                {
                    if (Convert.ToInt32(day) >= 10)
                    {
                        date = day + "-0" + month + "-" + year;
                    }
                    else
                    {
                        date = "0" + day + "-0" + month + "-" + year;
                    }

                }
                //u.MsgBox(date);

                //u.MsgBox(date);
                bindData(date);
                //bindData(day+"/"+month+"/"+year);
            }
            catch (Exception ex)
            {
                Response.Redirect("ManageDailyBookingRequest1.aspx");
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