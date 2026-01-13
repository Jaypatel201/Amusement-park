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
    public partial class AddMapPointer : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    bindMapgroup();
                }
                else
                {
                    bindMapgroup();
                }
            }
        }

        void bindMapgroup()
        {
            List<MapGroupMaster> SOM = s.MapGroupMaster.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                DrpMapgroupname.DataSource = SOM;
                DrpMapgroupname.DataValueField = "MapGroupName";
                DrpMapgroupname.DataTextField = "MapGroupName";
                DrpMapgroupname.DataBind();
                DrpMapgroupname.Items.Insert(0, new ListItem("--Select Map Group--", "0"));

            }
            else
            {
                DrpMapgroupname.Items.Insert(0, new ListItem("--Select Map Group--", "0"));
            }
        }
        void BindData(int GBPId)
        {

            MapPointerMaster al = s.MapPointerMaster.Get().Where(c => c.IsActive == true && c.MapPointerId == GBPId).OrderByDescending(c => c.MapPointerId).FirstOrDefault();
            if (al != null)
            {
                DrpMapgroupname.SelectedValue = al.MapGroupName;
                txtName.Text = al.Name;
                txtLatitude.Text = al.Latitude;
                txtLongitude.Text = al.Longitude;
                txtimage.Text = al.Image;
                //TextPPU.Text = Convert.ToInt32(al.GBPPricePerUser).ToString();
                //ViewState["FUimage"] = al.GBPImage;
                //img.ImageUrl = "../" + al.GBPImage;
                //img.Visible = true;
              
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            MapPointerMaster MP = new MapPointerMaster();
            MP.MapGroupName = DrpMapgroupname.SelectedValue;
            MP.Name = txtName.Text;
            MP.Longitude = txtLongitude.Text;
            MP.Latitude = txtLatitude.Text;
            MP.Image = txtimage.Text;


           
            MP.IsActive = true;
            if (!chkisdisplay.Checked)
            {
                MP.IsDisplay = false;
            }
            else
            {
                MP.IsDisplay = true;
            }
            if (lblId.Text != null && lblId.Text != "")
            {
                MP.IsUpdatedOn = DateTime.Now;
                MP.MapPointerId = Convert.ToInt32(lblId.Text);
                s.MapPointerMaster.Update(MP);
                MsgThenRedirectTo("Data Updated Successfully", "ViewMapPointer");
            }
            else
            {
                MP.IsAddedOn = DateTime.Now;
                s.MapPointerMaster.Add(MP);
                MsgThenRedirectTo(" Data Inserted Successfully", "ViewMapPointer");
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