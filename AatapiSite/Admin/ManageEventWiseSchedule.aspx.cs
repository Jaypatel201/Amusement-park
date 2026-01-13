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
    public partial class ManageEventWiseSchedule : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                
               
                if (Request.QueryString["II"] != null)
                {
                    
                    bindEvent();
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    BindData();
                    binddrp();
                }
                else
                {
                    binddrp();
                    bindEvent();
                    
                }
            }
        }
        void BindData()
        {
            try
            {
                List<EventwisescheduleMaster> P = s.EventwisescheduleMaster.Get().Where(c => c.EventWiseScheduleId == Convert.ToInt32(lblId.Text) && c.IsActive == true).ToList();
                if (P.Count > 0)
                {
                    rptr.DataSource = P;
                    rptr.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("ManageEventWiseSchedule.aspx");
            }
        }

        void bindEvent()
        {
            List<EventMaster> SOM = s.EventMaster.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                DrpGC.DataSource = SOM;
                DrpGC.DataValueField = "EventId";
                DrpGC.DataTextField = "EventName";
                DrpGC.DataBind();
                DrpGC.Items.Insert(0, new ListItem("--Select Event --", "0"));

            }
            else
            {
                DrpGC.Items.Insert(0, new ListItem("--Select Event --", "0"));
            }

            List<RidesMaster> SAM = s.RidesMasters.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                drpride.DataSource = SAM;
                drpride.DataValueField = "ServiceTitle";
                drpride.DataTextField = "ServiceTitle";
                drpride.DataBind();
                drpride.Items.Insert(0, new ListItem("--Select Ride --", "0"));

            }
            else
            {
                drpride.Items.Insert(0, new ListItem("--Select Ride --", "0"));
            }
        }
        void BindData(int documentId)
        {
           
            EventwisescheduleMaster al = s.EventwisescheduleMaster.Get().Where(c => c.IsActive == true && c.EventWiseScheduleId == documentId).OrderByDescending(c => c.EventWiseScheduleId).FirstOrDefault();
            if (al!=null)
            {
                DrpGC.SelectedValue = Convert.ToInt32(al.EventId).ToString();
                txtdate.Text = Convert.ToDateTime(al.ScheduleDate).Date.ToString("yyyy-MM-dd"); ToString();
                txtName.Text = al.ScheduleName;
                txttimefrom.Text = Convert.ToDateTime(al.TimeFrom).ToLongTimeString();
                txttimeto.Text = Convert.ToDateTime(al.TimeTo).ToLongTimeString();
                drpVenutype.SelectedValue = Convert.ToInt32(al.VenuType).ToString();
                txtschedulesequences.Text = al.Shedulesheat;
                txtDescription.Text = al.Description;
                drpride.SelectedValue = al.Ride;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);


            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                EventwisescheduleMaster CL = new EventwisescheduleMaster();
                CL.EventId = Convert.ToInt32(DrpGC.SelectedValue);
                CL.ScheduleDate = Convert.ToDateTime(txtdate.Text);
                CL.TimeFrom = Convert.ToDateTime(txttimefrom.Text);
                CL.TimeTo = Convert.ToDateTime(txttimeto.Text);
                CL.ScheduleName = txtName.Text;
                CL.Shedulesheat = txtschedulesequences.Text;
                CL.VenuType = drpVenutype.SelectedValue;
                CL.Ride = drpride.SelectedValue;
                CL.Description = txtDescription.Text;
                CL.IsActive = true;
                CL.IsAddedOn = DateTime.Now;
                CL.IsDisplay = chkDisplay.Checked;

                if (lblId.Text != null && lblId.Text != "")
                {
                    EventwisescheduleMaster CCM = s.EventwisescheduleMaster.Get().Where(c => c.ScheduleName == txtName.Text && c.EventWiseScheduleId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsUpdatedOn = DateTime.Now;
                        CL.EventWiseScheduleId = Convert.ToInt32(lblId.Text);
                         s.EventwisescheduleMaster.Update(CL);

                        MsgThenRedirectTo("Data Updated Successfully", "ViewEventWiseSchedule");
                    }
                }
                else
                {
                    EventwisescheduleMaster CCM = s.EventwisescheduleMaster.Get().Where(c => c.ScheduleName == txtName.Text && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                       s.EventwisescheduleMaster.Add(CL);

                        MsgThenRedirectTo("Data Inserted Successfully", "ViewEventWiseSchedule");
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
        protected void rptr_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                

                    EventwisescheduleMaster al = s.EventwisescheduleMaster.Get().Where(c => c.EventWiseScheduleId == Convert.ToInt32(lblId.Text)).FirstOrDefault();
                    DrpGC.SelectedValue = Convert.ToString(al.EventId);
                    txtdate.Text = Convert.ToDateTime(al.ScheduleDate).ToString();
                    txtName.Text = al.ScheduleName;
                    txttimefrom.Text = Convert.ToDateTime(al.TimeFrom).ToString();
                    txttimeto.Text = Convert.ToDateTime(al.TimeTo).ToString();
                    drpVenutype.SelectedValue = Convert.ToString(al.VenuType);
                    txtschedulesequences.Text = al.Shedulesheat;
                    txtDescription.Text = al.Description;
                    chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);




            }
            if (e.CommandName == "Delete")
            {

                EventwisescheduleMaster objB = s.EventwisescheduleMaster.Get(Convert.ToInt32(e.CommandArgument));
                objB.IsActive = false;
                objB.IsUpdatedOn = DateTime.Now;
                s.EventwisescheduleMaster.Update(objB);

                MsgThenRedirectTo("Data Delete Successfully", "ViewRestaurants");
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

        void binddrp()
        {
            if (drpVenutype.SelectedValue == "2")
            {
                test1.Style.Add("display", "block");
                drp.Style.Add("display", "block");
                RequiredFieldValidator7.Enabled = true;

            }
            if (drpVenutype.SelectedValue == "1")
            {

                test1.Style.Add("display", "none");
                drp.Style.Add("display", "none");
                RequiredFieldValidator7.Enabled = false;
            }
            if (drpVenutype.SelectedValue == "0")
            {
                test1.Style.Add("display", "none");
                drp.Style.Add("display", "none");
                RequiredFieldValidator7.Enabled = false;
            }
        }
        protected void drpVenutype_SelectedIndexChanged(object sender, EventArgs e)
        {
            binddrp();
        }
    }
}