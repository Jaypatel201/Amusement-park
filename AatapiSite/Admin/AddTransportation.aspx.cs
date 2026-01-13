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
    public partial class AddTransportation : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                
                if (Request.QueryString["II"] != null)
                {
                   
                    btnid.Text = Request.QueryString["II"].ToString();
                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));
                }
                else
                {
                   
                }
            }
        }

        void BindMasterRecord(int documentID)
        {
            TransportMaster al = s.TransportMaster.Get().Where(c => c.IsActive == true && c.TransportId == documentID).FirstOrDefault();
            if (al!=null)
            {
               
                txtTitle.Text = al.Title;
                txtStartpoint.Text = al.StartPoint;
                txtEndpoint.Text = al.EndPoint;
                RequiredFieldValidator3.Enabled = false;
                ViewState["FUimage"] = al.Image;
                img.ImageUrl = "../" + al.Image;
                img.Visible = true;
                txtDescription.Text = al.Description;
                chkDisplay.Checked = Convert.ToBoolean(al.IsDisplay);
               

            }
        }
    

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            try
            {

                TransportMaster CL = new TransportMaster();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath(@"~/Upload/Transport/" + filename1.Trim()));
                    CL.Image = "Upload/Transport/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        CL.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        CL.Image = "";
                    }
                }


                if (!chkDisplay.Checked)
                {
                    CL.IsDisplay = false;
                }
                else
                {
                    CL.IsDisplay = true;
                }

              
                CL.Title = txtTitle.Text;
                CL.StartPoint = txtStartpoint.Text;
                CL.EndPoint = txtEndpoint.Text;
               
                CL.Description = txtDescription.Text;
                CL.IsActive = true;
              

                if (btnid.Text != null && btnid.Text != "")
                {
                    TransportMaster CCM = s.TransportMaster.Get().Where(c => c.Title == txtTitle.Text && c.TransportId != Convert.ToInt32(btnid.Text) && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsUpdatedOn = DateTime.Now;
                        CL.TransportId = Convert.ToInt32(btnid.Text);
                         s.TransportMaster.Update(CL);

                        MsgThenRedirectTo("Data Updated Successfully", "ViewTransportation");
                    }
                }
                else
                {
                    TransportMaster CCM = s.TransportMaster.Get().Where(c => c.Title == txtTitle.Text && c.IsActive == true).FirstOrDefault();
                    if (CCM != null)
                    {
                        MsgBox("Record already exist !");
                    }
                    else
                    {
                        CL.IsAddedOn = DateTime.Now;

                         s.TransportMaster.Add(CL);

                        MsgThenRedirectTo("Data Inserted Successfully", "ViewTransportation");
                    }
                }
        }
            catch (Exception ex)
            {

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