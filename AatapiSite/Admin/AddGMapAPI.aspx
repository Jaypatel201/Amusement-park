<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddGMapAPI.aspx.cs" Inherits="AatapiSite.Admin.AddGMapAPI" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title"> Add GMap APIKey</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                             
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
                                <div class="row">
                                  



                                     <div class="col-lg-3 col-md-6 col-sm-12">
                                    <div class="form-group textlimit">
                                        <label class="form-label">API Key<span class="start-table" style="color: red">*</span></label>
                                        <asp:TextBox runat="server" ID="txtAPIKey" type="text" class="form-control" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtAPIKey" Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>


                                      <div class="col-lg-3 col-md-6 col-sm-12">
                                    <div class="form-group textlimit">
                                        <label class="form-label">Android API Key<span class="start-table" style="color: red">*</span></label>
                                        <asp:TextBox runat="server" ID="txtAndroidapikey" type="text" class="form-control" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtAndroidapikey" Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>


                                     <div class="col-lg-3 col-md-6 col-sm-12">
                                    <div class="form-group textlimit">
                                        <label class="form-label">IOS API Key<span class="start-table" style="color: red">*</span></label>
                                        <asp:TextBox runat="server" ID="txtIOSapikey" type="text" class="form-control" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtIOSapikey" Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                    
                                     <div class="col-lg-3 col-md-6 col-sm-12">
                                    <div class="form-group textlimit">
                                        <label class="form-label">ImageBase URL<span class="start-table" style="color: red">*</span></label>
                                        <asp:TextBox runat="server" ID="txtImageBaseURL" type="text" class="form-control" AutoPostBack="true"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtImageBaseURL" Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>


                                      <div class="col-lg-12 col-md-6 col-sm-12">
                                        <div class="form-group without-lable-checkbox " style="float: right; ">
                                            <asp:Button ID="btnsubmit" class="btn btn-primary" ValidationGroup="CP" runat="server" Text="Update" OnClick="btnsubmit_Click"/>
                                             <asp:Label ID="lblId" runat="server" Visible="false"></asp:Label>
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
