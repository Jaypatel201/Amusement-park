<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddMenuMaster.aspx.cs" validateRequest="false"  Inherits="AatapiSite.Admin.AddMenuMaster" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title"> Add Menu</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Admin Setup</li>
                                <li class="breadcrumb-item active" aria-current="page">Menu</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <div class="container-full">
        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div class="card" id="DivAdd" runat="server">
                            <div class="card-body card-padding">
                                <div class="row ">
                                    <div class="col-lg-2 col-md-4 col-sm-8">
                                        <label>Menu Name<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                               <asp:TextBox ID="txtmenu" runat="server" type="text" class="form-control input-sm" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtmenu"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                        </div>
                                    </div>
                                     <div class=" col-lg-2 col-md-4 col-sm-8">
                                        <label>Menu Icon<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                             <asp:TextBox ID="txtmenuicon" runat="server" type="text" class="form-control input-sm" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtmenuicon"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                            

                                        </div>
                                    </div>
                                     <div class="col-lg-2 col-md-4 col-sm-8">
                                                <div class="form-group without-lable-checkbox ">
                                                    <asp:CheckBox ID="Chkisparent" runat="server" Text="Is Parent" class="filled-in" />
                                                </div>
                                            </div>
                                    <div class="col-lg-2 col-md-4 col-sm-10 ">
                                        <div class="form-group">
                                                                <label>
                                                                    Select Parent<span style="color: red">*</span>
                                                                </label>
                                                                <asp:DropDownList ID="DrpParent" runat="server" class="form-control select2" AutoPostBack="true">

                                                                </asp:DropDownList>
                                           <%--   <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Select Parent" ControlToValidate="DrpParent" InitialValue="0" Display="Dynamic" ValidationGroup="CP1" Style="color: red"></asp:RequiredFieldValidator>--%>
                                                            </div>
                                    
                                    </div>
                                    
                                   <div class=" col-lg-2 col-md-4 col-sm-8">
                                        <label>Sequences<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                             <asp:TextBox ID="txtSequences" runat="server" type="text" class="form-control input-sm" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtSequences"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                            

                                        </div>
                                    </div>
                                          <div class="col-lg-2 col-md-4 col-sm-10">
                                        <label>Url<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                               <asp:TextBox ID="txturl" runat="server" type="text" class="form-control input-sm" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txturl"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                        </div>
                                    </div>
                                       
                                       
                                   <div class="col-lg-2 col-md-5 col-sm-12">
                                                <div class="form-group without-lable-checkbox ">
                                                    <asp:CheckBox ID="ts3" runat="server" Text="Is Display" class="filled-in" />
                                                </div>
                                            </div>
                                        <%--<asp:CheckBox ID="chkDisplay" runat="server" type="checkbox" class="toggle-switch toggle-switch-demo" data-ts-color="blue" />--%>
                                 <div class="col-lg-12 col-md-7 col-sm-12">
                                        <div class="form-group pull-right" style="margin-top:20px;"  >
                                            <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

                                           
                                            <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                
                            </div>
                      
                </div>
                </div>
              

            </ContentTemplate>
              <Triggers>
                <asp:PostBackTrigger ControlID="btnsubmit" />
                <%--<asp:PostBackTrigger ControlID="lnlPanel" />
                <asp:PostBackTrigger ControlID="rptr"  />--%>
            </Triggers>

        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
