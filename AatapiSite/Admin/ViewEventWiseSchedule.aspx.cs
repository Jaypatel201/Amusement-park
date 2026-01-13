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
    public partial class ViewEventWiseSchedule : System.Web.UI.Page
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
                    DivAllAccess.Style.Add("display", "none");
                    DivEditOnlyAccess.Style.Add("display", "none");
                    DivDeleteOnlyAccess.Style.Add("display", "none");
                    DivNoAccess.Style.Add("display", "block");
                }
                else
                {
                    List<EventWiseScheduleSubModel> CL = s.EventwisescheduleMaster.getEventWiseScheduleSubModel().Where(c => c.ES.IsActive == true).OrderByDescending(c => c.ES.EventWiseScheduleId).ToList();
                    if (Type == "FullAccess")
                    {
                        rptrAllAccess.DataSource = CL;
                        rptrAllAccess.DataBind();

                    }
                    else if (Type == "DeleteOnly")
                    {
                        rptrDeleteOnly.DataSource = CL;
                        rptrDeleteOnly.DataBind();
                    }
                    else if (Type == "EditOnly")
                    {
                        repeaterEditOnly.DataSource = CL;
                        repeaterEditOnly.DataBind();
                    }
                    else if (Type == "ViewOnly")
                    {
                        rptrViewOnly.DataSource = CL;
                        rptrViewOnly.DataBind();
                    }

                }




            }
            catch (Exception ex)
            {
                Response.Redirect("ViewEventWiseSchedule.aspx");
            }
        }
        public string CheckAccess(int departmentid)
        {
            DepartmentMaster DM = s.DepartmentMaster.Get(departmentid);
            if (DM.CreateRights == true)
            {
                AnchorAdd.Style.Add("display", "block");
            }
            else
            {
                AnchorAdd.Style.Add("display", "none");
            }
            if (DM.ViewRights == true)
            {
                if (DM.EditRights == true && DM.DeleteRights == true)
                {
                    DivAllAccess.Style.Add("display", "block");
                    return "FullAccess";
                }
                else if (DM.EditRights != true && DM.DeleteRights == true)
                {
                    DivDeleteOnlyAccess.Style.Add("display", "block");
                    return "DeleteOnly";
                }
                else if (DM.EditRights == true && DM.DeleteRights != true)
                {
                    DivEditOnlyAccess.Style.Add("display", "block");

                    return "EditOnly";
                }
                else if (DM.EditRights != true && DM.DeleteRights != true)
                {
                    DivViewOnlyAccess.Style.Add("display", "block");

                    return "ViewOnly";
                }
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

                EventwisescheduleMaster objB = s.EventwisescheduleMaster.Get(Convert.ToInt32(e.CommandArgument));
                objB.IsActive = false;
                objB.IsUpdatedOn = DateTime.Now;
                s.EventwisescheduleMaster.Update(objB);

                MsgThenRedirectTo("Data Delete Successfully", "ViewEventWiseSchedule");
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