using DataAccess;
using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite
{
    public partial class CMS : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    CMSMaster objCMS = s.CMSMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.CmsId == Convert.ToInt32(Request.QueryString["II"].ToString())).FirstOrDefault();
                    if (objCMS != null)
                    {
                        H2Title.InnerText = objCMS.CmsName;
                        LiBreadcumb.InnerText = objCMS.CmsName;
                        ltrlContent.Text = objCMS.CmsContent;
                    }
                    else
                    {
                        MsgThenRedirectTo("Invalid Data Access", "default");
                    }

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