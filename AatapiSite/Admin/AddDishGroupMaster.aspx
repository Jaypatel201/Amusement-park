<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddDishGroupMaster.aspx.cs" Inherits="AatapiSite.Admin.AddDishGroupMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Dish Group </h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Food & Beverages</li>
                                <li class="breadcrumb-item active" aria-current="page">Add Dish Group</li>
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
                            <div class="col-lg-2  col-md-4 col-sm-6">
                                <div class="form-group">

                                    <label>Select Restaurants<span style="color: red">*</span></label>

                                    <asp:DropDownList ID="Drpselectres1" runat="server" class="form-control select2" >
                                       
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage=" Select Restaurants" ControlToValidate="Drpselectres1" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-lg-2 col-md-4 col-sm-6">
                                <label>Dish Group Name<span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtDishgroup" runat="server" type="text" class="form-control input-sm" placeholder="ex.Maxican"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtDishgroup"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-6">
                              <label>Upload Icon Image<span style="color: red">*</span><span>(100*100)</span></label>
                                <div class="form-group fg-line">
                                    <span class="btn btn-primary btn-file m-r-10">
                                        <span class="fileinput-new">Upload Icon Image</span>
                                        <asp:FileUpload ID="FUimage" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                        <%--<input type="file" name="...">--%>
                                    </span>
                                    <span class="fileinput-filename"></span>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="FUimage"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                </div>
                            </div>

                              
                           
                            <div class="col-lg-2 col-md-4 col-sm-6">
                                <div class="form-group without-lable-checkbox ">
                                    <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                            </div>
                            <div class="col-lg-12 col-md-6 col-sm-6">
                                <div class="form-group pull-right mt-10 without-lable-checkbox ">
                                    <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

                                   <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>


                </div>

                
                   
                 
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnsubmit"/>
               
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
                    if (imgheight >= "100" && imgwidth >="100") {
                      
                      
                    return true;
                    }
                  else {
                        alert("Height and Width must not exceed 100px.");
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
