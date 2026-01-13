<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="Parkmap.aspx.cs" Inherits="AatapiSite.Parkmap" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <link rel="stylesheet" type="text/css" href="assets/css/magnifier.css">
    <link href="https://cdnjs.cloudflare.com/ajax/libs/magnify/2.3.3/css/magnify.css" rel="stylesheet">

    <style type="text/css">
        
  
        a {
          color: #00c0fa;
        }
  
        .ix-link {
          display: block;
          margin-bottom: 3em;
        }
  
        @media (max-width: 900px) {
  
          .detail,
          .drift-demo-trigger {
            float: none;
          }
  
          .drift-demo-trigger {
            max-width: 100%;
            width: auto;
            margin: 0 auto;
          }
  
          .detail {
            margin: 0;
            width: auto;
          }
  
          p {
            margin: 0 auto 1em;
          }
  
          .responsive-hint {
            display: none;
          }
  
          .drift-bounding-box {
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
                <h2 class="page-title">Our Park Map</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Map</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== PLACES CONTENT START ======-->
    <section class="places-wrapper pt-60 pb-60">
        <div class="container">
            <div class="places-details ">
                <p class="cc29">
                    Browse everything AATAPI Wonderland has to offer with this easy-to-use interactive map. Click, zoom
                    and explore to find your favorite rides, shows, attractions, dining and more.
                </p>

                <!-- default start -->
                <!-- <div class="detail">
                    <img class="drift-demo-trigger"data-zoom="assets/img/map/map-zoom.png" src="assets/img/map/map-zoom.png" />
                </div> -->


                <a href="assets/img/map/map-zoom.png"><img alt="" class="zoom" id="box" src="assets/img/map/map.png"></a>


                <!-- default end -->
            </div>

        </div>
    </section>

    <!--====== PLACES CONTENT END ======-->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
     <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.0/jquery.min.js">
	</script> 
	<script src="https://cdnjs.cloudflare.com/ajax/libs/magnify/2.3.3/js/jquery.magnify.min.js">
	</script> 
	<script>
	     $(document).ready(function() {
	           $('.zoom').magnify();
	       });
	</script>

</asp:Content>
