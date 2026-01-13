using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite
{
    public partial class Pay : System.Web.UI.Page
    {
        public string strEncRequest = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["Script"] != null)
                {
                    strEncRequest = Session["Script"].ToString();
                    Session["Script"] = null;
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("Pay.aspx");
            }
        }
    }
}