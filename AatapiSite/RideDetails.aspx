<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="RideDetails.aspx.cs" Inherits="AatapiSite.RideDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 id="H1BC" runat="server" class="page-title">Sky drop</h2>
               
                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li id="SpanBC" runat="server" class="active"></li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== PLACES CONTENT START ======-->
    <section class="places-wrapper pt-60 pb-60">
        <div class="container">
            <div class="places-details">
                <div class="about-text-box mb-20">
                    <div class="row align-items-center">
                        <div class="col-lg-6">
                            <section class="banner-area banner-style-two" id="bannerSlider">
                                <div class="single-banner align-items-center justify-content-center">
                                            <img id="imgmain" runat="server"  style="width: 100%">
                                    </div>
                                 <asp:Repeater ID="rptrGalleryDetail" runat="server">
                                        <ItemTemplate>
                                    <div class="single-banner align-items-center justify-content-center">
                                            <img src='<%#Eval("PathUrl") %>' style="width: 100%">
                                    </div>
                               <%-- <div class="single-banner align-items-center justify-content-center">
                                            <img src='assets/img/room/2.jpg' style="width: 100%">
                                    </div>--%>
                                             </ItemTemplate>
                                    </asp:Repeater>
                              <%--   <div class="single-banner align-items-center justify-content-center">
                                            <img src='assets/img/room/1.jpg' style="width: 100%">
                                    </div>
                                <div class="single-banner align-items-center justify-content-center">
                                            <img src='assets/img/room/2.jpg' style="width: 100%">
                                    </div>--%>
                            </section>            
                        </div>
                        <div class="col-lg-6">
                              <asp:Repeater ID="rptrDetail" runat="server">
                                        <ItemTemplate>
                            <div class="about-text">
                                <div class="row">
                                    <div class="col-md-8"><h3 class="animate-charcter" style="font-size: 35px;"><%#Eval("ServiceTitle") %></h3></div>
                                    <div class="col-2"><a href='<%#Eval("ReelsLink").ToString()!=""?Eval("ReelsLink"):"#"%>' target="_blank" style='<%# Eval("ReelsLink").ToString()!=""?"":"display:none;"%>'><img src="assets/img/icon/reel.png" alt=""></a></div>
                                    <div class="col-2"><a href="Parkmap.aspx"><img src="assets/img/icon/navigation.png" alt=""></a></div>
                                </div>
                                
                                <p class="cc29"><span>Location:</span> <%#Eval("IsGroupA").ToString()!="False"?"Zone 1":"Zone 2" %></p>
                                <p class="cc29"><span>Guests Must Be:</span> <%#Eval("GuestMustBe") %></p>
                                <p class="cc29"><span>Age Interest:</span> <%#Eval("AgeInterest") %></p>
                                <p class="cc29"><span>Thrill Type:</span> <%#Eval("RideType") %></p>
                                <p class="cc29" style="<%# Eval("IsCrown").ToString()=="True"?"display:block;font-weight: bold;color: #fbff00;":"display:block;font-weight: bold;color: #fbff00;"%>"><li ><%# Eval("IsCrown").ToString()=="True"?"Only Available on gold and Above packages":"Available for all package holders"%></p>
                            </div>
                                             </ItemTemplate>
                                    </asp:Repeater>
                        </div>
                    </div>
                </div>
                <div class="title-wrap mb-10 d-flex align-items-center justify-content-between">
                    <div class="title">
                        <h2 class="animate-charcter" style="font-size: 20px;font-weight: 800;">Description :</h2>
                    </div>
                </div>
                 <asp:Literal ID="ltrlDesc" runat="server" ></asp:Literal>
                <%--<p class="cc29">Takes to The top, gives you a drop an adrenaline rush that you cannot stop.</p>--%>
                               
            </div>
    
        </div>
    </section>

    <!--====== PLACES CONTENT END ======-->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
      <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="assets/js/swiper.min.js"></script>
    <script>var swiper = new Swiper('.blog-slider', {
            spaceBetween: 30,
            effect: 'fade',
            loop: false,
            mousewheel: {
                invert: false,
            },
            autoHeight: true,
            pagination: {
                el: '.blog-slider__pagination',
                clickable: true,
            }
        });</script>
</asp:Content>
