<%@ WebHandler Language="C#" Class="LogoutSchema" %>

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

public class LogoutSchema:IHttpHandler
{

    public void ProcessRequest(HttpContext context)
    {
          context.Session.Abandon();
                context.Response.Cookies.Clear();
                context.Response.Cookies.Remove("UD");
                context.Response.Cookies.Remove("UN");
                context.Response.Cookies.Remove("UI");

                //Response.Cookies.Remove("UPP");
                // Response.Cookies.Remove("UTI");
                context.Response.Cookies["UD"].Expires = DateTime.Now.AddDays(-1);
                context.Response.Cookies["UN"].Expires = DateTime.Now.AddDays(-1);
                context.Response.Cookies["UI"].Expires = DateTime.Now.AddDays(-1);

                //Response.Cookies["UPP"].Expires = DateTime.Now.AddDays(-1);
                // Response.Cookies["UTI"].Expires = DateTime.Now.AddDays(-1);
                HttpContext.Current.Response.Cookies.Remove("UD");
                HttpContext.Current.Response.Cookies.Remove("UN");
                HttpContext.Current.Response.Cookies.Remove("UI");
            
        HttpResponse r = context.Response;
        r.ContentType = "text/plain" ;
        r.Write("Default.aspx");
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