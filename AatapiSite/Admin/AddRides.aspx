<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddRides.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.AddRides" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div class="content-header">
                    <div class="d-flex align-items-center">
                        <div class="me-auto">

                            <h3 class="page-title">Add Rides</h3>
                            <div class="d-inline-block align-items-center">
                                <nav>
                                    <ol class="breadcrumb">
                                        <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                        <li class="breadcrumb-item" aria-current="page">Rides & Packages</li>
                                        <li class="breadcrumb-item active" aria-current="page">Add Rides</li>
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
                                <div class="col-lg-3 col-md-4 col-sm-6 ">
                                    <label>Service Title <span style="color: red">*</span></label>
                                    <div class="form-group fg-line textlimit ">

                                        <asp:TextBox ID="txtTitle" runat="server" type="text" placeholder="ex: Service Title here" class="form-control input-sm" />
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtTitle"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="col-lg-3 col-md-4  col-sm-6">
                                    <label>Reels Link<span style="color: red">*</span></label>
                                    <div class="form-group fg-line textlimit ">
                                        <asp:TextBox ID="txtreelslink" runat="server" type="text" placeholder="ex: Reels Link here" class="form-control input-sm"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Required" ControlToValidate="txtreelslink"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-lg-3 col-md-4  col-sm-6">
                                    <label>Guest Must Be <span style="color: red">*</span></label>
                                    <div class="form-group fg-line  ">
                                        <asp:TextBox ID="txtGuestMustBe" runat="server" type="text" class="form-control input-sm" placeholder="ex: Guest Must Be here"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtGuestMustBe"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>

                                <div class="col-lg-3 col-md-4  col-sm-6">
                                    <div class="form-group">
                                        <label>
                                            Ride Suitable For <span style="color: red">*</span>
                                        </label>
                                        <asp:DropDownList ID="DrpRidefor" runat="server" class="form-control select2">
                                            <asp:ListItem Value="0">Select Ride Suitable For </asp:ListItem>
                                            <asp:ListItem Value="1">Both</asp:ListItem>
                                            <asp:ListItem Value="2">Adult</asp:ListItem>
                                            <asp:ListItem Value="3">Kids</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Ride Suitable For" ControlToValidate="DrpRidefor" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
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
                                <div class="col-lg-2 col-md-3 col-sm-6">

                                    <label>Age Interest<span style="color: red">*</span></label>
                                    <div class="form-group fg-line   ">
                                        <asp:TextBox ID="txtAgeInterest" runat="server" type="text" class="form-control input-sm" placeholder="ex: Age Interest here"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtAgeInterest"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>


                                <div class="col-lg-3 col-md-3 col-sm-6">
                                    <label>Ride Type<span style="color: red">*</span></label>
                                    <div class="form-group fg-line  textlimit">
                                        <asp:TextBox ID="txtRideType" runat="server" type="text" class="form-control input-sm" placeholder="ex: Ride Type here"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required" ControlToValidate="txtRideType"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="col-lg-3 col-md-3 col-sm-6">
                                    <label>Short Restriction <span style="color: red">*</span></label>
                                    <div class="form-group fg-line  textlimit">
                                        <asp:TextBox ID="txtSRestriction" runat="server" type="text" class="form-control input-sm" placeholder="ex:Short Restriction here"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Required" ControlToValidate="txtSRestriction"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>

                                <div class="col-lg-3 col-md-4 col-sm-6">

                                    <label>Upload Service Image<span style="color: red">*</span><span>(500*500)</span></label>
                                    <div class="fileinput fileinput-new" data-provides="fileinput">
                                        <span class="btn btn-primary btn-file m-r-10">

                                            <span class="fileinput-new">Upload Service Image</span>
                                            <asp:FileUpload ID="FUimage" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                            <%--<input type="file" name="...">--%>
                                        </span>
                                        <span class="fileinput-filename"></span>
                                        <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required " ControlToValidate="FUimage"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                </div>

                                <div class="col-lg-3 col-md-3 col-sm-6">

                                    <label>Upload Header Image<span style="color: red">*</span><span>(500*500)</span></label>
                                    <div class="fileinput fileinput-new" data-provides="fileinput">
                                        <span class="btn btn-primary btn-file m-r-10">
                                            <span class="fileinput-new">Upload Header Image </span>
                                            <asp:FileUpload ID="FUHImage" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                            <%--<input type="file" name="...">--%>
                                        </span>
                                        <span class="fileinput-filename"></span>
                                        <asp:Image ID="imgH" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="FUHImage"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                                 <div class="col-lg-1 col-md-1 col-sm-12 ">
                                    <label>Sort Number<span style="color: red">*</span></label>
                                    <div class="form-group fg-line">
                                        <asp:TextBox ID="txtsortnum" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm"></asp:TextBox>
                                           <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ErrorMessage="Required" ControlToValidate="txtsortnum"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>  

                                <div class="col-lg-12 col-md-12 col-sm-12">
                                    <label>Description<span style="color: red">*</span></label>
                                    <div class="form-group fg-line">
                                        <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage=" Required" ControlToValidate="txtDescription"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>


                                <div class="col-lg-2 col-md-4 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="ChkIsCrown" runat="server" Text="Is Crown" class="filled-in" />
                                    </div>
                                </div>
                                <div class="col-lg-2 col-md-4 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="ts3" runat="server" Text="Is Display" class="filled-in" />
                                    </div>
                                </div>

                                <div class="col-lg-2 col-md-4 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="ts4" runat="server" Text="Ride in Zone 1 ?" class="filled-in" />
                                    </div>
                                </div>

                                <div class="col-lg-2 col-md-4 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="IsDisplayOnHome" runat="server" Text="Display On Home?" class="filled-in" />
                                    </div>
                                </div>

                                <div class="col-lg-1 col-md-4  col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="IsBlur" runat="server" Text="Is Blur" class="filled-in" />
                                    </div>
                                </div>
                                <div class="col-lg-2 col-md-4 col-sm-12" style="margin-top: 30px">
                                    <label>Blur Text</label>
                                    <div class="form-group fg-line">
                                        <asp:TextBox ID="txtBlurText" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm"></asp:TextBox>

                                    </div>
                                </div>

                              
                                <div class="col-lg-12 col-md-2 col-sm-12">
                                    <div class="form-group pull-right without-lable-checkbox">
                                        <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" OnClick="btnsubmit_Click" Text="Submit" />


                                        <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnsubmit" />
                <%--<asp:PostBackTrigger ControlID="lnlPanel" />
                <asp:PostBackTrigger ControlID="rptr"  />--%>
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">


    <script type="text/javascript">
        $('#FUimage').bind('change', function () {
            var maxFileSize = 5248000; // 5MB -> 5 * 1024 * 1024
            var fileUpload = $('#FUimage');

            if (fileUpload.val() == '') {
                return false;
            }
            else {
                if (fileUpload[0].files[0].size < maxFileSize) {
                    $('#btnsubmit').prop('disabled', false);
                    //$('#lblUpload').text('')
                    return true;
                } else {
                    $('#btnsubmit').prop('disabled', true);

                    alert('File too Large.. 5 MB Size Allowed.. !');

                    return false;
                }
            }
        });
    </script>
    <script>
        var file = document.getElementById('FUimage');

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
    <script type="text/javascript">

        $('#FUHImage').bind('change', function () {
            var fileUpload = $("#FUHImage")[0];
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
                        alert("Height and Width should be Grater than 500px.");
                        $(fileUpload).val('');
                        return false;
                    }
                };
            }

        });
    </script>

</asp:Content>
