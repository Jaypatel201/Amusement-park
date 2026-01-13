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
    public partial class AddHotelMaster : System.Web.UI.Page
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


            HotelMaster hm = s.HotelMaster.Get().Where(c => c.HotelId == documentID).FirstOrDefault();

            if (hm != null)
            {
                List<HotelGalleryMaster> CL = s.HotelGalleryMaster.Get().Where(c => c.IsActive == true && c.HotelId == Convert.ToInt32(lblidsubmit.Text)).OrderByDescending(c => c.HotelGalleryId).ToList();
                if (CL.Count > 0)
                {
                    rptr.DataSource = CL;
                    rptr.DataBind();

                }
                CheckBox1.Checked = (bool)hm.IsDisplay;
                txtTitle.Text = hm.Title;
                txtDesc.Text = hm.Description;
                RequiredFieldValidator5.Enabled = false;
                ViewState["FileUpload1"] = hm.Image;
                Image1.ImageUrl = "../" + hm.Image;
                Image1.Visible = true;
                BtnTxt.Text = hm.ButtonText;
                BtnUrl.Text = hm.ButtonUrl;

            }
        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {

            if (Request.QueryString["II"] != null)
            {
                HotelMaster objH = new HotelMaster();

                if (FileUpload1.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Upload/Hotel/" + filename1.Trim()));
                    objH.Image = "Upload/Hotel/" + filename1.Trim();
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
               
                objH.Description = txtDesc.Text;
                objH.Title = txtTitle.Text;
                objH.ButtonText = BtnTxt.Text;
                objH.ButtonUrl = BtnUrl.Text;
                objH.IsActive = true;
                objH.IsDisplay = CheckBox1.Checked;
                objH.IsUpdatedOn = DateTime.Now;
                objH.HotelId = Convert.ToInt32(lblidsubmit.Text);
                s.HotelMaster.Update(objH);


                MsgThenRedirectTo(" Data Update Successfully", "ViewHotelMaster");

            }
            else
            {
                HotelMaster objH = new HotelMaster();

                if (FileUpload1.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
                    FileUpload1.PostedFile.SaveAs(Server.MapPath("~/Upload/Hotel/" + filename1.Trim()));
                    objH.Image = "Upload/Hotel/" + filename1.Trim();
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
                objH.Title = txtTitle.Text;
                objH.ButtonText = BtnTxt.Text;
                objH.ButtonUrl = BtnUrl.Text;
                objH.Description = txtDesc.Text;
                objH.IsActive = true;
                objH.IsDisplay = CheckBox1.Checked;
                objH.IsAddedOn = DateTime.Now;
                s.HotelMaster.Add(objH);

                HotelGalleryMaster objA = new HotelGalleryMaster();
                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Hotel/" + filename1.Trim()));
                    objA.Image = "Upload/Hotel/" + filename1.Trim();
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

               
                objA.HotelId = objH.HotelId;
               
                objA.IsActive = true;

                objA.IsDisplay = chkisdisplay.Checked;
               
                objA.IsAddedOn = DateTime.Now;
                s.HotelGalleryMaster.Add(objA);

                MsgBox(" Data Insert Successfully");
                Response.Redirect("AddHotelMaster.aspx?II=" + objH.HotelId);
                // MsgThenRedirectTo(" Data Insert Successfully","AddHospitalityDetail.aspx?II="+objH.HospitalityID);


            }



        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            if (lblId.Text != null && lblId.Text != "")
            {
                HotelGalleryMaster HMD = new HotelGalleryMaster();
               
                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Hotel/" + filename1.Trim()));
                    HMD.Image = "Upload/Hotel/" + filename1.Trim();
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
                HMD.HotelId = Convert.ToInt32(lblidsubmit.Text);
                HMD.IsDisplay = chkisdisplay.Checked;
                HMD.IsActive = true;
                HMD.IsUpdatedOn = DateTime.Now;
                HMD.HotelGalleryId = Convert.ToInt32(lblId.Text);
                s.HotelGalleryMaster.Update(HMD);
                MsgBox("Data Update Successfully");
                Response.Redirect("AddHotelMaster.aspx?II=" + lblidsubmit.Text);


            }
            else
            {
                HotelGalleryMaster HMD = new HotelGalleryMaster();
               
                if (FileUpload2.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FileUpload2.PostedFile.FileName);
                    FileUpload2.PostedFile.SaveAs(Server.MapPath("~/Upload/Hotel/" + filename1.Trim()));
                    HMD.Image = "Upload/Hotel/" + filename1.Trim();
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
                HMD.HotelId = Convert.ToInt32(lblidsubmit.Text);
                HMD.IsDisplay = chkisdisplay.Checked;
                HMD.IsActive = true;
                HMD.IsUpdatedOn = DateTime.Now;
                s.HotelGalleryMaster.Add(HMD);
                MsgBox("Data Insert  Successfully ");
                Response.Redirect("AddHotelMaster.aspx?II=" + lblidsubmit.Text);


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
                HotelGalleryMaster PP = s.HotelGalleryMaster.Get().Where(c => c.HotelGalleryId == Convert.ToInt32(e.CommandArgument)).FirstOrDefault();
               
                lblId.Text = Convert.ToString(e.CommandArgument);
                RequiredFieldValidator8.Enabled = false;
                ViewState["FileUpload2"] = PP.Image;
                img.ImageUrl = "../" + PP.Image;
                img.Visible = true;
                chkisdisplay.Checked = Convert.ToBoolean(PP.IsDisplay);

            }
            if (e.CommandName == "Delete")
            {
                HotelGalleryMaster objC = s.HotelGalleryMaster.Get(Convert.ToInt32(e.CommandArgument));

                objC.IsDeletedOn = DateTime.Now;
                objC.IsActive = false;
                s.HotelGalleryMaster.Update(objC);
                Response.Redirect("AddHotelMaster.aspx?II=" + lblidsubmit.Text);
            }
        }
    }
}