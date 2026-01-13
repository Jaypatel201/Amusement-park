<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="Attractions.aspx.cs" Inherits="AatapiSite.Attractions" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
          .div-plane {
            position: absolute;
            top: 0;
            left: 0;
            z-index: 999;
            /*background-color: #ffffffde;*/
            width: 100%;
            height: 100%;
            border-radius: 15px;
        }

            .div-plane p {
               background-color: #0094fe;
    color: #fff;
    font-size: 23px;
    font-weight: 600;
    text-align: center;
    bottom: 83px;
    position: absolute;
    left: 20px;
    right: 20px;
            }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Our Rides</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Rides</li>
                </ul>
            </div>
        </div>
    </section>
   <div class="marquee"  id="DivMarquee" runat="server">
        <div class="inner">
            <p class="text">
                <span id="SpanMarquee" runat="server"></span>
            </p>
        </div>
    </div>
    <!--====== ROOM TYPE START ======-->
    <section class="room-type-section pt-30">
        <div class="container">
            <div class="row align-items-center">
                <div class="col-lg-4">
                    <div class="section-title text-lg-left text-center">
                        <span class="title-tag">A land of imagination</span>
                        <h2>Our Exotic Rides</h2>
                    </div>
                </div>
                <div class="col-lg-5 col-md-12">
                   
                        <p class="cc15">Select Category for Viewing Rides</p>
                        <div class="row">
                            <div class="col-6">
                                <div class="form-group">
                                     <asp:DropDownList ID="DrpRidesCategory" runat="server" class="form-control" >
                                    <asp:ListItem Selected="True" Value="0" Text="All"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Zone 1"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Zone 2"></asp:ListItem>
                                </asp:DropDownList>
                                  <%--  <select class="form-control" id="exampleFormControlSelect1">
                                        <option>All</option>
                                        <option>Zone 1</option>
                                        <option>Zone 2</option>
                                    </select>--%>
                                </div>
                            </div>
                            <div class="col-6">
                                <div class="form-group">
                                       <asp:DropDownList ID="DRPfOR" runat="server" class="form-control" >
                                    <asp:ListItem Selected="True" Value="1" Text="Both"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Adult"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Kids"></asp:ListItem>
                                </asp:DropDownList>
                                   <%-- <select class="form-control" id="exampleFormControlSelect1">
                                        <option>Both</option>
                                        <option>Adult</option>
                                        <option>Kids</option>
                                    </select>--%>
                                </div>
                            </div>
                        </div>
                   
                </div>
                <div class="col-lg-3">
                 
                        <div class="row">
                            <div class="col-lg-8">
                                <p class="cc16">Premium rides</p>
                                 <input class="cc17" type="checkbox" id="inlineCheckbox1" runat="server" value="">
                                <%--<input type="checkbox" class="cc17">--%>
                            </div>
                            <div class="col-lg-4 cc18">
                                <button ID="btnsearch" runat="server"  onserverclick="btnsearch_ServerClick" class="btn" style="padding: 7px 20px;background-color: #191f48; color: #FFF;">
                                    Search</button>
                                         
                                <%--<button type="button" class="btn" style="padding: 7px 20px;background-color: #191f48; color: #FFF;">Search</button>--%>
                            </div>
                        </div>
                   
                </div>
            </div>
        </div>
    </section>
    <section class="room-section room-grid-style pt-60 pb-40">
        <div class="container">
            <div class="row justify-content-center room-gird-loop">

                 <asp:Repeater ID="rptrRides" runat="server">
                                    <ItemTemplate>
                                        <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style='<%#"background-image: url("+Eval("ServiceImage")+");" %>'">
                                 <%# Eval("IsCrown").ToString()=="True"?"<img class='crown' src='upload/crown-logo.png'>":""%>
                                                
                                  <div class="div-plane" style='<%# Eval("IsBlur").ToString()=="True"?"display:block":"display:none"%>'>
                                                   <p><%#Eval("BlurText") %></p>
                                                </div>
                               <%-- //<img class="closed-ride" src="upload/closed.png">--%>
                            </div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href='<%#"RideDetails.aspx?RI="+Eval("RideId") %>' tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href='<%#Eval("ServiceImage") %>' class="insta-popup"><img src="assets/img/icon/search.png" alt=""></a></li>
                                <li style='<%# Eval("ReelsLink").ToString()!=""?"":"display:none"%>'><a href='<%#Eval("ReelsLink").ToString()!=""?Eval("ReelsLink"):"#"%>' tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href='<%#"RideDetails.aspx?RI="+Eval("RideId") %>'
                                    style="text-transform: capitalize;"><%#Eval("ServiceTitle") %></a></h4>
                        </div>
                    </div>
                </div>

                                          </ItemTemplate>
                                </asp:Repeater>
               <%-- <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/1.jpg);">
                                <img class="crown" src="upload/crown-logo.png">
                                <img class="closed-ride" src="upload/closed.png">
                            </div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/1.jpg" class="insta-popup"><img src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Flying Carousel</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/2.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/2.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Sky Drop</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/3.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/3.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">BoB And Splash</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/4.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/4.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Batwing Coaster</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/5.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/5.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Thrilling Engine</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/6.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/6.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">DholuBholu Bubble</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/7.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/7.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Tik- Tok</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/8.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/8.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Bheem the Boomerang</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/9.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/9.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Alibaba Rotating</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/10.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/10.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">SOFTPLAY</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/11.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/11.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Flying Horses</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/12.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/12.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Racer's Edge</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/13.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/13.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">NET CRICKET</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/14.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/14.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">TWIST TOWER</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/15.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/15.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Goofy Golf</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/16.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/16.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Rock & Bounce</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/17.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/17.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">The Dynamic Bheem</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/18.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/18.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Feeling Flight</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/19.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/19.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">TUBBY JUMP</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/20.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/20.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Water Laser Show</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/21.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/21.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">No Limits</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/22.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/22.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Fender Bender</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/23.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/23.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Bang bang</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/24.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/24.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">whoosh..</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/25.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/25.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Jungle-Fun</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/26.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/26.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Kids Paddle Boats</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/27.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/27.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Badminton</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/28.jpeg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/28.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Selfie Zone</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/29.jpeg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/29.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Water Park</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/30.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/30.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Lost Valley of Dinosaurs</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/31.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/31.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Water Splash Mountain</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/32.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/32.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Maze</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/33.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/33.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Trampoline Park</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/34.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/34.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Swap Super Swing</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/35.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/35.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">REVERSE BUNGEE</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/36.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/36.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Sky paddle</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/37.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/37.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">FOOT BILLIARDS</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/38.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/38.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Aapnu Gom</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/39.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/39.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Cruzer Ride</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/40.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/40.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Kids Lazy River</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/41.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="RideDetails.aspx" tabindex="-1"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image3"><a href="assets/img/room/41.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href="#" tabindex="-1"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title" style=" font-size: 19px; "><a href="#"
                                    style="text-transform: capitalize;">Disco Tagada</a></h4>
                        </div>
                    </div>
                </div>--%>
            </div>
            <!-- <div class="pagination-wrap">
                <ul>
                    <li><a href="#"><i class="far fa-angle-double-left"></i></a></li>
                    <li class="active"><a href="#">1</a></li>
                    <li><a href="#">2</a></li>
                    <li><a href="#">3</a></li>
                    <li><a href="#">...</a></li>
                    <li><a href="#">10</a></li>
                    <li><a href="#"><i class="far fa-angle-double-right"></i></a></li>
                </ul>
            </div> -->
        </div>
    </section>
    <!--====== PLACES CONTENT START ======-->
    <section class="places-wrapper pt-20 pb-80">
        <div class="container">
            <div class="places-details">
                <asp:Literal ID="ltrlCMS" runat="server"></asp:Literal>
               <%-- <p class="mb-15 cc11">
                <ul class="cc19">
                    <li>Adult Ticket : For Guests Above 48 inches height</li>
                    <li>Kids Ticket : For Guests between 32 inches & 48 inches height</li>
                    <li>NOTE : Free Entry for kids below 32 inches (They are not eligible for any ride)</li>
                </ul>
                </p>
                <h3 class="animate-charcter" style="font-size: 40px; margin-top: 15px;">Upcoming Rides & Attractions
                </h3>
                <p class="mb-15 cc11">
                <ul class="cc19">
                    <li>Chhota Bheem Dholakpur – Meet & Play with Chhota Bheem and friends in their houses, explore Raja
                        Indraverma’s Castle and experience Rides, Attractions, Shows, Activities entirely designed to
                        immerse you in the world of the most famous cartoon character of India.</li>
                    <li>AATAPI Flying Cobra 360° - A Roller Coaster Ride that shall be the most thrilling experience of
                        adrenalin rush with unbelievable loops, drops, twists & turns that will leave you screaming with
                        joy till the end of the ride.</li>
                </ul>
                </p>--%>
            </div>
        </div>
    </section>

    <!--====== PLACES CONTENT END ======-->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Swiper/4.3.5/js/swiper.min.js"></script>
    <script>var swiper = new Swiper('.blog-slider', {
            spaceBetween: 30,
            effect: 'fade',
            loop: false,
            mousewheel: {
                invert: false,
            },
            // autoHeight: true,
            pagination: {
                el: '.blog-slider__pagination',
                clickable: true,
            }
        });</script>
</asp:Content>
