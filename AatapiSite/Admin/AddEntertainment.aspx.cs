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
    public partial class AddEntertainment : System.Web.UI.Page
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

            }
        }
        void BindData(int documentID)
        {


            EntertainmentMaster hm = s.EntertainmentMaster.Get().Where(c => c.EntertainmentId == documentID).FirstOrDefault();

            if (hm != null)
            {
                List<EntertainmentGalleryMaster> CL = s.EntertainmentGalleryMaster.Get().Where(c => c.IsActive == true && c.EntertainmentId == Convert.ToInt32(lblidsubmit.Text)).OrderByDescending(c => c.EntertainmentGalleryId).ToList();
                if (CL.Count > 0)
                {
                    rptr.DataSource = CL;
                    rptr.DataBind();

                }
                
                txtTitle.Text = hm.Title;
                TxtSort.Text = hm.SortDescription;
                txtTi.Text = hm.Timing;
                CheckBox1.Checked = (bool)hm.IsDisplay;
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            if (Request.QueryString["II"] != null)
            {
                EntertainmentMaster objH = new EntertainmentMaster();

               
                objH.Title = txtTitle.Text;
                objH.SortDescription = TxtSort.Text;
                objH.Timing = txtTi.Text;
                objH.IsActive = true;
                objH.IsDisplay = CheckBox1.Checked;
                objH.IsUpdatedOn = DateTime.Now;
                objH.EntertainmentId = Convert.ToInt32(lblidsubmit.Text);
                s.EntertainmentMaster.Update(objH);


                MsgThenRedirectTo(" Data Update Successfully", "ViewEntertainment");

            }
            else
            {
                EntertainmentMaster objH = new EntertainmentMaster();


                objH.Title = txtTitle.Text;
                objH.SortDescription = TxtSort.Text;
                objH.Timing = txtTi.Text;
                objH.IsActive = true;
                objH.IsDisplay = CheckBox1.Checked;
                objH.IsAddedOn = DateTime.Now;
                s.EntertainmentMaster.Add(objH);

                EntertainmentGalleryMaster objA = new EntertainmentGalleryMaster();
                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Entertainment/" + filename1.Trim()));
                    objA.Image = "Upload/Entertainment/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FileUpload2"] != null)
                    {
                        objA.Image = ViewState["FileUpload2"].ToString();
                    }
                    else
                    {
                        objA.Image = "";
                    }
                }


                objA.EntertainmentId = objH.EntertainmentId;
                objA.Title = txtTitle2.Text;
                objA.IsActive = true;

                objA.IsDisplay = chkisdisplay.Checked;

                objA.IsAddedOn = DateTime.Now;
                s.EntertainmentGalleryMaster.Add(objA);

                MsgBox(" Data Insert Successfully");
                Response.Redirect("AddEntertainment.aspx?II=" + objH.EntertainmentId);
                // MsgThenRedirectTo(" Data Insert Successfully","AddHospitalityDetail.aspx?II="+objH.HospitalityID);


            }



        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            if (lblId.Text != null && lblId.Text != "")
            {
                EntertainmentGalleryMaster HMD = new EntertainmentGalleryMaster();

                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Entertainment/" + filename1.Trim()));
                    HMD.Image = "Upload/Entertainment/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FileUpload2"] != null)
                    {
                        HMD.Image = ViewState["FileUpload2"].ToString();
                    }
                    else
                    {
                        HMD.Image = "";
                    }
                }
                HMD.EntertainmentId = Convert.ToInt32(lblidsubmit.Text);
                HMD.IsDisplay = chkisdisplay.Checked;
                HMD.Title = txtTitle2.Text;
                HMD.IsActive = true;
                HMD.IsUpdatedOn = DateTime.Now;
                HMD.EntertainmentGalleryId = Convert.ToInt32(lblId.Text);
                s.EntertainmentGalleryMaster.Update(HMD);
                MsgBox("Data Update Successfully");
                Response.Redirect("AddEntertainment.aspx?II=" + lblidsubmit.Text);


            }
            else
            {
                EntertainmentGalleryMaster HMD = new EntertainmentGalleryMaster();

                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Entertainment/" + filename1.Trim()));
                    HMD.Image = "Upload/Entertainment/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FileUpload2"] != null)
                    {
                        HMD.Image = ViewState["FileUpload2"].ToString();
                    }
                    else
                    {
                        HMD.Image = "";
                    }
                }
                HMD.EntertainmentId = Convert.ToInt32(lblidsubmit.Text);
                HMD.Title = txtTitle2.Text;
                HMD.IsActive = true;
                HMD.IsUpdatedOn = DateTime.Now;
                s.EntertainmentGalleryMaster.Add(HMD);
                MsgBox("Data Insert  Successfully ");
                Response.Redirect("AddEntertainment.aspx?II=" + lblidsubmit.Text);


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
                EntertainmentGalleryMaster PP = s.EntertainmentGalleryMaster.Get().Where(c => c.EntertainmentGalleryId == Convert.ToInt32(e.CommandArgument)).FirstOrDefault();

                lblId.Text = Convert.ToString(e.CommandArgument);
                RequiredFieldValidator8.Enabled = false;
                txtTitle2.Text = PP.Title;
                ViewState["FileUpload2"] = PP.Image;
                img.ImageUrl = "../" + PP.Image;
                img.Visible = true;
                chkisdisplay.Checked = Convert.ToBoolean(PP.IsDisplay);

            }
            if (e.CommandName == "Delete")
            {
                EntertainmentGalleryMaster objC = s.EntertainmentGalleryMaster.Get(Convert.ToInt32(e.CommandArgument));

                objC.IsDeletedOn = DateTime.Now;
                objC.IsActive = false;
                s.EntertainmentGalleryMaster.Update(objC);
                Response.Redirect("AddEntertainment.aspx?II=" + lblidsubmit.Text);
            }
        }
    }
}