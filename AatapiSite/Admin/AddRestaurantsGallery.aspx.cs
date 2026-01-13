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
    public partial class AddRestaurantsGallery : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindRestaurant();
                if (Request.QueryString["II"] != null)
                {


                    int documentID = Convert.ToInt32(Request.QueryString["II"].ToString());

                    btnid.Text = Convert.ToString(documentID);
                    BindMasterRecord(documentID);


                }
            }
        }

        void bindRestaurant()
        {
            List<Restaurant> SOM = s.Restaurant.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                DrpRestaurant.DataSource = SOM;
                DrpRestaurant.DataValueField = "RestaurantId";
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
            List<RestaurantGallery> RS = s.RestaurantGallery.Get().Where(c => c.IsActive == true && c.RestaurantGalleryId == documentID).ToList();
            if (RS.Count > 0)
            {
                RestaurantGallery al = s.RestaurantGallery.Get().Where(c => c.RestaurantGalleryId == documentID).FirstOrDefault();
                DrpRestaurant.SelectedValue =Convert.ToInt32( al.RestaurantId).ToString();
                txtDGTitle.Text = al.DGTitle;
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.Image;
                img.ImageUrl = "../" + al.Image;
                img.Visible = true;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            try
            {
                RestaurantGallery CL = new RestaurantGallery();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/upload/Restaurant/Gallery/" + filename1.Trim()));
                    CL.Image = "upload/Restaurant/Gallery/" + filename1.Trim();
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
                CL.RestaurantId = Convert.ToInt32(DrpRestaurant.SelectedValue);
                CL.DGTitle = txtDGTitle.Text;
                CL.IsActive = true;
                CL.IsAddedOn = DateTime.Now;


                if (btnid.Text != null && btnid.Text != "")
                {
                    RestaurantGallery CCM = s.RestaurantGallery.Get().Where(c => c.DGTitle == txtDGTitle.Text && c.RestaurantGalleryId != Convert.ToInt32(btnid.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {

                        CL.IsUpdatedOn = DateTime.Now;
                        CL.RestaurantGalleryId = Convert.ToInt32(btnid.Text);
                        s.RestaurantGallery.Update(CL);

                        MsgThenRedirectTo("Data Updated Successfully", "ViewRestaurantsGallery");
                    }
                }
                else
                {
                    RestaurantGallery CCM = s.RestaurantGallery.Get().Where(c => c.DGTitle == txtDGTitle.Text && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                       s.RestaurantGallery.Add(CL);

                        MsgThenRedirectTo("Data Inserted Successfully", "ViewRestaurantsGallery");
                    }
                }
            }
            catch(Exception ex)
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