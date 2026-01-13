<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddCareer.aspx.cs" Inherits="AatapiSite.Admin.AddCareer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Career </h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Admin Set Up </li>
                                <li class="breadcrumb-item active" aria-current="page">Add Career </li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>



        <div class="card">


            <div class="card-body card-padding">
                <div class="row">
                    <div class="col-md-12">
                        <h3>Career</h3>
                        <hr />
                    </div>

                    <div class="col-lg-3 col-md-4 col-sm-6">
                        <label>Title <span style="color: red">*</span></label>
                        <div class="form-group fg-line ">
                            <asp:TextBox ID="txtTitle" runat="server" type="text" class="form-control input-sm" placeholder="ex.Carnival Parade"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtTitle"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                        </div>
                    </div>

                 
                    <div class="col-lg-3 col-md-4 col-sm-6">
                        <label>Required Basic Qualifications <span style="color: red">*</span></label>
                        <div class="form-group fg-line ">
                            <asp:TextBox ID="txtrbq" runat="server" type="text" class="form-control input-sm" placeholder="ex.Carnival Parade"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtrbq"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                        </div>
                    </div>
                    <div class="col-lg-2 col-md-2 col-sm-2  without-lable-checkbox">
                        <asp:CheckBox ID="chkdisplay" runat="server" Text="Is Display " CssClass="checkbox-inline"></asp:CheckBox>
                    </div>

                       <div class="col-lg-12 col-md-12 col-sm-12">
                        <label>Sort Description <span style="color: red">*</span></label>
                        <div class="form-group fg-line ">
                            <asp:TextBox ID="TxtSort" runat="server" type="text" TextMode="MultiLine" class="form-control input-sm" ></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="TxtSort"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                        </div>
                    </div>
                  

                    <div class="col-lg-12 col-md-12 col-sm-12">
                    <div class="form-group pull-right without-lable-checkbox">
                        <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" OnClick="btnsubmit_Click" Text="Submit" />
                        <asp:Label ID="lblid" runat="server" Visible="false"></asp:Label>

                    </div>
                </div>
              

                </div>

                

                
            </div>
        </div>



    </div>



</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
    <script type="text/javascript">
        $('#FileUpload2').bind('change', function () {
            var maxFileSize = 5248000; // 5MB -> 5 * 1024 * 1024
            var fileUpload = $('#FileUpload2');

            if (fileUpload.val() == '') {
                return false;
            }
            else {
                if (fileUpload[0].files[0].size < maxFileSize) {
                    $('#BtnAdd').prop('disabled', false);
                    //$('#lblUpload').text('')
                    return true;
                } else {
                    $('#BtnAdd').prop('disabled', true);

                    alert('File too Large.. 5 MB Size Allowed.. !');

                    return false;
                }
            }
        });
    </script>
    <script type="text/javascript">

        $('#FileUpload2').bind('change', function () {
            var fileUpload = $("#FileUpload2")[0];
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
                    if (imgheight >= "600" && imgwidth >= "1300") {

                        return true;
                    }
                    else {
                        alert("Height and Width must be greater than 1300*600.");
                        $(fileUpload).val('');
                        return false;
                    }
                };
            }

        });
    </script>
</asp:Content>
