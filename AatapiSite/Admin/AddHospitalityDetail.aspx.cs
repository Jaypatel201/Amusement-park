using DataAccess;
using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;


namespace AatapiSite.Admin
{
    public partial class AddHospitalityDetail : System.Web.UI.Page
    {
        Service s = new Service();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["II"] != null)
                {
                    lblidsubmit.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    DivAdd.Style.Add("display", "block");

                   
                }
                else
                {
                    chk();

                }
            }
        }

        void BindData(int documentID)
        {


            HospitalityMaster hm = s.HospitalityMaster.Get().Where(c => c.HospitalityID == documentID).FirstOrDefault();

            if (hm != null)
            {
                List<HospitalityDetailMaster> CL = s.HospitalityDetailMaster.Get().Where(c => c.IsActive == true && c.HospitalityID == Convert.ToInt32(lblidsubmit.Text)).OrderByDescending(c => c.HospitalityDetailID).ToList();
                if (CL.Count > 0)
                {
                    rptr.DataSource = CL;
                    rptr.DataBind();

                }
                CheckBox1.Checked = (bool)hm.IsDisplay;
                drpFor.SelectedValue = hm.HospitalityFor;
                txtDesc.Text = hm.Description;
                RequiredFieldValidator5.Enabled = false;
                RequiredFieldValidator6.Enabled = false;
                ViewState["FileUpload1"] = hm.Image;
                Image1.ImageUrl = "../" + hm.Image;
                Image1.Visible = true;

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            if (Request.QueryString["II"] != null)
            {
                HospitalityMaster objH = new HospitalityMaster();

                if (FileUpload1.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Upload/Hospitality/" + filename1.Trim()));
                    objH.Image = "Upload/Hospitality/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FileUpload1"] != null)
                    {
                        objH.Image = ViewState["FileUpload1"].ToString();
                    }
                    else
                    {
                        objH.Image = "";
                    }
                }
                objH.HospitalityFor = drpFor.SelectedValue;
                objH.Description = txtDesc.Text;
                
                objH.IsActive = true;
                objH.IsDisplay = CheckBox1.Checked;
                objH.IsUpdatedOn = DateTime.Now;
                objH.HospitalityID = Convert.ToInt32(lblidsubmit.Text);
                 s.HospitalityMaster.Update(objH);


                MsgThenRedirectTo(" Data Update Successfully", "ViewHospitalityDetail");

            }
            else
            {
                HospitalityMaster objH = new HospitalityMaster();

                if (FileUpload1.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Upload/Hospitality/" + filename1.Trim()));
                    objH.Image = "Upload/Hospitality/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FileUpload1"] != null)
                    {
                        objH.Image = ViewState["FileUpload1"].ToString();
                    }
                    else
                    {
                        objH.Image = "";
                    }
                }
                objH.HospitalityFor = drpFor.SelectedValue;
                objH.Description = txtDesc.Text;
                objH.IsActive = true;
                objH.IsDisplay = CheckBox1.Checked;
                objH.IsAddedOn = DateTime.Now;
                 s.HospitalityMaster.Add(objH);

                HospitalityDetailMaster objA = new HospitalityDetailMaster();
                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Hospitality/" + filename1.Trim()));
                    objA.Image = "Upload/Hospitality/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        objA.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        objA.Image = "";
                    }
                }

                objA.Description = txtDescription.Text;
                objA.HospitalityID = objH.HospitalityID;
                objA.Title = txtTitle.Text;
                objA.IsActive = true;
              
                objA.IsDisplay = chkisdisplay.Checked;
                objA.IsRedirect = chkisredirect.Checked;
                objA.RedirectUrl = txtUrl.Text;
                objA.IsAddedOn = DateTime.Now;
                s.HospitalityDetailMaster.Add(objA);

                MsgBox(" Data Insert Successfully");
                Response.Redirect("AddHospitalityDetail.aspx?II="+objH.HospitalityID);
               // MsgThenRedirectTo(" Data Insert Successfully","AddHospitalityDetail.aspx?II="+objH.HospitalityID);


            }



        }


        protected void chkisredirect_CheckedChanged(object sender, EventArgs e)
        {
            chk();


        }
        void chk()
        {
            if (chkisredirect.Checked == false)
            {
                //url.Visible = false;
                //img.Visible = true;
                test1.Style.Add("display", "none");
                url.Style.Add("display", "none");

                RequiredFieldValidator6.Enabled = false;

            }

            if (chkisredirect.Checked == true)
            {
                //url.Visible = true;
                //img.Visible = false;


                url.Style.Add("display", "block");
                test1.Style.Add("display", "block");
                RequiredFieldValidator6.Enabled = true;

            }


        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            if (lblId.Text != null && lblId.Text != "")
            {
                HospitalityDetailMaster HMD = new HospitalityDetailMaster();
                HMD.Title = txtTitle.Text;
                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Hospitality/" + filename1.Trim()));
                    HMD.Image = "Upload/Hospitality/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        HMD.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        HMD.Image = "";
                    }
                }
                HMD.HospitalityID = Convert.ToInt32(lblidsubmit.Text);
                HMD.Description = txtDescription.Text;
               
                HMD.RedirectUrl = txtUrl.Text;
                chkisredirect.Checked = Convert.ToBoolean(HMD.IsRedirect);
                HMD.IsActive = true;
                HMD.IsUpdatedOn = DateTime.Now;
                HMD.HospitalityDetailID = Convert.ToInt32(lblId.Text);
                s.HospitalityDetailMaster.Update(HMD);
                MsgBox("Data Update Successfully");
                Response.Redirect("AddHospitalityDetail.aspx?II="+lblidsubmit.Text);


            }
            else
            {
                HospitalityDetailMaster HMD = new HospitalityDetailMaster();
                HMD.Title = txtTitle.Text;
                if(FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Hospitality/" + filename1.Trim()));
                    HMD.Image = "Upload/Hospitality/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        HMD.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        HMD.Image = "";
                    }
                }
                HMD.HospitalityID = Convert.ToInt32(lblidsubmit.Text);

                HMD.Description = txtDescription.Text;
                HMD.RedirectUrl = txtUrl.Text;
                chkisredirect.Checked = Convert.ToBoolean(HMD.IsRedirect);
                HMD.IsActive = true;
                HMD.IsUpdatedOn = DateTime.Now;
                s.HospitalityDetailMaster.Add(HMD);
                MsgBox("Data Insert  Successfully ");
                Response.Redirect("AddHospitalityDetail.aspx?II="+lblidsubmit.Text);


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

        protected void rptr_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                HospitalityDetailMaster PP = s.HospitalityDetailMaster.Get().Where(c => c.HospitalityDetailID == Convert.ToInt32(e.CommandArgument)).FirstOrDefault();
                txtTitle.Text = PP.Title;
                lblId.Text = Convert.ToString(e.CommandArgument);
                RequiredFieldValidator8.Enabled = false;
                ViewState["FUimage"] = PP.Image;
                img.ImageUrl = "../" + PP.Image;
                img.Visible = true;
                txtDescription.Text = PP.Description;
                txtUrl.Text = PP.RedirectUrl;
                chkisredirect.Checked = Convert.ToBoolean(PP.IsRedirect);
                chkisdisplay.Checked = Convert.ToBoolean(PP.IsDisplay);
               
            }
            if (e.CommandName == "Delete")
            {
                HospitalityDetailMaster objC = s.HospitalityDetailMaster.Get(Convert.ToInt32(e.CommandArgument));

                objC.IsDeletedOn = DateTime.Now;
                objC.IsActive = false;
                s.HospitalityDetailMaster.Update(objC);
                Response.Redirect("AddHospitalityDetail.aspx?II="+lblidsubmit.Text);
            }
        }


    }
}
