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
    public partial class AddRidesGallery : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    BindRide();

                    lblid.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));

                  

                }
                else
                {
                    BindRide();

                    Binddrp();

                }


            }
        }
        void BindData(int documentID)
        {

            RidesGallery al = s.RideGallery.Get().Where(c => c.RideGalleryId == documentID).FirstOrDefault();
            if (al != null)
            {
                drpselectride.SelectedValue = Convert.ToInt32(al.RideId).ToString();
                DrpFileType.SelectedValue = al.GalleryType;
                if (DrpFileType.SelectedValue == "Photo")
                {
                    //url.Visible = false;
                    //img.Visible = true;
                    test1.Style.Add("display", "none");
                    url.Style.Add("display", "none");
                    test.Style.Add("display", "block");
                    pic.Style.Add("display", "block");
                    RequiredFieldValidator6.Enabled = false;
                    RequiredFieldValidator1.Enabled = true;

                }
                if (DrpFileType.SelectedValue == "Video")
                {
                    //url.Visible = true;
                    //img.Visible = false;

                    test.Style.Add("display", "none");
                    pic.Style.Add("display", "none");
                    url.Style.Add("display", "block");
                    test1.Style.Add("display", "block");
                    RequiredFieldValidator1.Enabled = false;
                    RequiredFieldValidator6.Enabled = true;
                }

                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.PathUrl;
                img.ImageUrl = "../" + al.PathUrl;
                img.Visible = true;

                txtUrl.Text = al.PathUrl;
                ts3.Checked = Convert.ToBoolean(al.IsDisplay);
                BindRide();
            }

        }

        void BindRide()
        {
            List<RidesMaster> COM = s.RidesMasters.Get().Where(c => c.IsActive == true).OrderBy(c => c.RideId).ToList();
            {
                if (COM.Count > 0)
                {
                    drpselectride.DataSource = COM;
                    drpselectride.DataValueField = "RideId";
                    drpselectride.DataTextField = "ServiceTitle";
                    drpselectride.DataBind();
                    drpselectride.Items.Insert(0, new ListItem("--Select Rides--", "0"));
                }
                else
                {
                    drpselectride.Items.Insert(0, new ListItem("--Select Rides--", "0"));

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
        void Binddrp()
        {

            if (DrpFileType.SelectedValue == "Photo")
            {
                //url.Visible = false;
                //img.Visible = true;
                test1.Style.Add("display", "none");
                url.Style.Add("display", "none");
                test.Style.Add("display", "block");
                pic.Style.Add("display", "block");
                RequiredFieldValidator6.Enabled = false;
                RequiredFieldValidator1.Enabled = true;

            }
            if (DrpFileType.SelectedValue == "Video")
            {
                //url.Visible = true;
                //img.Visible = false;

                test.Style.Add("display", "none");
                pic.Style.Add("display", "none");
                url.Style.Add("display", "block");
                test1.Style.Add("display", "block");
                RequiredFieldValidator1.Enabled = false;
                RequiredFieldValidator6.Enabled = true;
            }
            if (DrpFileType.SelectedValue == "0")
            {
                //url.Visible = false;
                //img.Visible = false;
                url.Style.Add("display", "none");
                pic.Style.Add("display", "none");
                test.Style.Add("display", "none");
                test1.Style.Add("display", "none");
            }
        }

        protected void drpselectride_SelectedIndexChanged(object sender, EventArgs e)
        {
            Binddrp();
        }

        protected void btnsubmit_Click1(object sender, EventArgs e)
        {
            RidesGallery objRide = new RidesGallery();

            objRide.RideId = Convert.ToInt32(drpselectride.SelectedValue);

            objRide.GalleryType = DrpFileType.SelectedValue;
            if(DrpFileType.SelectedValue== "Photo")
            {
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/RidesGallery/" + filename1.Trim()));
                    objRide.PathUrl = "Upload/RidesGallery/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        objRide.PathUrl = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        objRide.PathUrl = "";
                    }
                }
                txtUrl.Enabled = false;
            }
            else
            {
                objRide.PathUrl = txtUrl.Text;
                FUimage.Enabled =false ;
            }



            objRide.IsDisplay = ts3.Checked;
            objRide.IsActive = true;



            if (lblid.Text != null && lblid.Text != "")
            {
                RidesGallery CCM = s.RideGallery.Get().Where(c => c.PathUrl == txtUrl.Text && c.PathUrl == FUimage.FileName && c.RideGalleryId != Convert.ToInt32(lblid.Text) && c.IsActive == true).FirstOrDefault();


                if (CCM != null)
                {
                    MsgBox("Record already exist !");

                }

                else
                {
                    objRide.RideGalleryId = Convert.ToInt32(lblid.Text);
                    RidesGallery CLS = s.RideGallery.Update(objRide);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewRidesGallery");
                }
            }
            else
            {
                RidesGallery CCM = s.RideGallery.Get().Where(c => c.PathUrl == txtUrl.Text && c.PathUrl== FUimage.FileName && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objRide.IsAddedOn = DateTime.Now;
                    RidesGallery CLS = s.RideGallery.Add(objRide);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewRidesGallery");
                }
            }
        }
    }
   

}


