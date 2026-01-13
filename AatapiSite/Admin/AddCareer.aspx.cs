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
    public partial class AddCareer : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblid.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));
                  


                }

            }
        }
        void BindData(int documentID)
        {
            CareerMaster al = s.CareerMaster.Get().Where(c => c.CareerId == documentID).FirstOrDefault();
            if (al != null)
            {
                txtTitle.Text = al.Title;
                TxtSort.Text = al.Sortdescription;
                txtrbq.Text = al.RequiredBasicQualifications;
                chkdisplay.Checked = Convert.ToBoolean(al.IsDisplay);
               
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            CareerMaster CL = new CareerMaster();
          
          
            CL.Title = txtTitle.Text;
            CL.Sortdescription = TxtSort.Text;
            CL.RequiredBasicQualifications = txtrbq.Text;
            CL.IsActive = true;
            CL.IsDisplay = chkdisplay.Checked;
            if (lblid.Text != null && lblid.Text != "")
            {
                CareerMaster CCM = s.CareerMaster.Get().Where(c => c.Title == txtTitle.Text && c.CareerId != Convert.ToInt32(lblid.Text) && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsUpdatedOn = DateTime.Now;
                    CL.CareerId = Convert.ToInt32(lblid.Text);
                    s.CareerMaster.Update(CL);
                    MsgThenRedirectTo("Data Updated Successfully", "ViewCareer");

                }

            }

            else
            {
                CareerMaster CCM = s.CareerMaster.Get().Where(c => c.Title == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                if (CCM != null)
                {
                    MsgBox("Record already exist !");
                }
                else
                {
                    CL.IsAddedOn = DateTime.Now;
                    s.CareerMaster.Add(CL);
                    MsgThenRedirectTo("Data Inserted Successfully", "ViewCareer");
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