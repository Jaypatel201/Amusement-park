<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="OurAttractions.aspx.cs" Inherits="AatapiSite.OurAttractions" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Our Attractions</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Park Attractions</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== ROOM TYPE START ======-->
    <section class="room-section room-grid-style pt-60 pb-40">
        <div class="container">
            <div class="row justify-content-center room-gird-loop">
                 <asp:Repeater ID="rptrGalleryCategory" runat="server">
                                        <ItemTemplate>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style='<%#"background-image: url("+Eval("AttractionGCImage")+");" %>'></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href='<%#"AttractionDetail.aspx?GI="+Eval("AttractionGCId") %>' tabindex="-1"><img src="assets/img/icon/link.png" alt=""></a></li>
                            </ul>
                           <h4 class="title" style=" font-size: 19px; "><a href='<%#"AttractionDetail.aspx?GI="+Eval("AttractionGCId") %>' style="text-transform: capitalize;"><%#Eval("AttractionGCTitle") %></a></h4>
                        </div>
                    </div>
                </div>
                                              </ItemTemplate>
                                    </asp:Repeater>
            <%--    <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/1-2.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="AttractionDetail.aspx" tabindex="-1"><img src="assets/img/icon/link.png" alt=""></a></li>
                            </ul>
                           <h4 class="title" style=" font-size: 19px; "><a href="#" style="text-transform: capitalize;">Aapnu Gom</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/1-3.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="AttractionDetail.aspx" tabindex="-1"><img src="assets/img/icon/link.png" alt=""></a></li>
                            </ul>
                           <h4 class="title" style=" font-size: 19px; "><a href="#" style="text-transform: capitalize;">Water Laser Show</a></h4>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/1-4.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href="AttractionDetail.aspx" tabindex="-1"><img src="assets/img/icon/link.png" alt=""></a></li>
                            </ul>
                           <h4 class="title" style=" font-size: 19px; "><a href="#" style="text-transform: capitalize;">Vrundavan Garden</a></h4>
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
