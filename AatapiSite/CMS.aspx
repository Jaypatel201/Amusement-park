<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="CMS.aspx.cs" Inherits="AatapiSite.CMS" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .nice-select{
            height:40px !important;
            background: #f8f8f8;
            font-size:16px;
            border:none;
            line-height: 40px!important;
        }
        .modal-dialog{
            max-width:600px !important;
        }
        .nice-select::before{
                font-weight: 500;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 id="H2Title" runat="server" class="page-title"></h2>

                <ul class="breadcrumb-nav">
                    <li><a href="Default.aspx">Home</a></li>
                    <li id="LiBreadcumb" runat="server" class="active"></li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== PLACES CONTENT START ======-->
    <section class="about-section pt-60 pb-60">
        <div class="container">

            <asp:Literal ID="ltrlContent" runat="server"></asp:Literal>


            <%-- <div class="places-details">
                <p class="cc29">Being Gujarat’s Largest Theme Park with the capability to cater millions of guests from all age groups, AATAPI Wonderland is truly a treasure cove of a massive audience base. Partner with us to capture this greatest opportunity to improve visibility of your brand in the market. We are a team of storytellers who created this mesmerizing Theme Park. We will help tell your brand's story too!</p>

                <p class="cc29">We can increase your brand's recall value by implementing fresh ideas to present your story and engage with guests of our park to create a long lasting impact in their mind when they are most receptive to it. Our park is attracting guests from all around India and abroad who spend fun time with Family & Friends in our Park the whole day. Guests from UK, USA, Germany, China and South Africa have also visited our park and gave great feedback.</p>

                <p class="cc29">We provide association opportunities for brands throughout the year. Join with us for Branding & Advertising options like Sponsoring our best Rides, Shows or Attractions, Visual marketing through hoardings at strategic locations and activity zones for interactive marketing. We can also explore Embedded Marketing to integrate your brands content into our upcoming Major attractions. </p>

                <p class="cc29">Gujarat State Fertilizer and Chemicals Ltd. has been associated with us by sponsoring our spectacular attraction, Water Laser Show. Their brand is reaching thousands of people everyday through our large audience base. Grab this advantage before your competitor does! Partner with us for your most successful brand campaign at our Theme Park.</p>

                <p class="cc29">Contact our team to partner with us for Advertising & Branding at AATAPI Wonderland.</p>

                <h3>Call us :<a href="tel:+916359603989" class="animate-charcter cc13">+91 6359603989</a> <br> Mail Us: <a href="mailto:enquiry@aatapiwonderland.com" class="animate-charcter cc13">enquiry@aatapiwonderland.com</a></h3>
            </div>--%>



          




        </div>
    </section>

    <!--====== PLACES CONTENT END ======-->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
   <%-- <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Swiper/4.3.5/js/swiper.min.js"></script>
    <script>
        function showmodalpopup() {
            $("#exampleModalCenter").modal("show");
        };
    </script>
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
        });</script>--%>
</asp:Content>
