<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddRidesGallery.aspx.cs" Inherits="AatapiSite.Admin.AddRidesGallery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div class="content-header">
                    <div class="d-flex align-items-center">
                        <div class="me-auto">

                            <h3 class="page-title">Rides Gallery</h3>
                            <div class="d-inline-block align-items-center">
                                <nav>
                                    <ol class="breadcrumb">
                                        <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                        <li class="breadcrumb-item" aria-current="page">Rides & Packages</li>
                                        <li class="breadcrumb-item active" aria-current="page">Add Rides Gallery</li>
                                    </ol>
                                </nav>
                            </div>
                        </div>

                    </div>


                </div>


                <!-- Content Header (Page header) -->

                <div>
                    <div class="box">
                        <div class="box-body">


                            <div class="row">



                                <%--<div class="col-lg-2 col-md-3 col-sm-6">
                            <label>RideId<span style="color: red">*</span></label>
                            <div class="form-group fg-line  textlimit">
                                <asp:TextBox ID="txtrideID" runat="server" type="text" class="form-control input-sm"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtrideID"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                            </div>
                        </div>--%>
                                <div class="col-lg-3 col-md-4 col-sm-6 ">
                                    <label>Select Ride <span style="color: red">*</span></label>
                                    <div class="form-group fg-line textlimit ">

                                        <asp:DropDownList ID="drpselectride" runat="server" class="form-control select2"></asp:DropDownList>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage=" Select Ride" ControlToValidate="drpselectride" InitialValue="0"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="col-lg-3 col-md-4  col-sm-6">
                                    <div class="form-group">
                                        <label>
                                            GalleryType<span style="color: red">*</span>
                                        </label>
                                        <asp:DropDownList ID="DrpFileType" runat="server" class="form-control select2" OnSelectedIndexChanged="drpselectride_SelectedIndexChanged" AutoPostBack="true">
                                            <asp:ListItem Value="0">Select GalleryType </asp:ListItem>
                                            <asp:ListItem Value="Photo">Photo</asp:ListItem>
                                            <asp:ListItem Value="Video">Video</asp:ListItem>

                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Gallery Type" ControlToValidate="DrpFileType" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>

                                <div class="col-lg-3 col-md-3 col-sm-6" id="test" runat="server">
                                    <asp:Panel ID="pic" runat="server" Style="display: none">
                                        <div class="row">
                                        <div  class="col-lg-8 col-md-6 col-sm-12">
                                        <label>Upload Service Image<span style="color: red">*</span><span>(500*500)</span></label>
                                        <div class="fileinput fileinput-new" data-provides="fileinput">
                                            <span class="btn btn-primary btn-file ">

                                                <span class="fileinput-new">Upload Service Image</span>
                                                <asp:FileUpload ID="FUimage" runat="server" type="file" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                                <%--<input type="file" name="...">--%>
                                            </span>
                                            <span class="fileinput-filename"></span>

                                        </div>
                                       
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required " ControlToValidate="FUimage"
                                            Style="color: red" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                        </div>
                                         <div class="col-lg-4 col-md-6 col-sm-12">
                                            <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px;" />
                                        </div></div>
                                    </asp:Panel>
                                </div>

                                                                        



                                <div class="col-lg-3 col-md-4 col-sm-6 " id="test1" runat="server">
                                    <asp:Panel ID="url" runat="server" Style="display: none">
                                        <asp:Label runat="server"> Url<span style="color: red">*</span></asp:Label>
                                        <div class="form-group fg-line   ">
                                            <asp:TextBox ID="txtUrl" runat="server" type="text" class="form-control input-sm" placeholder="URL" Display="Dynamic"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtUrl"
                                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                        </div>
                                    </asp:Panel>
                                </div>


                                <div class="col-lg-3 col-md-3 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="ts3" runat="server" Text="Is Display" class="filled-in" />
                                    </div>
                                </div>

                                <div class="col-lg-12 col-md-2 col-sm-12">
                                    <div class="form-group pull-right without-lable-checkbox">

                                        <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click1" />


                                        <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>


                            </div>
                        </div>
                    </div>
            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="DrpFileType" EventName="SelectedIndexChanged" />

                <%--   <asp:PostBackTrigger ControlID="drpselectride" />--%>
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
                    $('#DrpFileType').selectpicker();
                    $('#drpselectride').selectpicker();
                    //$('#radcompany').selectpicker();
                    //$('#data-table-basic').DataTable();
                }
            });
        };
    </script>
    <script type="text/javascript">

        $('#FUimage').bind('change', function () {
            var fileUpload = $("#FUimage")[0];
            var reader = new FileReader();
            //Read the contents of Image File.
            reader.readAsDataURL(fileUpload.files[0]);
            reader.onload = function (e) {
                //Initiate the JavaScript Image object.
                var image = new Image();
                //Set the Base64 string return from FileReader as source.
                image.src = e.target.result;
                image.onload = function () {
                    //Determine the Height and Width.
                    var imgheight = this.height;
                    var imgwidth = this.width;
                    $("#width").text(imgwidth);
                    $("#height").text(imgheight);
                    if (imgheight >= "500" && imgwidth >= "500") {

                        // alert("Uploaded image has valid Height and Width.");
                        return true;
                    }
                    else {
                        alert("Height and Width should be Grater than 500px.");
                        $(fileUpload).val('');
                        return false;
                    }
                };
            }

        });
    </script>
</asp:Content>
