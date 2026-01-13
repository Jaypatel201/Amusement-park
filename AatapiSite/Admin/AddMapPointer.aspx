<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddMapPointer.aspx.cs" Inherits="AatapiSite.Admin.AddMapPointer" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Map Pointer Master</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Admin Setup</li>
                                <li class="breadcrumb-item active" aria-current="page">Map Pointer Master </li>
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
                                <div class="row ">

                                       <div class="col-lg-2 col-md-3 col-sm-12">
                                <div class="form-group">
                                    <label >
                                        Select Map Group<span style="color: red">*</span>
                                    </label>
                                    <asp:DropDownList ID="DrpMapgroupname" runat="server" class="form-control select2" >
                                        <%--<asp:ListItem Value="0">Select Restaurant </asp:ListItem>
                                        <asp:ListItem Value="1">Red Potato</asp:ListItem>
                                        <asp:ListItem Value="2">Green Potato</asp:ListItem>--%>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select  MapGroup Name" ControlToValidate="DrpMapgroupname" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                </div>

                            </div>
                                    <div class="col-lg-3 col-md-4 col-sm-6">
                                        <label>Name<span style="color: red">*</span></label>
                                        <div class="form-group fg-line textlimit">
                                                <asp:TextBox ID="txtName" runat="server" type="text" class="form-control input-sm"  AutoPostBack="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtName"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                        </div>
                                    </div>
                                     <div class="col-lg-2 col-md-4 col-sm-6">
                                        <label>Latitude <span style="color: red">*</span></label>
                                        <div class="form-group fg-line numlimit">
                                              <asp:TextBox ID="txtLatitude" runat="server" type="text" class="form-control input-sm"  AutoPostBack="true" ></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtLatitude"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                              
                                        </div>
                                    </div>
                             

                                    <div class="col-lg-2 col-md-4 col-sm-6">
                                        <label>Longitude<span style="color: red">*</span></label>
                                        <div class="form-group fg-line numlimit">
                                            <asp:TextBox ID="txtLongitude" runat="server" type="text" class="form-control input-sm"  AutoPostBack="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required" ControlToValidate="txtLongitude"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                 
                                           
                                        </div>
                                    </div>


                                    <div class="col-lg-3 col-md-4 col-sm-6">
                                        <label>Image<span style="color: red">*</span></label>
                                        <div class="form-group fg-line ">
                                            <asp:TextBox ID="txtimage" runat="server" type="text" class="form-control input-sm"  AutoPostBack="true"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtimage"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                 
                                           
                                        </div>
                                    </div>
                               

                                <%-- <asp:Image ID="FUHImage" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />--%>
                        

                                    
                          <div class="col-lg-6 col-md-6 col-sm-6 ">
                            <asp:CheckBox ID="chkisdisplay" runat="server" Text="Is Display " CssClass="checkbox-inline" >
                            </asp:CheckBox>
                        </div>
                                    
                           
                              
                                    
                                    <div class="col-lg-6 col-md-6 col-sm-6">
                                        <div class="form-group float-end ">
                                            <asp:Button ID="btnsubmit" class="btn btn-primary   " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

                                            <asp:Label ID="lblId" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                        </div>
                            

                        </div>



               
                                  </div>
                                </div>
                    </div>
                
                

            </ContentTemplate>
             <Triggers>
                <asp:PostBackTrigger ControlID="btnsubmit" />

            </Triggers>
            </asp:UpdatePanel>
  
        </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">

</asp:Content>

