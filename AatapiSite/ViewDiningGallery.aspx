<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="ViewDiningGallery.aspx.cs" Inherits="AatapiSite.ViewDiningGallery" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 id="H1BC" runat="server" class="page-title">Chilli Tadka Gallery Gallery</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                      <li><a href="OurDining.aspx">Restaurant</a></li>
                    <li class="active" id="SpanBC" runat="server">Chilli Tadka Gallery Parade</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== ROOM TYPE START ======-->
     <section class="places-wrapper pt-20">
        <div class="container">
            <div class="places-details">
                <div id="PDesc" runat="server" class="mb-15 cc14">
                   
                </div>
                 <p id="PSpecials" runat="server" class="mb-15 cc14">
                    
                </p>
            </div>
            <!-- Places Boxes -->
        </div>
    </section>
    <section class="room-section room-grid-style pt-20 pb-40">
        <div class="container">
            <div class="row justify-content-center room-gird-loop">

                  <asp:Repeater ID="rptrGallery" runat="server">
                                        <ItemTemplate>
                <div class="col-lg-3 col-md-6 col-sm-6">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap" style="height: 260px;">
                            <div class="room-img" style='<%#"background-image: url("+Eval("RG.Image")+");" %>'></div>
                        </div>
                        <div class="room-desc">
                            <ul class="icons">
                                <li class="image3"><a href='<%#Eval("RG.Image") %>' class="insta-popup" tabindex="-1"><img
                                            src="assets/img/icon/search.png" alt=""></a></li>
                            </ul>
                           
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
    <!--====== PLACES CONTENT START ======-->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
