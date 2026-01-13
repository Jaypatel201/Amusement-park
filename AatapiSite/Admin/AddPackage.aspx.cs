using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Logic;
using DataAccess.Entities;
using System.Drawing;

namespace AatapiSite.Admin
{
    public partial class AddPackage : System.Web.UI.Page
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
                    Divprice.Style.Add("display", "block");
                    DivBreakDate.Style.Add("display", "block");
                    Binddrp();

                }
                else
                {


                    Binddrp();

                }
            }
        }
        void Binddrp()
        {

            if (DrpPKType.SelectedValue == "Offer")
            {
                Offer();
                test.Style.Remove("display");
                //pic.Style.Remove("display");
                RequiredFieldValidator5.Enabled = true;
                //RequiredFieldValidator7.Enabled = true;


            }
            if (DrpPKType.SelectedValue == "Regular")
            {


                test.Style.Add("display", "none");
                //pic.Style.Add("display", "none");

                RequiredFieldValidator5.Enabled = false;
                //RequiredFieldValidator7.Enabled = true;
            }
            if (DrpPKType.SelectedValue == "AddOn")
            {


                test.Style.Add("display", "none");
                //pic.Style.Add("display", "none");

                RequiredFieldValidator5.Enabled = false;
                //RequiredFieldValidator7.Enabled = true;
            }
            if (DrpPKType.SelectedValue == "0")
            {

                //pic.Style.Add("display", "none");
                test.Style.Add("display", "none");
                RequiredFieldValidator5.Enabled = false;
               


            }


        }
        void Offer()
        {
            List<OfferBookingPackage> SOM = s.OfferBookingPackage.Get().Where(c => c.IsActive == true).ToList();
            if (SOM.Count > 0)
            {
                drpoffer.DataSource = SOM;
                drpoffer.DataValueField = "OBPTitle";
                drpoffer.DataTextField = "OBPTitle";
                drpoffer.DataBind();
                drpoffer.Items.Insert(0, new ListItem("--Select Offer--", "0"));

            }
            else
            {
                drpoffer.Items.Insert(0, new ListItem("--Select Offer--", "0"));
            }
        }

        void BindData(int Id)
        {
            Package al = s.Packages.Get().Where(c => c.PackageId == Id).FirstOrDefault();
            if (al != null)
            {
                List<PackagePriceMaster> CL = s.PackagePrice.Get().Where(c => c.IsActive == true && c.PackageID == Convert.ToInt32(lblidsubmit.Text)).OrderByDescending(c => c.PackagePriceID).ToList();
                if (CL.Count > 0)
                {
                    rptrPrice.DataSource = CL;
                    rptrPrice.DataBind();


                }

                List<PackageLimitMaster> CLl = s.PackageLimit.Get().Where(c => c.IsActive == true && c.PackageID == Convert.ToInt32(lblidsubmit.Text)).OrderByDescending(c => c.PackageLimitID).ToList();
                if (CLl.Count > 0)
                {
                    rptrdate.DataSource = CLl;
                    rptrdate.DataBind();

                }
                drpoffer.SelectedValue = al.OfferPackage;
                DrpPKType.SelectedValue = al.PackageType;
                txtPackage.Text = al.Name;
                txtBookingperday.Text = Convert.ToInt32(al.PerDayAllowed).ToString();
                RequiredFieldValidator1.Enabled = false;
                ViewState["FUimage"] = al.Image;
                img.ImageUrl = "../" + al.Image;
                img.Visible = true;
                txtDescription.Text = al.Description;
                chkdate.Checked = Convert.ToBoolean(al.IsBookingDateLimit);
                ts3.Checked = Convert.ToBoolean(al.IsDisplay);
                txtSortnum.Text = Convert.ToInt32(al.SortNum).ToString();

            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["II"] != null)
            {

                Package Rs = new Package();

                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath("~/Upload/Package/" + filename1.Trim()));
                    Rs.Image = "/Upload/Package/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        Rs.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        Rs.Image = "";
                    }
                }
                Rs.PackageType = DrpPKType.SelectedValue;
                Rs.IsBookingDateLimit = chkdate.Checked;
                Rs.IsDisplay = ts3.Checked;

                Rs.Name = txtPackage.Text;

                Rs.OfferPackage = drpoffer.SelectedValue;
                Rs.PerDayAllowed = Convert.ToInt32(txtBookingperday.Text);
                Rs.Description = txtDescription.Text;
                Rs.SortNum = Convert.ToInt32(txtSortnum.Text);

                Rs.IsActive = true;
                Rs.IsUpdatedOn = DateTime.Now;
                Rs.PackageId = Convert.ToInt32(lblidsubmit.Text);
                s.Packages.Update(Rs);


                MsgThenRedirectTo(" Data Update Successfully", "ViewPackage");


            }
            else
            {
                Package Rs = new Package();
                if (FUimage.HasFile)
                {
                    string filetype1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    string filename1 = Guid.NewGuid().ToString().Replace("-", "") + filetype1;
                    string ext1 = System.IO.Path.GetExtension(this.FUimage.PostedFile.FileName);
                    FUimage.PostedFile.SaveAs(Server.MapPath(@"~/upload/Package/" + filename1.Trim()));
                    Rs.Image = "upload/Package/" + filename1.Trim();
                }
                else
                {
                    if (ViewState["FUimage"] != null)
                    {
                        Rs.Image = ViewState["FUimage"].ToString();
                    }
                    else
                    {
                        Rs.Image = "";
                    }
                }
                Rs.PackageType = DrpPKType.SelectedValue;
                Rs.IsBookingDateLimit = chkdate.Checked;
                Rs.IsDisplay = ts3.Checked;
                Rs.Name = txtPackage.Text;

                Rs.OfferPackage = drpoffer.SelectedValue;
                Rs.PerDayAllowed = Convert.ToInt32(txtBookingperday.Text);
                Rs.Description = txtDescription.Text;
                Rs.SortNum = Convert.ToInt32(txtSortnum.Text);

                Rs.IsActive = true;
                Rs.IsAddedOn = DateTime.Now;
                Package CLS = s.Packages.Add(Rs);



                PackageLimitMaster PL = new PackageLimitMaster();
                 
                PL.PackageID = Convert.ToInt32(CLS.PackageId);
                if (txtbrkdatefrom.Text != "" && txtbrkdatefrom.Text != null)
                {
                    PL.PackageFrom = Convert.ToDateTime(txtbrkdatefrom.Text);
                }
                else
                {
                    txtbrkdatefrom.Text = null;
                }
                if (txtbrkdateto.Text != "" && txtbrkdateto.Text != null)
                {
                    PL.PackageTo = Convert.ToDateTime(txtbrkdateto.Text);
                }
                else
                {
                    txtbrkdateto.Text = null;
                }

                PL.IsDisplay = true;
                PL.IsActive = true;
                PL.IsAddedOn = DateTime.Now;
                 s.PackageLimit.Add(PL);


                PackagePriceMaster PP = new PackagePriceMaster();
                PP.PackageID = CLS.PackageId;

                if (txtPackagekides.Text != "" && txtPackagekides.Text != null)
                {
                    PP.PriceForKids = Convert.ToInt32(txtPackagekides.Text);
                }
                else
                {
                    txtPackagekides.Text = "0" ;
                   
                }
                if (txtPackagePriceAdult.Text != "" && txtPackagePriceAdult.Text != null)
                {
                    PP.PriceForAdult = Convert.ToInt32(txtPackagePriceAdult.Text);
                }
                else
                {
                    txtPackagePriceAdult.Text = null;
                }
                if (txtallowdatefrom.Text != "" && txtallowdatefrom.Text != null)
                {
                    PP.BookingFrom = Convert.ToDateTime(txtallowdatefrom.Text);
                }
                else
                {
                    txtallowdatefrom.Text = null;
                }
                if (txtallowdateto.Text != "" && txtallowdateto.Text != null)
                {
                    PP.BookingTo = Convert.ToDateTime(txtallowdateto.Text);
                }
                else
                {
                    txtallowdateto.Text = null;
                }
                PP.IsDisplay = true;
                PP.IsActive = true;
                PP.IsAddedOn = DateTime.Now;
                 s.PackagePrice.Add(PP);


                MsgThenRedirectTo(" Data Insert Successfully", "ViewPackage");

                // Response.Redirect("AddPackage.aspx?II=" + Rs.PackageId);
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

        protected void DrpPKType_SelectedIndexChanged(object sender, EventArgs e)
        {
            Binddrp();
        }

      

        protected void btnPrice_Click(object sender, EventArgs e)
        {
            if (Labelprice.Text != null && Labelprice.Text != "")
            {
                PackagePriceMaster PP = new PackagePriceMaster();
                PP.PackageID = Convert.ToInt32(lblidsubmit.Text);
                
                if (txtPackagekides.Text != "" && txtPackagekides.Text != null)
                {
                    PP.PriceForKids = Convert.ToInt32(txtPackagekides.Text);
                }
                else
                {
                    PP.PriceForKids = Convert.ToInt32("0");

                }
                PP.PriceForAdult = Convert.ToInt32(txtPackagePriceAdult.Text);
                PP.BookingFrom = Convert.ToDateTime(txtallowdatefrom.Text);
                PP.BookingTo = Convert.ToDateTime(txtallowdateto.Text);
                PP.IsDisplay = true;
                PP.IsActive = true;
                PP.IsUpdatedOn = DateTime.Now;
                PP.PackagePriceID = Convert.ToInt32(Labelprice.Text);
                PackagePriceMaster PPS = s.PackagePrice.Update(PP);
               MsgBox("Data Update Successfully");
                Response.Redirect("AddPackage.aspx?II=" + lblidsubmit.Text);
            }
            else
            {
                PackagePriceMaster PP = new PackagePriceMaster();
                PP.PackageID = Convert.ToInt32(lblidsubmit.Text);
                if (txtPackagekides.Text != "" && txtPackagekides.Text != null)
                {
                    PP.PriceForKids = Convert.ToInt32(txtPackagekides.Text);
                }
                else
                {
                    PP.PriceForKids = Convert.ToInt32("0");

                }
                PP.PriceForAdult = Convert.ToInt32(txtPackagePriceAdult.Text);
                PP.BookingFrom = Convert.ToDateTime(txtallowdatefrom.Text);
                PP.BookingTo = Convert.ToDateTime(txtallowdateto.Text);
                PP.IsDisplay = true;
                PP.IsActive = true;
                PP.IsAddedOn = DateTime.Now;
                PackagePriceMaster PPS = s.PackagePrice.Add(PP);
                MsgBox("Data Insert Successfully");
                Response.Redirect("AddPackage.aspx?II=" + lblidsubmit.Text);
            }
        }

        protected void BreakDate_Click(object sender, EventArgs e)
        {
            if (Labeldate.Text != null && Labeldate.Text != "")
            {
                PackageLimitMaster PL = new PackageLimitMaster();
                PL.PackageID = Convert.ToInt32(lblidsubmit.Text);
                PL.PackageFrom = Convert.ToDateTime(txtbrkdatefrom.Text);
                PL.PackageTo = Convert.ToDateTime(txtbrkdateto.Text);
                PL.IsActive = true;
                PL.IsUpdatedOn = DateTime.Now;
                PL.PackageLimitID = Convert.ToInt32(Labeldate.Text);
                PackageLimitMaster PPS = s.PackageLimit.Update(PL);
                MsgBox("Line Data Update Successfully");
                Response.Redirect("AddPackage.aspx?II=" + lblidsubmit.Text);
            }
            else
            {
                PackageLimitMaster PL = new PackageLimitMaster();
                PL.PackageID = Convert.ToInt32(lblidsubmit.Text);
                PL.PackageFrom = Convert.ToDateTime(txtbrkdatefrom.Text);
                PL.PackageTo = Convert.ToDateTime(txtbrkdateto.Text);
                PL.IsActive = true;
                PL.IsAddedOn = DateTime.Now;
                PackageLimitMaster PLS = s.PackageLimit.Add(PL);
                MsgBox("Line Data Insert Successfully");
                Response.Redirect("AddPackage.aspx?II=" + lblidsubmit.Text);
            }
        }

        protected void rptrPrice_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                PackagePriceMaster PP = s.PackagePrice.Get().Where(c => c.PackagePriceID == Convert.ToInt32(e.CommandArgument)).FirstOrDefault();
                txtPackagekides.Text = Convert.ToString(PP.PriceForKids);
                txtPackagePriceAdult.Text = Convert.ToString(PP.PriceForAdult);
                txtallowdatefrom.Text = Convert.ToDateTime(PP.BookingFrom).Date.ToString("yyyy-MM-dd"); ToString();
                txtallowdateto.Text = Convert.ToDateTime(PP.BookingTo).Date.ToString("yyyy-MM-dd"); ToString();
                Labelprice.Text = Convert.ToString(e.CommandArgument);
            }
            if (e.CommandName == "Delete")
            {
                PackagePriceMaster objC = s.PackagePrice.Get(Convert.ToInt32(e.CommandArgument));

                objC.IsDeletedOn = DateTime.Now;
                objC.IsActive = false;
                s.PackagePrice.Update(objC);
                Response.Redirect("AddPackage.aspx?II=" + lblidsubmit.Text);
            }
        }
        protected void rptrdate_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                PackageLimitMaster PP = s.PackageLimit.Get().Where(c => c.PackageLimitID == Convert.ToInt32(e.CommandArgument)).FirstOrDefault();
                txtbrkdatefrom.Text = Convert.ToDateTime(PP.PackageFrom).Date.ToString("yyyy-MM-dd"); ToString();
                txtbrkdateto.Text = Convert.ToDateTime(PP.PackageTo).Date.ToString("yyyy-MM-dd"); ToString();
                Labeldate.Text = Convert.ToString(e.CommandArgument);
            }
            if (e.CommandName == "Delete")
            {
                PackageLimitMaster objC = s.PackageLimit.Get(Convert.ToInt32(e.CommandArgument));

                objC.IsDeletedOn = DateTime.Now;
                objC.IsActive = false;
                s.PackageLimit.Update(objC);
                Response.Redirect("AddPackage.aspx?II=" + lblidsubmit.Text);
            }
        }
    }
}