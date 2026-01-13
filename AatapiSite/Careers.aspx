<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="Careers.aspx.cs" Inherits="AatapiSite.Careers" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Career</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Career</li>
                </ul>
            </div>
        </div>
    </section>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>

       
      <section class="contact-part pt-115 pb-115">
        <div class="container">
            <asp:Literal ID="ltrlContent" runat="server"></asp:Literal>
            <asp:Repeater ID="rptrCareer" runat="server" OnItemCommand="rptrCareer_ItemCommand">
                <ItemTemplate>
                     <div class="places-details mb-20">
                <div class="title-wrap mb-10 d-flex align-items-center justify-content-between">
                    <div class="title">
                        <h2 class="animate-charcter" style="font-size: 20px; font-weight: 800;"><%# Container.ItemIndex+1 %>. <%# Eval("Title") %></h2>
                    </div>
                </div>


                <p class="cc40">Job Summary:</p>
                <p class="cc29">
                 <%# Eval("Sortdescription") %>
                </p>
                <p class="cc40">Required Basic Qualifications:</p>
                <p class="cc29">
                     <%# Eval("RequiredBasicQualifications") %>
                </p>
                <div class="text-right">
                    <asp:LinkButton ID="lnkApply" CommandName="Apply" CommandArgument='<%# Eval("CareerId") %>' runat="server" class="blog-slider__button" >Apply</asp:LinkButton>
                   <%-- <a href="#" class="blog-slider__button" data-toggle="modal" data-target="#exampleModalCenter">Apply</a>--%>
                </div>
            </div>
                </ItemTemplate>
            </asp:Repeater>
           
        
            <h3 style="font-size: 27px;">Want to join our team in bringing fun &amp; joy to thousands of families every day?
    Write to us on how you can help our organisation serve guests better and send your Resume/CV to <a
        href="mailto:hr@arvedajwa.com" class="animate-charcter cc13">hr@arvedajwa.com</a></h3>













            <!-- Modal -->
            <div class="modal fade" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
                <div class="modal-dialog modal-dialog-centered modal-lg" role="document">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="exampleModalLongTitle">Careers</h5>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <div class="contact-form"style="padding: 15px;">
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="input-group mb-30"> <label style="font-weight:bold;color:black">Full Name</label>
                                            <span class="icon"><i class="far fa-user"></i></span>
                                            <asp:TextBox ID="txtName" runat="server" placeholder="Your full name"></asp:TextBox>
                                            <%--<input type="text" name="name" placeholder="Your full name">--%>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="input-group mb-30"> <label style="font-weight:bold;color:black">Email</label>
                                            <span class="icon"><i class="far fa-envelope"></i></span>
                                             <asp:TextBox ID="txtEmail" runat="server" placeholder="Your Email"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6"> <label style="font-weight:bold;color:black">Mobile</label>
                                        <div class="input-group mb-30">
                                            <span class="icon"><i class="far fa-phone"></i></span>
                                           <asp:TextBox ID="txtMobile" runat="server" placeholder="Your 10 Digit Mobile"></asp:TextBox>
                                        </div>
                                    </div>
                                   
                                    <div class="col-md-6">
                                        <label style="font-weight:bold;color:black">Upload Resume</label>
                                        <div class="input-group mb-30">
                                            <span class="icon"><i class="fa fa-file-alt"></i></span>
                                            <asp:FileUpload ID="FUResume" runat="server" style="padding-top: 4px;"/>
                                            <%--<input type="file" id="myfile" name="myfile" style="padding-top: 4px;">--%>
                                        </div>
                                    </div>
                                    <!-- <div class="col-md-6">
            <div class="input-group mb-30">
                <span class="icon"><i class="far fa-book"></i></span>
                <input type="text" name="subject" placeholder="Select Subject">
            </div>
        </div> -->
                                    <%--<div class="col-12">
                                        <div class="input-group textarea mb-30">
                                            <span class="icon"><i class="far fa-pen"></i></span>
                                            <textarea placeholder="Enter messages"></textarea>
                                        </div>
                                    </div>--%>
                                    <div class="col-12 text-center">
                                        <asp:HiddenField ID="HFPositionID" runat="server" />
                                        <button id="btnSubmit" runat="server" class="main-btn btn-filled" onserverclick="btnSubmit_ServerClick">Submit</button>
                                        
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </section>
             </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="rptrCareer" EventName="ItemCommand"/>
             <asp:PostBackTrigger ControlID="btnSubmit"/>
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
     <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Swiper/4.3.5/js/swiper.min.js"></script>
    <script>
        function ShowModal() {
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
        });</script>


    
    <script>
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                     function ShowModal() {
            $("#exampleModalCenter").modal("show");
        };
                    var swiper = new Swiper('.blog-slider', {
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
        });
                }
            });
        }
    </script>
</asp:Content>
