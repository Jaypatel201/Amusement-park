<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ManageHomeVideoBlock.aspx.cs" Inherits="AatapiSite.Admin.ManageHomeVideoBlock" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Manage Home Video Block</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">Manage Home Video Block</li>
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


                                <div class="col-lg-3 col-md-3 col-sm-12">
                                    <div class="form-group">
                                        <label>
                                            Video URL<span style="color: red">*</span>
                                        </label>
                                        <asp:TextBox ID="txturl" runat="server" type="text" class="form-control input-sm numlimit"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Required" ControlToValidate="txturl" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                    </div>

                                </div>

                                <div class="col-lg-2 col-md-3 col-sm-12">
                                    <label>Upload  Image<span style="color: red">*</span></label>
                                    <div class="fileinput fileinput-new" data-provides="fileinput">
                                        <span class="btn btn-primary btn-file m-r-10" id="img">
                                            <span class="fileinput-new">Upload  Image </span>

                                            <asp:FileUpload ID="FileUpload1" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                            <%--<input type="file" name="...">--%>
                                            </span>
                                        <span class="fileinput-filename"></span>

                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required Image" ControlToValidate="FileUpload1"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                </div>

                                <div class="col-lg-2 col-md-3 col-sm-12">

                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="chkdoh" runat="server" Text=" Display On Home" class="filled-in" />
                                    </div>
                                </div>
                                <div class="col-lg-2 col-md-3 col-sm-12">

                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                                    </div>
                                </div>
                                <div class="col-lg-3 col-md-12 col-sm-12">
                                    <div class="form-group pull-right without-lable-checkbox">
                                        <asp:Button ID="Button1" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="Button1_Click" />


                                        <asp:Label ID="lblId" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>
                                <div class="col-lg-2 col-md-4 col-sm-6">
                                    <asp:Image ID="Image1" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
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
</asp:Content>
