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
    public partial class AddEventOwner : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Request.QueryString["II"] != null)
                {
                    bindEvent();
                    lblid.Text = Request.QueryString["II"].ToString();

                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));


                }
                else
                {
                    bindEvent();


                }

            }
        }
        void bindEvent()
        {
            List<EventMaster> SOM = s.EventMaster.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                DrpGC.DataSource = SOM;
                DrpGC.DataValueField = "UUID";
                DrpGC.DataTextField = "EventName";
                DrpGC.DataBind();
                DrpGC.Items.Insert(0, new ListItem("--Select Event--", "0"));

            }
            else
            {
                DrpGC.Items.Insert(0, new ListItem("--Select Event--", "0"));
            }
        }
        void BindData(int documemntId)
        {
            UserMaster al = s.UserMasters.Get().Where(c => c.IsActive == true && c.UserId == documemntId).FirstOrDefault();
            if (al != null)
            {
                txtName.Text = al.Name;
                txtEmail.Text = al.Email;
                txtMobile.Text = al.Mobile;
                txtUUID.Text = al.UUID;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);

                UserAnalyticsMaster em = s.UserAnalyticsMaster.Get().Where(c => c.IsActive == true && c.UserId == documemntId).FirstOrDefault();
                DrpGC.SelectedValue = em.AnalyticsUUID;

            }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            if (lblid.Text != null && lblid.Text != "")
            {

                UserMaster CL = new UserMaster();

                CL.Name = txtName.Text;
                CL.Email = txtEmail.Text;
                CL.Mobile = txtMobile.Text;
                CL.Password = txtMobile.Text;

                CL.UUID = txtUUID.Text;

                CL.IsDisplay = chkDisplay.Checked;

                CL.IsActive = true;

                CL.IsAddedOn = DateTime.Now;



                CL.IsAddedOn = DateTime.Now;
                UserMaster ev = s.UserMasters.Update(CL);

                UserAnalyticsMaster UAM = new UserAnalyticsMaster();

                UAM.AnalyticsType = "PV";
                UAM.UserId = ev.UserId;
                UAM.UserUUID = ev.UUID;
                UAM.AnalyticsUUID = DrpGC.SelectedValue;
                UAM.IsActive = true;
                UAM.IsAddedOn = DateTime.Now;
                EventMaster em = s.EventMaster.Get().Where(c => c.UUID == DrpGC.SelectedValue).FirstOrDefault();

                UAM.AnalyticsId = em.EventId;
                UAM.StartDate = em.EventDateFrom;
                UAM.EndDate = em.EventDateTo;

                if (em.EventDays == "1")
                {
                    UAM.IsMultiDate = false;
                }
                else
                {
                    UAM.IsMultiDate = true;

                }
                s.UserAnalyticsMaster.Add(UAM);
                MsgThenRedirectTo("Data Add Successfully", "ViewEventOwner");



            }
            else
            {
                UserMaster us = s.UserMasters.Get().Where(c => c.Mobile == txtMobile.Text && c.IsActive == true).FirstOrDefault();
                if (us != null)
                {
                    UserAnalyticsMaster UAM = new UserAnalyticsMaster();

                    UAM.AnalyticsType = "PV";
                    UAM.UserId = us.UserId;
                    UAM.UserUUID = us.UUID;
                    UAM.AnalyticsUUID = DrpGC.SelectedValue;
                    UAM.IsActive = true;
                    UAM.IsAddedOn = DateTime.Now;
                    EventMaster em = s.EventMaster.Get().Where(c => c.UUID == DrpGC.SelectedValue).FirstOrDefault();

                    UAM.AnalyticsId = em.EventId;
                    UAM.StartDate = em.EventDateFrom;
                    UAM.EndDate = em.EventDateTo;

                    if (em.EventDays == "1")
                    {
                        UAM.IsMultiDate = false;
                    }
                    else
                    {
                        UAM.IsMultiDate = true;

                    }
                    s.UserAnalyticsMaster.Add(UAM);
                    MsgThenRedirectTo("Data Add Successfully", "ViewEventOwner");
                }
                else
                {

                    UserMaster CL = new UserMaster();

                    CL.Name = txtName.Text;
                    CL.Email = txtEmail.Text;
                    CL.Mobile = txtMobile.Text;
                    CL.Password = txtMobile.Text;

                    CL.UUID = txtUUID.Text;

                    CL.IsDisplay = chkDisplay.Checked;

                    CL.IsActive = true;

                    CL.IsAddedOn = DateTime.Now;



                    CL.IsAddedOn = DateTime.Now;
                    UserMaster ev = s.UserMasters.Add(CL);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewEventOwner");

                    UserAnalyticsMaster UAM = new UserAnalyticsMaster();

                    UAM.AnalyticsType = "PV";
                    UAM.UserId = ev.UserId;
                    UAM.UserUUID = ev.UUID;
                    UAM.AnalyticsUUID = DrpGC.SelectedValue;
                    UAM.IsActive = true;
                    UAM.IsAddedOn = DateTime.Now;
                    EventMaster em = s.EventMaster.Get().Where(c => c.UUID == DrpGC.SelectedValue).FirstOrDefault();

                    UAM.AnalyticsId = em.EventId;
                    UAM.StartDate = em.EventDateFrom;
                    UAM.EndDate = em.EventDateTo;

                    if (em.EventDays == "1")
                    {
                        UAM.IsMultiDate = false;
                    }
                    else
                    {
                        UAM.IsMultiDate = true;
                    }
                    s.UserAnalyticsMaster.Add(UAM);
                    MsgThenRedirectTo("Data Add Successfully", "ViewEventOwner");
                }
                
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

        public void MsgBox(string message)
        {
            Page page = HttpContext.Current.Handler as Page;
            if (page != null)
            {
                message = message.Replace("'", "'");
                ScriptManager.RegisterStartupScript(page, page.GetType(), "Message", "alert('" + message + "')", true);
            }
        }

        protected void txtMobile_TextChanged(object sender, EventArgs e)
        {
            UserMaster us = s.UserMasters.Get().Where(c => c.Mobile == txtMobile.Text).FirstOrDefault();
            if (us != null)
            {
                txtUUID.Text = us.UUID;
                txtEmail.Text = us.Email;
                txtName.Text = us.Name;
                
            }
            else
            {
                string uuid = "PV-" + Guid.NewGuid().ToString("N").Substring(0, 10);
                txtUUID.Text = uuid;
            }
        }
    }
}