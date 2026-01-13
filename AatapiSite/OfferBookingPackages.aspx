<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="OfferBookingPackages.aspx.cs" Inherits="AatapiSite.OfferBookingPackages" %>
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
	padding-top: 15%;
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
      <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Offers Booking Packages</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Offers</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== PLACES CONTENT START ======-->
    <section class="places-wrapper pt-30 pb-30">
        <div class="container">
            <div class="places-details">
                <p class="mb-15 cc14">
                    NOTE: Aatapi Wonderland is not responsible for any inconvenience or financial loss due to unauthorized duplication and/or resale of tickets on websites such as The Red Deals, The Next Deals, The Group Deals and other auction sites. Their tickets are not valid for entry into Wonderland. Aatapi Wonderland has implemented Enhanced Online Security measures to help limit the number of fraudulent tickets that are in the marketplace, and as such you may be required to provide proof of purchase at the front gate.
                </p>
            </div>
            <!-- Places Boxes -->
        </div>
    </section>

    <%--  <section class="text-block pt-30 pb-30" id="secOffer" runat="server">
        <div class="container">
            <div class="row align-items-center justify-content-center wow fadeInLeft" data-wow-delay=".3s">
                <div class="content">
    <div class="grid1">
        <figure class="effect-bubba">
            <img id="ImgOffer" runat="server" src="Upload/ATAPI_HOLI_FEST.jpg" alt="img02" style="border-radius: 25px;"/>
            <figcaption>
                <h2 id="H2Offer" runat="server" class="animate-charcter" style="font-size: 40px;font-weight: 500;">Holi Offer</h2>
            <%--    <p style="font-size: 22px;font-weight: 600;color:#191f48;">book our holi special offers</p>--%>
                <%--<a id="AnchorOffer" runat="server" href="Packages.aspx?id=23-03-2023" class="main-btn btn-filled ">View Packages</a>--%>
                <!-- <a href="#">View more</a> -->
            <%--</figcaption>
        </figure>
    </div>
</div>
            </div>
        </div>
    </section>   --%>
    <asp:Repeater ID="rptrOffer" runat="server" OnItemDataBound="rptrOffer_ItemDataBound">
        <ItemTemplate>
             <section class="text-block pt-30 pb-30" id="secOffer" runat="server">
        <div class="container">
            <div class="row align-items-center justify-content-center wow fadeInLeft" data-wow-delay=".3s">
                <div class="content">
    <div class="grid1">
        <figure class="effect-bubba">
            <img id="ImgOffer" runat="server" src='<%#Eval("OBPImage") %>' alt="img02" style="border-radius: 25px;"/>
            <figcaption>
                <asp:HiddenField id="HFDtFrom" runat="server" Value='<%#Eval("OBPFrom") %>'/>
                <asp:HiddenField id="HFDtTo" runat="server" Value='<%#Eval("OBPTo") %>'/>
                <h2 id="H2Offer" runat="server" class="animate-charcter" style="font-size: 40px;font-weight: 500;"><%#Eval("OBPTitle") %></h2>
                <%--<p style="font-size: 22px;font-weight: 600;color:#191f48;"><%#Eval("OBPDescription") %></p>--%>
                <a id="AnchorOffer" runat="server" href="Packages.aspx?id=23-03-2023" class="main-btn btn-filled ">View Packages</a>
                <!-- <a href="#">View more</a> -->
            </figcaption>
        </figure>
    </div>
</div>
            </div>
        </div>
    </section>   
        </ItemTemplate>
    </asp:Repeater>

     <section id="SecEmpty" runat="server" class="places-wrapper pt-30 pb-60" style="display:none">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                   
                    <h3 class="animate-charcter text-center" style="font-size: 40px;text-transform: none;margin-top:25px;font-weight: 800;">No Offers available !</h3>
                </div>
            </div>
            <!-- Places Boxes -->
        </div>
    </section>
  <%--  <section class="places-wrapper pt-30 pb-30">
        <div class="container">
            <div class="row">
                <div class="col-lg-12">
                    <img src="Upload/ATAPI_HOLI_FEST.jpg">
                    <h3 class="animate-charcter text-center" style="font-size: 40px;text-transform: none;margin-top:25px;font-weight: 800;">Aatapi Holi Fest Offers</h3>
                </div>
            </div>
            <!-- Places Boxes -->
        </div>
    </section>
    <section class="pt-60">
        <div class="container">
            <div class="row cc51">
                <div class="offer cc52 ">
                    <p style="margin: 10px 0;font-size:16px;">Special Offer</p>
                </div>
                <div class="col-lg-4 col-md-4 col-sm-4 col-xs-6 col-12 cc53">
                    <div class="cc54">
                        <img src="assets/img/packages/1.png" class="w-100" style="border-radius: 20px;" alt="">
                    </div>
                </div>
                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                    <div class="box-content">
                        <div class="div-title">Fast Track Package</div>
                        <div class="div-text">In this time period, We're offering single time entry on each and every rides</div>
                        <div class="div-red-text">Note: Height between 32” (2.7ft) to 48” will be considered for kid’s tickets and above 48” (4ft) will be considered for adult tickets.</div>
                        <a href="packages.aspx" style="" class="blog-slider__button float-right">Add To Cart</a>
                        <p class="animate-charcter cc9">1900 ₹<span>/Adult</span></p>,
                        <p class="animate-charcter cc9">1300 ₹<span>/Kids</span></p>
                        <p class="cc9"><span>Incl. all taxes</span></p>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <section class="pt-60">
        <div class="container">
            <div class="row cc51">
                <div class="offer cc52 ">
                    <p style="margin: 10px 0;font-size:16px;">Special Offer</p>
                </div>
                <div class="col-lg-4 col-md-4 col-sm-4 col-xs-6 col-12 cc53">
                    <div class="cc54">
                        <img src="assets/img/packages/2.png" class="w-100" style="border-radius: 20px;" alt="">
                    </div>
                </div>
                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                    <div class="box-content">
                        <div class="div-title">Gold Crown Package</div>
                        <div class="div-text">One time access to all Rides & Attractions</div>
                        <div class="div-text">Includes Water Laser Show & Vrundavan Garden</div>
                        <div class="div-text">**Height & Weight criteria applicable**</div>
                        <div class="div-red-text">Note: Height between 32” (2.7ft) to 48” will be considered for kid’s tickets and above 48” (4ft) will be considered for adult tickets.</div>
                        <a href="packages.aspx" style="" class="blog-slider__button float-right" >Add To Cart</a>
                        <p class="animate-charcter cc9">1250 ₹<span>/Adult</span></p>,
                        <p class="animate-charcter cc9">850 ₹<span>/Kids</span></p>
                        <p class="cc9"><span>Incl. all taxes</span></p>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <section class="pt-60 pb-60">
        <div class="container">
            <div class="row cc51">
                <div class="offer cc52 ">
                    <p style="margin: 10px 0;font-size:16px;">Special Offer</p>
                </div>
                <div class="col-lg-4 col-md-4 col-sm-4 col-xs-6 col-12 cc53">
                    <div class="cc54">
                        <img src="assets/img/packages/3.png" class="w-100" style="border-radius: 20px;" alt="">
                    </div>
                </div>
                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                    <div class="box-content">
                        <div class="div-title">Gold Package</div>
                        <div class="div-text">One time access to all Rides & Attractions</div>
                        <div class="div-text">*Not Included: Water Laser Show , AC Indoor Game zone ( Trampoline Park & Kids Soft Play Area )*</div>
                        <div class="div-text">**Height and Weight criteria applicable**</div>
                        <div class="div-red-text">Note: Height between 32” (2.7ft) to 48” will be considered for kid’s tickets and above 48” (4ft) will be considered for adult tickets.</div>
                        <a href="packages.aspx" style="" class="blog-slider__button float-right" >Add To Cart</a>
                        <p class="animate-charcter cc9">950 ₹<span>/Adult</span></p>,
                        <p class="animate-charcter cc9">600 ₹<span>/Kids</span></p>
                        <p class="cc9"><span>Incl. all taxes</span></p>
                    </div>
                </div>
            </div>
        </div>
    </section>--%>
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
