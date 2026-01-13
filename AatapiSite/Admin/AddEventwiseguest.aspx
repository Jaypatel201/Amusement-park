<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddEventwiseguest.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.AddEventwiseguest" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                 <div class="me-auto">

                    <h3 class="page-title"> Add Event Wise Guest</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Event Management</li>
                                <li class="breadcrumb-item active" aria-current="page">Add Event Wise Guest</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <div class="container-fluid">
        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>
              
                <div class="card" id="DivAdd" runat="server">
                   
                           

                            <div class="card-body card-padding">
                                <div class="row ">
                                        <div class="col-lg-3 col-md-6 col-sm-12 ">
                                        <div class="form-group">
                                                                <label>
                                                                    Select Event<span style="color: red">*</span>
                                                                </label>
                                                                <asp:DropDownList ID="DrpGC" runat="server" class="form-control select2">
                                                                    
                                                                </asp:DropDownList>
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Event" ControlToValidate="DrpGC" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                                            </div>
                                    
                                    </div>
                                     
                 <div class="col-lg-2 col-md-4 col-sm-12 ">
                                        <label>Import Excel<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                            <span class="btn btn-primary btn-file m-r-10">
                                        <span class="fileinput-new">Import Excel</span>
                                        <asp:FileUpload ID="FUexcel" runat="server" type="file" ClientIDMode="Static" accept="..xls,.xlsx,.XLS,.XLSX" />
                                        <%--<input type="file" name="...">--%>
                                    </span> </div>
                                    <span class="fileinput-filename"></span>
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Import  Excel" ControlToValidate="FUexcel"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                 
                                           
                                       
                                    </div>
             <div class="col-lg-4 col-md-6 col-sm-12 ">
                                   <label></label>
                                    <div class="form-group fg-line">
                                      
                                            <a href="Sample.xlsx">View Sample</a>
                                            <%--<input type="file" name="...">--%>
                                  
                                    </div>
                                </div>
                <div class="col-lg-3 col-md-4 col-sm-12 ">
                                        <div class="form-group pull-right without-lable-checkbox">
                                            <asp:Button ID="btnsubmit" class="btn btn-primary   " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

                                            <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
             
            </div>
                                </div>
                            </div>
                <div>
                    <center>
                  <h2><b>OR</b></h2>
                        </center>
                </div>

                <div class="card" id="Div1" runat="server">
                     <div class="card-body card-padding">
                                <div class="row ">
                                        <div class="col-lg-2 col-md-6 col-sm-12 ">
                                        <div class="form-group">
                                                                <label>
                                                                    Select Event<span style="color: red">*</span>
                                                                </label>
                                                                <asp:DropDownList ID="drpEvent1" runat="server" class="form-control select2" >
                                                                 
                                                                </asp:DropDownList>
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Select Event" ControlToValidate="drpEvent1" InitialValue="0" Display="Dynamic" ValidationGroup="CP1" Style="color: red"></asp:RequiredFieldValidator>
                                                            </div>
                                    
                                    </div>

                 <div class="col-lg-3 col-md-6 col-sm-12 ">
                                <label>Name <span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtName" runat="server" type="text" class="form-control input-sm " placeholder="ex: name here"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtName"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                                    <div class="col-lg-3 col-md-6 col-sm-12 ">
                                <label>Email <span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtEmail" runat="server" type="text" class="form-control input-sm " placeholder="ex: email@email.com"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required " ControlToValidate="txtEmail"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>
                                   <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Style="color:red" Display="Dynamic" ValidationGroup="CP1"
                                        ErrorMessage="Valid Email" ControlToValidate="txtEmail"
                                        ValidationExpression="^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$"></asp:RegularExpressionValidator>

                                </div>
                            </div>
                                    <div class="col-lg-3 col-md-6 col-sm-12 ">
                                <label>Mobile <span style="color: red">*</span></label>
                                <div class="form-group fg-line numlimit">
                                    <asp:TextBox ID="txtMobile" runat="server" type="text" class="form-control input-sm " placeholder="ex: 9876543210"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtMobile"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>
                                     <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Style="color:red" Display="Dynamic"
                                        ErrorMessage="10 digit" ControlToValidate="txtMobile"  ValidationGroup="CP1"
                                        ValidationExpression="^([0-9]{10})$"></asp:RegularExpressionValidator>
                                           

                                </div>
                            </div>
             
                <div class="col-lg-1 col-md-6 col-sm-12 ">
                                        <div class="form-group pull-right" style="margin-top:15px;">
                                            <asp:Button ID="btnsave" class="btn btn-primary   " ValidationGroup="CP1" runat="server" Text="Submit" onclick="btnsave_Click" />

                                            <asp:Label ID="Label1" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
             
            </div>
                                </div>
                            </div>
                </div>
         </ContentTemplate>
             <Triggers>
                <%--<asp:PostBackTrigger ControlID="DrpGC"/>--%>
                <asp:PostBackTrigger ControlID="btnsubmit"/>
                 
                   <%--<asp:PostBackTrigger ControlID="DrpGC"/>--%>
             <%--<asp:PostBackTrigger  ControlID="lnlPanel" />--%>
            <%--     <asp:AsyncPostBackTrigger  ControlID="rptr" EventName="ItemCommand"/>--%>
        </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    //$('#rademployee').selectpicker();
                    //$('#raddepartment').selectpicker();
                    //$('#radcompany').selectpicker();
                    //$('#data-table-basic').DataTable();
                }
            });
        };
    </script>
</asp:Content>
