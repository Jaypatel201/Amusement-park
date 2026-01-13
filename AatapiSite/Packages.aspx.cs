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
using System.Globalization;
using DataAccess.Model;

namespace AatapiSite
{
    public partial class Packages : System.Web.UI.Page
    {
        Service s = new Service();
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                if (!IsPostBack)
                {
                    Dayblocking();


                    var id = Request.QueryString["id"];
                    if (!string.IsNullOrEmpty(id))
                    {

                        txtBookingDate.Text = id;
                        //HttpCookie BDC = new HttpCookie("BDC");
                        //string EULN = txtBookingDate.Text;
                        //BDC.Value = EULN;
                        //HttpContext.Current.Response.Cookies.Add(Request.QueryString["id"].ToString());

                        string dayofweek = CheckDay();
                        if (dayofweek != "Wednesday")
                        {
                            DateTime dtsel = Convert.ToDateTime(Request.QueryString["id"].ToString());
                            BindPackage(dtsel);
                        }
                        else
                        {
                            MsgThenRedirectTo("Park Closed for this day ! Recheck for another day.", "Packages");
                        }


                    }


                    if (Request.Cookies["SYS"] != null)
                    {
                        string SYSId = Request.Cookies["SYS"].Value.ToString();

                        PackageBookingMaster PBM = s.PackageBookingMaster.Get().Where(c => c.BookingCode == SYSId && c.IsActive == true && c.IsDisplay == true).FirstOrDefault();
                        if (PBM != null)
                        {
                            System.Web.UI.HtmlControls.HtmlAnchor AnchorCart = Master.FindControl("AnchorCart") as System.Web.UI.HtmlControls.HtmlAnchor;
                            System.Web.UI.HtmlControls.HtmlGenericControl cartcounter = Master.FindControl("cartcounter") as System.Web.UI.HtmlControls.HtmlGenericControl;
                            int count = s.PackageBookingDetail.Get().Where(c => c.PackageBookingId == PBM.PackageBookingId && c.IsActive == true).ToList().Count;
                            if (count > 0)
                            {
                                AnchorCart.HRef = "ViewCart.aspx";
                                cartcounter.InnerText = count.ToString();
                            }
                            else
                            {
                                AnchorCart.HRef = "#";
                                cartcounter.InnerText = "0";
                            }
                            //txtBookingDate.Style.Add("display", "none");
                            anchorProcCheckout.Style.Add("display", "inline-flex");
                          
                            DateTime dt = Convert.ToDateTime(PBM.BookingDate);
                            txtBookingDate.Text = dt.ToString("dd-MM-yyyy");
                            //DateTime dtsel = DateTime.ParseExact(PBM.BookingDate.ToString(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                            BindPackage(Convert.ToDateTime(PBM.BookingDate));
                        }
                        else
                        {
                            //txtBookingDate.Style.Add("display", "inline-flex");
                            anchorProcCheckout.Style.Add("display", "none");
                            //AnchorCart.HRef = "#";
                            //cartcounter.InnerText = "0";
                        }
                    }
                    else
                    {
                        string uuid = Guid.NewGuid().ToString("N").Substring(0, 8);
                        HttpCookie SYS = new HttpCookie("SYS");
                        string EULN = uuid;
                        SYS.Value = EULN;
                        HttpContext.Current.Response.Cookies.Add(SYS);
                        txtBookingDate.Style.Add("display", "inline-flex");
                        anchorProcCheckout.Style.Add("display", "none");
                    }
                }
                //updatecart();
            }
            catch (Exception ex)
            {
                //Response.Redirect("Packages.aspx");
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
        void Dayblocking()
        {
            int DaysCount;
            DateTime dtcheck = DateTime.ParseExact("14/07/2021", "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime dtcheck1 = DateTime.ParseExact("15/07/2021", "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime dtcheck2 = DateTime.ParseExact("22/03/2021", "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            DateTime dtcheck3 = DateTime.ParseExact("16/02/2021", "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
            if (DateTime.Now.Date == dtcheck)
            {
                DaysCount = 2;

            }
            else if (DateTime.Now.Date <= dtcheck1)
            {
                DaysCount = 1;
            }
            else if (DateTime.Now.Date <= dtcheck2)
            {
                DaysCount = 1;
            }
            else if (DateTime.Now.Date <= dtcheck2)
            {
                DaysCount = 1;
            }
            else
            {
                DaysCount = 1;
            }

            Calendar1.StartDate = DateTime.Now.AddDays(DaysCount);
        }
        protected void Calendar1_DayRender(object sender, DayRenderEventArgs e)
        {
            try
            {
                DateTime dtsel = Convert.ToDateTime(txtBookingDate.Text);
                BindPackage(dtsel);
                //BindGroupRides();
            }
            catch (Exception ex)
            {
                Response.Redirect("Packages.aspx");
            }
        }

        protected void txtBookingDate_TextChanged(object sender, EventArgs e)
        {
            try
            {

                //if (Request.Cookies["BDC"] != null)
                //{
                //    if (txtBookingDate.Text != Request.Cookies["BDC"].Value.ToString())
                //    {
                //        HttpContext.Current.Session["PackageCart"] = null;
                //    }
                //    //updatecart();
                //}

                //HttpCookie BDC = new HttpCookie("BDC");
                //string EULN = txtBookingDate.Text;
                //BDC.Value = EULN;
                //HttpContext.Current.Response.Cookies.Add(BDC);

                DateTime dtsel = Convert.ToDateTime(txtBookingDate.Text);
                BindPackage(dtsel);
            }
            catch (Exception ex)
            {
                Response.Redirect("Packages.aspx");
            }

        }
        public bool CheckDate()
        {

            bool IsValid;
            DateTime d;
            IsValid = DateTime.TryParseExact(txtBookingDate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out d);
            return IsValid;
        }
        public DateTime CheckDatework()
        {
            DateTime d = DateTime.ParseExact(txtBookingDate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture);
            return d;
        }
        public string CheckDay()
        {
            string day = "";
            DateTime d = DateTime.ParseExact(txtBookingDate.Text, "dd-MM-yyyy", CultureInfo.InvariantCulture);
            day = d.DayOfWeek.ToString();
            return day;
        }
        //void BindGroupRides()
        //{
        //    try
        //    {
        //        List<SingleService> SS = s.SingleService.Get().Where(c => c.IsActive == true && c.IsDisplay == true).OrderBy(c => c.IsUpdatedOn).ToList();
        //        if (SS.Count > 0)
        //        {
        //            List<SingleService> SSA = SS.Where(c => c.IsGroupA == true).OrderBy(c => c.ServiceTitle).ToList();
        //            List<SingleService> SSB = SS.Where(c => c.IsGroupA == false).OrderBy(c => c.ServiceTitle).ToList();
        //            rptrGroupA.DataSource = SSA;
        //            rptrGroupA.DataBind();
        //            rptrGroupB.DataSource = SSB;
        //            rptrGroupB.DataBind();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Redirect("Packages.aspx");
        //    }
        //}
        //void updatecart()
        //{
        //    try
        //    {
        //        if (Request.Cookies["BDC"] != null)
        //        {
        //            if (txtBookingDate.Text != Request.Cookies["BDC"].Value.ToString())
        //            {
        //                HttpContext.Current.Session["PackageCart"] = null;
        //            }

        //        }
        //        if (HttpContext.Current.Session["PackageCart"] != null)
        //        {
        //            List<PackageCart> PC = HttpContext.Current.Session["PackageCart"] as List<PackageCart>;
        //            int index = PC.Count;
        //            HtmlGenericControl SpanCartCount = this.Master.FindControl("SpanCartCount") as HtmlGenericControl;
        //            HtmlAnchor ACart = this.Master.FindControl("ACart") as HtmlAnchor;

        //            HtmlGenericControl DivTopPanel = this.Master.FindControl("DivTopPanel") as HtmlGenericControl;
        //            DivTopPanel.Attributes.Add("class", "site_top_panel wave slider active");
        //            SpanCartCount.InnerText = index.ToString();
        //            if (PC.Count > 0)
        //            {
        //                ACart.HRef = "ViewCart.aspx";
        //                Divcount.Style.Add("display", "block");
        //                spancount.InnerHtml = "(" + index.ToString() + ")";
        //                anchorCart.Attributes.Add("href", "ViewCart.aspx");
        //            }
        //            else
        //            {
        //                Divcount.Style.Add("display", "none");
        //                spancount.InnerHtml = "(0)";
        //                anchorCart.Attributes.Add("href", "#");
        //            }
        //        }
        //        else
        //        {
        //            HtmlGenericControl SpanCartCount = this.Master.FindControl("SpanCartCount") as HtmlGenericControl;
        //            HtmlAnchor ACart = this.Master.FindControl("ACart") as HtmlAnchor;
        //            SpanCartCount.InnerText = "0";
        //            ACart.HRef = "#";
        //            Divcount.Style.Add("display", "none");
        //            spancount.InnerHtml = "(0)";
        //            anchorCart.Attributes.Add("href", "#");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Redirect("Packages.aspx");
        //    }
        //}
        void BindPackage(DateTime dt)
        {
            List<DataAccess.Entities.Package> RD = new List<DataAccess.Entities.Package>();
            List<Package> objRD2 = new List<Package>();
            List<Package> RD2 = s.Package.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsBookingDateLimit == true && c.PackageType != "AddOn").OrderByDescending(c => c.SortNum).ToList();
            if (RD2.Count > 0)
            {
                for (int i = 0; i < RD2.Count; i++)
                {
                    decimal Packageid = RD2[i].PackageId;
                    List<PackageLimitMaster> objbl = s.PackageLimit.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.PackageID == Packageid && (c.PackageFrom <= dt && c.PackageTo >= dt)).OrderByDescending(c => c.IsAddedOn).ToList();
                    if (objbl.Count > 0)
                    {

                    }
                    else
                    {
                        objRD2.Add(RD2[i]);
                    }
                }
                RD.AddRange(objRD2);
            }
            List<DataAccess.Entities.Package> RD1 = s.Package.Get().Where(c => c.IsActive == true && c.IsDisplay == true && c.IsBookingDateLimit != true && c.PackageType != "AddOn").OrderByDescending(c => c.SortNum).ToList();
            if (RD1.Count > 0)
            {
                RD.AddRange(RD1);
            }

            if (RD.Count > 0)
            {
                rptr.DataSource = RD.OrderBy(c => c.SortNum);
                rptr.DataBind();
            }
            else
            {
                rptr.DataSource = null;
                rptr.DataBind();
            }

        }

        protected void rptr_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                HiddenField HFPID = e.Item.FindControl("HFPID") as HiddenField;
                HiddenField HFPType = e.Item.FindControl("HFPType") as HiddenField;
                HiddenField HFAdultRate = e.Item.FindControl("HFAdultRate") as HiddenField;
                HiddenField HFChildRate = e.Item.FindControl("HFChildRate") as HiddenField;
                HiddenField HFPackagePriceId = e.Item.FindControl("HFPackagePriceId") as HiddenField;
                HtmlGenericControl PAdultPrice = e.Item.FindControl("PAdultPrice") as HtmlGenericControl;
                HtmlGenericControl PChildPrice = e.Item.FindControl("PChildPrice") as HtmlGenericControl;
                HtmlGenericControl SECFull = e.Item.FindControl("SECFull") as HtmlGenericControl;


                DateTime dtsel = Convert.ToDateTime(txtBookingDate.Text);
                PackagePriceMaster PPM = s.PackagePrice.Get().Where(c => c.IsActive == true && c.PackageID==Convert.ToInt32(HFPID.Value) && c.IsDisplay == true && (c.BookingFrom <= dtsel && c.BookingTo >= dtsel)).OrderByDescending(c => c.IsAddedOn).FirstOrDefault();
                if (PPM != null)
                {
                    HFAdultRate.Value = PPM.PriceForAdult.ToString();
                    HFChildRate.Value = PPM.PriceForKids.ToString();
                    HFPackagePriceId.Value = PPM.PackagePriceID.ToString();
                    PAdultPrice.InnerHtml = PPM.PriceForAdult.ToString() + " ₹<span>/Adult</span>";
                    PChildPrice.InnerHtml = PPM.PriceForKids.ToString() + " ₹<span>/Kids</span>";
                }
                else
                {
                    SECFull.Style.Add("display", "none");

                }

            }
        }

        protected void rptr_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "AddToCart")
            {
                int id = Convert.ToInt32(e.CommandArgument);
                HiddenField HFPID = e.Item.FindControl("HFPID") as HiddenField;
                HiddenField HFPType = e.Item.FindControl("HFPType") as HiddenField;
                HiddenField HFAdultRate = e.Item.FindControl("HFAdultRate") as HiddenField;
                HiddenField HFChildRate = e.Item.FindControl("HFChildRate") as HiddenField;
                HiddenField HFPackagePriceId = e.Item.FindControl("HFPackagePriceId") as HiddenField;
                Package PST = s.Package.Get(id);
                PackagePriceMaster PPM = s.PackagePrice.Get(Convert.ToInt32(HFPackagePriceId.Value));

                HFMPID.Value = PST.PackageId.ToString();
                MImg.Src = PST.Image;
                MPName.InnerText = PST.Name;

                HFMPPID.Value = PPM.PackagePriceID.ToString();
                HFMPAdultPrice.Value = PPM.PriceForAdult.ToString();
                HFMPChildPrice.Value = PPM.PriceForKids.ToString();
                //HFMPAdultQty.Value = PPM.PriceForAdult.ToString();
                //HFMPChildQty.Value = PPM.PriceForAdult.ToString();
                //HFMCartId.Value = PPM.PriceForAdult.ToString();
                MSpanAdultP.InnerText = PPM.PriceForAdult.ToString() + " ₹";
                MSpanKidsP.InnerText = PPM.PriceForKids.ToString() + " ₹";

                string SYSId = "";
                if (Request.Cookies["SYS"] != null)
                {
                    SYSId = Request.Cookies["SYS"].Value.ToString();
                    PackageBookingMaster PBM = s.PackageBookingMaster.Get().Where(c => c.BookingCode == SYSId && c.IsActive == true).FirstOrDefault();
                    if (PBM != null)
                    {
                        PackageBookingDetail objCPBD = s.PackageBookingDetail.Get().Where(c => c.OrderId == PBM.OrderId && c.IsActive == true && c.PackageId == PST.PackageId).FirstOrDefault();
                        if (objCPBD!=null)
                        {
                            if (PBM.BookingDate==Convert.ToDateTime(txtBookingDate.Text))
                            {
                                HFMPAdultQty.Value = objCPBD.NoOfAdult.ToString();
                                HFMPChildQty.Value = objCPBD.NoOfChild.ToString();
                                HFMCartId.Value = objCPBD.PackageBookingDetailId.ToString();
                            }
                            else
                            {
                                HFMPAdultQty.Value = "0";
                                HFMPChildQty.Value = "0";
                                HFMCartId.Value = "0";
                            }
                           
                        }
                        else
                        {
                            HFMPAdultQty.Value = "0";
                            HFMPChildQty.Value = "0";
                            HFMCartId.Value = "0";
                        }
                    }
                    else
                    {
                        HFMPAdultQty.Value = "0";
                        HFMPChildQty.Value = "0";
                        HFMCartId.Value = "0";
                    }
                }
                else
                {
                    SYSId = Guid.NewGuid().ToString("N").Substring(0, 8);
                    HttpCookie SYS = new HttpCookie("SYS");
                    string EULN = SYSId;
                    SYS.Value = EULN;
                    HttpContext.Current.Response.Cookies.Add(SYS);
                    HFMPAdultQty.Value = "0";
                    HFMPChildQty.Value = "0";
                    HFMCartId.Value = "0";

                }




                ScriptManager.RegisterStartupScript(this, GetType(), "Show Modal Popup", "showmodalpopup();", true);
            }
        }

        protected void lnkAddToCart_Click(object sender, EventArgs e)
        {
            if (txtAdultQty.Text != "" && txtKidQty.Text != "")
            {
                if (txtAdultQty.Text == "0" && txtKidQty.Text == "0")
                {
                    MsgBox("Both QTY can not be Zero"); ScriptManager.RegisterStartupScript(this, GetType(), "Show Modal Popup", "showmodalpopup();", true);
                }
                else
                {
                    int AdultQty = 0;
                    int KidQty = 0;
                    if (Convert.ToInt32(txtAdultQty.Text) >= 0)
                    {
                        AdultQty = Convert.ToInt32(txtAdultQty.Text);
                    }
                    if (Convert.ToInt32(txtKidQty.Text) >= 0)
                    {
                        KidQty = Convert.ToInt32(txtKidQty.Text);
                    }
                    int PID = Convert.ToInt32(HFMPID.Value);
                    int PPID = Convert.ToInt32(HFMPPID.Value);

                    Package PST = s.Package.Get(PID);
                    PackagePriceMaster PPM = s.PackagePrice.Get(PPID);
                    double AdultPrice = Convert.ToDouble(HFMPAdultPrice.Value);
                    double ChildPrice = Convert.ToDouble(HFMPChildPrice.Value);
                    int existingAdultQty = Convert.ToInt32(HFMPAdultQty.Value);
                    int existingChildQty = Convert.ToInt32(HFMPChildQty.Value);
                    int CartId = Convert.ToInt32(HFMCartId.Value);
                    string SYSId = "";
                    if (Request.Cookies["SYS"] != null)
                    {
                        SYSId = Request.Cookies["SYS"].Value.ToString();
                        string OrderID = "BOD" + Guid.NewGuid().ToString("N").Substring(0, 8);
                        PackageBookingMaster PBM = s.PackageBookingMaster.Get().Where(c => c.BookingCode == SYSId && c.IsActive == true).FirstOrDefault();
                        if (PBM != null)
                        {
                            if (PBM.BookingDate == Convert.ToDateTime(txtBookingDate.Text))
                            {
                                PackageBookingDetail objCPBD = s.PackageBookingDetail.Get().Where(c => c.OrderId == PBM.OrderId && c.IsActive == true && c.PackageId == PST.PackageId).FirstOrDefault();
                                if (objCPBD != null)
                                {
                                    objCPBD.PackageBookingId = PBM.PackageBookingId;
                                    objCPBD.OrderId = OrderID;
                                    objCPBD.PackageType = PST.PackageType;
                                    objCPBD.PackageId = PST.PackageId;
                                    objCPBD.PackagePriceID = PPM.PackagePriceID;
                                    objCPBD.PackageName = PST.Name;
                                    objCPBD.PackagePricePerAdult = PPM.PriceForAdult;
                                    objCPBD.NoOfAdult = (AdultQty + existingAdultQty);
                                    objCPBD.PackagePricePerChild = PPM.PriceForKids;
                                    objCPBD.NoOfChild = (KidQty + existingChildQty);
                                    decimal subtotal = Convert.ToDecimal((objCPBD.PackagePricePerAdult * objCPBD.NoOfAdult) + (objCPBD.PackagePricePerChild * objCPBD.NoOfChild));
                                    objCPBD.PackageSubTotal = subtotal;
                                    objCPBD.IsDisplay = true;
                                    objCPBD.IsActive = true;
                                    objCPBD.IsAddedOn = DateTime.Now;
                                    PackageBookingDetail objPBDAdd = s.PackageBookingDetail.Update(objCPBD);

                                    MsgThenRedirectTo("Package Updated to cart...", "Packages");
                                }
                                else
                                {
                                    PackageBookingDetail objPBD = new PackageBookingDetail();
                                    objPBD.PackageBookingId = PBM.PackageBookingId;
                                    objPBD.OrderId = OrderID;
                                    objPBD.PackageType = PST.PackageType;
                                    objPBD.PackageId = PST.PackageId;
                                    objPBD.PackagePriceID = PPM.PackagePriceID;
                                    objPBD.PackageName = PST.Name;
                                    objPBD.PackagePricePerAdult = PPM.PriceForAdult;
                                    objPBD.NoOfAdult = (AdultQty + existingAdultQty);
                                    objPBD.PackagePricePerChild = PPM.PriceForKids;
                                    objPBD.NoOfChild = (KidQty + existingChildQty);
                                    decimal subtotal = Convert.ToDecimal((objPBD.PackagePricePerAdult * objPBD.NoOfAdult) + (objPBD.PackagePricePerChild * objPBD.NoOfChild));
                                    objPBD.PackageSubTotal = subtotal;
                                    objPBD.IsDisplay = true;
                                    objPBD.IsActive = true;
                                    objPBD.IsAddedOn = DateTime.Now;
                                    PackageBookingDetail objPBDAdd = s.PackageBookingDetail.Add(objPBD);

                                    MsgThenRedirectTo("Package added to cart...", "Packages");
                                }

                            }
                            else
                            {
                                PBM.IsActive = false;
                                PBM.IsDisplay = false;
                                s.PackageBookingMaster.Update(PBM);
                                MsgBox("Your current Booking Cart Date and Selected Date is Different, in this case old cart values will be replaced with new info...");


                                PackageBookingMaster objPBM = new PackageBookingMaster();
                                objPBM.OrderId = OrderID;
                                objPBM.BookingCode = SYSId;
                                objPBM.BookingDate = Convert.ToDateTime(txtBookingDate.Text);
                                objPBM.IsPaid = false;
                                objPBM.IsDisplay = true;
                                objPBM.IsActive = true;
                                objPBM.IsAddedOn = DateTime.Now;
                                PackageBookingMaster objPBMAdd = s.PackageBookingMaster.Add(objPBM);


                                PackageBookingDetail objPBD = new PackageBookingDetail();
                                objPBD.PackageBookingId = objPBMAdd.PackageBookingId;
                                objPBD.OrderId = OrderID;
                                objPBD.PackageType = PST.PackageType;
                                objPBD.PackageId = PST.PackageId;
                                objPBD.PackagePriceID = PPM.PackagePriceID;
                                objPBD.PackageName = PST.Name;
                                objPBD.PackagePricePerAdult = PPM.PriceForAdult;
                                objPBD.NoOfAdult = (AdultQty + existingAdultQty);
                                objPBD.PackagePricePerChild = PPM.PriceForKids;
                                objPBD.NoOfChild = (KidQty + existingChildQty);
                                decimal subtotal = Convert.ToDecimal((objPBD.PackagePricePerAdult * objPBD.NoOfAdult) + (objPBD.PackagePricePerChild * objPBD.NoOfChild));
                                objPBD.PackageSubTotal = subtotal;
                                objPBD.IsDisplay = true;
                                objPBD.IsActive = true;
                                objPBD.IsAddedOn = DateTime.Now;
                                PackageBookingDetail objPBDAdd = s.PackageBookingDetail.Add(objPBD);

                                MsgThenRedirectTo("Package added to cart...", "Packages");
                            }
                        }
                        else
                        {
                            PackageBookingMaster objPBM = new PackageBookingMaster();
                            objPBM.OrderId = OrderID;
                            objPBM.BookingCode = SYSId;
                            objPBM.BookingDate = Convert.ToDateTime(txtBookingDate.Text);
                            objPBM.IsPaid = false;
                            objPBM.IsDisplay = true;
                            objPBM.IsActive = true;
                            objPBM.IsAddedOn = DateTime.Now;
                            PackageBookingMaster objPBMAdd = s.PackageBookingMaster.Add(objPBM);


                            PackageBookingDetail objPBD = new PackageBookingDetail();
                            objPBD.PackageBookingId = objPBMAdd.PackageBookingId;
                            objPBD.OrderId = OrderID;
                            objPBD.PackageType = PST.PackageType;
                            objPBD.PackageId = PST.PackageId;
                            objPBD.PackagePriceID = PPM.PackagePriceID;
                            objPBD.PackageName = PST.Name;
                            objPBD.PackagePricePerAdult = PPM.PriceForAdult;
                            objPBD.NoOfAdult = (AdultQty + existingAdultQty);
                            objPBD.PackagePricePerChild = PPM.PriceForKids;
                            objPBD.NoOfChild = (KidQty + existingChildQty);
                            decimal subtotal = Convert.ToDecimal((objPBD.PackagePricePerAdult * objPBD.NoOfAdult) + (objPBD.PackagePricePerChild * objPBD.NoOfChild));
                            objPBD.PackageSubTotal = subtotal;
                            objPBD.IsDisplay = true;
                            objPBD.IsActive = true;
                            objPBD.IsAddedOn = DateTime.Now;
                            PackageBookingDetail objPBDAdd = s.PackageBookingDetail.Add(objPBD);

                            MsgThenRedirectTo("Package added to cart...", "Packages");


                        }
                    }
                    else
                    {
                        SYSId = Guid.NewGuid().ToString("N").Substring(0, 8);
                        HttpCookie SYS = new HttpCookie("SYS");
                        string EULN = SYSId;
                        SYS.Value = EULN;
                        HttpContext.Current.Response.Cookies.Add(SYS);
                        string OrderID = "BOD" + Guid.NewGuid().ToString("N").Substring(0, 8);



                        PackageBookingMaster objPBM = new PackageBookingMaster();
                        objPBM.OrderId = OrderID;
                        objPBM.BookingCode = SYSId;
                        objPBM.BookingDate = Convert.ToDateTime(txtBookingDate.Text);
                        objPBM.IsPaid = false;
                        objPBM.IsDisplay = true;
                        objPBM.IsActive = true;
                        objPBM.IsAddedOn = DateTime.Now;
                        PackageBookingMaster objPBMAdd = s.PackageBookingMaster.Add(objPBM);


                        PackageBookingDetail objPBD = new PackageBookingDetail();
                        objPBD.PackageBookingId = objPBMAdd.PackageBookingId;
                        objPBD.OrderId = OrderID;
                        objPBD.PackageType = PST.PackageType;
                        objPBD.PackageId = PST.PackageId;
                        objPBD.PackagePriceID = PPM.PackagePriceID;
                        objPBD.PackageName = PST.Name;
                        objPBD.PackagePricePerAdult = PPM.PriceForAdult;
                        objPBD.NoOfAdult = (AdultQty + existingAdultQty);
                        objPBD.PackagePricePerChild = PPM.PriceForKids;
                        objPBD.NoOfChild = (KidQty + existingChildQty);
                        decimal subtotal = Convert.ToDecimal((objPBD.PackagePricePerAdult * objPBD.NoOfAdult) + (objPBD.PackagePricePerChild * objPBD.NoOfChild));
                        objPBD.PackageSubTotal = subtotal;
                        objPBD.IsDisplay = true;
                        objPBD.IsActive = true;
                        objPBD.IsAddedOn = DateTime.Now;
                        PackageBookingDetail objPBDAdd = s.PackageBookingDetail.Add(objPBD);

                        MsgThenRedirectTo("Package added to cart...", "Packages");

                    }

                }
            }
            else
            {
                MsgBox("Both QTY can not be Zero"); ScriptManager.RegisterStartupScript(this, GetType(), "Show Modal Popup", "showmodalpopup();", true);
            }
        }
        //protected void rptr_ItemCommand(object source, RepeaterCommandEventArgs e)
        //{
        //    try
        //    {
        //        if (e.CommandName == "AddToCart")
        //        {
        //            int PId = Convert.ToInt32(e.CommandArgument.ToString());
        //            Package P = s.Package.Get(PId);
        //            if (P != null)
        //            {
        //                if (HttpContext.Current.Session["PackageCart"] != null)
        //                {
        //                    List<PackageCart> PC = HttpContext.Current.Session["PackageCart"] as List<PackageCart>;
        //                    string Status = "";
        //                    for (int i = 0; i < PC.Count; i++)
        //                    {
        //                        if (PC[i].PackageId == P.PackageId)
        //                        {
        //                            Status = "In";
        //                            PC[i].PackageId = P.PackageId;
        //                            PC[i].Name = P.Name;
        //                            PC[i].PricePerAdult = P.PriceAdult;
        //                            PC[i].NoOfAdult = PC[i].NoOfAdult + 1;
        //                            PC[i].PricePerChild = P.PriceChild;
        //                            PC[i].NoOfChild = PC[i].NoOfChild + 1;
        //                            PC[i].SubTotal = (P.PriceChild * PC[i].NoOfChild) + (P.PriceAdult * PC[i].NoOfAdult);

        //                            HttpContext.Current.Session["PackageCart"] = PC;
        //                        }
        //                    }
        //                    if (Status == "In")
        //                    {
        //                        Status = "";
        //                    }
        //                    else
        //                    {
        //                        PC.Add(new PackageCart());
        //                        PC[PC.Count - 1].PackageId = P.PackageId;
        //                        PC[PC.Count - 1].Name = P.Name;
        //                        PC[PC.Count - 1].PricePerAdult = P.PriceAdult;
        //                        PC[PC.Count - 1].NoOfAdult = 1;
        //                        PC[PC.Count - 1].PricePerChild = P.PriceChild;
        //                        PC[PC.Count - 1].NoOfChild = 1;
        //                        PC[PC.Count - 1].SubTotal = P.PriceChild + P.PriceAdult;

        //                        HttpContext.Current.Session["PackageCart"] = PC;
        //                    }

        //                }
        //                else
        //                {
        //                    List<PackageCart> PC = new List<PackageCart>();
        //                    PC.Add(new PackageCart());
        //                    PC[0].PackageId = P.PackageId;
        //                    PC[0].Name = P.Name;
        //                    PC[0].PricePerAdult = P.PriceAdult;
        //                    PC[0].NoOfAdult = 1;
        //                    PC[0].PricePerChild = P.PriceChild;
        //                    PC[0].NoOfChild = 1;
        //                    PC[0].SubTotal = P.PriceChild + P.PriceAdult;

        //                    HttpContext.Current.Session["PackageCart"] = PC;
        //                }

        //            }

        //            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "script", "ShowMessage();", true);
        //            updatecart();

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Response.Redirect("Packages.aspx");
        //    }

        //}
    }
}