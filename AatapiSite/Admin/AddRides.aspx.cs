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

namespace AatapiSite.Admin
{
    public partial class AddRides : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    bindDrp();
                }
                else
                {
                    bindDrp();
                }
            }
           
        }

        void bindDrp()
        {
            List<MapPointerMaster> SOM = s.MapPointerMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                Drppt.DataSource = SOM;
                Drppt.DataValueField = "MapPointerId";
                Drppt.DataTextField = "Name";
                Drppt.DataBind();
                Drppt.Items.Insert(0, new ListItem("--Select Map Pointer--", "0"));

            }
            else
            {
                Drppt.Items.Insert(0, new ListItem("--Select Map Pointer--", "0"));
            }
        }
        void BindMasterRecord(int documentID)
        {
           
            RidesMaster al = s.RidesMasters.Get().Where(c => c.RideId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.ServiceTitle;
                txtreelslink.Text = al.ReelsLink;
                txtGuestMustBe.Text = al.GuestMustBe;
                Drppt.SelectedValue = Convert.ToInt32(al.MapPointerID).ToString();
                DrpRidefor.SelectedValue = Convert.ToInt32(al.RideFor).ToString();
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.ServiceImage;
                img.ImageUrl = "../" + al.ServiceImage;
                img.Visible = true;
                RequiredFieldValidator3.Enabled = false;
                ViewState["FUHImage"] = al.ServiceHeaderImage;
                imgH.ImageUrl = "../" + al.ServiceHeaderImage;
                imgH.Visible = true;
                txtAgeInterest.Text = al.AgeInterest;
                txtRideType.Text = al.RideType;
                txtSRestriction.Text = al.Restriction;
                txtDescription.Text = al.ServiceDescription;
                ChkIsCrown.Checked = Convert.ToBoolean(al.IsCrown);
                
                ts3.Checked = Convert.ToBoolean(al.IsDisplay);
                ts4.Checked = Convert.ToBoolean(al.IsGroupA);
                IsDisplayOnHome.Checked = Convert.ToBoolean(al.IsDisplayHome);
                IsBlur.Checked = Convert.ToBoolean(al.IsBlur);
                txtBlurText.Text = al.BlurText;
                txtsortnum.Text = Convert.ToInt32(al.SortNum).ToString();

            }
        }
      

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            RidesMaster Rs = new RidesMaster();
            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath(@"~/Upload/Ride/" + filename1.Trim()));
                Rs.ServiceImage = "upload/Ride/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    Rs.ServiceImage = ViewState["FUimage"].ToString();
                }
                else
                {
                    Rs.ServiceImage = "";
                }
            }

            if (FUHImage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUHImage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUHImage.PostedFile.FileName);
                FUHImage.PostedFile.SaveAs(Server.MapPath(@"~/Upload/RideH/" + filename1.Trim()));
                Rs.ServiceHeaderImage = "Upload/RideH/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUHImage"] != null)
                {
                    Rs.ServiceHeaderImage = ViewState["FUHImage"].ToString();
                }
                else
                {
                    Rs.ServiceHeaderImage = "";
                }
            }

           
                Rs.IsDisplay = ts3.Checked;
      
            if (!ts4.Checked)
            {
                Rs.IsGroupA = false;
            }
            else
            {
                Rs.IsGroupA = true;
            }
            if (!IsDisplayOnHome.Checked)
            {
                Rs.IsDisplayHome = false;
            }
            else
            {
                Rs.IsDisplayHome = true;
            }
            if (!IsBlur.Checked)
            {
                Rs.IsBlur = false;
            }
            else
            {
                Rs.IsBlur = true;
                Rs.BlurText = txtBlurText.Text;
            }
            if (!ChkIsCrown.Checked)
            {
                Rs.IsCrown = false;
            }
            else
            {
                Rs.IsCrown = true;
            }
            Rs.ServiceTitle = txtTitle.Text;
            Rs.ReelsLink = txtreelslink.Text;
            Rs.MapPointerID = Convert.ToInt32(Drppt.SelectedValue);
            Rs.GuestMustBe = txtGuestMustBe.Text;
            Rs.RideFor = Convert.ToInt32(DrpRidefor.SelectedValue);
            Rs.AgeInterest = txtAgeInterest.Text;
            Rs.RideType = txtRideType.Text;
            Rs.Restriction = txtSRestriction.Text;
            Rs.ServiceDescription = txtDescription.Text;
            Rs.SortNum = Convert.ToInt32(txtsortnum.Text);
            Rs.IsActive = true;
            Rs.IsAddedOn = DateTime.Now;
            Rs.IsUpdatedOn = DateTime.Now;
            if (lblid.Text != null && lblid.Text != "")
            {
                RidesMaster CCM = s.RidesMasters.Get().Where(c => c.ServiceTitle == txtTitle.Text && c.RideId != Convert.ToInt32(lblid.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    Rs.RideId = Convert.ToInt32(lblid.Text);
                   
                    s.RidesMasters.Update(Rs);

                    MsgThenRedirectTo("Data Updated Successfully", "ViewRides");
                }
            }
            else
            {
                RidesMaster CCM = s.RidesMasters.Get().Where(c => c.ServiceTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    s.RidesMasters.Add(Rs);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewRides");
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