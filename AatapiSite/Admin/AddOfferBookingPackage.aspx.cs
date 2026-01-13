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
    public partial class AddOfferBookingPackage : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {

                   
                    lblId.Text =Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));


                }
            }

        }
        void BindData(int OBPId)
        {
    
            OfferBookingPackage al = s.OfferBookingPackage.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.OBPId== OBPId).FirstOrDefault();
            if (al!= null)
            {
                txtTitle.Text = al.OBPTitle;
                //TextPt.Text = al.PriceTagLine;
                TextOt.Text = al.OfferTagLine;
                txtallowdatefrom.Text =Convert.ToDateTime(al.OBPFrom).Date.ToString("yyyy-MM-dd").ToString();
                txtallowdateto.Text =Convert.ToDateTime(al.OBPTo).Date.ToString("yyyy-MM-dd").ToString();

                RequiredFieldValidator3.Enabled = false;
                //TextPrice.Text = Convert.ToInt32(al.OBPPricePerUser).ToString();
                
                ViewState["FUimage"] = al.OBPImage;
                img.ImageUrl = "../" + al.OBPImage;
                img.Visible = true;
                txtDescription.Text = al.OBPDescription;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            OfferBookingPackage objBk = new OfferBookingPackage();
            if (FUimage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                FUimage.PostedFile.SaveAs(Server.MapPath("~/upload/OfferBookingPackage/" + filename1.Trim()));
                objBk.OBPImage = "upload/OfferBookingPackage/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUimage"] != null)
                {
                    objBk.OBPImage = ViewState["FUimage"].ToString();
                }
                else
                {
                    objBk.OBPImage = "";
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

            objBk.OBPTitle = txtTitle.Text;
            //objBk.PriceTagLine = TextPt.Text;
            objBk.OfferTagLine = TextOt.Text;
            //objBk.OBPPricePerUser = Convert.ToInt32(TextPrice.Text);
            objBk.OBPFrom = Convert.ToDateTime(txtallowdatefrom.Text);
            objBk.OBPTo = Convert.ToDateTime(txtallowdateto.Text);
            objBk.OBPDescription = txtDescription.Text;
            objBk.IsActive = true;



            if (lblId.Text != null && lblId.Text != "")
            {
                OfferBookingPackage CCM = s.OfferBookingPackage.Get().Where(c => c.OBPTitle == txtTitle.Text && c.OBPId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objBk.IsUpdatedOn = DateTime.Now;
                    objBk.OBPId = Convert.ToInt32(lblId.Text);
                    s.OfferBookingPackage.Update(objBk);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewOfferBookingPackage");
                }
            }
            else
            {
                OfferBookingPackage CCM = s.OfferBookingPackage.Get().Where(c => c.OBPTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objBk.IsAddedOn = DateTime.Now;
                    s.OfferBookingPackage.Add(objBk);
                    MsgThenRedirectTo("Data Inserted  Successfully", "ViewOfferBookingPackage");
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