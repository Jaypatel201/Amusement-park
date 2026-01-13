<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="ViewCart.aspx.cs" Inherits="AatapiSite.ViewCart" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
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
    <link rel="stylesheet" href="assets/css/marquee.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">View Cart</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">View Cart</li>
                </ul>
            </div>
        </div>
    </section>
    <div class="marquee">
        <div class="inner">
            <p class="text">
                <span>Driving Licence compulsory for Racer’s Edge. Adventure Activities minimum 35 Kg and Max 85*  Note: Water
                    park, Lost velley, Racer edge,Feeling flight, No limit, Rides is not operational</span>
            </p>
        </div>
    </div>
     <asp:UpdatePanel ID="updcart" runat="server" UpdateMode="Always">
        <ContentTemplate>
    <!--====== PLACES CONTENT START ======-->
    <section class="contact-part pt-30 pb-60">
        <div class="container">

            <div class="contact-form" style="padding: 30px;">
                <asp:HiddenField ID="HFBookingID" runat="server"></asp:HiddenField>
                <asp:HiddenField ID="HFBookingCode" runat="server"></asp:HiddenField>
                <asp:Repeater ID="rptrCart" runat="server" OnItemCommand="rptrCart_ItemCommand">
                    <HeaderTemplate>
                        <table class="table table-bordered table-responsive">
                            <thead>
                                <tr>
                                    <th scope="col">Package</th>
                                    <th scope="col">Price</th>
                                    <th scope="col">No of Adults/ Qty</th>
                                    <th scope="col">No of Kids/ Qty</th>
                                    <th scope="col">Sub Total</th>
                                    <th scope="col"></th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td class="text-center align-middle">
                                
                                    <b style='<%#Eval("PackageType").ToString()=="Regular"?"padding:2%;color: #fff;background:#8b001d":Eval("PackageType").ToString()=="Offer"?"padding:2%;color: #fff;background:linear-gradient(147deg, #191f48 0%, #8b001d 74%)":"padding:2%;color: #fff;background:#191f48" %>'><%#Eval("PackageType") %></b>
                                     <br />
                                <b><%#Eval("PackageName") %></b></td>
                            <td class="text-center align-middle">
                                
                                
                                <%#Eval("PackageType").ToString()=="AddOn"?Eval("PackagePricePerAdult")+" ₹":"Adults : "+Eval("PackagePricePerAdult")+" ₹" %>
                               <%#Eval("PackageType").ToString()=="AddOn"?"":"<br>Kids : "+Eval("PackagePricePerChild")+" ₹" %>
                                
                                </td>
                            <td class="text-center align-middle">
                                <div class="number">
                                    <%--<asp:LinkButton ID="LinkButton1" runat="server">LinkButton</asp:LinkButton>--%>
                                    <span class="minus">-</span>
                                    <asp:TextBox ID="txtCAdultQty" runat="server"  type="text"  Style="width: 66px; padding: 0 25px; color: #000;" value='<%#Eval("NoOfAdult") %>' onkeydown="return false" ClientIdMode="Static" autocomplete="off" onkeypress="return false" onkeyup="return false" oncopy="return false" onpaste="return false" oncut="return false"></asp:TextBox>
                                    <%--<input type="text" style="width: 66px; padding: 0 25px;" value='<%#Eval("NoOfAdult") %>' readonly="readonly" onkeydown="return false" ClientIdMode="Static" autocomplete="off" onkeypress="return false" onkeyup="return false" oncopy="return false" onpaste="return false" oncut="return false" />--%>
                                    <span class="plus">+</span>
                                    <asp:HiddenField ID="HFAdultQTY" runat="server" Value='<%#Eval("NoOfAdult") %>' />
                                    <asp:HiddenField ID="HFAdultPrice" runat="server" Value='<%#Eval("PackagePricePerAdult") %>' />
                                </div>
                            </td>
                            <td class="text-center align-middle">
                                <div class="number" style='<%#Eval("PackageType").ToString()=="AddOn"?"display:none":"" %>'>
                                    <span class="minus">-</span>
                                    <asp:TextBox ID="txtCKidQty" runat="server"  type="text"  Style="width: 66px; padding: 0 25px; color: #000;" value='<%#Eval("NoOfChild") %>' onkeydown="return false" ClientIdMode="Static" autocomplete="off" onkeypress="return false" onkeyup="return false" oncopy="return false" onpaste="return false" oncut="return false"></asp:TextBox>

                                    <%--<input type="text" style="width: 66px; padding: 0 25px;" value='<%#Eval("NoOfChild") %>' readonly="readonly" onkeydown="return false" ClientIdMode="Static" autocomplete="off" onkeypress="return false" onkeyup="return false" oncopy="return false" onpaste="return false" oncut="return false" />--%>
                                    <span class="plus">+</span>
                                    <asp:HiddenField ID="HFKidQty" runat="server" Value='<%#Eval("NoOfChild") %>' />
                                    <asp:HiddenField ID="HFKidPrice" runat="server" Value='<%#Eval("PackagePricePerChild") %>' />
                                </div>
                                <div class="number" style='<%#Eval("PackageType").ToString()!="AddOn"?"display:none;":"" %>'>
                                    <b style="color:red">Not Applicable</b>
                                    </div>
                            </td>
                            <td class="text-center align-middle"><%#Eval("PackageSubTotal") %> ₹</td>
                            <td class="text-center align-middle">
                                 <asp:LinkButton ID="lnkUpdate" runat="server" ToolTip="Update Cart" CssClass="btn btn-success" CommandArgument='<%#Eval("PackageBookingDetailId") %>' CommandName="UpdateCart"><i class="fa fa-refresh" aria-hidden="true"></i></asp:LinkButton>


                                <asp:LinkButton ID="lnkRemoveFromCart" runat="server" ToolTip="Remove Item" CssClass="btn btn-dark" CommandArgument='<%#Eval("PackageBookingDetailId") %>' CommandName="RemoveCart"><i class="fa fa-times" aria-hidden="true"></i></asp:LinkButton>
                               
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>
                </table>
                    </FooterTemplate>
                </asp:Repeater>
                <%--<table class="table table-bordered table-responsive">
                    <thead>
                      <tr>
                        <th scope="col">Package</th>
                        <th scope="col">Price</th>
                        <th scope="col">No of Adults</th>
                        <th scope="col">No of Kids</th>
                        <th scope="col">Sub Total</th>
                        <th scope="col"></th>
                      </tr>
                    </thead>
                    <tbody>
                      <tr>
                        <td class="text-center align-middle">Fast Track Package</td>
                        <td class="text-center align-middle">Adults : 1900 ₹ <br> Kids : 1300 ₹</td>
                        <td class="text-center align-middle"><div class="number">
                            <span class="minus">-</span>
                            <input type="text" style="width: 66px;padding: 0 25px;" value="0"/>
                            <span class="plus">+</span>
                        </div></td>
                        <td class="text-center align-middle"><div class="number">
                            <span class="minus">-</span>
                            <input type="text" style="width: 66px;padding: 0 25px;" value="0"/>
                            <span class="plus">+</span>
                        </div></td>
                        <td class="text-center align-middle">3200 ₹</td>
                        <td class="text-center align-middle"><a href=""><i class="fa fa-times" aria-hidden="true"></i></a></td>
                      </tr>
                    </tbody>
                </table>--%>

                <div id="DivAddon" class="addons" runat="server" style="display: none">
                    <div class="shopping-cart">
                        <!-- Title -->
                        <div class="title">
                            Add Ons
                        </div>

                        <asp:Repeater ID="rptrAddon" runat="server" OnItemDataBound="rptrAddon_ItemDataBound" OnItemCommand="rptrAddon_ItemCommand">

                            <ItemTemplate>
                                <div id="SECFull" runat="server" class="item">
                                    <div class="row w-100">
                                        <div class="col-md-2">
                                            <div class="image">
                                                <img src='<%#Eval("Image") %>' alt="" style="height: 100px;"/>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="description">
                                                <span><%#Eval("Name") %></span>
                                                <span><%#Eval("Description") %></span>
                                            </div>
                                        </div>
                                        <div class="col-md-2 pt-20" >
                                            <div class="quantity">
                                                <div class="number">
                                                    <asp:HiddenField ID="HFPID" runat="server" Value='<%#Eval("PackageId") %>' />
                                                    <asp:HiddenField ID="HFPType" runat="server" Value='<%#Eval("PackageType") %>' />
                                                    <asp:HiddenField ID="HFAdultRate" runat="server" />
                                                    <asp:HiddenField ID="HFChildRate" runat="server" />
                                                    <asp:HiddenField ID="HFPackagePriceId" runat="server" />
                                                     <asp:HiddenField ID="HFMPAdultQty" runat="server" />
                                                    <span class="minus1">-</span>
                                                    <asp:TextBox ID="txtAdultQty" runat="server" ClientIDMode="Static" CssClass="AddonQty" type="text"  Style="width: 66px; padding: 0 25px; color: #000;" value="0"></asp:TextBox>
                                                  <%--  <input type="text" style="width: 66px; padding: 0 25px;" value="0" />--%>
                                                    <span class="plus1">+</span>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-md-1">
                                            <div id="PAdultPrice" runat="server" class="total-price">₹549</div>
                                           
                                        </div>
                                         <div class="col-md-1  pt-20">
                                            <asp:LinkButton ID="lnkAddToCart" CommandArgument='<%#Eval("PackageId") %>' CssClass="btn btn-success" ToolTip="Add to cart" CommandName="AddToCart" runat="server"><i class="fa fa-plus-circle"></i></asp:LinkButton>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>

                        </asp:Repeater>
                      <%--   <div class="item">
                            <div class="row w-100">
                                <div class="col-md-2">
                                    <div class="image">
                                        <img src="assets/img/addons1.png" alt="" />
                                    </div>
                                </div>
                                <div class="col-md-7">
                                    <div class="description">
                                        <span>Swimming Pool Tube</span>
                                        <span>also known as a swimming ring, swim tube, rubber ring, water donut, floatie, inner tube,
                                            or, in the United States, a lifesaver</span>
                                    </div>
                                </div>
                                <div class="col-md-2" style="padding: 20px;">
                                    <div class="quantity">
                                        <div class="number">
                                            <span class="minus">-</span>
                                            <input type="text" style="width: 66px;padding: 0 25px;" value="0" />
                                            <span class="plus">+</span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-1">
                                    <div class="total-price">₹549</div>
                                </div>
                
                            </div>
                        </div>
                        <div class="item">
                            <div class="row w-100">
                                <div class="col-md-2">
                                    <div class="image">
                                        <img src="assets/img/addons2.png" alt="" />
                                    </div>
                                </div>
                                <div class="col-md-7">
                                    <div class="description">
                                        <span>Pool Goggles</span>
                                        <span>Goggles Can Protect Your Eyes</span>
                                    </div>
                                </div>
                                <div class="col-md-2" style="padding: 20px;">
                                    <div class="quantity">
                                        <div class="number">
                                            <span class="minus">-</span>
                                            <input type="text" style="width: 66px;padding: 0 25px;" value="0" />
                                            <span class="plus">+</span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-1">
                                    <div class="total-price">₹549</div>
                                </div>
                
                            </div>
                        </div>
                        <div class="item">
                            <div class="row w-100">
                                <div class="col-md-2">
                                    <div class="image">
                                        <img src="assets/img/addons3.png" alt="" />
                                    </div>
                                </div>
                                <div class="col-md-7">
                                    <div class="description">
                                        <span>Pool Life Jackets</span>
                                        <span>When and Where to Wear a Life Jacket. For everyone: Around cold water and ice</span>
                                    </div>
                                </div>
                                <div class="col-md-2" style="padding: 20px;">
                                    <div class="quantity">
                                        <div class="number">
                                            <span class="minus">-</span>
                                            <input type="text" style="width: 66px;padding: 0 25px;" value="0" />
                                            <span class="plus">+</span>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-1">
                                    <div class="total-price">₹549</div>
                                </div>
                
                            </div>
                        </div>--%>
                    </div>
                </div>

                <div class="mf_form_validate">
                    <div class="row" style="margin-top: 20px;">
                        <div class="col-md-6" style="padding-bottom: 22px;">
                            <p id="H2BookingDate" runat="server" class="cc35">Booking Date : 23-02-2023</p>
                            <asp:HiddenField ID="HFBookingDate" runat="server"></asp:HiddenField>
                        </div>
                        <div class="col-md-6" style="padding-bottom: 22px;">
                            <p id="PTotalPayable" runat="server" class="cc35">Total Payable Amount : 3200 ₹</p>
                            <asp:HiddenField ID="HFTotalPayable" runat="server" />
                        </div>
                        <div class="col-md-6">
                            <div class="input-group mb-30">
                                <span class="icon"><i class="far fa-user"></i></span>
                                <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" Display="Dynamic" ValidationGroup="Checkout" ErrorMessage="Required !" Style="color: red"></asp:RequiredFieldValidator>

                                <asp:TextBox ID="txtName" runat="server" type="text" ClientIDMode="Static" placeholder="Enter Full Name"></asp:TextBox>

                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="input-group mb-30">
                                <span class="icon"><i class="far fa-envelope"></i></span>
                              <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic" ValidationGroup="Checkout" ErrorMessage="Invalid Email !" Style="color: red"></asp:RegularExpressionValidator>
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtEmail" Display="Dynamic" ValidationGroup="Checkout" ErrorMessage="Required !" Style="color: red"></asp:RequiredFieldValidator>

                                                                    <asp:TextBox ID="txtEmail" runat="server" type="email" ClientIDMode="Static"  placeholder="Enter Email"></asp:TextBox>

                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="input-group mb-30">
                                <span class="icon"><i class="far fa-phone"></i></span>
                                <asp:RegularExpressionValidator ID="REM" runat="server" ValidationExpression="^[0-9]{10}$" ControlToValidate="txtMobile" Display="Dynamic" ValidationGroup="Checkout" ErrorMessage="Invalid Mobile (10 Digits Allowed) !" Style="color: red"></asp:RegularExpressionValidator>
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtMobile" Display="Dynamic" ValidationGroup="Checkout" ErrorMessage="Required !" Style="color: red"></asp:RequiredFieldValidator>

                                                                    <asp:TextBox ID="txtMobile" runat="server" type="text" ClientIDMode="Static"  placeholder="Enter 10 Digit Mobile No"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="input-group mb-30">
                                <span class="icon"><i class="far fa-book"></i></span>
                                  <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtbirthDate" ValidationGroup="Checkout" ErrorMessage="Required !" Style="color: red" Display="Dynamic"></asp:RequiredFieldValidator>

                                                                    <asp:TextBox ID="txtbirthDate" onKeyDown="return false;"  ClientIDMode="Static" autocomplete="off" oncopy="return false"  onpaste="return false" oncut="return false" runat="server" type="text" CssClass="textbox-n"  placeholder="Enter Birth Date"></asp:TextBox>
                                                                    <cc1:CalendarExtender ID="CalendarExtender1" PopupButtonID="imgPopup" runat="server" ClientIDMode="Static" TargetControlID="txtbirthDate" Format="dd-MM-yyyy"></cc1:CalendarExtender>
                                <%--<input placeholder="Birth Date" class="textbox-n" type="text" onfocus="(this.type='date')" id="date" />--%>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="input-group mb-30">
                                 <asp:RadioButtonList ID="RBPayUsing" runat="server" type="radio" TabIndex="5"  RepeatColumns="2" RepeatDirection="Horizontal" style="height: 21px; width: 7%; margin-left: 10px; margin-top: 6px;">
                                                            <asp:ListItem Selected="True" Text="CCAvenue" Value="1"></asp:ListItem>
                                                        </asp:RadioButtonList>
                              <%--  <input type="radio" checked style="height: 21px; width: 7%; margin-left: 10px; margin-top: 6px;">
                                <span style="font-size: 20px;">Pay With CCAvenue</span>--%>
                            </div>
                        </div>
                        <div class="col-md-6 text-md-right">
                             <asp:Button ID="btnCheckout" runat="server" TabIndex="6" class="main-btn btn-filled" Text="Proceed to Checkout" ValidationGroup="Checkout" OnClick="btnCheckout_Click" />

                            <%--<a href="PaymentFail.aspx" class="main-btn btn-filled">Proceed To Checkout</a>--%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
     </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="rptrCart" />
            <asp:PostBackTrigger ControlID="rptrAddon" />
            <asp:PostBackTrigger ControlID="btnCheckout" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Swiper/4.3.5/js/swiper.min.js"></script>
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
        $('.minus-btn').on('click', function (e) {
            e.preventDefault();
            var $this = $(this);
            var $input = $this.closest('div').find('input');
            var value = parseInt($input.val());

            if (value > 1) {
                value = value - 1;
            } else {
                value = 0;
            }

            $input.val(value);

        });

        $('.plus-btn').on('click', function (e) {
            e.preventDefault();
            var $this = $(this);
            var $input = $this.closest('div').find('input');
            var value = parseInt($input.val());

            if (value < 100) {
                value = value + 1;
            } else {
                value = 100;
            }

            $input.val(value);
        });

        $('.minus1').on('click', function (e) {
            debugger;
            e.preventDefault();
            var $this = $(this);
            var $input = $this.closest('div').find('.AddonQty');
            var value = parseInt($input.val());

            if (value > 1) {
                value = value - 1;
            } else {
                value = 0;
            }

            $input.val(value);

        });

        $('.plus1').on('click', function (e) {debugger;
            e.preventDefault();
            var $this = $(this);
            var $input = $this.closest('div').find('.AddonQty');
            var value = parseInt($input.val());

            if (value < 100) {
                value = value + 1;
            } else {
                value = 100;
            }

            $input.val(value);
        });

        $('.like-btn').on('click', function () {
            $(this).toggleClass('is-active');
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
                     $('.minus1').on('click', function (e) {
            debugger;
            e.preventDefault();
            var $this = $(this);
            var $input = $this.closest('div').find('.AddonQty');
            var value = parseInt($input.val());

            if (value > 1) {
                value = value - 1;
            } else {
                value = 0;
            }

            $input.val(value);

        });

        $('.plus1').on('click', function (e) {debugger;
            e.preventDefault();
            var $this = $(this);
            var $input = $this.closest('div').find('.AddonQty');
            var value = parseInt($input.val());

            if (value < 100) {
                value = value + 1;
            } else {
                value = 100;
            }

            $input.val(value);
        });
                }
            });
        };
    </script>
</asp:Content>
