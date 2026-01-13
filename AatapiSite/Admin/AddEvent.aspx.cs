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
    public partial class AddEvent : System.Web.UI.Page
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
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
                else
                {
                    bindEvent();
                    string uuid = "EV-"+Guid.NewGuid().ToString("N").Substring(0, 10);
                    txtUuid.Text = uuid;
                }
            }
        }
        void bindEvent()
        {
            List<EventTypeMaster> SOM = s.EventType.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                DrpGC.DataSource = SOM;
                DrpGC.DataValueField = "EventTypeName";
                DrpGC.DataTextField = "EventTypeName";
                DrpGC.DataBind();
                DrpGC.Items.Insert(0, new ListItem("--Select Event Type--", "0"));

            }
            else
            {
                DrpGC.Items.Insert(0, new ListItem("--Select Event Type--", "0"));
            }
        }
        void BindMasterRecord(int documentID)
        {
            EventMaster al = s.EventMaster.Get().Where(c => c.IsActive == true && c.EventId == documentID).FirstOrDefault();
            if (al!=null)
            {
                bindEvent();
                DrpGC.SelectedValue = Convert.ToString(al.EventTypeId);
                txtName.Text = al.EventName;
                txtdatefrom.Text = Convert.ToDateTime(al.EventDateFrom).Date.ToString("yyyy-MM-dd"); ToString();
                txtdateto.Text = Convert.ToDateTime(al.EventDateTo).Date.ToString("yyyy-MM-dd"); ToString();
                txteventdays.Text = al.EventDays;
                txtApproxparking.Text = al.ApproxParking;
                chkpr.Checked = Convert.ToBoolean(al.AloatParking);
                txtUuid.Text = al.UUID;
                txtApproxguest.Text = al.ApproxGuest;
                RequiredFieldValidator11.Enabled = false;
                ViewState["FUimage"] = al.EventImg;
                img.ImageUrl = "../" + al.EventImg;
                img.Visible = true;
                drpParking.SelectedValue = al.ParkingFor;
                txtDescription.Text = al.Description;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);


            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                EventMaster CL = new EventMaster();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/Event/" + filename1.Trim()));
                    CL.EventImg = "Upload/Event/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        CL.EventImg = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        CL.EventImg = "";
                    }
                }
                CL.EventTypeId = Convert.ToString(DrpGC.SelectedValue);
                CL.EventName = txtName.Text;
                CL.EventDateFrom = Convert.ToDateTime(txtdatefrom.Text);
                CL.EventDateTo = Convert.ToDateTime(txtdateto.Text);
                CL.UUID = txtUuid.Text;
                CL.EventDays = txteventdays.Text;
                CL.ApproxParking = txtApproxparking.Text;
                CL.ApproxGuest = txtApproxguest.Text;
                CL.AloatParking = chkpr.Checked;
                if(chkpr.Checked== true)
                {
                    CL.ParkingUUID = Guid.NewGuid().ToString("N").Substring(0, 8);
                }
                else
                {
                    CL.ParkingUUID = "";
                }
                
                CL.ParkingFor = drpParking.SelectedValue;
                CL.IsDisplay = true;
                CL.Description = txtDescription.Text;
                CL.IsActive = true;
              


                if (lblId.Text != null && lblId.Text != "")
                {
                    CL.IsUpdatedOn = DateTime.Now;
                    CL.EventId = Convert.ToInt32(lblId.Text);
                    s.EventMaster.Update(CL);

                    MsgThenRedirectTo("Data Updated Successfully", "ViewEvent");
                }
                else
                {
                    CL.IsAddedOn = DateTime.Now;
                     s.EventMaster.Add(CL);

                    MsgThenRedirectTo("Data Inserted Successfully", "ViewEvent");
                }
            }
            catch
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

        protected void txtdateto_TextChanged(object sender, EventArgs e)
        {
            DateTime from = Convert.ToDateTime(txtdatefrom.Text);
            DateTime to = Convert.ToDateTime(txtdateto.Text);
            var date = (to - from).TotalDays +1;
            txteventdays.Text = Convert.ToString(date);
        }

        //protected void txtdatefrom_TextChanged(object sender, EventArgs e)
        //{
        //    DateTime from = Convert.ToDateTime(txtdatefrom.Text);
        //    DateTime to = Convert.ToDateTime(txtdateto.Text);
        //    var date = (to - from).TotalDays + 1;
        //    txteventdays.Text = Convert.ToString(date);
        //}
    }
}