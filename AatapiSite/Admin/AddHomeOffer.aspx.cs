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
    public partial class AddHomeOffer : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblId.Text = Request.QueryString["II"].ToString();
                    BindHomeOffer(Convert.ToInt32(Request.QueryString["II"].ToString()));

                }
            }
        }

        void BindHomeOffer(int documentID)
        {

            HomeOfferMaster al = s.HomeOfferMasters.Get().Where(c => c.HomeofferID == documentID).FirstOrDefault();
            if (al != null)
            {
                RequiredFieldValidator2.Enabled = false;
                ViewState["FUImage"] = al.Image;
                img.ImageUrl = "../" + al.Image;
                img.Visible = true;
                txtTitle.Text = al.HomeOfferTitle;
                txtUrl.Text = al.Url;
                chkisdisplay.Checked = Convert.ToBoolean(al.IsDisplay);


            }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            HomeOfferMaster objG = new HomeOfferMaster();


            if (FUImage.HasFile)
            {
                string filetype1 = System.IO.Path.GetExtension(this.FUImage.PostedFile.FileName);
                string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                string ext1 = System.IO.Path.GetExtension(this.FUImage.PostedFile.FileName);
                FUImage.PostedFile.SaveAs(Server.MapPath("~/Upload/HomeOffer/" + filename1.Trim()));
                objG.Image = "Upload/HomeOffer/" + filename1.Trim();
            }
            else
            {
                if (ViewState["FUImage"] != null)
                {
                    objG.Image = ViewState["FUImage"].ToString();
                }
                else
                {
                    objG.Image = "";
                }
            }

            objG.HomeOfferTitle = txtTitle.Text;
            objG.Url = txtUrl.Text;
            objG.IsActive = true;
            objG.IsDisplay = chkisdisplay.Checked;

            if (lblId.Text != null && lblId.Text != "")
            {
                HomeOfferMaster CCM = s.HomeOfferMasters.Get().Where(c => c.HomeOfferTitle == txtTitle.Text && c.HomeofferID != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objG.IsUpdatedOn = DateTime.Now;
                    objG.HomeofferID = Convert.ToInt32(lblId.Text);
                    HomeOfferMaster CLS = s.HomeOfferMasters.Update(objG);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewHomeOffer");

                }

            }
            else
            {
                HomeOfferMaster CCM = s.HomeOfferMasters.Get().Where(c => c.HomeOfferTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objG.IsAddedOn = DateTime.Now;
                    HomeOfferMaster CLS = s.HomeOfferMasters.Add(objG);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewHomeOffer");

                }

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
        public void MsgBox(string message)
        {
            Page page = HttpContext.Current.Handler as Page;
            if (page != null)
            {
                message = message.Replace("'", "'");
                ScriptManager.RegisterStartupScript(page, page.GetType(), "Message", "alert('" + message + "')", true);
            }
        }

    }
}