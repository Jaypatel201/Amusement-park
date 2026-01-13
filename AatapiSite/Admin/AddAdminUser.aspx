<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddAdminUser.aspx.cs" Inherits="AatapiSite.Admin.AddAdminUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Admin User</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Admin Setup</li>
                                <li class="breadcrumb-item active" aria-current="page">Admin User </li>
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
                                <div class="form-group">
                                    <label>
                                        Select Department<span style="color: red">*</span>
                                    </label>
                                    <asp:DropDownList ID="DrpDp" runat="server" class="form-control select2" >
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Department" ControlToValidate="DrpDp" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                </div>

                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-6">
                                <label>Name<span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtName" runat="server" type="text" placeholder="ex: Name here"  class="form-control input-sm"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required " ControlToValidate="txtName"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-6">
                                <label>Email<span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtEmail" runat="server" type="text" placeholder="ex: email@email.com"  class="form-control input-sm"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required " ControlToValidate="txtEmail"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Style="color:red" Display="Dynamic" ValidationGroup="CP"
                                        ErrorMessage="InValid Email" ControlToValidate="txtEmail"
                                        ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-6">
                                <label>Mobile<span style="color: red">*</span></label>
                                <div class="form-group fg-line numlimit">
                                    <asp:TextBox ID="txtMobile" runat="server" type="text" placeholder="ex: 9874587891"  class="form-control input-sm"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required " ControlToValidate="txtMobile"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                     <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Style="color:red" Display="Dynamic" ValidationGroup="CP"
                                        ErrorMessage="10 digit" ControlToValidate="txtMobile"
                                        ValidationExpression="^([0-9]{10})$"></asp:RegularExpressionValidator>

                                </div>
                            </div>

                            <div class="col-lg-3 col-md-4 col-sm-6">
                                <label>UUID<span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtUUID" runat="server" type="text" class="form-control input-sm" ReadOnly="true"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required UUID" ControlToValidate="txtUUID"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                </div>
                            </div>

                            <div class="col-lg-2 col-md-4 col-sm-6 without-lable-checkbox">
                                <asp:CheckBox ID="chkride" runat="server" Text="Can Manage Ride" CssClass="checkbox-inline"></asp:CheckBox>
                            </div>





                            <div class="col-lg-2 col-md-4 col-sm-12  without-lable-checkbox">
                                <asp:CheckBox ID="chkisdisplay" runat="server" Text="Is Display " CssClass="checkbox-inline"></asp:CheckBox>
                            </div>




                            <div class="col-lg-5 col-md-9 col-sm-12 ">
                                <div class="form-group pull-right without-lable-checkbox">
                                    <asp:Button ID="btnsubmit" class="btn btn-primary   " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

                                    <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>


            </ContentTemplate>

        </asp:UpdatePanel>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
