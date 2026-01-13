<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddSocialIcon.aspx.cs" Inherits="AatapiSite.Admin.AddSocialIcon" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Social Icon </h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Admin Setup</li>
                                <li class="breadcrumb-item active" aria-current="page">Add Social Icon</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>

        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>

                <div class="card" id="DivAdd" runat="server">


                    <div class="card-body card-padding">
                        <div class="row">
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>Icon Name <span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtName" runat="server" type="text" class="form-control input-sm" placeholder="ex: Icon Name Here"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required " ControlToValidate="txtName"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>Icon Class <span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtClass" runat="server" type="text" class="form-control input-sm" placeholder="ex: fab fa-youtube"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required " ControlToValidate="txtClass"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>Icon URL<span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="TextUrl" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor" placeholder="https://XYZ/YMGKuUH35kA"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage=" Required " ControlToValidate="TextUrl"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                   <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="TextUrl"
                                        ErrorMessage="Please enter Valid URL" ForeColor="Red" ValidationExpression="http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?">  
                                    </asp:RegularExpressionValidator>--%>

                                </div>
                            </div>
                               <div class="col-lg-2 col-md-4 col-sm-6">
                            <div class="form-group without-lable-checkbox ">
                                <asp:CheckBox ID="ts3" runat="server" Text="Is Display" class="filled-in" />
                            </div>
                        </div>
                            <div class="col-lg-12 col-md-12 col-sm-6">
                                <div class="form-group" style="float: right">
                                    <asp:Button ID="Button1" class="btn btn-primary  " Style="margin-top: 20px" ValidationGroup="CP" runat="server" Text="Submit" OnClick="Button1_Click"  />
                                    <asp:Label ID="lblId" runat="server" Visible="false"></asp:Label>

                                </div>

                            </div>

                        </div>

                    </div>
                </div>




            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="Button1" />

            </Triggers>

        </asp:UpdatePanel>
    </div>


</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
