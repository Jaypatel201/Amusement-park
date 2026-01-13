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
    public partial class AddMarquee : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

            }
        }


        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            Marquee CL = new Marquee();

            CL.IsDisplay = chkDisplay.Checked;
            CL.MarqueeFor = drpMarquee.SelectedValue;
            CL.MarqueeText = txtMarquee.Text;
            CL.IsActive = true;


            Marquee al = s.Marquee.Get().Where(c => c.IsActive == true && c.MarqueeFor == drpMarquee.SelectedValue).FirstOrDefault();

            CL.IsUpdatedOn = DateTime.Now;
            CL.MarqueeId = al.MarqueeId;
            s.Marquee.Update(CL);

            MsgThenRedirectTo("Data Updated Successfully", "AddMarquee");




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

        protected void drpMarquee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpMarquee.SelectedValue == "0")
            {
                txtMarquee.Text = null;
                chkDisplay.Checked = false;
            }
            else
            {
                Marquee al = s.Marquee.Get().Where(c => c.IsActive == true && c.MarqueeFor == drpMarquee.SelectedValue).FirstOrDefault();
                txtMarquee.Text = al.MarqueeText;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
            }
        }
    }
}