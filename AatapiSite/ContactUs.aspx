<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="ContactUs.aspx.cs" Inherits="AatapiSite.ContactUs" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Reach Us</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Reach Us</li>
                </ul>
            </div>
        </div>
    </section>
      <section class="contact-part pt-115 pb-115">
        <div class="container">
            <asp:Literal ID="ltrlContent" runat="server"></asp:Literal>
            <!-- Contact Info -->
            <!--<div class="contact-info">
                <div class="row justify-content-center">
                    <div class="col-lg-4 col-sm-6 col-10">
                        <div class="info-box" style="min-height: 176px;">
                            <div class="icon">
                                <i class="flaticon-location"></i>
                            </div>
                            <div class="desc">
                                <h4>Office Address</h4>
                                <p style="color: #191f48;;">Ajwa Garden, Rayan Talavdi, Village, Vadodara, Gujarat 391510</p>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-4 col-sm-6 col-10">
                        <div class="info-box" style="min-height: 176px;">
                            <div class="icon">
                                <i class="flaticon-phone-call"></i>
                            </div>
                            <div class="desc">
                                <h4>Phone Number</h4>
                                <a href="tel:+916359603989">+91 6359603989</a>
                                <a href="tel:+916359603989">+91 6359603989</a>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-4 col-sm-6 col-10">
                        <div class="info-box" style="min-height: 176px;">
                            <div class="icon">
                                <i class="flaticon-mail"></i>
                            </div>
                            <div class="desc">
                                <h4>Email Address</h4>
                                <a href = "mailto:enquiry@aatapiwonderland.com">enquiry@aatapiwonderland.com</a>
                                <a href = "mailto:support@aatapiwonderland.com">support@aatapiwonderland.com</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>-->
            <!-- Contact Mapts -->
            <!--<iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d5689.882964340187!2d73.38638907878439!3d22.375041773464833!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x395fd75cf75f4789%3A0x2ed1ac0ca895688f!2sAATAPI%20WONDERLAND!5e0!3m2!1sen!2sin!4v1676351782644!5m2!1sen!2sin" width="100%" height="450" style="border:0;-webkit-box-shadow: 0px 0px 19px -3px rgba(0,0,0,0.65);
            -moz-box-shadow: 0px 0px 19px -3px rgba(0,0,0,0.65);
            box-shadow: 0px 0px 19px -3px rgba(0,0,0,0.65);
            " allowfullscreen="" loading="lazy" referrerpolicy="no-referrer-when-downgrade"></iframe>-->
            <!-- Contact Form -->
            <div class="contact-form">
                <div class="mf_form_validate ajax_submit">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="input-group mb-30">
                                <span class="icon"><i class="far fa-user"></i></span>
                                <asp:TextBox ID="txtName" runat="server" type="text" placeholder="Your full name"></asp:TextBox>
                                

                            </div>
                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ValidationGroup="CD" ControlToValidate="txtName" ErrorMessage="Name required" Style="color: red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-md-6">
                            <div class="input-group mb-30">
                                <span class="icon"><i class="far fa-envelope"></i></span>
                                <asp:TextBox ID="txtEmail" runat="server" type="email" placeholder="Enter email address"></asp:TextBox>
                                 <asp:TextBox ID="txtEmail1" runat="server" type="email" style="display:none"></asp:TextBox>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ValidationGroup="CD" ControlToValidate="txtEmail" ErrorMessage="Email required" Style="color: red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                       
                        <div class="col-12">
                            <div class="input-group textarea mb-30">
                                <span class="icon"><i class="far fa-pen"></i></span>
                                <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" placeholder="Enter messages"></asp:TextBox>
                               
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ValidationGroup="CD" ControlToValidate="txtMessage" ErrorMessage="Message required" Style="color: red" Display="Dynamic"></asp:RequiredFieldValidator>
                        </div>
                        <div class="col-12 text-center">
                            <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" type="button" class="main-btn btn-filled" Text="Submit" ValidationGroup="CD" />
                           
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
