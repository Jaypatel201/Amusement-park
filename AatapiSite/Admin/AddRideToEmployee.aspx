<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddRideToEmployee.aspx.cs" Inherits="AatapiSite.Admin.AddRideToEmployee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Ride Allocation To Employee</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Admin Setup</li>
                                <li class="breadcrumb-item active" aria-current="page">Ride Allocation To Employee</li>
                            </ol>
                        </nav>
                    </div>
                </div>

            </div>
        </div>

          <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>

        <div class="card" id="DivAdd" runat="server">

            <%--    <div class="card-header">
                               
                            </div>--%>

            <div class="card-body card-padding">
                <div class="row">
                    <div class="col-lg-3 col-mb-4 col-sm-12">
                        <div class="form-group">
                            <label>
                                Employee <span class="start-lable" style="color: red">*</span>
                            </label>
                            <asp:DropDownList ID="DrpGC" runat="server" class="form-control select2" >
                               
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select  Employee " ControlToValidate="DrpGC" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                        </div>

                    </div>

                    <div class="col-lg-3 col-mb-4 col-sm-12"">
                        <div class="form-group">
                            <label>
                                Ride <span class="start-lable" style="color: red">*</span>
                            </label>
                            <asp:DropDownList ID="drpRides" runat="server" class="form-control select2" >
                               
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Select Ride  " ControlToValidate="drpRides" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                        </div>

                    </div>

                    <div class="col-lg-3 col-mb-4 col-sm-12"">

                        <div class="form-group without-lable-checkbox ">
                            <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                        </div>
                    </div>
                    <div class="col-lg-3 col-mb-12 col-sm-12"">
                        <div class="form-group pull-right" style="padding-top: 20px;" >
                            <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" Onclick="btnsubmit_Click"/>
                             <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                        </div>
                    </div>
                </div>




            </div>

        </div>
                  </ContentTemplate>
                <Triggers>
                <asp:PostBackTrigger ControlID="btnsubmit"/>
                   <%--  <asp:PostBackTrigger ControlID="DrpGC"/>
                    <asp:PostBackTrigger ControlID="drpRides"/>--%>
            
        </Triggers>

        </asp:UpdatePanel>

    </div>



</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
