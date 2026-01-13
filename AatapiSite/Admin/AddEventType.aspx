<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddEventType.aspx.cs" Inherits="AatapiSite.Admin.AddEventType" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Event Type</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Event Management</li>
                                <li class="breadcrumb-item active" aria-current="page"> Event Type</li>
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
                                    <div class="col-lg-3 col-sm-6 col-md-4">
                                        <label>Event Type Name <span style="color: red">*</span></label>
                                        <div class="form-group fg-line textlimit">
                                            <asp:TextBox ID="txtTitle" runat="server" type="text" class="form-control input-sm " ></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtTitle"
                                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>
                                    
                                    <div class="col-lg-3 col-md-4 col-sm-6">
                                                <div class="form-group without-lable-checkbox ">
                                                    <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                                                </div>
                                            </div>

                                    <div class="col-lg-6 col-md-4 col-sm-6">
                                        <div class="form-group pull-right mt-10 ">
                                            <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" OnClick="btnsubmit_Click" Text="Submit" />

                                               <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                                        </div>
                                             </div>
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
