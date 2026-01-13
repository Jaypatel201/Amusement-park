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
    public partial class AddDishtype : System.Web.UI.Page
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
                DrpRestaurant.DataSource = SOM;
                DrpRestaurant.DataValueField = "RestaurantName";
                DrpRestaurant.DataTextField = "RestaurantName";
                DrpRestaurant.DataBind();
                DrpRestaurant.Items.Insert(0, new ListItem("--Select Restaurant--", "0"));

            }
            else
            {
                DrpRestaurant.Items.Insert(0, new ListItem("--Select Restaurant--", "0"));
            }
        }

        void BindMasterRecord(int documentID)
        {
            Dishtype al = s.Dishtype.Get().Where(c => c.IsActive == true && c.DishTypeId == documentID).FirstOrDefault();
            if (al != null)
            {
                DrpRestaurant.SelectedValue = Convert.ToString(al.RestaurantName);
                txtDishType.Text = al.Name;
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.Symbol;
                img.ImageUrl = "../" + al.Symbol;
                img.Visible = true;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                Dishtype CL = new Dishtype();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/Restaurant/DishType/" + filename1.Trim()));
                    CL.Symbol = "Upload/Restaurant/DishType/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        CL.Symbol = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        CL.Symbol = "";
                    }
                }
                Restaurant rs = s.Restaurant.Get().Where(c => c.RestaurantName == DrpRestaurant.SelectedValue).FirstOrDefault();
                CL.RestaurantUUID = rs.UUID;
                CL.RestaurantName = DrpRestaurant.SelectedValue;
                CL.Name = txtDishType.Text;
                //CL.RestaurantUUID = CL.RC.UUID;
                CL.IsDisplay = chkDisplay.Checked;
                CL.IsActive = true;
                


                if (btnid.Text != null && btnid.Text != "")
                {
                    Dishtype CCM = s.Dishtype.Get().Where(c =>c.RestaurantName == DrpRestaurant.SelectedValue && c.Name == txtDishType.Text && c.DishTypeId != Convert.ToInt32(btnid.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsUpdatedOn = DateTime.Now;
                        CL.DishTypeId = Convert.ToInt32(btnid.Text);
                         s.Dishtype.Update(CL);

                        MsgThenRedirectTo("Data Updated Successfully", "ViewDishType");
                    }
                }
                else
                {
                    Dishtype CCM = s.Dishtype.Get().Where(c => c.RestaurantName == DrpRestaurant.SelectedValue && c.Name == txtDishType.Text && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsAddedOn = DateTime.Now;
                         s.Dishtype.Add(CL);

                        MsgThenRedirectTo("Data Inserted Successfully", "ViewDishType");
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
    }
}