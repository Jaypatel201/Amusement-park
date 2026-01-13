using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccess;
using DataAccess.Entities;
using DataAccess.Logic;
namespace AatapiSite
{
    public partial class Attractions : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                if (!IsPostBack)
                {
                    BindMarquee();
                    BindRides();


                    CMSMaster objCMS = s.CMSMaster.Get(20);
                    if (objCMS != null)
                    {
                        ltrlCMS.Text = objCMS.CmsContent;
                    }
                    
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("Attractions.aspx");
            }



        }
        void BindMarquee()
        {
            Marquee objMarquee = s.Marquee.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.MarqueeFor == "Rides").FirstOrDefault();
            if (objMarquee != null)
            {
                //DivMarquee.Style.Add("display", "inherit");
                SpanMarquee.InnerText = objMarquee.MarqueeText;
            }
            else
            {
                DivMarquee.Style.Add("display", "none");
            }
        }

        protected void btnsearch_ServerClick(object sender, EventArgs e)
        {
            try
            {
                BindRides();
            }
            catch (Exception ex)
            {
                Response.Redirect("Attractions.aspx");
            }
        }

        void BindRides()
        {
            try
            {
                rptrRides.DataSource = null;
                rptrRides.DataBind();
                bool ISPRIM = inlineCheckbox1.Checked;
                List<RidesMaster> RD = new List<RidesMaster>();

                if (DrpRidesCategory.SelectedValue != "0")
                {
                    if (DrpRidesCategory.SelectedValue == "1" && DRPfOR.SelectedValue == "1")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == true && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == true).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    else if (DrpRidesCategory.SelectedValue == "1" && DRPfOR.SelectedValue == "2")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == true && c.RideFor != 3 && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == true && c.RideFor != 3).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    else if (DrpRidesCategory.SelectedValue == "1" && DRPfOR.SelectedValue == "3")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == true && c.RideFor == 3 && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == true && c.RideFor == 3).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    else if (DrpRidesCategory.SelectedValue == "2" && DRPfOR.SelectedValue == "1")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == false && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == false).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    else if (DrpRidesCategory.SelectedValue == "2" && DRPfOR.SelectedValue == "2")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == false && c.RideFor != 3 && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == false && c.RideFor != 3).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    else if (DrpRidesCategory.SelectedValue == "2" && DRPfOR.SelectedValue == "3")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == false && c.RideFor == 3 && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsGroupA == false && c.RideFor == 3).OrderBy(c => c.SortNum).ToList();
                        }
                    }

                }
                else
                {
                    if (DrpRidesCategory.SelectedValue == "0" && DRPfOR.SelectedValue == "1")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    else if (DrpRidesCategory.SelectedValue == "0" && DRPfOR.SelectedValue == "2")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RideFor != 3 && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RideFor != 3).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    else if (DrpRidesCategory.SelectedValue == "0" && DRPfOR.SelectedValue == "3")
                    {
                        if (ISPRIM == true)
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RideFor == 3 && c.IsCrown == true).OrderBy(c => c.SortNum).ToList();
                        }
                        else
                        {
                            RD = s.RidesMasters.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.RideFor == 3).OrderBy(c => c.SortNum).ToList();
                        }
                    }
                    //RD = s.RidesMaster.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderBy(c => c.SortNum).ToList();
                }

                if (RD.Count > 0)
                {
                    rptrRides.DataSource = RD;
                    rptrRides.DataBind();
                }
            }
            catch (Exception ex)
            {
                Response.Redirect("Attractions.aspx");
            }
        }
    }
}