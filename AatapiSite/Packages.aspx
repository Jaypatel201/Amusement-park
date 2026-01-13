<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="Packages.aspx.cs" Inherits="AatapiSite.Packages" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .profile-card {
            display: flex;
            flex-direction: column;
            align-items: center;
            width: 100%;
            background: #fff;
            border-radius: 24px;
            padding: 0;
            position: relative;
        }

            .profile-card::before {
                content: "";
                position: absolute;
                top: 0;
                left: 0;
                height: 25%;
                width: 100%;
                background-color: #191f48;
            }

        .modal .image {
            position: relative;
            height: 150px;
            width: 150px;
            border-radius: 50%;
            background-color: #191f48;
            padding: 0px;
            margin-bottom: 10px;
        }

            .modal .image .profile-img {
                height: 100%;
                width: 100%;
                object-fit: cover;
                border-radius: 50%;
                border: 3px solid #fff;
            }

        .modal .profile-card .text-data {
            display: flex;
            flex-direction: column;
            align-items: center;
            color: #333;
        }

        .modal .text-data .name {
            font-size: 30px;
            font-weight: 500;
        }

        .modal .text-data .job {
            font-size: 24px;
            font-weight: 600;
            margin: 5px 0;
        }

        .modal .profile-card .media-buttons {
            display: flex;
            align-items: center;
            margin-top: 15px;
        }

        span {
            cursor: pointer;
        }

        .number {
            margin: 0px;
        }

        .minus, .plus {
            width: 28px;
            background: #f2f2f2;
            border-radius: 4px;
            padding: 0 0;
            border: 1px solid #ddd;
            display: inline-block;
            vertical-align: middle;
            text-align: center;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:UpdatePanel ID="updcart" runat="server" UpdateMode="Always">
        <ContentTemplate>
            <!--====== BREADCRUMB PART START ======-->
            <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
                <div class="container">
                    <div class="breadcrumb-text">
                        <span>Let your inner kid play.</span>
                        <h2 class="page-title">Our Executive Package</h2>

                        <ul class="breadcrumb-nav">
                            <li><a href="default.aspx">Home</a></li>
                            <li class="active">Packages</li>
                        </ul>
                    </div>
                </div>
            </section>
            <!--====== BREADCRUMB PART END ======-->
            <section class="booking-form boxed-layout">
                <div class="container">
                    <div class="row justify-content-center">
                        <div class="col-xl-5 col-lg-5">
                            <div class="booking-form-inner">
                                <div id="form">
                                    <div class="row align-items-end">
                                        <div class="col-12">
                                            <div class="inputs-filed text-center">
                                                <h2 class="animate-charcter" style="font-size: 30px;">Select Park Visit Date</h2>
                                                <div class="icon cc32"><i class="fal fa-calendar-alt"></i></div>
                                                <asp:TextBox ID="txtBookingDate" class="cc32 Datepic" onKeyDown="return false" placeholder="Select Date" ClientIDMode="Static" autocomplete="off" onKeyPress="return false" OnKeyUp="return false" oncopy="return false" onpaste="return false" oncut="return false" runat="server" type="text" TabIndex="3" OnTextChanged="txtBookingDate_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                <cc1:CalendarExtender ID="Calendar1" PopupButtonID="imgPopup" runat="server" ClientIDMode="Static" TargetControlID="txtBookingDate" Format="dd-MM-yyyy" OnClientDateSelectionChanged="detect_sunday"></cc1:CalendarExtender>
                                                <%--<input class="cc32" type="text" placeholder="Select Date" name="arrival-date" id="arrival-date">--%>
                                                <a id="anchorProcCheckout" runat="server" href="ViewCart.aspx" class="blog-slider__button float-center cc31">Proceed To Checkout</a>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </section>
            <!--====== ROOM SLIDER START ======-->

            <asp:Repeater ID="rptr" runat="server" OnItemCommand="rptr_ItemCommand" OnItemDataBound="rptr_ItemDataBound">
                <ItemTemplate>
                    <section id="SECFull" runat="server" class="pt-60">
                        <div class="container">
                            <div class="row cc51">
                                <div class="offer cc52 " style='<%#Eval("PackageType").ToString()=="Offer"?"": "display:none" %>'>
                                    <p style="margin: 4px 0; font-size: 16px; font-weight: bold;"><%#Eval("PackageType").ToString()=="Offer"?Eval("OfferPackage"):"" %></p>
                                </div>
                                <div class="col-lg-4 col-md-4 col-sm-4 col-xs-6 col-12 cc53">
                                    <div class="cc54">
                                        <img src='<%#Eval("Image") %>' class="w-100" style="border-radius: 20px;" alt="">
                                    </div>
                                </div>
                                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                                    <div class="box-content">
                                        <div class="div-title"><%#Eval("Name") %></div>
                                        <div class="div-text"><%#Eval("Description") %></div>
                                        <div class="div-red-text">Note: Height between 32” (2.7ft) to 48” will be considered for kid’s tickets and above 48” (4ft) will be considered for adult tickets.</div>
                                        <asp:LinkButton ID="lnkAddToCart" CommandArgument='<%#Eval("PackageId") %>' CommandName="AddToCart" class="blog-slider__button float-right" runat="server">Add To Cart</asp:LinkButton>

                                        <%--<a href="#" style="" class="blog-slider__button float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>--%>
                                        <asp:HiddenField ID="HFPID" runat="server" Value='<%#Eval("PackageId") %>' />
                                        <asp:HiddenField ID="HFPType" runat="server" Value='<%#Eval("PackageType") %>' />
                                        <asp:HiddenField ID="HFAdultRate" runat="server" />
                                        <asp:HiddenField ID="HFChildRate" runat="server" />
                                        <asp:HiddenField ID="HFPackagePriceId" runat="server" />
                                        <p id="PAdultPrice" runat="server" class="animate-charcter cc9">1900 ₹<span>/Adult</span></p>
                                        ,
                        <p id="PChildPrice" runat="server" class="animate-charcter cc9">1300 ₹<span>/Kids</span></p>
                                        <p class="cc9"><span>Incl. all taxes</span></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </section>
                </ItemTemplate>
            </asp:Repeater>
            <%--  <section class="pt-60">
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
                        <a href="#" style="" class="blog-slider__button float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>
                        <p class="animate-charcter cc9">1250 ₹<span>/Adult</span></p>,
                        <p class="animate-charcter cc9">850 ₹<span>/Kids</span></p>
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
                        <a href="#" style="" class="blog-slider__button float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>
                        <p class="animate-charcter cc9">950 ₹<span>/Adult</span></p>,
                        <p class="animate-charcter cc9">600 ₹<span>/Kids</span></p>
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
                        <img src="assets/img/packages/4.png" class="w-100" style="border-radius: 20px;" alt="">
                    </div>
                </div>
                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                    <div class="box-content">
                        <div class="div-title">Silver Crown Package</div>
                        <div class="div-text">Access to selected any 4 Rides or Activities (Height & Weight criteria applicable)</div>
                        <div class="div-text">Includes Aapnu Gom, Water Laser Show, Vrundavan Garden & Selfie Zone</div>
                        <div class="div-text">*Not Included: Water Park, Sky Paddle, Water Splash Mountain, The Lost Valley, Whoosh, Feeling Flight & Racer’s Edge, AC Indoor Game zone ( Trampoline Park & Kids Soft Play Area )*</div>
                        <div class="div-red-text">Note: Height between 32” (2.7ft) to 48” will be considered for kid’s tickets and above 48” (4ft) will be considered for adult tickets.</div>
                        <a href="#" style="" class="blog-slider__button float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>
                        <p class="animate-charcter cc9">450 ₹<span>/Adult</span></p>,
                        <p class="animate-charcter cc9">405 ₹<span>/Kids</span></p>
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
                        <img src="assets/img/packages/5.png" class="w-100" style="border-radius: 20px;" alt="">
                    </div>
                </div>
                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                    <div class="box-content">
                        <div class="div-title">Silver Package</div>
                        <div class="div-text">Rides & Attractions : Selected 4 Rides, Activities or Attraction (Height &
                            Weight criteria applicable) </div>
                        <div class="div-text">*Not Included: Water Park, Sky Paddle, Water Laser Show, Water Splash
                            Mountain, The Lost Valley, Feeling Flight, Whoosh & Racer’s Edge, AC Indoor Game zone (
                            Trampoline Park & Kids Soft Play Area )*</div>
                        <div class="div-text">**Silver package information given subject to availability. We suggest to
                            book online** </div>
                        <div class="div-red-text">Note: Height between 32” (2.7ft) to 48” will be considered for kid’s
                            tickets and above 48” (4ft) will be considered for adult tickets.</div>
                        <a href="#" style="" class="blog-slider__button float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>
                        <p class="animate-charcter cc9">276 ₹<span>/Adult</span></p>,
                        <p class="animate-charcter cc9">234 ₹<span>/Kids</span></p>
                        <p class="cc9"><span>Incl. all taxes</span></p>
                    </div>
                </div>
            </div>
        </div>
    </section>--%>



            <!--====== ROOM SLIDER END ======-->
            <section class="places-wrapper pt-20 pb-80">
                <div class="container">
                    <div class="places-details">
                        <p class="mb-15 cc11">
                        </p>
                        <ul class="cc19">
                            <li>Adult Ticket : For Guests Above 48 inches height</li>
                            <li>Kids Ticket : For Guests between 32 inches &amp; 48 inches height</li>
                            <li>NOTE : Free Entry for kids below 32 inches (They are not eligible for any ride)</li>
                        </ul>
                    </div>
                </div>
            </section>


            <!-- Modal -->
            <div class="modal fade" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered" role="document">
                    <div class="modal-content">
                        <div class="modal-header" style="padding: 3px 10px; background: #191f48; border: 0;">
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close" style="font-size: 25px; color: #fff; opacity: 1;">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div class="profile-card">
                                <div class="image">
                                    <img id="MImg" runat="server" border="0" height="150" width="150" src="assets/img/packages/1.png" style="border-radius: 75px;" />
                                </div>
                                <div class="text-data">
                                    <span id="MPName" runat="server" class="name animate-charcter" style="text-transform: capitalize; margin-bottom: 10px;">Fast Track Package</span>
                                    <span class="job">
                                        <asp:HiddenField ID="HFMPID" runat="server" />
                                        <asp:HiddenField ID="HFMPPID" runat="server" />
                                        <asp:HiddenField ID="HFMPAdultPrice" runat="server" />
                                        <asp:HiddenField ID="HFMPChildPrice" runat="server" />
                                        <asp:HiddenField ID="HFMPAdultQty" runat="server" />
                                        <asp:HiddenField ID="HFMPChildQty" runat="server" />
                                        <asp:HiddenField ID="HFMCartId" runat="server" />
                                        <div class="cc41"><span id="MSpanAdultP" runat="server" class="cc41s1">1,900 ₹</span><span class="cc41s2">/Adult</span></div>
                                        <div class="cc41"><span id="MSpanKidsP" runat="server" class="cc41s1">1,300 ₹</span><span class="cc41s2">/Kid</span></div>
                                    </span>
                                    <span class="job">
                                        <div class="cc41">
                                            <div class="number">
                                                <span class="minus">-</span>
                                                <asp:TextBox ID="txtAdultQty" runat="server" type="text" Style="width: 66px; padding: 0 25px; color: #000;" value="0"></asp:TextBox>

                                                <%--<input type="text" style="width: 66px;padding: 0 25px;color: #000;" value="0">--%>
                                                <span class="plus">+</span>
                                            </div>
                                        </div>
                                        <div class="cc41">
                                            <div class="number">
                                                <span class="minus">-</span>
                                                <asp:TextBox ID="txtKidQty" runat="server" type="text" Style="width: 66px; padding: 0 25px; color: #000;" value="0"></asp:TextBox>
                                                <span class="plus">+</span>
                                            </div>
                                        </div>
                                    </span>
                                </div>



                            </div>
                        </div>
                        <div class="modal-footer">
                            <!-- <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button> -->
                            <!-- <button type="button" class="btn btn-primary">Save changes</button> -->
                            <asp:LinkButton ID="lnkAddToCart" runat="server" class="blog-slider__button addTocart float-right" OnClick="lnkAddToCart_Click">Add To Cart</asp:LinkButton>
                            <%--<a href="#" class="blog-slider__button addTocart float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>--%>
                        </div>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="txtBookingDate" />
            <asp:PostBackTrigger ControlID="rptr" />
            <asp:AsyncPostBackTrigger ControlID="lnkAddToCart" EventName="Click" />

        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Swiper/4.3.5/js/swiper.min.js"></script>
    <script>
        function showmodalpopup() {
            $("#exampleModalCenter").modal("show");
        };
    </script>
    <script>
        var swiper = new Swiper('.blog-slider', {
            spaceBetween: 30,
            effect: 'fade',
            loop: false,
            observer: true,
            observeParents: true,
            // autoHeight: true,
            pagination: {
                el: '.blog-slider__pagination',
                clickable: true,
            }
        });

    </script>
    <script>
        $(document).ready(function () {
            $(".addTocart").click(function () {
                $(".cc32").css({ "display": "none" });
                $(".cc31").css({ "display": "inline-flex" });
            });
            //        	$('.Datepic').datepicker({
            //format: 'dd-mm-yyyy',
            //autoclose: true,
            //        });

            $('.Datepic').bind('copy paste cut', function (e) {
                e.preventDefault(); //disable cut,copy,paste
            });
        });
    </script>
    <script type="text/javascript">
        //disable sunday
        function detect_sunday(sender, args) {
            debugger;
            if (sender._selectedDate.format("dd-MM-yyyy") == '04-05-2022') {

            }
            else if (sender._selectedDate.format("dd-MM-yyyy") == '26-10-2022') {

            }
            else if (sender._selectedDate.format("dd-MM-yyyy") == '02-11-2022') {

            }
            else if (sender._selectedDate.getDay() == 3) {
                var oldDate = new Date()
                var newdate = new Date(oldDate.getFullYear(), oldDate.getMonth(), oldDate.getDate() + 1);
                sender._selectedDate = newdate;
                if (newdate.getDay() == 3) {
                    var oldDate = new Date()
                    var newdate = new Date(oldDate.getFullYear(), oldDate.getMonth(), oldDate.getDate() + 2);
                    sender._selectedDate = newdate;
                    sender._textbox.set_Value(sender._selectedDate.format(sender._format));
                    $("#txtBookingDate").change();
                    alert("AATAPI Wonderland is Closed On Wednesday!");
                }
                else {
                    sender._textbox.set_Value(sender._selectedDate.format(sender._format));
                    $("#txtBookingDate").change();
                    alert("AATAPI Wonderland is Closed On Wednesday!");
                }


            }


        }
    </script>
    <script>	$(document).ready(function () {
            $('.minus').click(function () {
                var $input = $(this).parent().find('input');
                var count = parseInt($input.val()) - 1;
                count = count < 0 ? 0 : count;
                $input.val(count);
                $input.change();
                return false;
            });
            $('.plus').click(function () {
                var $input = $(this).parent().find('input');
                $input.val(parseInt($input.val()) + 1);
                $input.change();
                return false;
            });
        });
    </script>
    <script type="text/javascript">

        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.minus').click(function () {
                        var $input = $(this).parent().find('input');
                        var count = parseInt($input.val()) - 1;
                        count = count < 0 ? 0 : count;
                        $input.val(count);
                        $input.change();
                        return false;
                    });
                    $('.plus').click(function () {
                        var $input = $(this).parent().find('input');
                        $input.val(parseInt($input.val()) + 1);
                        $input.change();
                        return false;
                    });
                }
            });
        };
    </script>
</asp:Content>
