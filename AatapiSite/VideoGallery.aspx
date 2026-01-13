<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="VideoGallery.aspx.cs" Inherits="AatapiSite.VideoGallery" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Video Gallery</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Video Gallery</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== ROOM TYPE START ======-->
    <section class="room-section room-grid-style pt-60 pb-40">
        <div class="container">
            <div class="row justify-content-center room-gird-loop">
               <%--  <div class="col-lg-12 col-md-12 col-sm-12">
                     <h4>Video Gallery</h4>
                     <hr />
                     </div>--%>
                                   <asp:Repeater ID="rptrVideo" runat="server">
                                    <ItemTemplate>
                                         <div class="col-lg-6 col-md-12 col-sm-12">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap">
                            <iframe id="iframe" width="100%" height="340" src="<%# Eval("VideoUrl") %>" frameborder="0" allow="accelerometer; autoplay; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>
                        </div>
                    </div>
                </div>
                                     
                                    </ItemTemplate>
                                </asp:Repeater>
                
                   
            </div>
            <%-- <div id="DivTestimonial" runat="server" class="row justify-content-center room-gird-loop">

                   <div class="col-lg-12 col-md-12 col-sm-12">
                     <h4>What Our Guests Say</h4>
                     <hr />
                     </div>
                   <asp:Repeater ID="rptrTestimonial" runat="server">
                                    <ItemTemplate>
                                         <div class="col-lg-6 col-md-12 col-sm-12">
                    <div class="room-box mb-30">
                        <div class="room-img-wrap">
                            <iframe id="iframe" width="100%" height="340" src='<%# Eval("VideoUrl") %>' frameborder="0" allow="accelerometer; autoplay; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>
                        </div>
                    </div>
                </div>
                                     
                                    </ItemTemplate>
                                </asp:Repeater>
                  </div>--%>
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
</asp:Content>
