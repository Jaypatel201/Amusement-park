<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AatapiSite.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   <style>
       .grid1 {
	position: relative;
	margin: 0 auto;
	padding: 1em 0 4em;
	list-style: none;
	text-align: center;
}

/* Common style */
.grid1 figure {
	position: relative;
	float: left;
	overflow: hidden;

	text-align: center;
	cursor: pointer;
}

.grid1 figure img {
	position: relative;
	display: block;
	min-height: 100%;
	max-width: 100%;
	opacity: 0.8;
}

.grid1 figure figcaption {
	padding: 2em;
	color: #fff;
	text-transform: uppercase;
	font-size: 1.25em;
	-webkit-backface-visibility: hidden;
	backface-visibility: hidden;
}

.grid1 figure figcaption::before,
.grid1 figure figcaption::after {
	pointer-events: none;
}

.grid1 figure figcaption{
	position: absolute;
	top: 0;
	left: 0;
	width: 100%;
	height: 100%;
}

/* Anchor will cover the whole item by default */
/* For some effects it will show as a button */
.grid1 figure figcaption > a {
	z-index: 1000;
	white-space: nowrap;
	font-size: 10px;
	opacity: 0;
}

.grid1 figure h2 {
	font-weight: 300;
}

.grid1 figure h2 span {
	font-weight: 800;
}

.grid1 figure h2,
.grid1 figure p {
	margin: 0;
}

.grid1 figure p {
	letter-spacing: 1px;
	font-size: 68.5%;
}



/*---------------*/
/***** Bubba *****/
/*---------------*/



figure.effect-bubba img {
	opacity: 1;
	-webkit-transition: opacity 0.35s;
	transition: opacity 0.35s;
}

figure.effect-bubba:hover img {
	opacity: 0.4;
}

figure.effect-bubba figcaption::before,
figure.effect-bubba figcaption::after {
	position: absolute;
	top: 70px;
	right: 70px;
	bottom: 70px;
	left: 70px;
	content: '';
	opacity: 0;
	-webkit-transition: opacity 0.35s, -webkit-transform 0.35s;
	transition: opacity 0.35s, transform 0.35s;
}

figure.effect-bubba figcaption::before {
	border-top: 1px solid #191f48;
	border-bottom: 1px solid #191f48;
	-webkit-transform: scale(0,1);
	transform: scale(0,1);
}

figure.effect-bubba figcaption::after {
	border-right: 1px solid #191f48;
	border-left: 1px solid #191f48;
	-webkit-transform: scale(1,0);
	transform: scale(1,0);
}

figure.effect-bubba h2 {
    opacity: 0;
	padding-top: 10%;
	-webkit-transition: -webkit-transform 0.35s;
	transition: transform 0.35s;
	-webkit-transform: translate3d(0,-20px,0);
	transform: translate3d(0,-20px,0);
}



figure.effect-bubba p {
	padding: 20px 2.5em;
	opacity: 0;
	-webkit-transition: opacity 0.35s, -webkit-transform 0.35s;
	transition: opacity 0.35s, transform 0.35s;
	-webkit-transform: translate3d(0,20px,0);
	transform: translate3d(0,20px,0);
}

figure.effect-bubba:hover figcaption::before,
figure.effect-bubba:hover figcaption::after {
	opacity: 1;
	-webkit-transform: scale(1);
	transform: scale(1);
}

figure.effect-bubba:hover h2,
figure.effect-bubba:hover p,
figure.effect-bubba:hover a {
	opacity: 1;
	-webkit-transform: translate3d(0,0,0);
	transform: translate3d(0,0,0);
}

/*---------------*/
/***** Romeo *****/
/*---------------*/


@media screen and (max-width: 50em) {
	.content {
		padding: 0 10px;
		text-align: center;
	}
	.grid1 figure {
		display: inline-block;
		float: none;
		margin: 10px auto;
		width: 100%;
	}
}
*, *:after, *:before { -webkit-box-sizing: border-box; box-sizing: border-box; }
.clearfix:before, .clearfix:after { display: table; content: ''; }
.clearfix:after { clear: both; }




/* Header */
.codrops-header {
	margin: 0 auto;
	padding: 4em 1em;
	text-align: center;
}

.codrops-header h1 {
	margin: 0;
	font-weight: 800;
	font-size: 4em;
	line-height: 1.3;
}

.codrops-header h1 span {
	display: block;
	padding: 0 0 0.6em 0.1em;
	color: #74777b;
	font-weight: 300;
	font-size: 45%;
}

/* Demo links */
.codrops-demos {
	clear: both;
	padding: 1em 0 0;
	text-align: center;
}

.content + .codrops-demos {
	padding-top: 5em;
}

.codrops-demos a {
	display: inline-block;
	margin: 0 5px;
	padding: 1em 1.5em;
	text-transform: uppercase;
	font-weight: bold;
}

.codrops-demos a:hover,
.codrops-demos a:focus,
.codrops-demos a.current-demo {
	background: #3c414a;
	color: #fff;
}

/* To Navigation Style */
.codrops-top {
	width: 100%;
	text-transform: uppercase;
	font-weight: 800;
	font-size: 0.69em;
	line-height: 2.2;
}

.codrops-top a {
	display: inline-block;
	padding: 1em 2em;
	text-decoration: none;
	letter-spacing: 1px;
}

.codrops-top span.right {
	float: right;
}

.codrops-top span.right a {
	display: block;
	float: left;
}

.codrops-icon:before {
	margin: 0 4px;
	text-transform: none;
	font-weight: normal;
	font-style: normal;
	font-variant: normal;
	font-family: 'codropsicons';
	line-height: 1;
	speak: none;
	-webkit-font-smoothing: antialiased;
}

.codrops-icon-drop:before {
	content: "\e001";
}

.codrops-icon-prev:before {
	content: "\e004";
}

/* Related demos */
.related {
	clear: both;
	padding: 6em 1em;
	font-size: 120%;
}

.related > a {
	display: inline-block;
	margin: 20px 10px;
	padding: 25px;
	border: 1px solid #4f7f90;
	text-align: center;
}

.related a:hover {
	border-color: #39545e;
}

.related a img {
	max-width: 100%;
	opacity: 0.8;
}

.related a:hover img,
.related a:active img {
	opacity: 1;
}

.related a h3 {
	margin: 0;
	padding: 0.5em 0 0.3em;
	max-width: 300px;
	text-align: left;
}

/* Demo ad design */
body #cdawrap {
	background: none;
	top: 50px;
	border: none;
}

body #cdawrap a {
	color: #fff !important;
}

body #cda-remove {
	color: #fff;
}

@media screen and (max-width: 25em) {
	.codrops-header {
		font-size: 75%;
	}
	.codrops-icon span {
		display: none;
	}
}
   </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <!--====== BANNER PART START ======-->
    <section class="banner-area banner-style-two" id="bannerSlider" >
       <%-- <div class="single-banner align-items-center justify-content-center">
            <img src="assets/img/banner/04.jpg" alt="" width="100%">
        </div>--%>

        <asp:Repeater ID="rptrBanner" runat="server">
            <ItemTemplate>
                 <div class="single-banner align-items-center justify-content-center">
            <img src='<%#Eval("BannerImage") %>' alt='<%#Eval("BannerTitle") %>' style="width:100%">
        </div>

            </ItemTemplate>
        </asp:Repeater>
        <%--<div class="single-banner align-items-center justify-content-center">
            <img src="assets/img/banner/05.jpg" alt="" width="100%">
        </div>--%>
        
    </section>
    <!--====== BANNER PART ENDS ======-->
    <!--====== BOOKING FORM START ======-->

    <div class="marquee"  id="DivMarquee" runat="server">
        <div class="inner">
            <p class="text">
                <span id="SpanMarquee" runat="server"></span>
            </p>
        </div>
    </div>
    <section class="text-block pt-30 cc60" id="secOffer" runat="server" style="display:none">
        <div class="container">
            <div class="row align-items-center justify-content-center wow fadeInLeft" data-wow-delay=".3s">
                <div class="content">
    <div class="grid1">
        <figure class="effect-bubba">
            <img id="ImgOffer" runat="server" src="Upload/ATAPI_HOLI_FEST.jpg" alt="img02" style="border-radius: 25px;"/>
            <figcaption>
                <h2 id="H2Offer" runat="server" class="animate-charcter" style="font-size: 40px;font-weight: 500;">Holi Offer</h2>
            <%--    <p style="font-size: 22px;font-weight: 600;color:#191f48;">book our holi special offers</p>--%>
                <a id="AnchorOffer" runat="server" href="OfferBookingPackages.aspx" class="main-btn btn-filled ">Book Now</a>
                <!-- <a href="#">View more</a> -->
            </figcaption>
        </figure>
    </div>
</div>
            </div>
        </div>
    </section>   
    <!--====== BOOKING FORM END ======-->
    <!--====== TEXT BLOCK START ======-->
    <section class="text-block pt-30 pb-30 cc61">
        <div class="container">
            <div class="row align-items-center justify-content-center wow fadeInLeft" data-wow-delay=".3s">
                <asp:Literal ID="ltrlHomeAboutContent" runat="server"></asp:Literal>


             <%--   <div class="col-lg-7">
                    <div class="text-img text-center text-lg-left mb-small">
                        <img src="assets/img/text-block/02.jpg" alt="Image" style="border-radius:20px">
                    </div>
                </div>
                <div class="col-lg-5 col-md-8 col-sm-10 wow fadeInRight" data-wow-delay=".5s">
                    <div class="block-text">
                        <div class="section-title mb-20">
                            <span class="title-tag">Gujarat's Largest Theme Park</span>
                            <h2 class="animate-charcter">AATAPI WONDERLAND</h2>
                        </div>
                        <p>
                            AATAPI WONDERLAND is award winning theme park in the outskirts of Vadodara at Ajwa. A government project spread over 70 acres of land. We have some of the best Rides & Attractions from all around the world, A place where you can spend the whole day and explore with your family.
                        </p>
                        <a href="About.html" class="main-btn btn-filled mt-40">Read More</a>
                    </div>
                </div>--%>
            </div>
        </div>
    </section>
    <!--====== TEXT BLOCK END ======-->
    <!--====== INSTAGRAM FEED PART START ======-->
 <%--   <section class="instagram-feed-section" style="margin-bottom: 0;">
        <div class="container-fluid p-0">
            <div class="instagram-slider">

                 <asp:Repeater ID="rptrhomeGallery" runat="server">
            <ItemTemplate>
                  <div class="image">
                    <a href='<%#Eval("ImagePath") %>' class="insta-popup">
                        <img src='<%#Eval("ImagePath") %>' alt='<%#Eval("Name") %>'>
                    </a>
                </div>
            </ItemTemplate>
        </asp:Repeater>
              
            </div>
        </div>
    </section>--%>
    <!--====== INSTAGRAM FEED PART END ======-->
    <!--====== CORE FEATURES START ======-->
    <section class="core-feature-section bg-white pt-60 pb-60">
        <div class="container">
            <div class="section-title text-center">
                <span class="title-tag"> Info </span>
                <h2 class="animate-charcter">Our Packages And Map</h2>
            </div>
            <!-- Featre Loop -->
            <div class="row features-loop">
                <asp:Literal ID="ltrlHomePackagesandmap" runat="server"></asp:Literal>
              <%--  <div class="col-lg-4 col-sm-6 order-1">
                    <div class="feature-box with-hover-img wow fadeInLeft" data-wow-delay=".3s">
                        <div class="icon">
                            <img src="assets/img/icon/calendar.png" alt="" width="70px" height="70px">
                        </div>
                        <h3><a href="GroupBookingPackages.aspx">Group & Event Booking</a></h3>
                        <p>
                            From Birthdays, Family Occasions to Corporate Events and more. If you have a group with something to celebrate, AATAPI WONDERLAND has everything you need to make it more magical.
                        </p>
                        <a href="GroupBookingPackages.aspx"style="margin-top: 10px;font-size: 15px;">Read More</a>
                        <span class="count">01</span>
                        <!-- <div class="hover-img" style="background-image: url(assets/img/feature/01.jpg);"></div> -->
                    </div>
                </div>
                <div class="col-lg-4 col-sm-6 order-1">
                    <div class="feature-box with-hover-img wow fadeInLeft" data-wow-delay=".3s">
                        <div class="icon">
                            <img src="assets/img/icon/pricetag.png" alt="" width="70px" height="70px">
                        </div>
                        <h3><a href="Packages.aspx">Packages</a></h3>
                        <p>
                            We would like to present our New Packages. Choose from a wide range of packages that best suits to make your visit at AATAPI WONDERLAND most memorable.
                        </p>
                        <a href="Packages.aspx"style="margin-top: 10px;font-size: 15px;">Read More</a>
                        <span class="count">02</span>
                        <!-- <div class="hover-img" style="background-image: url(assets/img/feature/02.jpg);"></div> -->
                    </div>
                </div>
                <div class="col-lg-4 col-sm-6 order-1">
                    <div class="feature-box with-hover-img wow fadeInLeft" data-wow-delay=".3s">
                        <div class="icon">
                            <img src="assets/img/icon/map.png" alt="" width="70px" height="70px">
                        </div>
                        <h3><a href="Parkmap.aspx">Park Map</a></h3>
                        <p>
                            Browse everything AATAPI WONDERLAND has to offer with this easy-to-use interactive map. Click, zoom and explore to find your favorite rides, shows, attractions, dining and more.
                        </p>
                        <a href="Parkmap.aspx"style="margin-top: 10px;font-size: 15px;">Read More</a>
                        <span class="count">03</span>
                        <!-- <div class="hover-img" style="background-image: url(assets/img/feature/03.jpg);"></div> -->
                    </div>
                </div>--%>
            </div>
        </div>
    </section>
    <!--====== CORE FEATURES END ======-->
    <!--====== COUNTER UP START ======-->
    <section class="counter-section bg-black" style="padding: 15px 0;">
        <div class="container">
            <div class="row">
                <asp:Literal ID="ltrlHomeCounter" runat="server"></asp:Literal>
                
            </div>
        </div>
    </section>
    <!--====== COUNTER UP END ======-->
    <!--====== FEATURE ROOM START ======-->
    <section class="feature-room-section pt-60 pb-60">
        <div class="container">
            <div class="row align-items-center">
                <div class="col-lg-6 col-md-8 col-sm-7">
                    <div class="section-title">
                        <span class="title-tag">Our Exciting Rides & Attractions</span>
                        <h2 class="animate-charcter">Rides</h2>
                    </div>
                </div>
                <div class="col-lg-6 col-md-4 col-sm-5 d-none d-sm-block">
                    <div class="feature-room-arrow arrow-style text-right">
                    </div>
                </div>
            </div>
            <!-- Room Looop -->
            <div class="row room-gird-loop mt-10 feature-room-slider">
                  <asp:Repeater ID="rptrRides" runat="server">
            <ItemTemplate>
                 
                   <div class="col-lg-4">
                    <div class="room-box">
                        <div class="room-img-wrap">
                            <div class="room-img" style='<%#"background-image: url("+Eval("ServiceImage")+");" %>'></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href='<%#"RideDetails.aspx?RI="+Eval("RideId") %>' target="_blank"><img src="assets/img/icon/share.png" alt=""></a></li>
                                <li class="image1"><a href='<%#Eval("ServiceImage") %>' class="insta-popup"><img src="assets/img/icon/search.png" alt=""></a></li>
                                <li><a href='<%#Eval("ReelsLink").ToString()!=""?Eval("ReelsLink"):"#" %>'  target="_blank"><img src="assets/img/icon/instagram.png" alt=""></a></li>
                            </ul>
                            <h4 class="title"><a href='<%#"RideDetails.aspx?RI="+Eval("RideId") %>'><%#Eval("ServiceTitle") %></a></h4>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>

             
               
            </div>
        </div>
    </section>
    <!--====== FEATURE ROOM END ======-->
    
    <!--====== VIDEO WRAP START ======-->
    <section id="secVideoBlock" runat="server" class="video-wrap full-section" style="background-image: url(assets/img/bg/05.jpg);">
        <a id="AnchorVideoUrl" runat="server" class="popup-video wow fadeInDown" data-wow-delay=".3s">
            <img src="assets/img/icon/07.png" alt="Icon">
        </a>
    </section>
    
    <!--====== VIDEO WRAP END ======-->
    
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
    
</asp:Content>
