<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ManageCMSMaster.aspx.cs" Inherits="AatapiSite.Admin.ManageCMSMaster" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Manage CMS</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">Manage CMS</li>
                            </ol>
                        </nav>
                    </div>
                </div>

            </div>
        </div>
        <!-- Main content -->
        <div class="row">
            <div class="col-12">
                <div>
                    <div class="box">
                        <div class="box-body">


                            <div class="row">

                              
                                    <div class="col-lg-3 col-md-4 col-sm-12">
                                        <div class="form-group">
                                            <label>
                                                Select Page<span style="color: red">*</span>
                                            </label>
                                            <asp:DropDownList ID="DrpGC" runat="server" class="form-control select2" AutoPostBack="true" OnSelectedIndexChanged="DrpGC_SelectedIndexChanged">
                                               

                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Page" ControlToValidate="DrpGC" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                        </div>

                                    </div>
                                 <div class="col-lg-9 col-sm-9">
                                            <div class="form-group pull-right without-lable-checkbox" >
                                                <asp:Button ID="Button1" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="Button1_Click" />


                                                <asp:Label ID="Label1" runat="server" Visible="false"></asp:Label>
                                            </div>
                                        </div>
                                   

                                  
                                        <div class="col-lg-12 col-sm-12">
                                            <label>Description<span style="color: red">*</span></label>
                                            <div class="form-group fg-line">
                                                <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" Rows="2" runat="server" type="text" class="form-control ckeditor"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtDescription"
                                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                            </div>
                                        </div>
                               
                                     
                                   
                               

                            </div>
                            <!-- /.box-body -->
                        </div>





                    </div>


                </div>

            </div>
            <!-- /.row -->
            <%-- </section>--%>
            <!-- /.content -->
            <%--  </div>--%>
        </div>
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
