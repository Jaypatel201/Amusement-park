<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddRestaurants.aspx.cs" Inherits="AatapiSite.Admin.AddRestaurants" ValidateRequest="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <%-- <style>
        table label {
            padding-right: 30px;
        }
    </style>--%>
    <link href="vendors/bower_components/bootstrap-select/dist/css/bootstrap-select.css" rel="stylesheet">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Restaurants</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Food & Beverages</li>
                                <li class="breadcrumb-item active" aria-current="page">Add Restaurants </li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <div class="container-full">
        <div class="card" id="DivAdd" runat="server">
            <div class="card-body card-padding">
                <div class="row">
                    <div class="col-lg-3 col-md-6 col-sm-12">
                        <label>Owner Name<span style="color: red">*</span></label>
                        <div class="form-group fg-line textlimit">
                            <asp:TextBox ID="txtowner" runat="server" type="text" class="form-control input-sm" Placeholder="ex.Owner"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtowner"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                        </div>
                    </div>
                    <div class="col-lg-3 col-md-6 col-sm-12">

                        <label>Email <span style="color: red">*</span></label>
                        <div class="form-group fg-line">
                            <asp:TextBox ID="txtemail" runat="server" type="text" class="form-control input-sm " Placeholder="ex.email@email.com"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required " ControlToValidate="txtemail"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Style="color: red" Display="Dynamic" ValidationGroup="CP"
                                ErrorMessage="InValid Email" ControlToValidate="txtemail"
                                ValidationExpression="^([\w-\.]+)@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([\w-]+\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\]?)$"></asp:RegularExpressionValidator>

                        </div>

                    </div>
                    <div class="col-lg-3 col-md-6 col-sm-12">
                        <label>Mobile<span style="color: red">*</span></label>
                        <div class="form-group fg-line numlimit">
                            <asp:TextBox ID="txtmobile" runat="server" type="text" class="form-control input-sm" Placeholder="ex.9876543210"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtmobile"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Style="color: red" Display="Dynamic" ValidationGroup="CP"
                                ErrorMessage="10 Digit" ControlToValidate="txtmobile"
                                ValidationExpression="^([0-9]{10})$"></asp:RegularExpressionValidator>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-6 col-sm-12">
                        <label>UUID<span style="color: red">*</span></label>
                        <div class="form-group fg-line ">
                            <asp:TextBox ID="txtuuid" runat="server" type="text" ReadOnly="true" class="form-control input-sm"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Required" ControlToValidate="txtuuid"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                        </div>
                    </div>

                    <div class="col-lg-3 col-md-6 col-sm-12">
                        <label>Restaurant Name<span style="color: red">*</span></label>
                        <div class="form-group ">
                            <asp:TextBox ID="txtRestaurantName" runat="server" type="text" class="form-control input-sm" Placeholder="ex.Name Of Restaurants"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtRestaurantName"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                        </div>
                    </div>
                    <div class="col-lg-3 col-md-6 col-sm-12">
                        <div class="form-group">
                            <label>
                                Select Map Pointer<span style="color: red">*</span>
                            </label>
                            <asp:DropDownList ID="Drppt" runat="server" class="form-control select2">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Select Map Pointer" ControlToValidate="Drppt" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                        </div>

                    </div>
                <div class="col-lg-3 col-md-6 col-sm-12">
                    <label>Restaurant Specials<span style="color: red">*</span></label>
                    <div class="form-group fg-line">
                        <asp:TextBox ID="txtSpecials" runat="server" type="text" class="form-control input-sm" Placeholder="ex.Special Item"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtSpecials"
                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                    </div>
                </div>
                <div class="col-lg-3 col-md-6 col-sm-12">
                    <label>Restaurant Location<span style="color: red">*</span></label>
                    <div class="form-group fg-line ">
                        <asp:TextBox ID="txtLocation" runat="server" type="text" class="form-control input-sm" Placeholder="ex.Food Court"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required" ControlToValidate="txtLocation"
                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                    </div>
                </div>
                <div class="col-lg-2 col-md-6 col-sm-12">
                    <label>
                        Restaurant Image<span style="color: red">*</span><span>(500*500)</span>
                    </label>
                    <div class="fileinput fileinput-new" data-provides="fileinput">
                        <span class="btn btn-primary btn-file">

                            <span class="fileinput-new">Upload Restaurant <span style="color: red"></span></span>
                            <asp:FileUpload ID="FResu" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                            <%--<input type="file" name="...">--%>
                        </span>
                        <span class="fileinput-filename"></span>

                    </div>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Required" ControlToValidate="FResu"
                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                </div>


                <div class="col-lg-1 col-md-3 col-sm-12">
                    <asp:Image ID="Image1" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                </div>
                <div class="col-lg-2 col-md-6 col-sm-12">
                    <label>
                        Upload Menu Card<span style="color: red">*</span><span>(500*500)</span>
                    </label>
                    <div class="fileinput fileinput-new" data-provides="fileinput">
                        <span class="btn btn-primary btn-file">

                            <span class="fileinput-new">Upload Menu Card <span style="color: red"></span></span>
                            <asp:FileUpload ID="FUMenu" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                            <%--<input type="file" name="...">--%>
                        </span>
                        <span class="fileinput-filename"></span>

                    </div>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Required" ControlToValidate="FUMenu"
                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                </div>

                <div class="col-lg-1 col-md-3 col-sm-12">
                    <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                </div>

                <div class="col-lg-2 col-md-2 col-sm-6 without-lable-checkbox ">
                    <asp:CheckBox ID="chkIsVeg" runat="server" Text="Is Veg " CssClass="checkbox-inline"></asp:CheckBox>
                </div>
                <div class="col-lg-2 col-md-2 col-sm-6  without-lable-checkbox">
                    <asp:CheckBox ID="chkIsNonVeg" runat="server" Text="Is Non Veg " CssClass="checkbox-inline"></asp:CheckBox>
                </div>
                <div class="col-lg-2 col-md-2 col-sm-6  without-lable-checkbox">
                    <asp:CheckBox ID="chkIsJain" runat="server" Text="Is Jain " CssClass="checkbox-inline"></asp:CheckBox>
                </div>
                <div class="col-lg-2 col-md-2 col-sm-6 without-lable-checkbox">
                    <asp:CheckBox ID="chkIsAlchohol" runat="server" Text="Is Alchohol " CssClass="checkbox-inline"></asp:CheckBox>
                </div>
                <div class="col-lg-2 col-md-2 col-sm-6 without-lable-checkbox">
                    <asp:CheckBox ID="chkIsInCarnival" runat="server" Text="Is In Carnival " CssClass="checkbox-inline"></asp:CheckBox>
                </div>
                <div class="col-lg-2 col-md-2 col-sm-6  without-lable-checkbox">
                    <asp:CheckBox ID="chkIsInFoodCourt" runat="server" Text="Is In FoodCourt " CssClass="checkbox-inline"></asp:CheckBox>
                </div>

                <div class="col-lg-2 col-md-2 col-sm-6  without-lable-checkbox">
                    <asp:CheckBox ID="chkIsInKiosk" runat="server" Text="Is In Kiosk " CssClass="checkbox-inline "></asp:CheckBox>
                </div>

                <div class="col-lg-2 col-md-2 col-sm-6  without-lable-checkbox">
                    <asp:CheckBox ID="chkisdisplay" runat="server" Text="Is Display " CssClass="checkbox-inline"></asp:CheckBox>
                </div>
            </div>
            <br />

            <div class="col-lg-12 col-md-12 col-sm-12">
                <label>Description<span style="color: red">*</span></label>
                <div class="form-group fg-line">
                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtDescription"
                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                </div>
            </div>




            <div class="col-lg-12 col-md-12 col-sm-12 ">
                <div class="form-group pull-right">
                    <asp:Button ID="btnsubmit" class="btn btn-primary" ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />
                    <asp:HiddenField ID="HFILId" runat="server" />
                    <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                </div>
            </div>

        </div>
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

    <script type="text/javascript">
        $('#FResu').bind('change', function () {
            var maxFileSize = 5248000; // 5MB -> 5 * 1024 * 1024
            var fileUpload = $('#FResu');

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
        var file = document.getElementById('FResu');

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

    <script type="text/javascript">

        $('#FResu').bind('change', function () {
            var fileUpload = $("#FResu")[0];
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


                        return true;
                    }
                    else {
                        alert("Height and Width must be greater than 500px.");
                        $(fileUpload).val('');
                        return false;
                    }
                };
            }

        });
    </script>


    <script type="text/javascript">
        $('#FUMenu').bind('change', function () {
            var maxFileSize = 5248000; // 5MB -> 5 * 1024 * 1024
            var fileUpload = $('#FUMenu');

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
        var file = document.getElementById('FUMenu');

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

    <script type="text/javascript">

        $('#FUMenu').bind('change', function () {
            var fileUpload = $("#FUMenu")[0];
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


                        return true;
                    }
                    else {
                        alert("Height and Width must be greater than 500px.");
                        $(fileUpload).val('');
                        return false;
                    }
                };
            }

        });
    </script>
</asp:Content>
