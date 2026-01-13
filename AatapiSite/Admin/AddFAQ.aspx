<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddFAQ.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.AddFAQ" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add FAQ</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">FAQ</li>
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
                               
                                    <div class="col-lg-4 col-md-8 col-sm-12">
                                        <label>FAQ Title<span style="color: red">*</span></label>
                                        <div class="form-group fg-line textlimit">
                                            <asp:TextBox ID="txtTitle" runat="server" type="text" class="form-control input-sm" ></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtTitle"
                                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>

                          
                               
                                    <div class="col-lg-12 col-md-12 col-sm-12">
                                        <label>Description<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                            <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                                           <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required " ControlToValidate="txtDescription"
                                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                <div class="col-lg-2 col-md-4 col-sm-12  without-lable-checkbox">
                                <asp:CheckBox ID="chkisdisplay" runat="server" Text="Is Display " CssClass="checkbox-inline"></asp:CheckBox>
                            </div>
                                    <div class="col-lg-12 col-md-12 col-sm-12">
                                        <div class="form-group" style="float: right; padding-top:40px;">
                                            <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />
                                               <asp:Label ID="lblId" runat="server" Visible="false"></asp:Label>
                                          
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
        $(function () {
            var editor = CKEDITOR.instances['<%=txtDescription.ClientID %>'];
              if (editor) {
                  editor.destroy(true);
              }
              CKEDITOR.replace('<%=txtDescription.ClientID %>',
                { filebrowserImageUploadUrl: '../Upload.ashx' }); //path to "Upload.ashx"
            extraPlugins: 'imageuploader'
        });
    </script>
    <script type="text/javascript">
        CKEDITOR.on('instanceReady', function () {
            $.each(CKEDITOR.instances, function (instance) {
                CKEDITOR.instances[instance].on("change",
                    function (e) {
                        for (instance in CKEDITOR.instances
                        )
                            CKEDITOR.instances[instance].updateElement();
                    });
            });
        });
    </script>
   
</asp:Content>
