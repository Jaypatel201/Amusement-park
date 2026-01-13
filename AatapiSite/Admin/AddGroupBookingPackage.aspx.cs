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
    public partial class AddGroupBookingPackage : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString() ));
                }
            }

        }
        void BindData(int GBPId)
        {

            GroupBookingPackage al = s.GroupBookingPackage.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.GBPId== GBPId).FirstOrDefault();
            if (al!=null)
            {
                txtTitle.Text = al.GBPTitle;
                TextPrice.Text = al.PriceTagLine;
                TextOffer.Text = al.OfferTagLine;
                RequiredFieldValidator3.Enabled = false;
                TextPPU.Text = Convert.ToInt32(al.GBPPricePerUser).ToString();
                ViewState["FUimage"] = al.GBPImage;
                img.ImageUrl = "../" + al.GBPImage;
                img.Visible = true;
                txtDescription.Text = al.GBPDescription;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            GroupBookingPackage objBk = new GroupBookingPackage();

            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/GroupBookingPackage/" + filename1.Trim()));
                objBk.GBPImage = "Upload/GroupBookingPackage/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    objBk.GBPImage = ViewState["FUimage"].ToString();
                }
                else
                {
                    objBk.GBPImage = "";
                }
            }
            if (!chkisdisplay.Checked)
            {
                objBk.IsDisplay = false;
            }
            else
            {
                objBk.IsDisplay = true;
            }
            objBk.GBPTitle = txtTitle.Text;
            objBk.PriceTagLine = TextPrice.Text;
            objBk.OfferTagLine = TextOffer.Text;
            objBk.GBPPricePerUser = Convert.ToInt32(TextPPU.Text);
            objBk.GBPDescription = txtDescription.Text;
            objBk.IsActive = true;



            if (lblId.Text != null && lblId.Text != "")
            {
                GroupBookingPackage CCM = s.GroupBookingPackage.Get().Where(c => c.GBPTitle == txtTitle.Text && c.GBPId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {

                    objBk.IsUpdatedOn = DateTime.Now;
                    objBk.GBPId = Convert.ToInt32(lblId.Text);
                    GroupBookingPackage CLS = s.GroupBookingPackage.Update(objBk);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewGroupBookingPackage");
                }
            }
            else
            {
                GroupBookingPackage CCM = s.GroupBookingPackage.Get().Where(c => c.GBPTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objBk.IsAddedOn = DateTime.Now;
                    GroupBookingPackage CLS = s.GroupBookingPackage.Add(objBk);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewGroupBookingPackage");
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