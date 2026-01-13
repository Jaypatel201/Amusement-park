using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess.Entities;
using DataAccess.Logic;
using DataAccess;
using System.Web.UI.HtmlControls;

namespace AatapiSite
{
    public partial class OurDining : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {
            //try
            //{
                if (!IsPostBack)
                {
                    BindDiningFoodCourt();
                    BindDiningKiosk();
                    BindDiningCarnival();
                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("OurDining.aspx");
            //}
        }

        void BindDiningFoodCourt()
        {
            //try
            //{
                List<Restaurant> SS = s.Restaurant.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsInFoodCourt == true).ToList();
                if (SS.Count > 0)
                {
                    rptr.DataSource = SS;
                    rptr.DataBind();
                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("OurDining.aspx");
            //}
        }
        void BindDiningKiosk()
        {
            //try
            //{
                List<Restaurant> SS = s.Restaurant.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsInKiosk == true).ToList();
                if (SS.Count > 0)
                {
                    Repeater1.DataSource = SS;
                    Repeater1.DataBind();
                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("OurDining.aspx");
            //}
        }
        void BindDiningCarnival()
        {
            //try
            //{
                List<Restaurant> SS = s.Restaurant.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsInCarnival == true).ToList();
                if (SS.Count > 0)
                {
                    Repeater2.DataSource = SS;
                    Repeater2.DataBind();
                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("OurDining.aspx");
            //}
        }

        protected void rptr_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            //try
            //{
                if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
                {
                    HiddenField HFDID = e.Item.FindControl("HFDID") as HiddenField;
                    HtmlAnchor PDetails = e.Item.FindControl("PDetails") as HtmlAnchor;
                    List<RestaurantGallery> DG = s.RestaurantGallery.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RestaurantId == Convert.ToInt32(HFDID.Value)).ToList();
                    if (DG.Count > 0)
                    {
                        PDetails.Style.Add("display", "block");
                    }

                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("OurDining.aspx");
            //}
        }
        protected void rptr1_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            //try
            //{
                if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
                {
                    HiddenField HFDID = e.Item.FindControl("HFDID1") as HiddenField;
                HtmlAnchor PDetails1 = e.Item.FindControl("PDetails1") as HtmlAnchor;
                    List<RestaurantGallery> DG = s.RestaurantGallery.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RestaurantId == Convert.ToInt32(HFDID.Value)).ToList();
                    if (DG.Count > 0)
                    {
                        PDetails1.Style.Add("display", "block");
                    }

                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("OurDining.aspx");
            //}
        }


        protected void rptr2_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            //try
            //{
                if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
                {
                    HiddenField HFDID = e.Item.FindControl("HFDID2") as HiddenField;
                HtmlAnchor PDetails2 = e.Item.FindControl("PDetails2") as HtmlAnchor;
                    List<RestaurantGallery> DG = s.RestaurantGallery.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RestaurantId == Convert.ToInt32(HFDID.Value)).ToList();
                    if (DG.Count > 0)
                    {
                        PDetails2.Style.Add("display", "block");
                    }

                }
            //}
            //catch (Exception ex)
            //{
            //    Response.Redirect("OurDining.aspx");
            //}
        }
    }
}