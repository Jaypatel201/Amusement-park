using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Entities;

namespace AatapiSite.Admin
{
    public partial class AddEventwiseguest : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               
                if (Request.QueryString["II"] != null)
                {
                    bindEvent();
                   

                    Label1.Text = Request.QueryString["II"].ToString();

                    BindMasterRecord(Convert.ToInt32(Request.QueryString["II"].ToString()));


                }
                else
                {
                    bindEvent();
                   
                }
            }
        }

        void bindEvent()
        {
            List<EventMaster> SOM = s.EventMaster.Get().Where(c => c.IsActive == true ).ToList();
            if (SOM.Count > 0)
            {
                DrpGC.DataSource = SOM;
                DrpGC.DataValueField = "UUID";
                DrpGC.DataTextField = "EventName";
                DrpGC.DataBind();
                DrpGC.Items.Insert(0, new ListItem("--Select Event--", "0"));
                drpEvent1.DataSource = SOM;
                drpEvent1.DataValueField = "UUID";
                drpEvent1.DataTextField = "EventName";
                drpEvent1.DataBind();
                drpEvent1.Items.Insert(0, new ListItem("--Select Event--", "0"));
            }
            else
            {
                DrpGC.Items.Insert(0, new ListItem("--Select EventType--", "0"));
                drpEvent1.Items.Insert(0, new ListItem("--Select Event--", "0"));
            }
        }

     


        void BindMasterRecord(int documentID)
        {
            //List<UserMaster> RS = s.UserMasters.Get().Where(c => c.IsActive == true && c.IsEventGuest== true && c.UserId == documentID).ToList();
            //if (RS.Count > 0)
            //{
            //    UserMaster al = s.UserMasters.Get().Where(c => c.UserId == documentID).FirstOrDefault();
            //    drpEvent1.SelectedValue = Convert.ToString(al.EventUUID);
            //    txtName.Text = al.Name;
            //    txtEmail.Text = al.Email;
            //    txtMobile.Text = al.Mobile;
               


            //}
        }
        protected void btnsave_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    UserMaster CL = new UserMaster();
            //    CL.EventUUID = Convert.ToString(drpEvent1.SelectedValue);
            //    CL.Name = txtName.Text;
            //    CL.Email = txtEmail.Text;
            //    CL.Mobile = txtMobile.Text;
            //    CL.UUID = "EG-" +Guid.NewGuid().ToString("N").Substring(0, 10);
            //    CL.Password = txtMobile.Text;
            //    CL.EventUUID = DrpGC.SelectedValue;
            //    CL.IsDisplay = true;
            //    CL.IsEventOwner = false;
            //    CL.IsNormal = false;
            //    CL.IsEventGuest = true;
            //    CL.IsActive = true;
            //    CL.UserType = "EG";

            //    CL.IsAddedOn = DateTime.Now;

            //    if (Label1.Text != null && Label1.Text != "")
            //    {
            //        CL.IsUpdatedOn = DateTime.Now;
            //        CL.UserId = Convert.ToInt32(Label1.Text);
            //        s.UserMasters.Update(CL);

            //        MsgThenRedirectTo(" Data Updated Successfully", "ViewEventwiseguest");
            //    }
            //    else
            //    {
            //        CL.IsAddedOn = DateTime.Now;
            //        UserMaster objadd= s.UserMasters.Add(CL);

            //        MsgThenRedirectTo("Data Inserted Successfully", "ViewEventwiseguest");
            //    }
            //}
            //catch (Exception ex)
            //{

            //}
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
        private DataTable Import_To_Grid(string FilePath, string Extension, string isHDR)

        {

            string conStr = "";

            switch (Extension)

            {

                case ".xls": //Excel 97-03  

                    conStr = ConfigurationManager.ConnectionStrings["Excel03ConString"]

                    .ConnectionString;

                    break;

                case ".xlsx": //Excel 07  

                    conStr = ConfigurationManager.ConnectionStrings["Excel07ConString"]

                    .ConnectionString;

                    break;

            }

            conStr = String.Format(conStr, FilePath, isHDR);

            OleDbConnection connExcel = new OleDbConnection(conStr);

            OleDbCommand cmdExcel = new OleDbCommand();

            OleDbDataAdapter oda = new OleDbDataAdapter();

            DataTable dt = new DataTable();

            cmdExcel.Connection = connExcel;


            //Get the name of First Sheet  

            connExcel.Open();

            DataTable dtExcelSchema;

            dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

            string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();

            connExcel.Close();

            //Read Data from First Sheet  

            connExcel.Open();

            cmdExcel.CommandText = "SELECT * From [" + SheetName + "]";



            oda.SelectCommand = cmdExcel;

            oda.Fill(dt);

            connExcel.Close();

            //Bind Data to GridView  

            //GridView1.Caption = Path.GetFileName(FilePath);

            return dt;



        }
        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    if (FUexcel.HasFile)

            //    {

            //        string FileName = Path.GetFileName(FUexcel.PostedFile.FileName);

            //        string Extension = Path.GetExtension(FUexcel.PostedFile.FileName);

            //        string FolderPath = ConfigurationManager.AppSettings["FolderPath"];

            //        string FilePath = Server.MapPath(FolderPath + FileName);

            //        FUexcel.SaveAs(FilePath);

            //        DataTable Dt = Import_To_Grid(FilePath, Extension, "No");
            //        DataRow row = Dt.Rows[0];
            //        Dt.Rows.Remove(row);


            //        List<UserMaster> emp = new List<UserMaster>();

            //        //Maintaining DataTable on ViewState
            //        //For Demo only

            //        DataTable dt = ViewState["CurrentEmp"] as DataTable;

            //        //read data from DataTable 
            //        //using lamdaexpression


            //        emp = (from DataRow row1 in Dt.Rows

            //               select new UserMaster
            //               {
            //                   Name = row1["F1"].ToString(),
            //                   Email = row1["F2"].ToString(),
            //                   Mobile = row1["F3"].ToString(),
            //                   //UUID = row1["F4"].ToString(),
                              
                               
                              


            //               }).ToList();


            //        foreach (var time in emp)
            //        {
            //            UserMaster mt = new UserMaster
            //            {
            //                Name = time.Name,
            //                Email = time.Email,
            //                Mobile = time.Mobile,
            //                UUID = Guid.NewGuid().ToString("N").Substring(0, 8),
            //                Password = time.Mobile,

            //                IsEventGuest = true,
            //            IsDisplay=true,
            //                IsActive = true,
            //                IsAddedOn = DateTime.Now,
            //                IsAddedBy = 1,
            //                IsUpdatedOn = DateTime.Now,
            //                IsUpdatedBy = 1
            //            };
            //            mt.EventUUID = DrpGC.SelectedValue;
            //            UserMaster us = s.UserMasters.Get().Where(c => c.Mobile == mt.Mobile).FirstOrDefault();
            //            if (us != null)
            //            {
                           
            //            }
            //            else
            //            {
            //                s.UserMasters.Add(mt);
            //            }
                        

            //        }
            //        //MsgBox("Data Imported Successfully!");
            //        MsgThenRedirectTo("Data Imported Successfully!", "ViewEventwiseguest");
            //    }
            //    else
            //    {
            //        MsgBox("Please Select File in Given excel format!");
            //    }

            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
        }
    }
}