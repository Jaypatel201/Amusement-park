<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddVideoGallery.aspx.cs" Inherits="AatapiSite.Admin.AddVideoGallery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Video Gallery</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">Video Gallery</li>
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
                                <label>Video Title <span style="color: red">*</span></label>
                                <div class="form-group fg-line ">
                                    <asp:TextBox ID="txtTitle" runat="server" type="text" class="form-control input-sm"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required " ControlToValidate="txtTitle"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>Youtube Video URL<span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="TextUrl" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor" placeholder="https://youtu.be/YMGKuUH35kA"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage=" Required" ControlToValidate="TextUrl"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="TextUrl"
                                        ErrorMessage="Please enter Valid URL" ForeColor="Red" ValidationExpression="http(s)?://([\w-]+\.)+[\w-]+(/[\w- ./?%&=]*)?">  
                                    </asp:RegularExpressionValidator>

                                </div>
                            </div>

                              <div class="col-lg-2 col-md-2 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="chkd" runat="server" Text="Is Display" class="filled-in" />
                                    </div>
                                </div>
                            <div class="col-lg-12 col-md-12 col-sm-12">
                                <div style="float: right">
                                    <asp:Button ID="Button1" class="btn btn-primary  " Style="margin-top: 20px" ValidationGroup="CP" runat="server" Text="Submit" OnClick="Button1_Click" />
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
