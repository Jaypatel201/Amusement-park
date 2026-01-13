<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddAttractionCategory.aspx.cs"  ValidateRequest="false" Inherits="AatapiSite.Admin.AddAttractionCategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title"> Add Attraction Catagory</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Rides & Packages</li>
                                <li class="breadcrumb-item active" aria-current="page">Attraction Catagory</li>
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
                                <div class="row sm-12">
                                    <div class="col-lg-3 col-md-6 col-sm-6">
                                        <label>Attraction Category Title<span style="color: red">*</span></label>
                                        <div class="form-group fg-line textlimit">
                                            <asp:TextBox ID="txtTitle" runat="server" type="text"  placeholder="ex: Attraction Category Title here" class="form-control input-sm" ></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtTitle"
                                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>

                                    <div class=" col-lg-3 col-md-6 col-sm-6">
                                        <label>Upload Catagory Image</label><span style="color: red">*</span><span>(500*500)</span>

                                        <div class="fileinput fileinput-new" data-provides="fileinput">
                                            <span class="btn btn-primary btn-file m-r-10">
                                                <span class="fileinput-new">Upload Attraction  Image<span style="color: red"></span></span>
                                                <asp:FileUpload ID="FUimage" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                                <%--<input type="file" name="...">--%>
                                            </span>
                                            <span class="fileinput-filename"></span>

                                        </div>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="FUimage"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>

                                     <div class="col-sm-3">
                            <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                        </div>
                             
                                    <div  class="col-lg-3 col-md-6 col-sm-12">
                                        
                                                <div class="form-group without-lable-checkbox ">
                                                    <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                                                </div>
                                    </div>
                                    
                                
                                    <div class="col-lg-12 col-md-12 col-sm-12">
                                        <label>Description<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                            <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                                            
                                             <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtDescription"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                   <div class="col-lg-12 col-md-12 col-sm-12">
                                        <div class="form-group" style="float: right; padding-top:40px ;">
                                            <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />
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
        $('#FUimage').bind('change', function () {
            var maxFileSize = 5248000; // 5MB -> 5 * 1024 * 1024
            var fileUpload = $('#FUimage');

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
                      
                        //alert("Uploaded image has valid Height and Width.");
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
