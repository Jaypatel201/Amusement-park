using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Collections.Specialized;
using CCA.Util;
using System.Configuration;
using DataAccess;
using DataAccess.Entities;
using DataAccess.Logic;
using System.Data;
using System.Text;
using System.IO;
using System;
using System.Net.Mail;
using System.Net;

namespace AatapiSite
{
    public partial class PaymentResponse : System.Web.UI.Page
    {
        DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.Now.ToUniversalTime(), TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
        public decimal? Totalamountcheck;
        public string DemoOID;
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request.Form["encResp"] != null)
                {
                   
                    string workingKey = ConfigurationManager.AppSettings["CCworkingKey"].ToString();//put in the 32bit alpha numeric key in the quotes provided here
                    CCACrypto ccaCrypto = new CCACrypto();
                    string encResponse = ccaCrypto.Decrypt(Request.Form["encResp"], workingKey);


                    NameValueCollection Params = new NameValueCollection();
                    string[] segments = encResponse.Split('&');
                    string failure_message = "";
                    string order_status = "";
                    string JoinBOString = segments[30].ToString().Replace("merchant_param5=", "");
                    //Response.Write(@"<script language='javascript'>alert('"+ JoinBOString + "');</script>");

                    string[] GetVal = JoinBOString.Split('_');
                    string Birthdate = GetVal[0];
                    string BookingCode = segments[28].ToString().Replace("merchant_param3=", "");
                    string PackBookingId = segments[29].ToString().Replace("merchant_param4=", "");

                    PackageBookingMaster PBM = s.PackageBookingMaster.Get().Where(c => c.BookingCode == BookingCode && c.IsActive == true).FirstOrDefault();
                    bindCartbyString1(PBM);


                    if (segments[0].ToString().Replace("order_id=", "").Trim() == DemoOID.Trim() && Convert.ToDecimal(Totalamountcheck.ToString()) == Convert.ToDecimal(segments[10].ToString().Replace("amount=", "").Replace(".00", "")))
                    {
                        if (segments[3].ToString().Replace("order_status=", "") == "Success" || segments[3].ToString().Replace("order_status=", "") == "Failure")
                        {
                            order_status = segments[3].ToString().Replace("order_status=", "");
                        }

                        failure_message = segments[4].ToString().Replace("failure_message=", "");
                    }
                    else
                    {
                        if (segments[3].ToString().Replace("order_status=", "") == "Success")
                        {
                            order_status = "Amount Tampering";
                        }
                        else
                        {
                            order_status = "Failure";
                        }
                        failure_message = "Amount Tampering from " + Totalamountcheck + " to " + Convert.ToDecimal(segments[10].ToString().Replace("amount=", ""));

                    }
                    string order_id = segments[0].ToString().Replace("order_id=", "");
                    string tracking_id = segments[1].ToString().Replace("tracking_id=", "");
                    string bank_ref_no = segments[2].ToString().Replace("bank_ref_no=", "");

                    string birthdate = Birthdate;
                    //string birthdate = dt.Rows[0]["BirthDate"].ToString();
                    string payment_mode = segments[5].ToString().Replace("payment_mode=", "");
                    string card_name = segments[6].ToString().Replace("card_name=", "");

                    string status_message = segments[8].ToString().Replace("status_message=", "");
                    string currency = segments[9].ToString().Replace("currency=", "");
                    string amount = segments[10].ToString().Replace("amount=", "");
                    string billing_name = segments[11].ToString().Replace("billing_name=", "");

                    string billing_tel = segments[17].ToString().Replace("billing_tel=", "");
                    string billing_email = segments[18].ToString().Replace("billing_email=", "");
                    string BookingDate = segments[26].ToString().Replace("merchant_param1=", "");
                    string PaymentFrom = segments[27].ToString().Replace("merchant_param2=", "");
                    string IdLine = segments[28].ToString().Replace("merchant_param3=", "");
                    string GuestLine = segments[29].ToString().Replace("merchant_param4=", "");
                    string trans_date = segments[40].ToString().Replace("trans_date=", "");
                    string PgType = segments[41].ToString().Replace("bin_country=", "");



                    if (order_status == "Success")
                    {
                        DivSuccess.Style.Add("display", "block");
                    }

                    else
                    {
                        if (order_status == "Amount Tampering")
                        {
                            DivMainTitle.InnerText = "Hey..Nice try. do it again please !";
                            DivSubTitle.InnerText = "We've detected some hacking activity during Transaction that's why system denied your booking, if anykind of money cut-off occurs from your bank then you can contact us at Support@aatapiwonderland.com";

                        }
                        else if (order_status == "Amount Tampering Failure")
                        {
                            DivMainTitle.InnerText = "Oops..Tried well but Payment Failed !";
                            DivSubTitle.InnerText = "We've detected some hacking activity during Transaction that's why system blocked your booking";
                        }
                        else
                        {
                            DivMainTitle.InnerText = "Oops..Payment Failed. No charges were made !";
                            DivSubTitle.InnerText = "We are unable to process your payment, if anykind of money cut-off occurs from your bank then you can contact us at Support@aatapiwonderland.com, Please try again";

                        }
                        DivError.Style.Add("display", "block");
                    }
                    //if (HttpContext.Current.Session["PackageCart"] != null)
                    //{
                    //    bindCart();
                    //}
                    //else
                    //{
                    //    bindCartbyString(IdLine, GuestLine);
                    //}

                    lblAmount.Text = amount + "  ₹";
                    lblEmail.Text = billing_email;
                    lblName.Text = billing_name;
                    lblOrderNo.Text = order_id;
                    if (order_status != "")
                    {
                        //lblStatusP.Text = order_status;
                        //lblStatusP2.Text = order_status;
                        lblPaymentStatus.Text = order_status;
                    }
                    else
                    {
                        //lblStatusP.Text = "Cancelled";
                        //lblStatusP2.Text = "Cancelled";
                        lblPaymentStatus.Text = "Cancelled";
                        order_status = "Cancelled";
                    }
                    lblPaymentType.Text = payment_mode;
                    lblPhone.Text = billing_tel;
                    lblTxtid.Text = tracking_id;
                    lblPaymentFrom.Text = PaymentFrom;
                    lblBookingDate.Text = BookingDate;
                    //string BookingDate = Request.Form["udf1"].ToString();
                    //string GatewayType = Request.Form["udf2"].ToString();
                    //string IDLine = Request.Form["udf3"].ToString();
                    //string GuestLine = Request.Form["udf4"].ToString();
                    //string order_id = Request.Form["udf5"].ToString();



                    bool IsPaid;

                    if (order_status == "Success")
                    {
                        IsPaid = true;
                    }
                    else
                    {
                        IsPaid = false;
                    }

                    PackageBookingMaster obPBM = new PackageBookingMaster();
                    if (order_status == "Success")
                    {
                        PBM.AdditionalCharges = "";
                        PBM.BankRefNo = bank_ref_no;
                        PBM.CardName = card_name;
                        PBM.Email = billing_email;
                        PBM.Error = failure_message;
                        PBM.Hash = "";
                        PBM.TransactionMode = payment_mode;
                        PBM.TransactionStatus = order_status;
                        PBM.IsActive = true;
                        PBM.IsAddedOn = DateTime.Now;
                        PBM.IsPaid = IsPaid;
                        PBM.IsUpdatedOn = DateTime.Now;
                        PBM.Myhpayid = "";
                        PBM.PaymentDatedOn = Convert.ToInt32(DateTime.Now.ToString("dd/mm/yyyy").Replace("-", "").Replace("/", ""));
                        PBM.PaymentFrom = PaymentFrom;
                        PBM.PgType = PgType;
                        PBM.TotalAmountPaid = Convert.ToDecimal(amount);
                        obPBM = s.PackageBookingMaster.Update(PBM);
                       
                        bindCartbyString(PBM);
                        CreateMailFormat(obPBM);
                        string uuid = Guid.NewGuid().ToString("N").Substring(0, 8);
                        HttpCookie SYS = new HttpCookie("SYS");
                        string EULN = uuid;
                        SYS.Value = EULN;
                        HttpContext.Current.Response.Cookies.Add(SYS);
                    }
                    else
                    {
                        PBM.AdditionalCharges = "";
                        PBM.BankRefNo = bank_ref_no;
                        PBM.CardName = card_name;
                        PBM.Email = billing_email;
                        PBM.Error = failure_message;
                        PBM.Hash = "";
                        PBM.TransactionMode = payment_mode;
                        PBM.TransactionStatus = order_status;
                        PBM.IsActive = true;
                        PBM.IsAddedOn = DateTime.Now;
                        PBM.IsPaid = IsPaid;
                        PBM.IsUpdatedOn = DateTime.Now;
                        PBM.Myhpayid = "";
                        PBM.PaymentDatedOn = Convert.ToInt32(DateTime.Now.ToString("dd/mm/yyyy").Replace("-", "").Replace("/", ""));
                        PBM.PaymentFrom = PaymentFrom;
                        PBM.PgType = PgType;
                        PBM.TotalAmountPaid = Convert.ToDecimal(amount);
                        obPBM = s.PackageBookingMaster.Update(PBM);
                      
                        bindCartbyString(obPBM);
                        CreateMailFormat(obPBM);
                        string uuid = Guid.NewGuid().ToString("N").Substring(0, 8);
                        HttpCookie SYS = new HttpCookie("SYS");
                        string EULN = uuid;
                        SYS.Value = EULN;
                        HttpContext.Current.Response.Cookies.Add(SYS);
                    }
                   
                }
                else
                {
                    //Utils u = new Utils();
                    MsgThenRedirectTo("Please visit Again, See you soon !", "Default");
                }
            }
            catch (Exception ex)
            {
                //Response.Redirect("PaymentResponse.aspx");
            }
        }
        void bindCartbyString(PackageBookingMaster PBM)
        {
            try
            {
                
                if (PBM != null)
                {
                   
                    List<PackageBookingDetail> objCPBD = s.PackageBookingDetail.Get().Where(c => c.IsActive == true && c.PackageBookingId == PBM.PackageBookingId).ToList();
                    if (objCPBD != null)
                    {
                        rptrCart.DataSource = objCPBD;
                        rptrCart.DataBind();
                        rptrMailCart.DataSource = objCPBD;
                        rptrMailCart.DataBind();
                        
                        decimal? Total = objCPBD.Sum(c => c.PackageSubTotal);
                        DemoOID = PBM.OrderId;
                        Totalamountcheck = Total;
                    }

                }
                else
                {
                    MsgThenRedirectTo("No Cart Availble !", "default");

                }
              
            }
            catch (Exception ex)
            {
                Response.Redirect("PaymentResponse.aspx");
            }
        }

        void bindCartbyString1(PackageBookingMaster PBM)
        {
            try
            {

                if (PBM != null)
                {

                    List<PackageBookingDetail> objCPBD = s.PackageBookingDetail.Get().Where(c => c.IsActive == true && c.PackageBookingId == PBM.PackageBookingId).ToList();
                    if (objCPBD != null)
                    {
                      
                        decimal? Total = objCPBD.Sum(c => c.PackageSubTotal);
                        DemoOID = PBM.OrderId;
                        Totalamountcheck = Total;
                    }

                }
                else
                {
                    MsgThenRedirectTo("No Cart Availble !", "default");

                }

            }
            catch (Exception ex)
            {
                Response.Redirect("PaymentResponse.aspx");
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

        public bool CheckExtension(FileUpload FU, string filename)
        {
            string ext = Path.GetExtension(filename);
            if ((ext != ".jpg") & (ext != ".jpeg") & (ext != ".gif") & (ext != ".png") & (ext != ".bmp") & (ext != ".JPG") & (ext != ".JPEG") & (ext != ".GIF"))
            {
                MsgBox("Please select jpg,jpeg,gif,png or bmp files only");
                FU.Focus();
                return false;
            }
            return true;



        }

        public bool CheckExtensionDocument(FileUpload FU, string filename)
        {
            string ext = Path.GetExtension(filename);
            if ((ext != ".pdf") & (ext != ".docx") & (ext != ".doc") & (ext != ".PDF") & (ext != ".DOC") & (ext != ".DOCX"))
            {
                MsgBox("Please select pdf files only for Brochure");
                FU.Focus();
                return false;
            }
            else return true;



        }

        public void SendBookingConfirmation(string name, string HTMLString, string email, string txnid, string ordrnumber, string mobile)
        {
            try
            {

                SendToAdmin(name, HTMLString, email, txnid, ordrnumber, mobile);
                SendToClient(name, HTMLString, email, txnid, ordrnumber, mobile);
            }
            catch (Exception ex)
            {
            }
        }
        void SendToAdmin(string name, string HTMLString, string email, string txnid, string ordrnumber, string mobile)
        {
            string filename = HttpContext.Current.Server.MapPath("MailFormat/AdminBookingEmail.html");
            string mailbody = System.IO.File.ReadAllText(filename);
            mailbody = mailbody.Replace("##Date##", localTime.ToString("dd/MM/yyyy"));
            mailbody = mailbody.Replace("##Name##", name);
            mailbody = mailbody.Replace("##HtmlTable##", HTMLString);


            MailMessage mailmsg = new MailMessage();
            MailAddress mailaddress = new MailAddress("booking@aatapiwonderland.com", "AaTapi Wonderland");
            mailmsg.From = mailaddress;

            mailmsg.To.Add("info@voltweb.in");
            mailmsg.IsBodyHtml = true;
            mailmsg.Priority = MailPriority.High;
            mailmsg.Subject = "Online Booking from " + name + "( Booking Id " + ordrnumber + ", Transaction Id " + txnid + " )";
            mailmsg.Body = mailbody;

            SmtpClient smtp = new SmtpClient("smtp.rediffmailpro.com", 587);
            smtp.Credentials = new NetworkCredential("booking@aatapiwonderland.com", "Login@123456");
            smtp.EnableSsl = false;
            smtp.Send(mailmsg);
            if (mobile != "" || mobile != null)
            {
                string mobilenumber = mobile.Replace("+91", "").Replace("-", "").Replace(" ", "");
                //"http://tran.rocktwosms.com/api.php?username=aatapi&password=Gopi@321&to="+mobile+"&from=AWMALL&message=Dear Sir Thank you for using our sms gateway.
                string sMessage = "Hello " + name + ", Thanks for Package Booking on " + localTime.ToString("dd/MM/yyyy") + ", Your Booking Id : " + ordrnumber + " and Transaction Id : " + txnid + ". Regards, TEAM AATAPI WONDERLAND";

                string sURL = "http://tran.rocktwosms.com/api.php?username=aatapi&password=813683&to=" + mobilenumber + "&from=AATAPI&message=" + sMessage;
                string sResponse = GetResponse(sURL);
            }
        }

        private string GetResponse(string sURL)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(sURL);
            request.MaximumAutomaticRedirections = 4;
            request.Credentials = CredentialCache.DefaultCredentials;
            try
            {
                HttpWebResponse response = (HttpWebResponse)request.GetResponse();
                System.IO.Stream receiveStream = response.GetResponseStream();
                System.IO.StreamReader readStream = new System.IO.StreamReader(receiveStream, System.Text.Encoding.UTF8);
                string sResponse = readStream.ReadToEnd();
                response.Close();
                readStream.Close();
                return sResponse;
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        void SendToClient(string name, string HTMLString, string email, string txnid, string ordrnumber, string mobile)
        {
            string filename = HttpContext.Current.Server.MapPath("MailFormat/CustomerBookingEmail.html");
            string mailbody = System.IO.File.ReadAllText(filename);
            mailbody = mailbody.Replace("##Date##", localTime.ToString("dd/MM/yyyy"));
            mailbody = mailbody.Replace("##Name##", name);
            mailbody = mailbody.Replace("##HtmlTable##", HTMLString);


            MailMessage mailmsg = new MailMessage();
            MailAddress mailaddress = new MailAddress("booking@aatapiwonderland.com", "AaTapi Wonderland");
            mailmsg.From = mailaddress;

            mailmsg.To.Add(email);
            mailmsg.IsBodyHtml = true;
            mailmsg.Priority = MailPriority.High;
            mailmsg.Subject = "Booking Confirmation from Aatapi Wonderland for Booking Id : " + ordrnumber;
            mailmsg.Body = mailbody;

            SmtpClient smtp = new SmtpClient("smtp.rediffmailpro.com", 587);
            smtp.Credentials = new NetworkCredential("booking@aatapiwonderland.com", "Login@123456");
            smtp.EnableSsl = false;
            smtp.Send(mailmsg);
        }
        protected void CreateMailFormat(PackageBookingMaster PBMAdd)
        {
            try
            {
                lblMBookingDate.Text = PBMAdd.BookingDate.ToString();
                lblMContactNo.Text = PBMAdd.Mobile;
                lblMEmail.Text = PBMAdd.Email;
                lblMName.Text = PBMAdd.CustomerName;
                lblMOrderNumber.Text = PBMAdd.OrderId;
                lblMPaidAmount.Text = PBMAdd.TotalAmountPaid + "  ₹";
                lblMPaymentStatus.Text = PBMAdd.TransactionStatus;
                lblMPaymentType.Text = PBMAdd.TransactionMode;
                lblMPaymentUsing.Text = PBMAdd.PaymentFrom;
                lblMTransactionNumber.Text = PBMAdd.Txnid;

                StringBuilder sb = new StringBuilder();
                StringWriter sw = new StringWriter(sb);
                HtmlTextWriter htmlTW = new HtmlTextWriter(sw);
                pnlMail.RenderControl(htmlTW);
                
               SendBookingConfirmation(PBMAdd.CustomerName, sb.ToString(), PBMAdd.Email, PBMAdd.Txnid, PBMAdd.OrderId, PBMAdd.Mobile);
            }
            catch (Exception ex)
            {
                Response.Redirect("PaymentResponse.aspx");
            }
        }

    }
}