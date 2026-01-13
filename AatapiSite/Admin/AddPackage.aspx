<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddPackage.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.AddPackage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-full">

        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Package</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Rides & Packages</li>
                                <li class="breadcrumb-item active" aria-current="page">Package</li>
                            </ol>
                        </nav>
                    </div>
                </div>

            </div>


        </div>

        <!-- Content Header (Page header) -->


        <div class="row">

            <div class="col-12">

                <div>

                    <div class="box">
                        <div class="box-body">
                            <div class="row">

                              <asp:UpdatePanel ID="UpClients" runat="server" class="col-md-12 col-lg-12">
                                <ContentTemplate>
                                    <div class="row">
                                        <div class="col-lg-2 col-md-4 col-sm-12">
                                            <div class="form-group ">
                                                <label>Package Type<span style="color: red">*</span></label>
                                                <asp:DropDownList runat="server" AutoPostBack="true" ID="DrpPKType" class="form-control select2" OnSelectedIndexChanged="DrpPKType_SelectedIndexChanged">

                                                    <asp:ListItem Value="0">--Select Package Type-- </asp:ListItem>
                                                    <asp:ListItem Value="Offer">Offer</asp:ListItem>
                                                    <asp:ListItem Value="Regular">Regular</asp:ListItem>
                                                    <asp:ListItem Value="AddOn">AddOn</asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required" InitialValue="0" ControlToValidate="DrpPKType" Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                            </div>
                                        </div>

                                        <div class="col-lg-2 col-md-4 col-sm-6" id="test" runat="server">
                                            <%--  <asp:Panel ID="pic" runat="server" Style="display: none">--%>
                                            <label>Offer<span style="color: red">*</span></label>
                                            <asp:DropDownList runat="server" ID="drpoffer" class="form-control select2">
                                            </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" InitialValue="0" ControlToValidate="drpoffer" Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                            <%-- </asp:Panel>--%>
                                        </div>
                                    </div>
                                </ContentTemplate>
                                <Triggers>
                                    <%--  <asp:PostBackTrigger ControlID="DrpPKType" />--%>
                                    <asp:AsyncPostBackTrigger ControlID="DrpPKType" EventName="SelectedIndexChanged" />

                                    <%--   <asp:PostBackTrigger ControlID="drpoffer"/>--%>
                                </Triggers>
                            </asp:UpdatePanel>

                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <div class="form-group ">
                                        <label>Package Name<span class="start-table" style="color: red">*</span></label>
                                        <asp:TextBox runat="server" ID="txtPackage" type="text" class="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtPackage" Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <div class="form-group without-lable-checkbox">
                                        <asp:CheckBox ID="chkdate" runat="server" Text="Is Date Based Booking ?" class="filled-in" />
                                    </div>


                                </div>

                                <%--                                        <div class="col-lg-3 col-md-6 col-sm-12">
                                            <label>Price for Kids((Including GST)<span style="color: red">*</span></label>
                                            <div class="form-group fg-line  numlimit">
                                                <asp:TextBox ID="txtPackagekides" runat="server" type="number" class="form-control input-sm" placeholder="Ex : 10000"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtPackagekides"
                                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Style="color: red" Display="Dynamic" ValidationGroup="CP"
                                                    ErrorMessage=" Enter Valid Price" ControlToValidate="txtPackagekides"
                                                    ValidationExpression="^[1-9]\d*$"></asp:RegularExpressionValidator>

                                            </div>
                                        </div>
                                        <div class="col-lg-3 col-md-6 col-sm-12">
                                            <label>Price for Adult((Including GST)<span style="color: red">*</span></label>
                                            <div class="form-group fg-line numlimit">
                                                <asp:TextBox ID="txtPackagePriceAdult" runat="server" type="number" class="form-control input-sm" placeholder="Ex : 10000"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Required" ControlToValidate="txtPackagePriceAdult"
                                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Style="color: red" Display="Dynamic" ValidationGroup="CP"
                                                    ErrorMessage=" Enter Valid Price" ControlToValidate="txtPackagePriceAdult"
                                                    ValidationExpression="^[1-9]\d*$"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>--%>

                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <label>Booking Allowed Per Day <span style="color: red">*</span></label>
                                    <div class="form-group fg-line numlimit">
                                        <asp:TextBox ID="txtBookingperday" runat="server" type="text" class="form-control input-sm"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage=" Required" ControlToValidate="txtBookingperday"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>
                                <div class="col-lg-2 col-md-2 col-sm-12">
                                    <div class="form-group">

                                        <label>Sort Number</label>
                                        <asp:TextBox ID="txtSortnum" class="form-control" type="text" runat="server"></asp:TextBox>



                                    </div>
                                </div>

                                <div class="col-lg-3 col-md-6 col-sm-12">
                                    <label>Upload Package Image</label><span style="color: red">*</span><span>(500*500)</span>

                                    <div class="fileinput fileinput-new" data-provides="fileinput">
                                        <span class="btn btn-primary btn-file m-r-10">

                                            <span class="fileinput-new">Upload Package Image<span style="color: red"></span></span>
                                            <asp:FileUpload ID="FUimage" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                            <%--<input type="file" name="...">--%>
                                        </span>
                                        <span class="fileinput-filename"></span>

                                    </div>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="FUimage"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                </div>
                                <div class="col-lg-2 col-md-4 col-sm-6">
                                    <div class="form-group without-lable-checkbox ">
                                        <asp:CheckBox ID="ts3" runat="server" Text="Is Display" class="filled-in" />
                                    </div>
                                </div>
                                <div class="col-lg-1 col-sm-4">
                                    <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                                </div>

                                <div class="col-lg-12 col-md-12 col-sm-12 without-lable-checkbox ">
                                    <label>Description<span style="color: red">*</span></label>
                                    <div class="form-group fg-line ">
                                        <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtDescription"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                    </div>
                                </div>





                                <div class="col-lg-12 col-md-12 col-sm-12 without-lable-checkbox ">
                                    <asp:Label runat="server"><h2>Price Package</h2> </asp:Label>
                                </div>

                                <hr />

                                 <div class="col-lg-2 col-md-4 col-sm-12">
                                    <label>Price for Adult((Including GST)<span style="color: red">*</span></label>
                                    <div class="form-group fg-line numlimit">
                                        <asp:TextBox ID="txtPackagePriceAdult" runat="server" type="number" class="form-control input-sm" placeholder="Ex : 10000"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Required" ControlToValidate="txtPackagePriceAdult"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" Style="color: red" Display="Dynamic" ValidationGroup="CP1"
                                            ErrorMessage=" Enter Valid Price" ControlToValidate="txtPackagePriceAdult"
                                            ValidationExpression="^[1-9]\d*$"></asp:RegularExpressionValidator>
                                    </div>

                                </div>

                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <label>Price for Kids((Including GST)</label>
                                    <div class="form-group fg-line  numlimit">
                                        <asp:TextBox ID="txtPackagekides" runat="server" type="number" class="form-control input-sm" placeholder="Ex : 10000"></asp:TextBox>
                                       
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" Style="color: red" Display="Dynamic" ValidationGroup="CP1"
                                            ErrorMessage=" Enter Valid Price" ControlToValidate="txtPackagekides"
                                            ValidationExpression="^[1-9]\d*$"></asp:RegularExpressionValidator>

                                    </div>
                                </div>
                               
                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <div class="form-group">

                                        <label>Booking Allowed From <span class="start-label" style="color: red">*</span></label>
                                        <asp:TextBox ID="txtallowdatefrom" class="form-control" TextMode="Date" runat="server"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="Required" ControlToValidate="txtallowdatefrom" Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>
                                        <%-- <input
                                type="text"
                                class="form-control"
                                placeholder="Ex: Diwali"
                              />--%>
                                    </div>
                                </div>

                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <div class="form-group">

                                        <label>Booking Allowed To <span class="start-label" style="color: red">*</span></label>
                                        <asp:TextBox ID="txtallowdateto" class="form-control" placeholder="Add Date" TextMode="Date" runat="server"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ErrorMessage="Required" ControlToValidate="txtallowdateto" Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>
                                        <%-- <input
                                type="text"
                                class="form-control"
                                placeholder="Ex: Diwali"
                              />--%>
                                    </div>
                                </div>
                                <div id="Divprice" runat="server" class="col-lg-4 col-md-4 col-sm-12" style="display: none">
                                    <div class="form-group pull-right without-lable-checkbox">
                                        <asp:Button ID="btnPrice" class="btn btn-primary  " ValidationGroup="CP1" runat="server" Text="Add Price" OnClick="btnPrice_Click" />


                                        <asp:Label ID="Labelprice" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>
                                <div class="table-responsive">
                                    <asp:Repeater ID="rptrPrice" runat="server" OnItemCommand="rptrPrice_ItemCommand">

                                        <HeaderTemplate>


                                            <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                                <thead>
                                                    <tr>
                                                        <th>Sr.No</th>
                                                        <th>Booking From</th>
                                                        <th>Booking To</th>
                                                        <th>Price For Adult</th>
                                                        <th>Price For Kids</th>
                                                        <th>Action</th>

                                                    </tr>
                                                </thead>
                                                <tbody>
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <tr>
                                                <td><%#  Container.ItemIndex + 1 %></td>

                                                <td><%#Eval("BookingFrom","{0:dd/MM/yyyy}")%></td>
                                                <td><%#Eval("BookingTo","{0:dd/MM/yyyy}")%></td>
                                                <td><%#Eval("PriceForAdult")%></td>
                                                <td><%#Eval("PriceForKids")%></td>


                                                <td>

                                                    <asp:LinkButton ID="lnkedit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("PackagePriceID")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                    </asp:LinkButton>



                                                    <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("PackagePriceID")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
                                               <i class="tab-icon-trash ti-trash"></i>
                                                    </asp:LinkButton>

                                                </td>
                                            </tr>

                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </tbody>
                                                    <tfoot>
                                                        <tr>
                                                            <th>Sr.No</th>
                                                            <th>Booking From</th>
                                                            <th>Booking To</th>
                                                            <th>Price For Adult</th>
                                                            <th>Price For Kids</th>
                                                            <th>Action</th>


                                                        </tr>

                                                    </tfoot>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>

                                </div>

                                <div class="col-lg-12 col-md-12 col-sm-12 without-lable-checkbox ">
                                    <asp:Label runat="server"><h2> Pakage Block</h2> </asp:Label>
                                </div>
                                <hr />

                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <div class="form-group">

                                        <label>Block From <span class="start-label" style="color: red">*</span></label>
                                        <asp:TextBox ID="txtbrkdatefrom" class="form-control" TextMode="Date" runat="server"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="Required" ControlToValidate="txtbrkdatefrom" Style="color: red" Display="Dynamic" ValidationGroup="CP2"></asp:RequiredFieldValidator>
                                        <%-- <input
                                type="text"
                                class="form-control"
                                placeholder="Ex: Diwali"
                              />--%>
                                    </div>
                                </div>

                                <div class="col-lg-2 col-md-4 col-sm-12">
                                    <div class="form-group">

                                        <label>Block To <span class="start-label" style="color: red">*</span></label>
                                        <asp:TextBox ID="txtbrkdateto" class="form-control" placeholder="Add Date" TextMode="Date" runat="server"></asp:TextBox>

                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ErrorMessage="Required" ControlToValidate="txtbrkdateto" Style="color: red" Display="Dynamic" ValidationGroup="CP2"></asp:RequiredFieldValidator>
                                        <%-- <input
                                type="text"
                                class="form-control"
                                placeholder="Ex: Diwali"
                              />--%>
                                    </div>
                                </div>
                                <div id="DivBreakDate" runat="server" class="col-lg-8 col-md-8 col-sm-12" style="display: none">
                                    <div class="form-group pull-right without-lable-checkbox">
                                        <asp:Button ID="BreakDate" class="btn btn-primary  " ValidationGroup="CP2" runat="server" Text="Add Break Date" OnClick="BreakDate_Click" />


                                        <asp:Label ID="Labeldate" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>

                                <asp:Repeater ID="rptrdate" runat="server" OnItemCommand="rptrdate_ItemCommand">

                                    <HeaderTemplate>


                                        <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                            <thead>
                                                <tr>
                                                    <th>Sr.No</th>
                                                    <th>Package Block From</th>
                                                    <th>Package Block TO</th>
                                                    <th>Action</th>

                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <tr>
                                            <td><%#  Container.ItemIndex + 1 %></td>

                                            <td><%#Eval("PackageFrom","{0:dd/MM/yyyy}")%></td>
                                            <td><%#Eval("PackageTo","{0:dd/MM/yyyy}")%></td>



                                            <%-- <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>
                                            <td>

                                                <asp:LinkButton ID="lnkedit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("PackageLimitID")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("PackageLimitID")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
                                               <i class="tab-icon-trash ti-trash"></i>
                                                </asp:LinkButton>

                                            </td>
                                        </tr>

                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                                    <tfoot>
                                                        <tr>
                                                            <th>Sr.No</th>
                                                            <th>Package Block From</th>
                                                            <th>Package Block TO</th>
                                                            <th>Action</th>


                                                        </tr>

                                                    </tfoot>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                                <div class="col-lg-12 col-md-12 col-sm-12">
                                    <div class="form-group pull-right without-lable-checkbox">
                                        <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" OnClick="btnsubmit_Click" Text="Submit" />


                                        <asp:Label ID="lblidsubmit" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>




                            </div>



                        </div>
                    </div>

                </div>
            </div>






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

                        return true;
                    }
                    else {
                        alert("Height and Width must be Grater than  500px.");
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
