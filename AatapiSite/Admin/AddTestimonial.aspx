<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddTestimonial.aspx.cs" Inherits="AatapiSite.Admin.AddTestimonial" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Testimonial</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">Testimonial</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>



        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div class="row">

                    <div class="card" id="DivAdd" runat="server">


                        <div class="card-body card-padding">
                            <div class="row ">
                                

                                <div class="col-lg-3 col-md-4 col-sm-6">
                                    <label>Testimonial By<span style="color: red">*</span></label>
                                    <div class="form-group fg-line">
                                        <asp:TextBox ID="txtTestimonialby" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage=" Required " ControlToValidate="txtTestimonialby"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>

                                   <div class="col-lg-3 col-md-4  col-sm-6">
                                    <div class="form-group">
                                        <label>
                                            Testimonial Type<span style="color: red">*</span>
                                        </label>
                                        <asp:DropDownList ID="DrpFileType" runat="server" class="form-control select2" OnSelectedIndexChanged="DrpFileType_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Value="0">Select Testimonial Type </asp:ListItem>
                                            <asp:ListItem Value="Message">Message</asp:ListItem>
                                            <asp:ListItem Value="Url">Url</asp:ListItem>

                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Testimonial Type " ControlToValidate="DrpFileType" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                 <div class="col-lg-3 col-md-4 col-sm-6" ID="test" runat="server">
                                    <asp:Panel ID="pic" runat="server" Style="display: none" >
                                        <label>Testimonial Comment<span style="color: red">*</span></label>
                                        <div class="form-group fg-line   ">
                                            <asp:TextBox ID="txttc" runat="server" type="text" class="form-control input-sm" ></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required " ControlToValidate="txttc"
                                            Style="color: red" ValidationGroup="CP"></asp:RequiredFieldValidator>                                        </div>
                                    </asp:Panel>
                                </div>





                                <div class="col-lg-3 col-md-4 col-sm-6 " ID="test1" runat="server" >
                                    <asp:Panel ID="url" runat="server"  Style="display: none">
                                        <asp:Label runat="server">Testimonial Url<span style="color: red">*</span></asp:Label>
                                        <div class="form-group fg-line   ">
                                            <asp:TextBox ID="txtUrl" runat="server" type="text" class="form-control input-sm" ></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtUrl"
                                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                        </div>
                                    </asp:Panel>
                                </div>
                                  <div class="col-lg-2 col-md-2 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="chkd" runat="server" Text="Is Display" class="filled-in" />
                                    </div>
                                </div>
                                <div class="col-lg-12 col-md-12 col-sm-12">
                                    <div class="form-group" style="float: right">
                                        <asp:Button ID="btnsubmit" class="btn btn-primary  " Style="margin-top: 20px" ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />
                                        <asp:label Id="lblid" runat="server" Visible="false"></asp:label>

                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                </div>



            </ContentTemplate>
               <Triggers>
                 <asp:PostBackTrigger ControlID="btnsubmit"/>
                <asp:PostBackTrigger ControlID="DrpFileType" />
                   </Triggers>
        </asp:UpdatePanel>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
