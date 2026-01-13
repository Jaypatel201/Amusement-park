<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddBanner.aspx.cs" Inherits="AatapiSite.Admin.AddBanner" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Banner</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">Banner</li>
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
                            <div class="col-lg-3 col-md-4 col-sm-6">
                                <label>Banner Title <span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtTitle" runat="server" type="text" class="form-control input-sm" placeholder="Ex.vrundavan garden"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtTitle"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-6">
                                <label>Banner Sub-Title<span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtbct" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor" placeholder="Ex.vrundavan garden"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required " ControlToValidate="txtbct"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                            <div class="col-lg-2 col-md-4 col-sm-4">
                                <label>Upload Image<span style="color: red">*</span><span>(1280*610)</span></label>
                                <div class="fileinput fileinput-new" data-provides="fileinput">
                                    <span class="btn btn-primary btn-file m-r-10">
                                        <span class="fileinput-new">Upload Banner Image </span>

                                        <asp:FileUpload ID="FileUpload1" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                        <%--<input type="file" name="...">--%>
                                            </span>
                                    <span class="fileinput-filename"></span>

                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required " ControlToValidate="FileUpload1"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                            </div>
                            <div class="col-lg-2 col-md-4 col-sm-4">

                                <div class="form-group without-lable-checkbox ">
                                    <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                                </div>
                            </div>
                            <div class="col-lg-2 col-md-4 col-sm-4">
                                <div class="form-group pull-right without-lable-checkbox">
                                    <asp:Button ID="btnsubmit" class="btn btn-primary" ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

                                    <asp:Label ID="lblId" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                            <div class="col-lg-2 col-md-4 col-sm-6">
                                <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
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
        $('#FileUpload1').bind('change', function () {
            var maxFileSize = 5248000; // 5MB -> 5 * 1024 * 1024
            var fileUpload = $('#FileUpload1');

            if (fileUpload.val() == '') {
                return false;
            }
            else {
                if (fileUpload[0].files[0].size < maxFileSize) {
                    $('#btnsave').prop('disabled', false);
                    //$('#lblUpload').text('')
                    return true;
                } else {
                    $('#btnsave').prop('disabled', true);

                    alert('File too Large.. 5 MB Size Allowed.. !');

                    return false;
                }
            }
        });
    </script>
    <script>
        var file = document.getElementById('FileUpload1');

        file.onchange = function (e) {
            var ext = this.value.match(/\.([^\.]+)$/)[1];
            switch (ext) {
                case 'jpg':
                case 'PNG':
                case 'png':
                case 'JPG':
                case 'jpeg':
                case 'JPEG':

                    break;
                default:
                    alert('This File-Format not Allowed');
                    this.value = '';
            }

        };
    </script>
 <script >
        
        $('#FileUpload1').bind('change', function () {
            var fileUpload = $("#FileUpload1")[0];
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
                    if (imgheight >= "610" && imgwidth >= "1280") {

                        //alert("Uploaded image has valid Height and Width.");
                        return true;
                    } else {
                        alert("Height and Width must be greater than 1280*610 px.");
                        $(fileUpload).val('');
                        return false;
                    }
                };
            }

        });
    </script>

</asp:Content>
