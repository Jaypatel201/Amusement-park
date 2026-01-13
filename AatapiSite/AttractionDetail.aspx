<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="AttractionDetail.aspx.cs" Inherits="AatapiSite.AttractionDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 id="H1BC" runat="server" class="page-title"></h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li><a href="OurAttractions.aspx">Attractions</a></li>
                    <li id="SpanBC" runat="server" class="active">Aapnu Gom</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== ROOM TYPE START ======-->
    <section class="room-section room-grid-style pt-60 pb-40">
        <div class="container">
            <div class="row justify-content-center room-gird-loop">
                <div class="col-12">
                    <asp:Literal ID="ltrldesc" runat="server"></asp:Literal>
                </div>
                <asp:Repeater ID="rptrGallery" runat="server">
                    <ItemTemplate>
                        <div class="col-lg-3 col-md-6 col-sm-6">
                            <div class="room-box mb-30">
                                <div class="room-img-wrap" style="height: 260px;">
                                    <div class="room-img" style='<%#"background-image: url("+Eval("G.AttractionGalleryImage")+");" %>'"></div>
                                </div>
                                <div class="room-desc">
                                    <ul class="icons">
                                        <li class="image3"><a href='<%#Eval("G.AttractionGalleryImage") %>' class="insta-popup" tabindex="-1">
                                            <img
                                                src="assets/img/icon/search.png" alt=""></a></li>
                                    </ul>

                                </div>
                            </div>
                        </div>

                    </ItemTemplate>
                </asp:Repeater>

                <%--     <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/a2.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li class="image3"><a href="assets/img/room/a2.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                            </ul>
                           
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/a3.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li class="image3"><a href="assets/img/room/a3.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                            </ul>
                           
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/a4.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li class="image3"><a href="assets/img/room/a4.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                            </ul>
                           
                        </div>
                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style="background-image: url(assets/img/room/a5.jpg);"></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li class="image3"><a href="assets/img/room/a5.jpg" class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                            </ul>
                           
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
