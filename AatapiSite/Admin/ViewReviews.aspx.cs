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
    public partial class ViewReviews : System.Web.UI.Page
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
                    bindData(type);
                }
                else
                {
                    Response.Redirect("Default.aspx");
                }



            }

        }
        void bindData(string Type)
        {
            try
            {
                if (Type == "NoView")
                {

                    DivNoAccess.Style.Add("display", "block");
                }
                else
                {
                    List<RestaurantReview> P = s.RestaurantReview.Get().Where(c => c.IsActive == true).ToList();
                    if (Type == "ViewOnly")
                    {
                        rptr.DataSource = P;
                        rptr.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("ViewReviews.aspx");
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
        protected void rptr_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {

                Restaurant objB = s.Restaurant.Get(Convert.ToInt32(e.CommandArgument));
                objB.IsActive = false;
                objB.IsUpdatedOn = DateTime.Now;
                s.Restaurant.Update(objB);

                MsgThenRedirectTo("Data Delete Successfully", "ViewManageRestaurants");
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