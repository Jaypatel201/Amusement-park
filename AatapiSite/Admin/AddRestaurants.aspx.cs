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
    public partial class AddRestaurants : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Request.QueryString["II"] != null)
                {
                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    bindDrp();
                }
                else
                {
                    string uuid = "RO-"+Guid.NewGuid().ToString("N").Substring(0, 10);
                 
                    txtuuid.Text = uuid;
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
            Restaurant al = s.Restaurant.Get().Where(c => c.IsActive == true && c.RestaurantId == documentID).FirstOrDefault();
            if (al != null)
            {

                txtowner.Text = al.OwnerName;
                txtemail.Text = al.Email;
                txtmobile.Text = al.Mobile;
                txtuuid.Text = al.UUID;
                Drppt.SelectedValue = Convert.ToInt32(al.MapPointerID).ToString();
                txtmobile.Text = al.Password;
                txtRestaurantName.Text = al.RestaurantName;
                txtSpecials.Text = al.Specials;
                txtLocation.Text = al.Location;
                chkIsVeg.Checked = Convert.ToBoolean(al.IsVeg);
                chkIsNonVeg.Checked = Convert.ToBoolean(al.IsNonVeg);
                chkIsJain.Checked = Convert.ToBoolean(al.IsJain);
                chkIsAlchohol.Checked = Convert.ToBoolean(al.IsAlchohol);
                chkIsInCarnival.Checked = Convert.ToBoolean(al.IsInCarnival);
                chkIsInFoodCourt.Checked = Convert.ToBoolean(al.IsInFoodCourt);
                chkIsInKiosk.Checked = Convert.ToBoolean(al.IsInKiosk);
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                txtDescription.Text = al.Description;
                RequiredFieldValidator9.Enabled = false;
                ViewState["FResu"] = al.Image;
                Image1.ImageUrl = "../" + al.Image;
                Image1.Visible = true;
                RequiredFieldValidator10.Enabled = false;
                ViewState["FUMenu"] = al.MenuCard;
                img.ImageUrl = "../" + al.MenuCard;
                img.Visible = true;

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            Restaurant CL = new Restaurant();
            if (FUMenu.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUMenu.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUMenu.PostedFile.FileName);
                FUMenu.PostedFile.SaveAs(Server.MapPath("~/Upload/Restaurant/Menu/" + filename1.Trim()));
                CL.MenuCard = "Upload/Restaurant/Menu/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUMenu"] != null)
                {
                    CL.MenuCard = ViewState["FUMenu"].ToString();
                }
                else
                {
                    CL.MenuCard = "";
                }
            }


            if (FResu.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FResu.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FResu.PostedFile.FileName);
                FResu.PostedFile.SaveAs(Server.MapPath("~/Upload/Restaurant/Restaurants/" + filename1.Trim()));
                CL.Image = "Upload/Restaurant/Restaurants/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FResu"] != null)
                {
                    CL.Image = ViewState["FResu"].ToString();
                }
                else
                {
                    CL.Image = "";
                }
            }

            CL.OwnerName = txtowner.Text;
            CL.Email = txtemail.Text;
            CL.Mobile = txtmobile.Text;
            CL.MapPointerID = Convert.ToInt32(Drppt.SelectedValue);
            CL.UUID = txtuuid.Text;
            CL.Password = txtmobile.Text;
            CL.RestaurantName = txtRestaurantName.Text;
            CL.Specials = txtSpecials.Text;
            CL.Location = txtLocation.Text;
            CL.IsVeg = chkIsVeg.Checked;
            CL.IsNonVeg = chkIsNonVeg.Checked;
            CL.IsJain = chkIsJain.Checked;
            CL.IsAlchohol = chkIsAlchohol.Checked;
            CL.IsInCarnival = chkIsInCarnival.Checked;
            CL.IsInFoodCourt = chkIsInFoodCourt.Checked;
            CL.IsInKiosk = chkIsInKiosk.Checked;
            CL.IsDisplay = chkisdisplay.Checked;
            CL.Description = txtDescription.Text;
            CL.IsActive = true;



            if (btnid.Text != null && btnid.Text != "")
            {
                Restaurant CCM = s.Restaurant.Get().Where(c => c.RestaurantName == txtRestaurantName.Text && c.RestaurantId != Convert.ToInt32(btnid.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsUpdatedOn = DateTime.Now;
                    CL.RestaurantId = Convert.ToInt32(btnid.Text);
                     s.Restaurant.Update(CL);

                    MsgThenRedirectTo("Data Updated Successfully", "ViewRestaurants");

                }


            }
            else
            {
                Restaurant CCM = s.Restaurant.Get().Where(c => c.RestaurantName == txtRestaurantName.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    s.Restaurant.Add(CL);

                    MsgThenRedirectTo("Data Inserted Successfully", "ViewRestaurants");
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


