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
    public partial class AddVideoGallery : System.Web.UI.Page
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



                }
            }
        }
        void BindData(int documentID)
        {
            DataAccess.Entities.VideoGallery al = s.VideoGallery.Get().Where(c => c.VideoId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.VideoTitle;
                TextUrl.Text = al.VideoUrl;
                chkd.Checked = Convert.ToBoolean(al.IsDisplay);
            }

            
          
        }

      

        protected void Button1_Click(object sender, EventArgs e)
        {
            DataAccess.Entities.VideoGallery objVideo = new DataAccess.Entities.VideoGallery();
            objVideo.VideoTitle = txtTitle.Text;
            objVideo.VideoUrl = TextUrl.Text;
            objVideo.IsDisplay = true;
            objVideo.IsActive = true;
            objVideo.IsDisplay = chkd.Checked;
            if (lblId.Text != null && lblId.Text != "")
            {
                DataAccess.Entities.VideoGallery CCM = s.VideoGallery.Get().Where(c => c.VideoTitle == txtTitle.Text && c.VideoId != Convert.ToInt32(lblId.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objVideo.IsUpdatedOn = DateTime.Now;

                    objVideo.VideoId = Convert.ToInt32(lblId.Text);
                    s.VideoGallery.Update(objVideo);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewVideoGallery");
                }
            }
            else
            {
                DataAccess.Entities.VideoGallery CCM = s.VideoGallery.Get().Where(c => c.VideoTitle == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    objVideo.IsAddedOn = DateTime.Now;

                     s.VideoGallery.Add(objVideo);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewVideoGallery");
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