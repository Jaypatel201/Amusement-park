using DataAccess;
using DataAccess.Entities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AatapiSite.Admin
{
    public partial class AddRoles : System.Web.UI.Page
    {
        Service s = new Service();
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bindDepartment();
            }
           
        }

        void bindDepartment()
        {
            List<DepartmentMaster> SOM = s.DepartmentMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
            if (SOM.Count > 0)
            {
                DrpDn.DataSource = SOM;
                DrpDn.DataValueField = "DepartmentId";
                DrpDn.DataTextField = "Name";
                DrpDn.DataBind();
                DrpDn.Items.Insert(0, new ListItem("--Select Department Name--", "0"));

            }
            else
            {
                DrpDn.Items.Insert(0, new ListItem("--Select Department Name--", "0"));
            }
        }

        protected void DrpDn_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<MenuMaster> parent = s.MenuMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsParent == true).ToList();
            List<MenuMaster> Sub = s.MenuMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsParent == false).ToList();
            List<RolesResposibility> rolscheck = s.RolesResposibility.Get().Where(c=>c.IsActive == true && c.IsDisplay == true && c.Department == DrpDn.SelectedItem.Text).ToList();
            if (rolscheck.Count>0)
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < parent.Count; i++)
                {
                    RolesResposibility objrol = rolscheck.Where(c => c.Menu == parent[i].MenuName ).FirstOrDefault();
                    if (objrol != null)
                    {
                        sb.Append("<div class='form-group'><span class='filled-in'><input class='chkmain chk" + parent[i].MenuName.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + parent[i].MenuId + "' name='" + parent[i].MenuName + "' value='" + parent[i].MenuName + "' checked='checked' onchange='funcheck(this)'><label for='PR" + parent[i].MenuId + "'>" + parent[i].MenuName + "</label></span></div>");
                    }
                    else
                    {
                        sb.Append("<div class='form-group'><span class='filled-in'><input class='chkmain chk" + parent[i].MenuName.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + parent[i].MenuId + "' name='" + parent[i].MenuName + "' value='" + parent[i].MenuName + "' onchange='funcheck(this)'><label for='PR" + parent[i].MenuId + "'>" + parent[i].MenuName + "</label></span></div>");
                    }



                    List<MenuMaster> child = Sub.Where(c => c.ParentMenu == parent[i].MenuName).ToList();
                    if (child.Count > 0)
                    {
                        for (int j = 0; j < child.Count; j++)
                        {
                            RolesResposibility objrol1 = rolscheck.Where(c => c.Menu == child[j].MenuName).FirstOrDefault();
                            if (objrol1 != null)
                            {
                                sb.Append("<div class='form-group' style='margin-left: 40px !important;'><span class='filled-in' ><input class='chkmain chk" + child[j].ParentMenu.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + child[j].MenuId + "' name='" + child[j].MenuName + "' value='" + child[j].MenuName + "' checked='checked'  onchange='funSubcheck(this)'><label for='PR" + child[j].MenuId + "'>" + child[j].MenuName + "</label></span></div>");
                            }
                            else
                            {
                                sb.Append("<div class='form-group' style='margin-left: 40px !important;'><span class='filled-in' ><input class='chkmain chk" + child[j].ParentMenu.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + child[j].MenuId + "' name='" + child[j].MenuName + "' value='" + child[j].MenuName + "'  onchange='funSubcheck(this)'><label for='PR" + child[j].MenuId + "'>" + child[j].MenuName + "</label></span></div>");
                            }



                        }
                    }
                }

                ltrlChk.InnerHtml = sb.ToString();
                UpClients.Update();
            }
            else
            {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < parent.Count; i++)
                {
                    sb.Append("<div class='form-group'><span class='filled-in'><input class='chkmain chk" + parent[i].MenuName.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + parent[i].MenuId + "' name='" + parent[i].MenuName + "' value='" + parent[i].MenuName + "'  onchange='funcheck(this)'><label for='PR" + parent[i].MenuId + "'>" + parent[i].MenuName + "</label></span></div>");


                    List<MenuMaster> child = Sub.Where(c => c.ParentMenu == parent[i].MenuName).ToList();
                    if (child.Count > 0)
                    {
                        for (int j = 0; j < child.Count; j++)
                        {
                            sb.Append("<div class='form-group' style='margin-left: 40px !important;'><span class='filled-in' ><input class='chkmain chk" + child[j].ParentMenu.Replace(" ", "").Replace("&", "") + "' type='checkbox' id='PR" + child[j].MenuId + "' name='" + child[j].MenuName + "' value='" + child[j].MenuName + "' onchange='funSubcheck(this)'><label for='PR" + child[j].MenuId + "'>" + child[j].MenuName + "</label></span></div>");

                        }
                    }
                }

                ltrlChk.InnerHtml = sb.ToString();
                UpClients.Update();
            }
            btnsubmit.Style.Add("display", "block");
            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "checkstring();", true);
        }

        protected void btnsubmit_Click(object sender, EventArgs e)
        {
            if (HFStringgg.Value!="")
            {
                SqlConnection connection2 = new SqlConnection(ConfigurationManager.ConnectionStrings["AppDbContext"].ConnectionString);
                connection2.Open();
                SqlCommand cmd2 = new SqlCommand("delete from RolesResposibility WHERE Department = '" + DrpDn.SelectedItem.Text+"';", connection2);
                cmd2.ExecuteNonQuery();
                connection2.Close();


                string[] menuids = HFStringgg.Value.Split(',');
                List<MenuMaster> allmenu = s.MenuMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true).ToList();
                for (int i=0;i<menuids.Length;i++)
                {
                    RolesResposibility objroles = new RolesResposibility();
                    MenuMaster objmenu = allmenu.Where(c => c.MenuId == Convert.ToInt32(menuids[i])).FirstOrDefault();
                    if (objmenu!=null)
                    {
                        objroles.Menu = objmenu.MenuName;
                        objroles.Department = DrpDn.SelectedItem.Text;
                        objroles.IsActive = true;
                        objroles.IsDisplay = true;
                         objroles.IsAddedOn = DateTime.Now;
                        objroles.IsUpdatedOn = DateTime.Now;
                        s.RolesResposibility.Add(objroles);
                    }
                }
                MsgThenRedirectTo("Data Updated Successfully !", "Addroles");
            }
            else
            {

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