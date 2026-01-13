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
    public partial class AddRestaurantsWiseMenu : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                
                if (Request.QueryString["II"] != null)
                {
                    BindRestaurant();
                  
                    BindDishGroup();

                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
                else
                {
                    BindRestaurant();
                    BindDishType(  );
                    BindDishGroup();
                }
            }
        }

        void BindMasterRecord(int documentID)
        {
            RestaurantWiseMenuMaster al = s.RestaurantWiseMenu.Get().Where(c => c.IsActive == true && c.RestaurantwisemenuId == documentID).FirstOrDefault();
            if (al!=null)
            {
                drpRestaurants.SelectedValue = Convert.ToString(al.RestaurantName);
                BindDishType();
                DrpDishGroup.SelectedValue = Convert.ToString(al.DishGroup);
                DrpDishType.SelectedValue = Convert.ToString(al.DishType);
                txtItemName.Text = al.ItemName;
                txtItemprice.Text = al.ItemPrice;
                txtsearch.Text = al.SearchTags;
                txtfpt.Text = al.FoodPreparationTime;
                RequiredFieldValidator3.Enabled = false;
                ViewState["FUimage"] = al.Image;
                img.ImageUrl = "../" + al.Image;
                img.Visible = true;
                txtDescription.Text = al.Description;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
                chkAvailable.Checked = Convert.ToBoolean(al.IsAvailable);

            }
        }
        void BindRestaurant()
        {
            List<Restaurant> SOM = s.Restaurant.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                drpRestaurants.DataSource = SOM;
                drpRestaurants.DataValueField = "RestaurantName";
                drpRestaurants.DataTextField = "RestaurantName";
                drpRestaurants.DataBind();
                drpRestaurants.Items.Insert(0, new ListItem("--Select Restaurant--", "0"));
                //BindDishType();
            }
            else
            {
                drpRestaurants.Items.Insert(0, new ListItem("--Select Restaurant--", "0"));
            }
        }
        void BindDishType()
        {
            List<Dishtype> SOM = s.Dishtype.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RestaurantName == drpRestaurants.SelectedValue).ToList();
            if (SOM.Count > 0)
            {
                DrpDishType.DataSource = SOM;
                DrpDishType.DataValueField = "Name";
                DrpDishType.DataTextField = "Name";
                DrpDishType.DataBind();
                DrpDishType.Items.Insert(0, new ListItem("--Select Dish Type--", "0"));

            }
            else
            {
                DrpDishType.DataSource = SOM;
                DrpDishType.DataValueField = "Name";
                DrpDishType.DataTextField = "Name";
                DrpDishType.DataBind();
                DrpDishType.Items.Insert(0, new ListItem("--Select Dish Type--", "0"));
            }
        }

        void BindDishGroup()
        {
            List<DishGroupMaster> SOM = s.DishGroupMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                DrpDishGroup.DataSource = SOM;
                DrpDishGroup.DataValueField = "DGName";
                DrpDishGroup.DataTextField = "DGName";
                DrpDishGroup.DataBind();
                DrpDishGroup.Items.Insert(0, new ListItem("--Select Dish Group--", "0"));

            }
            else
            {
                DrpDishGroup.Items.Insert(0, new ListItem("--Select Dish Group--", "0"));
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            try
            {

                RestaurantWiseMenuMaster CL = new RestaurantWiseMenuMaster();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath(@"~/Upload/RWM/" + filename1.Trim()));
                    CL.Image = "Upload/RWM/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        CL.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        CL.Image = "";
                    }
                }


                if (!chkDisplay.Checked)
                {
                    CL.IsDisplay = false;
                }
                else
                {
                    CL.IsDisplay = true;
                }

                if (!chkAvailable.Checked)
                {
                    CL.IsAvailable = false;
                 
                }
                else
                {
                    CL.IsAvailable = true;
                }
                Restaurant rs = s.Restaurant.Get().Where(c => c.RestaurantName == drpRestaurants.SelectedValue).FirstOrDefault();
                CL.RestaurantUUID = rs.UUID;
                CL.RestaurantName = drpRestaurants.SelectedValue;
                CL.DishGroup = Convert.ToString(DrpDishGroup.SelectedValue);
                CL.DishType = Convert.ToString(DrpDishType.SelectedValue);
                CL.ItemName = txtItemName.Text;
                CL.ItemPrice = txtItemprice.Text;
                CL.SearchTags = txtsearch.Text;
                CL.FoodPreparationTime = txtfpt.Text;
                CL.Description = txtDescription.Text;
                CL.IsActive = true;
              

                if (btnid.Text != null && btnid.Text != "")
                {
                    RestaurantWiseMenuMaster CCM = s.RestaurantWiseMenu.Get().Where(c => c.ItemName == txtItemName.Text && c.RestaurantwisemenuId != Convert.ToInt32(btnid.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsUpdatedOn = DateTime.Now;
                        CL.RestaurantwisemenuId = Convert.ToInt32(btnid.Text);
                         s.RestaurantWiseMenu.Update(CL);

                        MsgThenRedirectTo("Data Updated Successfully", "ViewRestaurantsWiseMenu");
                    }
                }
                else
                {
                    RestaurantWiseMenuMaster CCM = s.RestaurantWiseMenu.Get().Where(c => c.ItemName == txtItemName.Text && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsAddedOn = DateTime.Now;

                         s.RestaurantWiseMenu.Add(CL);

                        MsgThenRedirectTo("Data Inserted Successfully", "ViewRestaurantsWiseMenu");
                    }
                }
            }
            catch (Exception ex)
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

        protected void drpRestaurants_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindDishType();
        }
    }
}