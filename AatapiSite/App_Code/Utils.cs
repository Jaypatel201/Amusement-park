using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;
using System.Text;
using System.Web.UI;
using System.Threading;
using System.Globalization;
using System.IO;
using Microsoft.VisualBasic;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Net.Mail;
using System.Net;
public class Utils
{
    DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.Now.ToUniversalTime(), TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
    public const string UserName = "UserName";
    public const string Admin = "Admin";
    public const string Staff = "Staff";


    public DateTime CurrentIndianTime()
    {
        DateTime serverTime = DateTime.Now; // gives you current Time in server timeZone
        DateTime utcTime = serverTime.ToUniversalTime(); // convert it to Utc using timezone setting of server computer

        TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");
        DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi); // convert from utc to local

        return localTime;
        //u.MsgBox("Server Time : " + serverTime.ToString() + " utcTime : " + utcTime + " tzi : " + tzi + " localTime : " + localTime);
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

    public void SendBookingConfirmation(string name, string HTMLString, string email,string txnid,string ordrnumber,string mobile)
    {
		try
		{
			
        SendToAdmin(name, HTMLString, email, txnid, ordrnumber, mobile);
        SendToClient(name, HTMLString, email, txnid, ordrnumber, mobile);
		}
		catch(Exception ex){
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

        mailmsg.To.Add("booking@aatapiwonderland.com");
        mailmsg.IsBodyHtml = true;
        mailmsg.Priority = MailPriority.High;
        mailmsg.Subject = "Online Booking from " + name + "( Booking Id "+ordrnumber+", Transaction Id "+txnid+" )";
        mailmsg.Body = mailbody;

        SmtpClient smtp = new SmtpClient("smtp.rediffmailpro.com", 587);
        smtp.Credentials = new NetworkCredential("booking@aatapiwonderland.com", "Login@123456");
        smtp.EnableSsl = false;
        smtp.Send(mailmsg);
        if (mobile!="" || mobile!=null)
       {
            string mobilenumber = mobile.Replace("+91","").Replace("-","").Replace(" ","");
            //"http://tran.rocktwosms.com/api.php?username=aatapi&password=Gopi@321&to="+mobile+"&from=AWMALL&message=Dear Sir Thank you for using our sms gateway.
            string sMessage = "Hello " + name + ", Thanks for Package Booking on " + localTime.ToString("dd/MM/yyyy") + ", Your Booking Id : " + ordrnumber + " and Transaction Id : " + txnid+". Regards, TEAM AATAPI WONDERLAND";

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

    public void SendQuickEmail1(string email, string subject, string Message, string Name)
    {
        SendToAdmin1(email, subject, Message, Name);
        SendToClient1(email, Name);
    }
    void SendToAdmin1(string email, string subject, string Message, string Name)
    {
        string filename = HttpContext.Current.Server.MapPath("MailFormat/MailToAdmin1.html");
        string mailbody = System.IO.File.ReadAllText(filename);
        mailbody = mailbody.Replace("##Date##", localTime.ToString("dd/MM/yyyy"));
        mailbody = mailbody.Replace("##Email##", email);
        mailbody = mailbody.Replace("##Subject##", subject);
        mailbody = mailbody.Replace("##Message##", Message);
        mailbody = mailbody.Replace("##Name##", Name);
        MailMessage mailmsg = new MailMessage();
        MailAddress mailaddress = new MailAddress("magnamas.seo@gmail.com", "AaTapi Wonderland");
        //MailAddress mailaddress = new MailAddress("shreya@barodaweb.net", "sbweb@2016#");
        mailmsg.From = mailaddress;

        mailmsg.To.Add("sales@magnamas.net");
        mailmsg.IsBodyHtml = true;
        mailmsg.Priority = MailPriority.High;
        mailmsg.Subject = "Contact Details";
        mailmsg.Body = mailbody;

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 25);
        smtp.Credentials = new NetworkCredential("magnamas.seo@gmail.com", "magnamasseo ");
        smtp.EnableSsl = true;
        smtp.Send(mailmsg);

    }
    void SendToClient1(string email, string Name)
    {
        string filename = HttpContext.Current.Server.MapPath("MailFormat/MailToClient1.html");
        string mailbody = System.IO.File.ReadAllText(filename);
        mailbody = mailbody.Replace("##Date##", localTime.ToString("dd/MM/yyyy"));
        mailbody = mailbody.Replace("##Name##", Name);
        MailMessage mailmsg = new MailMessage();
        MailAddress mailaddress = new MailAddress("magnamas.seo@gmail.com", "AaTapi Wonderland");
        mailmsg.From = mailaddress;

        mailmsg.To.Add(email);
        //mailmsg.Bcc.Add("projects@barodaweb.net");
        mailmsg.IsBodyHtml = true;
        mailmsg.Priority = MailPriority.High;
        mailmsg.Subject = "Contact Details";
        mailmsg.Body = mailbody;

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 25);
        smtp.Credentials = new NetworkCredential("magnamas.seo@gmail.com", "magnamasseo ");
        smtp.EnableSsl = true;
        smtp.Send(mailmsg);
        MsgThenRedirectTo("Inquiry Sent Successfully", "default");
    }
}

