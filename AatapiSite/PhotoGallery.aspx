<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="PhotoGallery.aspx.cs" Inherits="AatapiSite.PhotoGallery" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Photo Gallery</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Photo Gallery</li>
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
                            <div class="room-img" style='<%#"background-image: url("+Eval("GalleryCategoryImage")+");" %>'></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li><a href='<%#"PhotoGalleryDetail.aspx?GI="+Eval("GalleryCategoryId") %>' tabindex="-1"><img src="assets/img/icon/link.png" alt=""></a></li>
                            </ul>
                           <h4 class="title" style=" font-size: 19px; "><a href='<%#"PhotoGalleryDetail.aspx?GI="+Eval("GalleryCategoryId") %>' style="text-transform: capitalize;">
                            <%#Eval("GalleryCategoryTitle") %></a></h4>
                        </div>
                    </div>
                </div>
              </ItemTemplate>
                                    </asp:Repeater>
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
