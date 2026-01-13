<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddMarquee.aspx.cs" Inherits="AatapiSite.Admin.AddMarquee" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Marquee </h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page"> Marquee </li>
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
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>
                                    Marquee For 
                                                                   
                                    <span class="start-lable"><span style="color: red">*</span></span>

                                </label>
                                <asp:DropDownList ID="drpMarquee" runat="server" class="form-control select2" OnSelectedIndexChanged="drpMarquee_SelectedIndexChanged" AutoPostBack="true">
                                   <asp:ListItem Value="0" Text="--Select Marquee For--"></asp:ListItem>
                                    <asp:ListItem Value="Home">Home</asp:ListItem>
                                    <asp:ListItem Value="Packages">Packages</asp:ListItem>
                                    <asp:ListItem Value="Rides">Rides</asp:ListItem>
                                    <asp:ListItem Value="RidesDetails">RidesDetails</asp:ListItem>
                                    <asp:ListItem Value="ViewCart">ViewCart</asp:ListItem>
                                    <asp:ListItem Value="PaymentResponse">PaymentResponse</asp:ListItem>
                                </asp:DropDownList>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Select Marquee For" ControlToValidate="drpMarquee" Display="Dynamic" InitialValue="0" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>

                            </div>
                       
                        <div class="col-lg-4 col-md-4 col-sm-12">
                            <label>Marquee Text<span style="color: red">*</span></label>
                            <div class="form-group fg-line ">
                                <asp:TextBox ID="txtMarquee" runat="server" type="text" class="form-control input-sm"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required!" ControlToValidate="txtMarquee"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                            </div>
                        </div>

                        <div class="col-lg-3 col-md-4 col-sm-12">
                            <div class="form-group without-lable-checkbox ">
                                <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                            </div>
                        </div>
                      
                        <div class="col-lg-2 col-md-12 col-sm-12">
                            <div class="form-group pull-right mt-10  ">
                                <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

                                <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>


                </div>

                
                   
                 
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnsubmit" />
               
                
               <%-- <asp:PostBackTrigger ControlID="Drpselectres1" />--%>
                <%--<asp:PostBackTrigger  ControlID="DrpRestaurant" />--%>
                <%--<asp:PostBackTrigger  ControlID="FUimage"/>--%>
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
                    if (imgheight <= "100" && imgwidth <= "100") {

                        alert("Uploaded image has valid Height and Width.");
                        return true;
                    }
                    else {
                        alert("Height and Width must not exceed 50px.");
                        $(fileUpload).val('');
                        return false;
                    }

                };
            }

        });
    </script>
    <script type="text/javascript">
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#btnsubmit').selectpicker();
                    //$('#DrpRestaurant').selectpicker();

                }
            });
        };
    </script>
</asp:Content>
