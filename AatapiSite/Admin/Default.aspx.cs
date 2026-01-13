using DataAccess;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Logic;
using DataAccess.Entities;


namespace AatapiSite.Admin
{
    public partial class Default : System.Web.UI.Page
    {
       // Utils u = new Utils();
        Service s = new Service();
       // Encription E = new Encription();
        protected void Page_Load(object sender, EventArgs e)
        {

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
        //protected void lnkLogin_Click(object sender, EventArgs e)
        //{
           
        //    EmployeeMaster al = s.Employee.Get().Where(c=>c.Email==txtUsername.Text && c.Password==txtPassword.Text && c.IsActive==true && c.IsLoginAllowed==true).FirstOrDefault();

        //        if (al!=null)
        //        {
        //        //AdminLogin objA = new AdminLogin();
        //        //objA.UserName = txtusername.Text;
        //        //objA.Password = txtpassword.Text;
        //        //HttpContext.Current.Session["AU"] = al.Email;
        //        //HttpContext.Current.Session["AP"] = al.Password;
        //        //HttpContext.Current.Session["AI"] = al.EmployeeId;
        //        HttpCookie UN = new HttpCookie("UN");
        //        HttpCookie UP = new HttpCookie("UP");
        //        HttpCookie UI = new HttpCookie("UI");
        //        string EUN = Encrypt(al.Email, true);
        //        string EUP = Encrypt(al.Password, true);
        //        string EUI = Encrypt(al.EmployeeId.ToString(), true);
        //        UN.Value = EUN;
        //        UP.Value = EUP;
        //        UI.Value = EUI;
        //        HttpContext.Current.Response.Cookies.Add(UN);
        //        HttpContext.Current.Response.Cookies.Add(UP);
        //        HttpContext.Current.Response.Cookies.Add(UI);
        //        Response.Redirect("Dashboard.aspx");
        //        }
        //        else
        //        {
        //            MsgBox("Password is Incorrect");
        //        }
           
        //}


        public string Encrypt(string toEncrypt, bool useHashing)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            System.Configuration.AppSettingsReader settingsReader =
                                                new AppSettingsReader();
            // Get the key from config file

            string key = "POSO2022/";
            //System.Windows.Forms.MessageBox.Show(key);
            //If hashing use get hashcode regards to your key
            if (useHashing)
            {
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                //Always release the resources and flush data
                // of the Cryptographic service provide. Best Practice

                hashmd5.Clear();
            }
            else
                keyArray = UTF8Encoding.UTF8.GetBytes(key);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            //set the secret key for the tripleDES algorithm
            tdes.Key = keyArray;
            //mode of operation. there are other 4 modes.
            //We choose ECB(Electronic code Book)
            tdes.Mode = CipherMode.ECB;
            //padding mode(if any extra byte added)

            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateEncryptor();
            //transform the specified region of bytes array to resultArray
            byte[] resultArray =
              cTransform.TransformFinalBlock(toEncryptArray, 0,
              toEncryptArray.Length);
            //Release resources held by TripleDes Encryptor
            tdes.Clear();
            //Return the encrypted data into unreadable string format
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        public string Decrypt(string cipherString, bool useHashing)
        {
            byte[] keyArray;
            //get the byte code of the string

            byte[] toEncryptArray = Convert.FromBase64String(cipherString.Replace(" ", "+"));

            System.Configuration.AppSettingsReader settingsReader = new System.Configuration.AppSettingsReader();
            //Get your key from config file to open the lock!
            string key = "POSO2022/";

            if (useHashing)
            {
                //if hashing was used get the hash code with regards to your key
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                //release any resource held by the MD5CryptoServiceProvider

                hashmd5.Clear();
            }
            else
            {
                //if hashing was not implemented get the byte code of the key
                keyArray = UTF8Encoding.UTF8.GetBytes(key);
            }

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            //set the secret key for the tripleDES algorithm
            tdes.Key = keyArray;
            //mode of operation. there are other 4 modes. 
            //We choose ECB(Electronic code Book)

            tdes.Mode = CipherMode.ECB;
            //padding mode(if any extra byte added)
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(
                                 toEncryptArray, 0, toEncryptArray.Length);
            //Release resources held by TripleDes Encryptor                
            tdes.Clear();
            //return the Clear decrypted TEXT
            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        protected void lnkLogin_Click(object sender, EventArgs e)

        {
            try
            {
                
                AdminLogin al = s.AdminLogin.Get().Where(c => c.UserName == txtUsername.Text && c.Password == txtPassword.Text  && c.IsActive == true).FirstOrDefault();

                if (al != null)
                {

                   // AdminLogin  = new AdminLogin();
                    //objA.UserName = txtUsername.Text;
                    //objA.Password = txtPassword.Text;
                    HttpCookie UD = new HttpCookie("UD");
                    HttpCookie UN = new HttpCookie("UN");
                    HttpCookie UI = new HttpCookie("UI");
                  
                    //HttpCookie UPP = new HttpCookie("UPP");
                    //HttpCookie UTI = new HttpCookie("UTI");
                    string EULN = al.Department.ToString();
                    string EULP =al.Name.ToString();
                    string EUI = Encrypt(al.AdminLoginId.ToString(), true);
                   
                   // string EUPP = Encrypt(al.ProfileImage, true);
                   // string EUTI = Encrypt(al.UserType, true);
                    UD.Value = EULN;
                    UN.Value = EULP;
                    UI.Value = EUI;
                  
                   // UPP.Value = EUPP;
                   // UTI.Value = EUTI;
                    HttpContext.Current.Response.Cookies.Add(UD);
                    HttpContext.Current.Response.Cookies.Add(UN);
                    HttpContext.Current.Response.Cookies.Add(UI);
                  
                   // HttpContext.Current.Response.Cookies.Add(UPP);
                   // HttpContext.Current.Response.Cookies.Add(UTI);
                    //HttpContext.Current.Session["AU"] = al.UserName;
                    //HttpContext.Current.Session["AP"] = al.Password;
                    //HttpContext.Current.Session["AI"] = al.Id;
                    Response.Redirect("Dashboard.aspx",false);

                }
                else
                {
                    MsgBox("Username is Incorrect");
                }
            }
            catch (Exception ex)
            {
                //Response.Redirect("Default.aspx");
            }
        }

      

    }
}