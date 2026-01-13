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
    public partial class AddGMapAPI : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                    GMapAPIMaster al = s.GMapAPIMaster.Get().Where(c => c.IsActive == true).FirstOrDefault(); ;

                    if (al != null)
                    {

                        txtImageBaseURL.Text = al.Imagebaseurl;
                        txtAPIKey.Text = al.GMapApiKey;
                        txtAndroidapikey.Text = al.AndroidApiKey;
                        txtIOSapikey.Text = al.ISOApiKey;


                    }

                

            }
        }
        void BindData(int documentID)
        {

            GMapAPIMaster al = s.GMapAPIMaster.Get().Where(c => c.GMapAPIId== documentID).FirstOrDefault(); ;

            if (al != null)
            {
            
                txtImageBaseURL.Text = Convert.ToInt32(al.GMapAPIId).ToString();
                txtAPIKey.Text = Convert.ToInt32(al.GMapAPIId).ToString();
                txtAPIKey.Text = "GMapApiKey";
                txtImageBaseURL.Text = "Imagebaseurl";

                txtAndroidapikey.Text = "AndroidApiKey";
                txtIOSapikey.Text = "ISOApiKey";
            }
           
            
        }
        
            
        
            protected void btnsubmit_Click(object sender, EventArgs e)
            {
            GMapAPIMaster MA = new GMapAPIMaster();
            MA.GMapApiKey = txtAPIKey.Text;
            MA.Imagebaseurl = txtImageBaseURL.Text;
            MA.AndroidApiKey = txtAndroidapikey.Text;
            MA.ISOApiKey = txtIOSapikey.Text;

            MA.IsActive = true;


            if (lblId.Text != null && lblId.Text != "")
            {
                MA.IsUpdatedOn = DateTime.Now;
                MA.GMapAPIId = Convert.ToInt32(lblId.Text);
            }


            else
            {
                GMapAPIMaster CLS = s.GMapAPIMaster.Update(MA);
                MsgThenRedirectTo("Data Updated Successfully", "AddGMapAPI");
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