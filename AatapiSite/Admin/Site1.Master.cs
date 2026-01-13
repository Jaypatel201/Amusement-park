using DataAccess.Entities;
using DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite.Admin
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Request.Cookies["UD"] != null && Request.Cookies["UN"] != null && Request.Cookies["UI"] != null)
                {
                    //if (HttpContext.Current.Session["AI"] != null && HttpContext.Current.Session["AP"] != null && HttpContext.Current.Session["AU"] != null)
                    //{
                    if (!IsPostBack)
                    {
                        lblUsername.Text = Request.Cookies["UN"].Value.ToString();
                        HFDeptID.Value = Request.Cookies["UD"].Value.ToString();

                    }

                }
                else
                {
                    Response.Redirect("Default.aspx");
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("Default.aspx");
            }
        }


      
    [WebMethod]
    public static string Logoutuser()
        {
            HttpContext.Current.Session.Abandon();
            HttpContext.Current.Response.Cookies.Clear();
            HttpContext.Current.Response.Cookies.Remove("UD");
            HttpContext.Current.Response.Cookies.Remove("UN");
            HttpContext.Current.Response.Cookies.Remove("UI");

            //Response.Cookies.Remove("UPP");
            // Response.Cookies.Remove("UTI");
            HttpContext.Current.Response.Cookies["UD"].Expires = DateTime.Now.AddDays(-1);
            HttpContext.Current.Response.Cookies["UN"].Expires = DateTime.Now.AddDays(-1);
            HttpContext.Current.Response.Cookies["UI"].Expires = DateTime.Now.AddDays(-1);

            //Response.Cookies["UPP"].Expires = DateTime.Now.AddDays(-1);
            // Response.Cookies["UTI"].Expires = DateTime.Now.AddDays(-1);
            HttpContext.Current.Response.Cookies.Remove("UD");
            HttpContext.Current.Response.Cookies.Remove("UN");
            HttpContext.Current.Response.Cookies.Remove("UI");
            return "Clear";
        }

        void Logout()
        {
            try
            {
              
                Session.Abandon();
                Response.Cookies.Clear();
                Response.Cookies.Remove("UD");
                Response.Cookies.Remove("UN");
                Response.Cookies.Remove("UI");

                //Response.Cookies.Remove("UPP");
                // Response.Cookies.Remove("UTI");
                Response.Cookies["UD"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["UN"].Expires = DateTime.Now.AddDays(-1);
                Response.Cookies["UI"].Expires = DateTime.Now.AddDays(-1);

                //Response.Cookies["UPP"].Expires = DateTime.Now.AddDays(-1);
                // Response.Cookies["UTI"].Expires = DateTime.Now.AddDays(-1);
                HttpContext.Current.Response.Cookies.Remove("UD");
                HttpContext.Current.Response.Cookies.Remove("UN");
                HttpContext.Current.Response.Cookies.Remove("UI");

                // HttpContext.Current.Response.Cookies.Remove("UPP");
                // HttpContext.Current.Response.Cookies.Remove("UTI");
                Response.Redirect("Default.aspx");
            }
            catch (Exception ex)
            {
                //Response.Redirect("Default.aspx");
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            try
            {
                Logout();
            }
            catch (Exception ex)
            {
                Response.Redirect("Default.aspx");
            }
        }

        public string Encrypt(string toEncrypt, bool useHashing)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            System.Configuration.AppSettingsReader settingsReader =
                                                new AppSettingsReader();
            // Get the key from config file

            string key = "KMP2341/";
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

            byte[] toEncryptArray = Convert.FromBase64String(cipherString);

            System.Configuration.AppSettingsReader settingsReader =
                                                new AppSettingsReader();
            //Get your key from config file to open the lock!
            string key = "KMP2341/";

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
    }
}