<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="PaymentFail.aspx.cs" Inherits="AatapiSite.PaymentFail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Payment Status</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Payment Status</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== PLACES CONTENT START ======-->
    <section class="contact-part pt-60 pb-60">

        <div class="container" id="printableArea">
            
            <div class="contact-form"style="padding: 30px;">
                <div class="row" style="background-color: red;">
                    <div class="col-12"style="padding: 10px 20px;">
                        <i class="fa fa-times cc37"aria-hidden="true"></i>
                        <p style="color: #fff;font-size: 15px;font-weight: 700;display: inline;margin-left: 20px;">Oops. Payment Failed. No Charges Were Made! We Are Unable To Process Your Payment, If Anykind Of Money Cut-Off Occurs From Your Bank Then You Can Contact Us At Support@Aatapiwonderland.Com Please Try Again</p>
                    </div>
                </div>
                <table class="table table-bordered table-responsive">
                    <thead>
                      <tr>
                        <th scope="col" style="background-color: #191f48;">Package</th>
                        <th scope="col" style="background-color: #191f48;">Price</th>
                        <th scope="col" style="background-color: #191f48;">No of Adults</th>
                        <th scope="col" style="background-color: #191f48;">No of Kids</th>
                        <th scope="col" style="background-color: #191f48;">Sub Total</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td class="text-center align-middle">Fast Track Package</td>
                        <td class="text-center align-middle">Adults : 1900 ₹ <br> Kids : 1300 ₹</td>
                        <td class="text-center align-middle">2</td>
                        <td class="text-center align-middle">2</td>
                        <td class="text-center align-middle">6400 ₹</td>
                      </tr>
                    </tbody>
                  </table>
                <form class="mf_form_validate ajax_submit">
                    <div class="row cc36" style="margin-top: 20px;">
                        <div class="col-md-6"><p>Transaction Number :112233445566</p></div>
                        <div class="col-md-6"><p>Name :Test</p></div>
                        <div class="col-md-6"><p>Order Number :74208352</p></div>
                        <div class="col-md-6"><p>Email :test@test.com</p></div>
                        <div class="col-md-6"><p>Paid Amount :6400.00</p></div>
                        <div class="col-md-6"><p>Phone :9784653120</p></div>
                        <div class="col-md-6"><p>Booking Date :23-02-2023</p></div>
                        <div class="col-md-6"><p>Payment Using :CCAvenue</p></div>
                        <div class="col-md-6"><p>PaymentStatus :Cancelled</p></div>
                        <div class="col-md-6"><p>Payment Type :null</p></div>
                    </div>
                </form>
                
            </div>
        </div>
        <div class="container mt-40">
            <div class="row">
                <div class="col-md-6 text-center cc41"><a href="default.aspx" class="main-btn btn-filled">Return To Home</a></div>
                <div class="col-md-6 text-center"><button type="submit" class="main-btn btn-filled" onclick="printDiv('printableArea')">Print Slip</button></div>
            </div>
        </div>
    </section>
    <section class="contact-part pt-60 pb-60">

        <div class="container" id="printableArea">
            
            <div class="contact-form"style="padding: 30px;">
                <div class="row" style="background-color: green;">
                    <div class="col-12"style="padding: 10px 20px;">
                        <i class="fa fa-check cc37" style="color:green" aria-hidden="true"></i>
                        <p style="color: #fff;font-size: 22px;font-weight: 700;display: inline-block;margin-left: 20px;">Payment Successful</p>
                    </div>
                </div>
                <table class="table table-bordered table-responsive">
                    <thead>
                      <tr>
                        <th scope="col">Package</th>
                        <th scope="col">Price</th>
                        <th scope="col">No of Adults</th>
                        <th scope="col">No of Kids</th>
                        <th scope="col">Sub Total</th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td class="text-center align-middle">Fast Track Package</td>
                        <td class="text-center align-middle">Adults : 1900 ₹ <br> Kids : 1300 ₹</td>
                        <td class="text-center align-middle">2</td>
                        <td class="text-center align-middle">2</td>
                        <td class="text-center align-middle">6400 ₹</td>
                      </tr>
                    </tbody>
                  </table>
                <form class="mf_form_validate ajax_submit">
                    <div class="row cc36" style="margin-top: 20px;">
                        <div class="col-md-6"><p>Transaction Number :112233445566</p></div>
                        <div class="col-md-6"><p>Name :Test</p></div>
                        <div class="col-md-6"><p>Order Number :74208352</p></div>
                        <div class="col-md-6"><p>Email :test@test.com</p></div>
                        <div class="col-md-6"><p>Paid Amount :6400.00</p></div>
                        <div class="col-md-6"><p>Phone :9784653120</p></div>
                        <div class="col-md-6"><p>Booking Date :23-02-2023</p></div>
                        <div class="col-md-6"><p>Payment Using :CCAvenue</p></div>
                        <div class="col-md-6"><p>PaymentStatus :Cancelled</p></div>
                        <div class="col-md-6"><p>Payment Type :null</p></div>
                    </div>
                </form>
                
            </div>
        </div>
        <div class="container mt-40">
            <div class="row">
                <div class="col-md-6 text-center"><button type="submit" class="main-btn btn-filled">Return To Home</button></div>
                <div class="col-md-6 text-center"><button type="submit" class="main-btn btn-filled" onclick="printDiv('printableArea')">Print Slip</button></div>
            </div>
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
        <script>
            function printDiv(divName) {
     var printContents = document.getElementById(divName).innerHTML;
     var originalContents = document.body.innerHTML;

     document.body.innerHTML = printContents;

     window.print();

     document.body.innerHTML = originalContents;
}
        </script>
</asp:Content>
