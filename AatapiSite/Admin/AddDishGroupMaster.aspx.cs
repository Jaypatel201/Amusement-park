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
    public partial class AddDishGroupMaster : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Request.QueryString["II"] != null)
                {
                    bindRestaurant();
                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
                else
                {
                    bindRestaurant();
                }
            }
        }


        void bindRestaurant()
        {
            List<Restaurant> SOM = s.Restaurant.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                Drpselectres1.DataSource = SOM;
                Drpselectres1.DataValueField = "RestaurantId";
                Drpselectres1.DataTextField = "RestaurantName";

                Drpselectres1.DataBind();
                Drpselectres1.Items.Insert(0, new ListItem("--Select Restaurant--", "0"));

            }
            else
            {
                Drpselectres1.Items.Insert(0, new ListItem("--Select Restaurant--", "0"));
            }
        }

        void BindMasterRecord(int documentID)
        {
            DishGroupMaster al = s.DishGroupMaster.Get().Where(c => c.IsActive == true && c.DishgroupId == documentID).FirstOrDefault();
            if (al != null)
            {
                Drpselectres1.SelectedValue = Convert.ToString(al.Restaurant);
                txtDishgroup.Text = al.DGName;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.Icon;
                img.ImageUrl = "../" + al.Icon;
                img.Visible = true;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);

            }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            DishGroupMaster CL = new DishGroupMaster();
            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/Restaurant/Group/" + filename1.Trim()));
                CL.Icon = "Upload/Restaurant/Group/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    CL.Icon = ViewState["FUimage"].ToString();
                }
                else
                {
                    CL.Icon = "";
                }
            }
            CL.IsDisplay = chkDisplay.Checked;
            CL.Restaurant = Convert.ToInt32(Drpselectres1.SelectedValue);
            CL.DGName = txtDishgroup.Text;
            Restaurant RS = s.Restaurant.Get().Where(C => C.RestaurantId == CL.Restaurant).FirstOrDefault();
            CL.RestaurantUUID = RS.UUID;
            CL.IsActive = true;



            if (btnid.Text != null && btnid.Text != "")
            {
                DishGroupMaster CCM = s.DishGroupMaster.Get().Where(c => c.DGName == txtDishgroup.Text && c.DishgroupId != Convert.ToInt32(btnid.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsUpdatedOn = DateTime.Now;
                    CL.DishgroupId = Convert.ToInt32(btnid.Text);
                    s.DishGroupMaster.Update(CL);

                    MsgThenRedirectTo("Data Updated Successfully", "ViewDishGroupMaster");
                }
            }
            else
            {
                DishGroupMaster CCM = s.DishGroupMaster.Get().Where(c => c.DGName == txtDishgroup.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsAddedOn = DateTime.Now;
                     s.DishGroupMaster.Add(CL);

                    MsgThenRedirectTo("Data Inserted Successfully", "ViewDishGroupMaster");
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