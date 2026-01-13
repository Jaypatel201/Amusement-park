using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Logic;
using DataAccess.Entities;

namespace AatapiSite.Admin
{
    public partial class AddMenuMaster : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
               

                if (Request.QueryString["II"] != null)
                {
                    lblid.Text = Request.QueryString["II"].ToString();
                    BindData(Convert.ToInt32(Request.QueryString["II"].ToString()));
                    BindParent();
                }

                else
                {
                    BindParent();
                }
            }
        }
        void BindParent()
        {
            List<MenuMaster> SOM = s.MenuMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsParent == true).ToList();
            if (SOM.Count > 0)
            {
                DrpParent.DataSource = SOM;
                DrpParent.DataValueField = "MenuName";
                DrpParent.DataTextField = "MenuName";
                DrpParent.DataBind();
                DrpParent.Items.Insert(0, new ListItem("--Select Menu--", "0"));

            }
            else
            {
                DrpParent.Items.Insert(0, new ListItem("--Select Menu--", "0"));
            }
        }
        void BindData(int Id)
        {
           
            MenuMaster al = s.MenuMasters.Get().Where(c => c.IsActive == true).OrderByDescending(c => c.MenuId== Id).FirstOrDefault();
            if (al!=null)
            {

             
                txtmenu.Text = al.MenuName;
                txtmenuicon.Text = al.MenuIcon;
                if (al.IsParent != true)
                {
                   Chkisparent.Checked= false;
                }
                else
                {
                    Chkisparent.Checked = true;
                }
              
                DrpParent.SelectedValue = al.ParentMenu;
                txtSequences.Text = al.Sequences;
                txturl.Text = al.Url;
                if (al.IsDisplay != true)
                {
                    ts3.Checked = false;
                }
                else
                {
                    ts3.Checked = true;
                }
            }
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            MenuMaster ML = new MenuMaster();
             ML.MenuName = txtmenu.Text;
             ML.MenuIcon = txtmenuicon.Text;
            if (!Chkisparent.Checked)
            {
                ML.IsParent = false;
            }
            else
            {
                ML.IsParent = true;
            }
            ML.ParentMenu= DrpParent.SelectedValue;
           ML.Sequences= txtSequences.Text;
            ML.Url = txturl.Text;
            if (!ts3.Checked)
            {
                ML.IsDisplay = false;
            }
            else
            {
                ML.IsDisplay = true;
            }
            ML.IsActive = true;
            if (lblid.Text != null && lblid.Text != "")
            {
                ML.IsUpdatedOn = DateTime.Now;
                ML.MenuId = Convert.ToInt32(lblid.Text);
                MenuMaster CLS = s.MenuMasters.Update(ML);
                MsgThenRedirectTo("Data Updated Successfully", "ViewMenuMaster");
            }
            else
            {
                ML.IsAddedOn = DateTime.Now;
                MenuMaster CLS = s.MenuMasters.Add(ML);
                MsgThenRedirectTo("Data Inserted Successfully", "ViewMenuMaster");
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
    }
}