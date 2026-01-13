<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="PaymentResponse.aspx.cs" Inherits="AatapiSite.PaymentResponse" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
      <style>
        span {
            cursor: pointer;
        }

        .number {
            margin: 0px;
        }

        .minus, .plus {
            width: 28px;
            height: 28px;
            background: #f2f2f2;
            border-radius: 4px;
            padding: 0 0;
            border: 1px solid #ddd;
            display: inline-block;
            vertical-align: middle;
            text-align: center;
        }
    </style>
    <style>
        .addons .shopping-cart {
            width: 100%;
            height: 100%;
            background: #FFFFFF;
            box-shadow: 1px 2px 3px 0px rgba(0,0,0,0.10);
            border-radius: 6px;
            border: 1px solid;
            display: flex;
            flex-direction: column;
        }

        .addons .title {
            height: 60px;
            border-bottom: 1px solid #E1E8EE;
            padding: 20px 30px;
            color: #ffffff;
            font-size: 18px;
            font-weight: 400;
            background-color: #191f48;
        }

        .addons .item {
           padding: 6px 15px;
    height: 100%;
    display: flex;
        }

            .addons .item:nth-child(3) {
                border-top: 1px solid #E1E8EE;
                border-bottom: 1px solid #E1E8EE;
            }

        /* Buttons -  Delete and Like */
        .addons .buttons {
            position: relative;
            padding-top: 30px;
            margin-right: 60px;
        }

        .addons .delete-btn {
            display: inline-block;
            cursor: pointer;
            width: 18px;
            height: 17px;
            background: url("https://designmodo.com/demo/shopping-cart/delete-icn.svg") no-repeat center;
            margin-right: 20px;
        }

        .addons .like-btn {
            position: absolute;
            top: 9px;
            left: 15px;
            display: inline-block;
            background: url('https://designmodo.com/demo/shopping-cart/twitter-heart.png');
            width: 60px;
            height: 60px;
            background-size: 2900%;
            background-repeat: no-repeat;
            cursor: pointer;
        }

        .addons .is-active {
            animation-name: animate;
            animation-duration: .8s;
            animation-iteration-count: 1;
            animation-timing-function: steps(28);
            animation-fill-mode: forwards;
        }

        @keyframes animate {
            0% {
                background-position: left;
            }

            50% {
                background-position: right;
            }

            100% {
                background-position: right;
            }
        }

        /* Product Image */
        .addons .image {
            /* margin-right: 50px; */
        }

        /* Product Description */
        .addons .description {
            /* padding-top: 10px;
          margin-right: 60px;
          width: 115px; */
        }

            .addons .description span {
                display: block;
                font-size: 14px;
                color: #43484D;
                font-weight: 400;
            }

                .addons .description span:first-child {
                    font-size: 17px;
                    font-weight: 800;
                }

                .addons .description span:last-child {
                    font-weight: 400;
                    font-size: 15px;
                    color: #181816;
                }

        /* Product Quantity */
        .addons .quantity {
            /* padding-top: 20px;
          margin-right: 60px; */
        }

            .addons .quantity input {
                -webkit-appearance: none;
                border: none;
                text-align: center;
                width: 32px;
                font-size: 16px;
                color: #000;
                font-weight: 300;
            }

        .addons button[class*=btn] {
            width: 30px;
            height: 30px;
            background-color: #E1E8EE;
            border-radius: 6px;
            border: none;
            cursor: pointer;
        }

        .addons .minus-btn img {
            margin-bottom: 3px;
        }

        .addons .plus-btn img {
            margin-top: 2px;
        }

        .addons button:focus,
        .addons input:focus {
            outline: 0;
        }

        /* Total Price */
        .addons .total-price {
            padding-top: 27px;
            text-align: center;
            font-size: 16px;
            color: #000;
            font-weight: 500;
        }

        /* Responsive */
        @media (max-width: 800px) {
            .addons .shopping-cart {
                width: 100%;
                height: auto;
                overflow: hidden;
            }

            .addons .item {
                height: auto;
                flex-wrap: wrap;
                justify-content: center;
            }

            .addons .image img {
                width: 50%;
            }

            .addons .image,
            .addons .quantity,
            .addons .description {
                width: 100%;
                text-align: center;
                margin: 6px 0;
            }

            .addons .buttons {
                margin-right: 20px;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Payment Status</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="index.html">Home</a></li>
                    <li class="active">Payment Status</li>
                </ul>
            </div>
        </div>
    </section>
     <div class="container" id="printableArea">
            
          <div class="contact-form"style="padding: 30px;">
              <div class="row" style="background-color: green;display:none" id="DivSuccess" runat="server">
                    <div class="col-12"style="padding: 10px 20px;">
                        <i class="fa fa-check cc37" style="color:green" aria-hidden="true"></i>
                        <h6 style="color: #fff;font-size: 22px;font-weight: 700;display: inline-block;margin-left: 20px;">Payment Successful</h6>
                         <p style="color: #fff;font-size: 15px;font-weight: 700;display: inline;margin-left: 20px;">
                           Email Sent to your given email id with Payment Details
                        </p>
                    </div>
                </div>
                <div class="row" style="background-color: red;display:none" id="DivError" runat="server">
                    <div class="col-12"style="padding: 10px 20px;">
                        <i class="fa fa-times cc37"aria-hidden="true"></i>
                        <h6 style="color: #fff;font-size: 15px;font-weight: 700;display: inline;margin-left: 20px;" id="DivMainTitle" runat="server">
                            Oops. Payment Failed. No Charges Were Made! We Are Unable To Process Your Payment, 
                            If Anykind Of Money Cut-Off Occurs From Your Bank Then You Can Contact Us At Support@Aatapiwonderland Com. Please Try Again

                        </h6>
                         <p style="color: #fff;font-size: 15px;font-weight: 700;display: inline;margin-left: 20px;" id="DivSubTitle" runat="server">
                            Oops. Payment Failed. No Charges Were Made! We Are Unable To Process Your Payment, 
                            If Anykind Of Money Cut-Off Occurs From Your Bank Then You Can Contact Us At Support@Aatapiwonderland Com. Please Try Again

                        </p>
                   
                        
                    </div>
                </div>
                <table class="table table-bordered table-responsive">
                    <thead>
                      <tr>
                        <th class="Heds" scope="col" style="background-color: #191f48;">Package</th>
                        <th class="Heds" scope="col" style="background-color: #191f48;">Price</th>
                        <th class="Heds" scope="col" style="background-color: #191f48;">No of Adults</th>
                        <th class="Heds" scope="col" style="background-color: #191f48;">No of Kids</th>
                        <th class="Heds" scope="col" style="background-color: #191f48;">Sub Total</th>
                      </tr>
                    </thead>
                    <tbody>
                         <asp:Repeater ID="rptrCart" runat="server">
                                                                <ItemTemplate>
                      <tr>
                        <td class="text-center align-middle"><%#Eval("PackageName") %></td>
                        <td class="text-center align-middle">
                             <%#Eval("PackageType").ToString()=="AddOn"?Eval("PackagePricePerAdult")+" ₹":"Adults : "+Eval("PackagePricePerAdult")+" ₹" %>
                               <%#Eval("PackageType").ToString()=="AddOn"?"":"<br>Kids : "+Eval("PackagePricePerChild")+" ₹" %>
                            <%--Adults : 1900 ₹ <br> Kids : 1300 ₹--%>

                        </td>
                        <td class="text-center align-middle"><%#Eval("NoOfAdult") %></td>
                        <td class="text-center align-middle"><%#Eval("PackageType").ToString()=="AddOn"?"-":Eval("NoOfChild") %></td>
                        <td class="text-center align-middle"><%#Eval("PackageSubTotal")+" ₹" %></td>
                      </tr>
                            </ItemTemplate>
                                                            </asp:Repeater>
                    </tbody>
                  </table>
                <div class="mf_form_validate ajax_submit">
                    <div class="row cc36" style="margin-top: 20px;">
                        <div class="col-md-6"><p>Transaction Number : <asp:Label ID="lblTxtid" runat="server" ></asp:Label></p></div>
                        <div class="col-md-6"><p>Name : <asp:Label ID="lblName" runat="server" style="text-transform:capitalize"></asp:Label></p></div>
                        <div class="col-md-6"><p>Order Number : <asp:Label ID="lblOrderNo" runat="server"></asp:Label></p></div>
                        <div class="col-md-6"><p>Email : <asp:Label ID="lblEmail" runat="server"></asp:Label></p></div>
                        <div class="col-md-6"><p>Paid Amount : <asp:Label ID="lblAmount" runat="server"></asp:Label></p></div>
                        <div class="col-md-6"><p>Phone : <asp:Label ID="lblPhone" runat="server"></asp:Label></p></div>
                        <div class="col-md-6"><p>Booking Date : <asp:Label ID="lblBookingDate" runat="server"></asp:Label></p></div>
                        <div class="col-md-6"><p>Payment Using : <asp:Label ID="lblPaymentFrom" runat="server"></asp:Label></p></div>
                        <div class="col-md-6"><p>PaymentStatus : <asp:Label ID="lblPaymentStatus" runat="server"></asp:Label></p></div>
                        <div class="col-md-6"><p>Payment Type : <asp:Label ID="lblPaymentType" runat="server"></asp:Label></p></div>
                    </div>
                </div>
                
            </div>
        </div>
     <section class="contact-part pt-60 pb-60">
        <div class="container mt-40">
            <div class="row">
                <div class="col-md-6 text-center"><a href="Default.aspx" class="main-btn btn-filled">Return To Home</a></div>
                <div class="col-md-6 text-center"><button type="submit" class="main-btn btn-filled" onclick="printDiv('printableArea')">Print Slip</button></div>
            </div>
        </div>
          </section>
      <div >
                <asp:Panel ID="pnlMail" runat="server" style="display: none; margin-bottom: 20px">
                    <table width="100%">
                        <tr>
                            <td style="font-family: Arial; font-size: 15px; color: #055A96; text-decoration: none; line-height: 25px; font-weight: bold; padding-top: 10px;">Booked Packages
                            </td>
                        </tr>
                        <tr>
                            <td style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; line-height: 25px; padding-top: 10px;">
                                <table width="900px" style="    border: 1px solid;">
                                                        <thead>
                                                            <tr>
                                                                <th align="center" width="200px" style="background-color: #26b4d7;color:white">Package </th>
                                                                <th align="center" width="200px" style="background-color: #26b4d7;color:white">Price</th>
                                                                <th align="center" width="200px" style="background-color: #26b4d7;color:white">No of Adults</th>
                                                                <th align="center" width="100px" style="background-color: #26b4d7;color:white">No of Kids</th>
                                                                <th align="center" width="100px" style="background-color: #26b4d7;color:white">Sub Total</th>
                                                               
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            <asp:Repeater ID="rptrMailCart" runat="server">
                                                                <ItemTemplate>
                                                                   
                                                            <tr >
                                                                <td align="center" width="200px">
                                                                   <%-- <div class="media_part">
                                                                        <div class="pic">  
                                                                       <img id="ImgBind"  runat="server" ClientIDMode="Static" width="120" height="120"  class="attachment-90x90" />

                                                                        </div>
                                                                    </div>--%>
                                                                    <a href="#" id="AnchorPackageTitle" runat="server" ClientIDMode="Static"><%#Eval("PackageName") %> </a>
                                                                   
                                                                </td>
                                                                <td align="center" width="200px">
                                                                    <span id="SpanPricePerUser" runat="server" ClientIDMode="Static" class="amount">
                                                                       <%#Eval("PackageType").ToString()=="AddOn"?Eval("PackagePricePerAdult")+" ₹":"Adults : "+Eval("PackagePricePerAdult")+" ₹" %> </span><br />
                                                                    <span id="Span1" runat="server" ClientIDMode="Static" class="amount" style='<%#Eval("PackageType").ToString()=="AddOn"?"display:none":"" %>'>
                                                                        <%#"Kids : "+Eval("PackagePricePerAdult")+ " ₹"%></span> 
                                                                   
                                                                </td>
                                                                <td align="center" width="200px">
                                                                    <div class="quantity">
                                                                        
                                                                      <span id="txtNoOfGuest" runat="server" ClientIDMode="Static" class="amount"><%#Eval("NoOfAdult")%></span> 
                                                                    </div>
                                                                </td>
                                                                 <td align="center" width="150px">
                                                                    <div class="quantity">
                                                                        
                                                                      <span id="Span2" runat="server" ClientIDMode="Static" class="amount"><%#Eval("PackageType").ToString()=="AddOn"?"-":Eval("NoOfChild") %></span> 
                                                                    </div>
                                                                </td>
                                                                <td align="center" width="150px">
                                                                    <span id="SpanSubTotalAmount" ClientIDMode="Static" runat="server" class="amount"><%#Eval("PackageSubTotal")+" ₹" %></span> </td>
                                                             
                                                            </tr>
                                                                      </ItemTemplate>
                                                            </asp:Repeater>
                                                        </tbody>
                                                    </table>
                            </td>
                        </tr>
                        <tr>
                            <td style="font-family: Arial; font-size: 15px; color: #055A96; text-decoration: none; line-height: 25px; font-weight: bold; padding-top: 10px;">Booking Information
                            </td>
                        </tr>
                        <tr>
                            <td style="font-family: Arial; font-size: 12px; color: #000000; text-decoration: none; padding-top: 10px;">
                                <table width="900px" style="    border: 1px solid;">
                                    <tr >
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Name</b> : <asp:Label ID="lblMName" runat="server" Text=""></asp:Label>
                                        </td>
                                        <td align="left" valign="middle" width="100px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;">
                                        </td>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Email</b> :   <asp:Label ID="lblMEmail" runat="server" Text=""></asp:Label>
                                            
                                        </td>
                                    </tr>
                                   
                                    <tr>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Contact No</b> :  <asp:Label ID="lblMContactNo" runat="server" Text=""></asp:Label>
                                        </td>
                                        <td align="left" valign="middle" width="100px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;">
                                        </td>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Order Number</b> :    <asp:Label ID="lblMOrderNumber" runat="server" Text=""></asp:Label>
                                           
                                        </td>
                                    </tr>
                                   
                                    <tr>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Transaction Number</b> :  <asp:Label ID="lblMTransactionNumber" runat="server" Text=""></asp:Label>
                                        </td>
                                        <td align="left" valign="middle" width="100px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;">
                                        </td>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Paid Amount</b> :    <asp:Label ID="lblMPaidAmount" runat="server" Text=""></asp:Label>
                                           
                                        </td>
                                    </tr>
                                   
                                    <tr>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Payment Status</b> :  <asp:Label ID="lblMPaymentStatus" runat="server" Text=""></asp:Label>
                                        </td>
                                        <td align="left" valign="middle" width="100px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;">
                                        </td>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Booking Date</b> :   <asp:Label ID="lblMBookingDate" runat="server" Text=""></asp:Label>
                                           
                                        </td>
                                    </tr>
                                  
                                    <tr>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Payment using</b> :   <asp:Label ID="lblMPaymentUsing" runat="server" Text=""></asp:Label>
                                        </td>
                                        <td align="left" valign="middle" width="100px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;">
                                        </td>
                                        <td align="left" valign="middle" width="400px" style="font-family: Arial; font-size: 13px; color: #000000; text-decoration: none; height: 25px;"><b>Payment Type</b> : <asp:Label ID="lblMPaymentType" runat="server" Text=""></asp:Label>
                                          
                                        </td>
                                    </tr>
                                   
                                </table>
                            </td>
                        </tr>
                       
                    </table>
                </asp:Panel>
            </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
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
