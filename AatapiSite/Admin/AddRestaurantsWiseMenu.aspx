<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddRestaurantsWiseMenu.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.AddRestaurantsWiseMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="vendors/bower_components/bootstrap-select/dist/css/bootstrap-select.css" rel="stylesheet">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Restaurants Wise Menu</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Food & Beverages</li>
                                <li class="breadcrumb-item active" aria-current="page">Restaurants Wise Menu</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>




                <div class="card" id="DivAdd" runat="server">


                    <div class="card-body card-padding">
                        <div class="row">
                            
        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div class="row">
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <div class="form-group">

                                    <label>Select Restaurants<span style="color: red">*</span></label>

                                    <asp:DropDownList ID="drpRestaurants" runat="server" class="form-control select2" OnSelectedIndexChanged="drpRestaurants_SelectedIndexChanged" AutoPostBack="true">
                                        <%--  <asp:ListItem Value="0">Select Restaurants</asp:ListItem>
                                                   <asp:ListItem  Value="1">Red hunt</asp:ListItem>
                                                   <asp:ListItem  Value="2">Hungry Birds</asp:ListItem>--%>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage=" Select Restaurants" ControlToValidate="drpRestaurants" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <div class="form-group">

                                    <label>Select Dish Type<span style="color: red">*</span></label>

                                    <asp:DropDownList ID="DrpDishType" runat="server" class="form-control select2">
                                       
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage=" Select Dish Type" ControlToValidate="DrpDishType" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                </div>

                            </div>
                     <div class="col-lg-3 col-md-4 col-sm-12">
                                <div class="form-group">

                                    <label>Select Dish Group<span style="color: red">*</span></label>

                                    <asp:DropDownList ID="DrpDishGroup" runat="server" class="form-control select2">
                                        <%--                                                                     <asp:ListItem Value="0">Select Dish Group </asp:ListItem>
                                                   <asp:ListItem  Value="1">Veg</asp:ListItem>
                                                   <asp:ListItem  Value="2">Non.Veg</asp:ListItem>--%>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Select Dish Group" ControlToValidate="DrpDishGroup" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                </div>

                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>Item Name<span style="color: red">*</span></label>
                                <div class="form-group fg-line ">
                                    <asp:TextBox ID="txtItemName" runat="server" type="text" class="form-control input-sm" placeholder="ex.VadaPav"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtItemName"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>

                </div>

                   </ContentTemplate>
            <Triggers>
             <%--   <asp:PostBackTrigger ControlID="drpRestaurants" />--%>
              <asp:PostBackTrigger ControlID="DrpDishType" />

            <%--    <asp:AsyncPostBackTrigger ControlID="drpRestaurants"  EventName="SelectedIndexChanged"/>--%>
            </Triggers>
        </asp:UpdatePanel>
                           
                            <div class="col-lg-3 col-md-4 col-sm-12 numlimit">
                                <label>Item Price<span style="color: red">*</span></label>
                                <div class="form-group fg-line ">
                                    <asp:TextBox ID="txtItemprice" runat="server" type="text" class="form-control input-sm" placeholder="ex.50"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtItemprice"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>


                                </div>
                            </div>
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>Search Tags<span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtsearch" runat="server" type="text" class="form-control input-sm" placeholder="ex.VadaPav"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtsearch"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                </div>
                            </div>

                            <div class="col-lg-2 col-md-3 col-sm-12">
                                <label>Food Preparation Time<span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtfpt" TextMode="Time" runat="server" type="text" class="form-control input-sm "></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Required" ControlToValidate="txtfpt"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                </div>
                            </div>
                            <%-- <div class="col-lg-3 col-md-4 col-sm-12">
                                        <label>Upload Image<span style="color: red">*</span></label>
                                        <div class="form-group fg-line">
                                              <span class="btn btn-primary btn-file m-r-15">
                                       
                                        <span class="fileinput-new">Upload Image<span style="color: red"></span></span>
                                        <asp:FileUpload ID="FUimage" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                        
                                    </span>
                                    <span class="fileinput-filename"></span>

                                     <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required Upload Image " ControlToValidate="FUimage"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                           
                                        </div>
                                    </div>--%>
                           
                              <div class="col-lg-2 col-md-2  col-sm-6 without-lable-checkbox">
                                <div class="form-group">
                                    <asp:CheckBox ID="chkAvailable" runat="server" Text="Is Available" class="filled-in" />
                                </div>
                            </div>
                            <div class="col-lg-2 col-md-2  col-sm-6 without-lable-checkbox">
                                <div class="form-group">
                                    <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                                </div>
                            </div>

                            <div class="col-lg-12 col-md-12 col-sm-12 ">
                                <label>Description<span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtDescription"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                          
                            <div class="col-lg-3 col-md-4 col-sm-12">
                                <label>Upload Image<span style="color: red">*</span><span>(500*500)</span></label>
                                <div class="fileinput fileinput-new" data-provides="fileinput">
                                    <span class="btn btn-primary btn-file m-r-10">

                                        <span class="fileinput-new">Upload Image </span>
                                        <asp:FileUpload ID="FUimage" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                        <%--<input type="file" name="...">--%>
                                            </span>
                                    <span class="fileinput-filename"></span>

                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="FUimage"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                            </div>
                             <div class="col-lg-2 col-md-4 col-sm-12">
                                <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                            </div>

                            <div class="col-lg-12 col-md-6  col-sm-12">
                                <div class="form-group without-lable-checkbox" style="float: right">
                                    <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" OnClick="btnsubmit_Click" Text="Submit" />


                                    <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                                </div>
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
     <script>

        // A $( document ).ready() block.
        $(document).ready(function () {
            $('.select2').selectpicker();
     <%-- $(function () {
            CKEDITOR.replace('<%=txtDescription.ClientID %>',
           
          { filebrowserImageUploadUrl: '../Upload.ashx' }); //path to "Upload.ashx"
            extraPlugins: 'imageuploader'
        });--%>
        });
    </script>
    <script type="text/javascript">

        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('.select2').selectpicker();

                  <%--  $(function () {
                        CKEDITOR.replace('<%=txtDescription.ClientID %>',
                      
                       { filebrowserImageUploadUrl: '../Upload.ashx' }); //path to "Upload.ashx"
                        extraPlugins: 'imageuploader'
                    });--%>
                }
            });
        };
    </script>
</asp:Content>
