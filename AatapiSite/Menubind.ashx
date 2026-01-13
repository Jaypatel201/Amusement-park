<%@ WebHandler Language="C#" Class="Menubind" %>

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

public class Menubind:IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
        context.Response.ContentType = "text/plain";

        int departmentid = Convert.ToInt32(context.Request.Form["departmentid"]);
        HttpRequest request = context.Request;
        string navmenu = "";
        StringBuilder SBMenu=new StringBuilder();
        DataAccess.Service s = new DataAccess.Service();
        DepartmentMaster DM = s.DepartmentMaster.Get(departmentid);
        List<MenumasterSubModel> MSM = s.MenuMasters.getMenumasterSubModel(DM.Name).Where(c => c.RC.IsParent == false).OrderBy(c=>c.RC.Sequences).ToList();
        List<MenumasterSubModel> MSMParent = s.MenuMasters.getMenumasterSubModel(DM.Name).Where(c=>c.RC.IsParent==true).OrderBy(c=>c.RC.Sequences).ToList();
        if (MSM.Count>0)
        {
            if (MSMParent.Count > 0)
            {
                for(int i=0;i< MSMParent.Count;i++)
                {
                    navmenu += "<li><a href='" + MSMParent[i].RC.Url + "'><i class='" + MSMParent[i].RC.MenuIcon + "'><span class='path1'></span><span class='path2'></span></i>" + MSMParent[i].RC.MenuName + "</a>";
                    List<MenumasterSubModel> subMSM = MSM.Where(c => c.RC.ParentMenu == MSMParent[i].RC.MenuName).OrderBy(c=>c.RC.Sequences).ToList();
                    if (subMSM.Count>0)
                    {
                        navmenu += "<ul>";
                        for (int j = 0; j < subMSM.Count; j++)
                        {
                            navmenu += "<li><a href='" + subMSM[j].RC.Url + "'><i class='" + subMSM[j].RC.MenuIcon + "'><span class='path1'></span><span class='path2'></span></i>" + subMSM[j].RC.MenuName + "</a></li>";
                        }
                        navmenu += "</ul>";
                    }

                    navmenu += "</li>";
                }

            }
        }
        //HFMenustring.Value = navmenu;
        //ViewState["Menustring"] = "";
        //return navmenu;

        HttpResponse r = context.Response;
        r.ContentType = "text/plain" ;
        r.Write(navmenu);
        //context.Session["Heartbeat"] = navmenu;
        //context.Response.ContentType = "text/plain";
        //context.Response.Write(navmenu);
        //context.Response.End();
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}