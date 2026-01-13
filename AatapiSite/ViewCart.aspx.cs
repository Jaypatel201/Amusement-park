using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Model;
using DataAccess.Entities;
using DataAccess.Logic;
using System.Web.UI.HtmlControls;
using CCA.Util;
using System.Configuration;
using System.Collections.Specialized;
using System.Text;
using System.Security.Cryptography;
using System.Data;
using System.Globalization;
namespace AatapiSite
{
    public partial class ViewCart : System.Web.UI.Page
    {
        CCACrypto ccaCrypto = new CCACrypto();
        public string action1 = string.Empty;
        public string hash1 = string.Empty;
        public string txnid1 = string.Empty;
        string amount;
        string ccaRequest = "";
        string order_id = "";
        string TxnId = "";
        //string TotalAmount = "";
        public string strEncRequest = "";
        public string strAccessCode = "";
        string BookingDate1 = "";
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.Cookies["SYS"] != null)
                {
                    string SYSId = Request.Cookies["SYS"].Value.ToString();

                    PackageBookingMaster PBM = s.PackageBookingMaster.Get().Where(c => c.BookingCode == SYSId && c.IsActive == true).FirstOrDefault();
                    if (PBM != null)
                    {
                        HFBookingDate.Value = PBM.BookingDate.ToString();
                        HFBookingID.Value = PBM.PackageBookingId.ToString();
                        HFBookingCode.Value = PBM.BookingCode.ToString();
                        List<PackageBookingDetail> objCPBD = s.PackageBookingDetail.Get().Where(c => c.IsActive == true && c.PackageBookingId == PBM.PackageBookingId).ToList();
                        if (objCPBD != null)
                        {
                            rptrCart.DataSource = objCPBD;
                            rptrCart.DataBind();
                            decimal? Total = objCPBD.Sum(c => c.PackageSubTotal);
                            DateTime dt = Convert.ToDateTime(PBM.BookingDate);
                            BindPackage(dt);
                            H2BookingDate.InnerText = "Booking Date : " + dt.ToString("dd-MM-yyyy");
                            PTotalPayable.InnerText = "Total Payable Amount : " + Total.ToString() + " ₹";
                            HFTotalPayable.Value = Total.ToString();

                        }

                    }
                    else
                    {
                        MsgThenRedirectTo("No Cart Availble !", "default");

                    }
                }
                else
                {
                    MsgThenRedirectTo("No Cart Availble !", "default");

                }
            }

        }
        public string Generatehash512(string text)
        {
            try
            {
                byte[] message = Encoding.UTF8.GetBytes(text);

                UnicodeEncoding UE = new UnicodeEncoding();
                byte[] hashValue;
                SHA512Managed hashString = new SHA512Managed();
                string hex = "";
                hashValue = hashString.ComputeHash(message);
                foreach (byte x in hashValue)
                {
                    hex += String.Format("{0:x2}", x);
                }
                return hex;
            }
            catch (Exception ex)
            {
                return "";
                //Response.Redirect("ViewCart.aspx");
            }
        }
        public void PayUsingCCAvenue(string txnId, string orderId, decimal? TotalAmount, string Bookingdate, string IDLine, string GuestLine, string BirthD)
        {
            try
            {
                strAccessCode = ConfigurationManager.AppSettings["CCstrAccessCode"].ToString();
                string billing_name = txtName.Text;
                string billing_tel = txtMobile.Text;
                string billing_email = txtEmail.Text;
                string merchant_param1 = Bookingdate;
                string merchant_param2 = RBPayUsing.SelectedItem.Text;
                ccaRequest = "tid=" + txnId + "&merchant_id=" + ConfigurationManager.AppSettings["CCmerchant_id"].ToString() + "&order_id=" + orderId + "&amount=" + TotalAmount.ToString() + "&currency=INR&redirect_url=" + ConfigurationManager.AppSettings["CCresponseUrl"].ToString() + "&cancel_url=" + ConfigurationManager.AppSettings["CCresponseUrl"].ToString() + "&billing_name=" + billing_name + "&billing_tel=" + billing_tel + "&billing_email=" + billing_email + "&merchant_param1=" + merchant_param1 + "&merchant_param2=" + merchant_param2 + "&merchant_param3=" + IDLine + "&merchant_param4=" + GuestLine + "&merchant_param5=" + BirthD + "&";

                strEncRequest = ccaCrypto.Encrypt(ccaRequest, ConfigurationManager.AppSettings["CCworkingKey"].ToString());
                string strForm = PreparePOSTForm(strEncRequest);

                //DataTable dt = new DataTable();
                //dt.Columns.Add("Orderid");
                //dt.Columns.Add("TotalAmount");
                //dt.Columns.Add("BirthDate");
                //DataRow dr = dt.NewRow();
                //dr[0] = orderId.Trim();
                //dr[1] = TotalAmount.ToString().Trim();
                //dr[2] = Bookingdate.Trim();
                //dt.Rows.Add(dr);
                //Session["VT"] = dt;
                Session["Script"] = strForm;
                Response.Redirect("Pay.aspx", false);
            }
            catch (Exception ex)
            {
                Response.Redirect("ViewCart.aspx");
            }
        }
        private static String PreparePOSTForm(string strEncRequest)
        {
            try
            {
                string formID = "nonseamless";
                StringBuilder strForm = new StringBuilder();
                //strForm.Append("<form id=\"" + formID + "\" name=\"redirect\" action=\"https://secure.ccavenue.com/transaction/transaction.do?command=initiateTransaction\" method=\"POST\">");
                strForm.Append("<form id=\"" + formID + "\" name=\"redirect\" action=\"https://test.ccavenue.com/transaction/transaction.do?command=initiateTransaction\" method=\"POST\">");


                strForm.Append("<input type=\"hidden\" id=\"encRequest\" name=\"encRequest\" value=\"" + strEncRequest + "\">");
                strForm.Append("<input type=\"hidden\" id=\"Hidden1\" name=\"access_code\" value=\"" + ConfigurationManager.AppSettings["CCstrAccessCode"].ToString() + "\">");

                strForm.Append("</form>");
                StringBuilder strScript = new StringBuilder();
                strScript.Append("<script language=\"javascript\">debugger;$(document).ready(function () {$(\"#nonseamless\").submit();});</script>");

                return strForm.ToString() + strScript.ToString();
            }
            catch (Exception ex)
            {
                return "fail";
                //Response.Redirect("ViewCart.aspx");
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
        void BindPackage(DateTime dt)
        {
            List<DataAccess.Entities.Package> RD = new List<DataAccess.Entities.Package>();
            List<Package> objRD2 = new List<Package>();
            List<Package> RD2 = s.Package.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsBookingDateLimit == true && c.PackageType == "AddOn").OrderByDescending(c => c.SortNum).ToList();
            if (RD2.Count > 0)
            {
                for (int i = 0; i < RD2.Count; i++)
                {
                    decimal Packageid = RD2[i].PackageId;
                    List<PackageLimitMaster> objbl = s.PackageLimit.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.PackageID == Packageid && (c.PackageFrom <= dt && c.PackageTo >= dt)).OrderByDescending(c => c.IsAddedOn).ToList();
                    if (objbl.Count > 0)
                    {

                    }
                    else
                    {
                        objRD2.Add(RD2[i]);
                    }
                }
                RD.AddRange(objRD2);
            }
            List<DataAccess.Entities.Package> RD1 = s.Package.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsBookingDateLimit != true && c.PackageType == "AddOn").OrderByDescending(c => c.SortNum).ToList();
            if (RD1.Count > 0)
            {
                RD.AddRange(RD1);
            }

            if (RD.Count > 0)
            {
                DivAddon.Style.Remove("display");
                rptrAddon.DataSource = RD.OrderBy(c => c.SortNum);
                rptrAddon.DataBind();
            }
            else
            {
                DivAddon.Style.Add("display", "none");
                rptrAddon.DataSource = null;
                rptrAddon.DataBind();
            }

        }
        protected void rptrCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "RemoveCart")
            {
                PackageBookingDetail PBD = s.PackageBookingDetail.Get(Convert.ToInt32(e.CommandArgument));
                if (PBD != null)
                {
                    PBD.IsActive = false;
                    PBD.IsDisplay = false;
                    s.PackageBookingDetail.Update(PBD);
                    MsgThenRedirectTo("Package Removed from cart !", "ViewCart");
                }
            }
            if (e.CommandName == "UpdateCart")
            {
                PackageBookingDetail PBD = s.PackageBookingDetail.Get(Convert.ToInt32(e.CommandArgument));
                if (PBD != null)
                {
                    TextBox txtCAdultQty = e.Item.FindControl("txtCAdultQty") as TextBox;
                    TextBox txtCKidQty = e.Item.FindControl("txtCKidQty") as TextBox;

                    if (txtCAdultQty.Text != "0" && txtCKidQty.Text != "0")
                    {
                        PBD.NoOfAdult = Convert.ToDecimal(txtCAdultQty.Text);
                        PBD.NoOfChild = Convert.ToDecimal(txtCKidQty.Text);
                        decimal subtotal = Convert.ToDecimal((PBD.PackagePricePerAdult * PBD.NoOfAdult) + (PBD.PackagePricePerChild * PBD.NoOfChild));
                        PBD.PackageSubTotal = subtotal;
                        PBD.IsUpdatedOn = DateTime.Now;
                        s.PackageBookingDetail.Update(PBD);
                        
                        MsgThenRedirectTo("Record updated in Cart !", "ViewCart");
                    }
                    else if (txtCAdultQty.Text != "0" && txtCKidQty.Text == "0")
                    {
                        PBD.NoOfAdult = Convert.ToDecimal(txtCAdultQty.Text);
                        PBD.NoOfChild = Convert.ToDecimal(txtCKidQty.Text);
                        decimal subtotal = Convert.ToDecimal((PBD.PackagePricePerAdult * PBD.NoOfAdult) + (PBD.PackagePricePerChild * PBD.NoOfChild));
                        PBD.PackageSubTotal = subtotal;
                        PBD.IsUpdatedOn = DateTime.Now;
                        s.PackageBookingDetail.Update(PBD);

                        MsgThenRedirectTo("Record updated in Cart !", "ViewCart");
                    }
                    else if (txtCAdultQty.Text == "0" && txtCKidQty.Text != "0")
                    {
                        PBD.NoOfAdult = Convert.ToDecimal(txtCAdultQty.Text);
                        PBD.NoOfChild = Convert.ToDecimal(txtCKidQty.Text);
                        decimal subtotal = Convert.ToDecimal((PBD.PackagePricePerAdult * PBD.NoOfAdult) + (PBD.PackagePricePerChild * PBD.NoOfChild));
                        PBD.PackageSubTotal = subtotal;
                        PBD.IsUpdatedOn = DateTime.Now;
                        s.PackageBookingDetail.Update(PBD);

                        MsgThenRedirectTo("Record updated in Cart !", "ViewCart");
                    }
                    else
                    {
                        MsgBox("invalid request!");
                    }
                }
                else
                {
                    MsgBox("invalid request!");
                }

            }
        }

        protected void rptrAddon_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HiddenField HFPID = e.Item.FindControl("HFPID") as HiddenField;
                HiddenField HFPType = e.Item.FindControl("HFPType") as HiddenField;
                HiddenField HFAdultRate = e.Item.FindControl("HFAdultRate") as HiddenField;
                HiddenField HFChildRate = e.Item.FindControl("HFChildRate") as HiddenField;
                HiddenField HFPackagePriceId = e.Item.FindControl("HFPackagePriceId") as HiddenField;
                HtmlGenericControl PAdultPrice = e.Item.FindControl("PAdultPrice") as HtmlGenericControl;
                HtmlGenericControl SECFull = e.Item.FindControl("SECFull") as HtmlGenericControl;

                DateTime dtsel = Convert.ToDateTime(HFBookingDate.Value);
                PackagePriceMaster PPM = s.PackagePrice.Get().Where(c => c.IsActive == true && c.PackageID == Convert.ToInt32(HFPID.Value) && c.IsDisplay == true && (c.BookingFrom <= dtsel && c.BookingTo >= dtsel)).OrderByDescending(c => c.IsAddedOn).FirstOrDefault();
                if (PPM != null)
                {
                    HFAdultRate.Value = PPM.PriceForAdult.ToString();
                    HFChildRate.Value = "0";
                    HFPackagePriceId.Value = PPM.PackagePriceID.ToString();
                    PAdultPrice.InnerHtml = PPM.PriceForAdult.ToString() + " ₹";
                }
                else
                {
                    SECFull.Style.Add("display", "none");

                }

            }
        }
        public bool CheckDate()
        {
            try
            {
                bool IsValid;
                DateTime d;
                IsValid = DateTime.TryParseExact(BookingDate1, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
                return IsValid;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public DateTime CheckDatework()
        {
            try
            {
                DateTime d = DateTime.ParseExact(BookingDate1, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                return d;
            }
            catch (Exception ex)
            {
                return DateTime.Now;
            }
        }
        public string CheckDay()
        {
            try
            {
                string day = "";
                DateTime d = DateTime.ParseExact(BookingDate1, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                day = d.DayOfWeek.ToString();
                return day;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            PackageBookingMaster PBM = s.PackageBookingMaster.Get(Convert.ToInt32(HFBookingID.Value));
            PBM.CustomerName = txtName.Text;
            PBM.Email = txtEmail.Text;
            PBM.Mobile = txtMobile.Text;
            PBM.BirthDate = Convert.ToDateTime(txtbirthDate.Text);
            UserMaster UM = s.UserMasters.Get().Where(c=>c.IsActive==true && c.Mobile==txtMobile.Text).FirstOrDefault();
            if (UM!=null)
            {
                PBM.CustomerId = UM.UserId;
            }
            //else
            //{
            //    UserMaster objUM = new UserMaster();
            //    objUM.Name= txtName.Text;
            //    objUM.Email = txtEmail.Text;
            //    objUM.Password = txtMobile.Text;
            //    objUM.Mobile = txtMobile.Text;
            //    objUM.UUID= "PV-"+Guid.NewGuid().ToString("N").Substring(0, 8);
            //    objUM.IsNormal=true;
            //    objUM.IsEventGuest = false;
            //    objUM.IsEventOwner = false;
            //    objUM.UserType="PV";
            //    objUM.IsDisplay = true;
            //    objUM.IsActive = true;
            //    objUM.IsAddedOn=DateTime.Now;
            //    UM = s.UserMasters.Add(objUM);
            //    PBM.CustomerId = UM.UserId;
            //}
            PBM.TransactionStatus = "Failure";
            PBM.IsPaid = false;
            if (PBM != null)
            {
                DateTime dt = Convert.ToDateTime(PBM.BookingDate);
                BookingDate1 = dt.ToString("dd-MM-yyyy");
                string Bookingdate = "";
                if (BookingDate1 != null)
                {
                    if (BookingDate1 != "")
                    {
                        Bookingdate = BookingDate1.Replace("/", "-");


                        Random r = new Random();
                        TxnId = r.Next(1000, 99999999).ToString();
                        PBM.Txnid = TxnId;
                        //order_id = r.Next(1000, 99999999).ToString();
                        List<PackageBookingDetail> PC = s.PackageBookingDetail.Get().Where(c => c.IsActive == true && c.PackageBookingId == PBM.PackageBookingId).ToList();
                        decimal? TotalAmount = 0;
                        string IDLine = ""; string GuestLine = "";
                        DateTime dtBD = Convert.ToDateTime(PBM.BirthDate);
                        string birthdate = dtBD.ToString("dd-MM-yyyy");
                        order_id = PBM.OrderId;
                        if (PC.Count > 0)
                        {
                           
                               TotalAmount = PC.Sum(c => c.PackageSubTotal);
                            PBM.TotalAmountPaid = TotalAmount;
                            IDLine = PBM.BookingCode;
                            GuestLine = PBM.PackageBookingId.ToString();
                            if (RBPayUsing.SelectedValue == "1")
                            {
                                s.PackageBookingMaster.Update(PBM);
                                PayUsingCCAvenue(TxnId, order_id, TotalAmount, Bookingdate, IDLine, GuestLine, birthdate);
                            }
                        }
                        else
                        {
                            MsgThenRedirectTo("Cart Can not be blank", "Packages");
                        }



                    }
                    else
                    {
                        MsgBox("Booking Date Can not be blank");
                    }
                }
                else
                {
                    MsgBox("Booking Date Can not be blank");
                }
            }


        }

        protected void rptrAddon_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                HiddenField HFPID = e.Item.FindControl("HFPID") as HiddenField;
                HiddenField HFPType = e.Item.FindControl("HFPType") as HiddenField;
                HiddenField HFAdultRate = e.Item.FindControl("HFAdultRate") as HiddenField;
                HiddenField HFChildRate = e.Item.FindControl("HFChildRate") as HiddenField;
                HiddenField HFPackagePriceId = e.Item.FindControl("HFPackagePriceId") as HiddenField;
                TextBox txtAdultQty = e.Item.FindControl("txtAdultQty") as TextBox;
                if (txtAdultQty.Text != "" && txtAdultQty.Text != "0")
                {
                    Package PST = s.Package.Get(id);
                    PackagePriceMaster PPM = s.PackagePrice.Get(Convert.ToInt32(HFPackagePriceId.Value));
                    int AdultQty = 0;
                    if (Convert.ToInt32(txtAdultQty.Text) >= 0)
                    {
                        AdultQty = Convert.ToInt32(txtAdultQty.Text);
                    }


                    double AdultPrice = Convert.ToDouble(PPM.PriceForAdult);
                    //int existingAdultQty = Convert.ToInt32(HFMPAdultQty.Value);
                    string SYSId = "";
                    SYSId = Request.Cookies["SYS"].Value.ToString();
                    //string OrderID = "BOD" + Guid.NewGuid().ToString("N").Substring(0, 8);
                    PackageBookingMaster PBM = s.PackageBookingMaster.Get().Where(c => c.BookingCode == SYSId && c.IsActive == true).FirstOrDefault();
                    if (PBM != null)
                    {

                        PackageBookingDetail objCPBD = s.PackageBookingDetail.Get().Where(c => c.OrderId == PBM.OrderId && c.IsActive == true && c.PackageId == PST.PackageId).FirstOrDefault();
                        if (objCPBD != null)
                        {
                            objCPBD.PackageBookingId = PBM.PackageBookingId;
                            objCPBD.OrderId = PBM.OrderId;
                            objCPBD.PackageType = PST.PackageType;
                            objCPBD.PackageId = PST.PackageId;
                            objCPBD.PackagePriceID = PPM.PackagePriceID;
                            objCPBD.PackageName = PST.Name;
                            objCPBD.PackagePricePerAdult = PPM.PriceForAdult;
                            objCPBD.NoOfAdult = (AdultQty + objCPBD.NoOfAdult);
                            objCPBD.PackagePricePerChild = 0;
                            objCPBD.NoOfChild = 0;
                            decimal subtotal = Convert.ToDecimal(objCPBD.PackagePricePerAdult * objCPBD.NoOfAdult);
                            objCPBD.PackageSubTotal = subtotal;
                            objCPBD.IsDisplay = true;
                            objCPBD.IsActive = true;
                            objCPBD.IsAddedOn = DateTime.Now;
                            PackageBookingDetail objPBDAdd = s.PackageBookingDetail.Update(objCPBD);

                            MsgThenRedirectTo("Package Updated to cart...", "ViewCart");
                        }
                        else
                        {
                            PackageBookingDetail objPBD = new PackageBookingDetail();
                            objPBD.PackageBookingId = PBM.PackageBookingId;
                            objPBD.OrderId = PBM.OrderId;
                            objPBD.PackageType = PST.PackageType;
                            objPBD.PackageId = PST.PackageId;
                            objPBD.PackagePriceID = PPM.PackagePriceID;
                            objPBD.PackageName = PST.Name;
                            objPBD.PackagePricePerAdult = PPM.PriceForAdult;
                            objPBD.NoOfAdult = (AdultQty);
                            objPBD.PackagePricePerChild = 0;
                            objPBD.NoOfChild = 0;
                            decimal subtotal = Convert.ToDecimal(objPBD.PackagePricePerAdult * objPBD.NoOfAdult);
                            objPBD.PackageSubTotal = subtotal;
                            objPBD.IsDisplay = true;
                            objPBD.IsActive = true;
                            objPBD.IsAddedOn = DateTime.Now;
                            PackageBookingDetail objPBDAdd = s.PackageBookingDetail.Add(objPBD);

                            MsgThenRedirectTo("Package added to cart...", "ViewCart");
                        }


                    }
                    else
                    {
                        MsgThenRedirectTo("Add packages to cart for adding Addon packages", "Packages");
                    }
                }
                else
                {
                    MsgBox("Qty can not be Zero or Blank");
                }



            }
        }
    }
}