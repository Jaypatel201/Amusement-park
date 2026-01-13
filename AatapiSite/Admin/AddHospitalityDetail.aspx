<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" MaintainScrollPositionOnPostback="true" AutoEventWireup="true" CodeBehind="AddHospitalityDetail.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.AddHospitalityDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Hospitality </h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">Hospitality </li>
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
                        <h3>Hospitality</h3>
                        <hr />
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-12">
                        <div class="form-group ">
                            <label>Hospitality For <span style="color: red">*</span></label>
                            <asp:DropDownList runat="server" ID="drpFor" class="form-control select2">

                                <asp:ListItem Value="">Select Hospitality For </asp:ListItem>
                                <asp:ListItem Value="Entertainment">Entertainment</asp:ListItem>
                                <asp:ListItem Value="Transportation">Transportation</asp:ListItem>
                                <asp:ListItem Value="Stay">Stay</asp:ListItem>
                                <asp:ListItem Value="Stay">Special Attraction</asp:ListItem>
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required" ControlToValidate="drpFor" Style="color: red" Display="Dynamic" ValidationGroup="CP">

                            </asp:RequiredFieldValidator>
                        </div>
                    </div>


                    <%--Img 1--%>

                    <div class="col-lg-2 md-4 col-sm-12">
                        <label>Upload  Image<span style="color: red">*</span><span>(500*500)</span></label>

                        <div class="fileinput fileinput-new" data-provides="fileinput">
                            <span class="btn btn-primary btn-file ">

                                <span class="fileinput-new">Upload  Image <span style="color: red"></span></span>
                                <asp:FileUpload ID="FileUpload1" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                <%--<input type="file" name="...">--%>
                            </span>
                            <span class="fileinput-filename"></span>

                        </div>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required " ControlToValidate="FileUpload1"
                            Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                    </div>

                    <div class="col-lg-2 col-md-2 col-sm-2  without-lable-checkbox">
                        <asp:CheckBox ID="CheckBox1" runat="server" Text="Is Display " CssClass="checkbox-inline"></asp:CheckBox>
                    </div>
                    <div class="col-sm-2 col-md-2 col-lg-1">
                        <asp:Image ID="Image1" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                    </div>

                    <div class="col-lg-12 md-12 col-sm-12">
                        <label>Description <span style="color: red">*</span></label>
                        <div class="form-group fg-line">
                            <asp:TextBox ID="txtDesc" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm  ckeditor"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtDesc"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                        </div>
                    </div>


                    <div class="col-md-12 without-lable-checkbox">
                        <h3>Hospitality Details </h3>
                        <hr />
                    </div>


                    <div class="col-lg-3 md-4 col-sm-6">
                        <label>Title <span style="color: red">*</span></label>
                        <div class="form-group fg-line textlimit">
                            <asp:TextBox ID="txtTitle" runat="server" type="text" class="form-control input-sm" placeholder="ex.Hotels"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtTitle"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>

                        </div>
                    </div>

                    <%--Img 2--%>

                    <div class="col-lg-2 md-4 col-sm-12">
                        <label>Upload  Image<span style="color: red">*</span><span>(500*500)</span></label>

                        <div class="fileinput fileinput-new" data-provides="fileinput">
                            <span class="btn btn-primary btn-file ">

                                <span class="fileinput-new">Upload  Image <span style="color: red"></span></span>
                                <asp:FileUpload ID="FileUpload2" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />

                            </span>
                            <span class="fileinput-filename"></span>

                        </div>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Required " ControlToValidate="FileUpload2"
                            Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>
                    </div>


                    <div class="col-lg-2 col-md-2 col-sm-2  without-lable-checkbox">
                        <asp:CheckBox ID="chkisdisplay" runat="server" Text="Is Display " CssClass="checkbox-inline"></asp:CheckBox>
                    </div>
                    <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
                        <ContentTemplate>
                           <div class="row">
                            <div class="col-lg-2 col-md-2 col-sm-2  without-lable-checkbox">
                                <asp:CheckBox ID="chkisredirect" runat="server" Text="Is Redirect " CssClass="checkbox-inline" OnCheckedChanged="chkisredirect_CheckedChanged" AutoPostBack="true"></asp:CheckBox>
                            </div>
                            <div class="col-lg-2 col-md-4 col-sm-6 " id="test1" runat="server">
                                <asp:Panel ID="url" runat="server" Style="display: none">
                                    <asp:Label runat="server"> Url<span style="color: red">*</span></asp:Label>
                                    <div class="form-group fg-line   ">
                                        <asp:TextBox ID="txtUrl" runat="server" type="text" class="form-control input-sm" placeholder="URL" Display="Dynamic"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtUrl"
                                            Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>
                                    </div>
                                </asp:Panel>
                            </div>
                                </div>
                        </ContentTemplate>
                        <Triggers>

                            <asp:AsyncPostBackTrigger ControlID="chkisredirect" EventName="CheckedChanged" />

                        </Triggers>
                    </asp:UpdatePanel>
                    <div class="col-sm-2 col-md-6 col-lg-3">
                        <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                    </div>


                    <div class="col-lg-12 md-6 col-sm-12 without-lable-checkbox">
                        <label>Description <span style="color: red">*</span></label>
                        <div class="form-group fg-line">
                            <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtDescription"
                                Style="color: red" Display="Dynamic" ValidationGroup="CP1"></asp:RequiredFieldValidator>

                        </div>
                    </div>

                    <div id="DivAdd" runat="server" class="col-lg-12 col-md-12 col-sm-12" style="display: none">
                        <div class="form-group pull-right without-lable-checkbox">
                            <asp:Button ID="BtnAdd" class="btn btn-primary  " ValidationGroup="CP1" runat="server" Text="Add Hospitality" OnClick="BtnAdd_Click" />

                            <asp:Label ID="lblId" runat="server" Visible="false"></asp:Label>
                        </div>
                    </div>

                </div>

                <div class="col-md-12">

                    <div class="table-responsive">
                        <asp:Repeater ID="rptr" runat="server" OnItemCommand="rptr_ItemCommand">
                            <HeaderTemplate>
                                <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                    <thead>
                                        <tr>
                                            <th>Sr.no</th>
                                            <th>Title</th>
                                            <th>Image </th>
                                            <th>Action</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <tr>
                                    <td><%#  Container.ItemIndex + 1 %></td>
                                    <td>
                                        <%#Eval("Title")%>
                                    </td>




                                    <td>
                                        <img src='<%#"../"+Eval("Image")%>' style="height: 100px" /></td>


                                    <td>
                                        <asp:LinkButton ID="Linkbutton1" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("HospitalityDetailID")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                        </asp:LinkButton>

                                         <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("HospitalityDetailID")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
                                               <i class="tab-icon-trash ti-trash"></i>
                                                        </asp:LinkButton>
                                     
                                    </td>

                                </tr>

                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                                        <tfoot>
                                                            <tr>
                                                                <th>Sr.no</th>
                                                                <th>Title</th>
                                                                <th>Image </th>

                                                                <th>Action</th>
                                                            </tr>
                                                        </tfoot>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>
                    </div>

                </div>

                <div class="col-lg-12 col-md-12 col-sm-12">
                    <div class="form-group pull-right without-lable-checkbox">
                        <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" OnClick="btnsubmit_Click" Text="Submit" />
                        <asp:Label ID="lblidsubmit" runat="server" Visible="false"></asp:Label>

                    </div>
                </div>
            </div>
        </div>



    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">

     <script type="text/javascript">
        $(function () {
            var editor = CKEDITOR.instances['<%=txtDesc.ClientID %>'];
              if (editor) {
                  editor.destroy(true);
              }
              CKEDITOR.replace('<%=txtDesc.ClientID %>',
                { filebrowserImageUploadUrl: '../Upload.ashx' }); //path to "Upload.ashx"
            extraPlugins: 'imageuploader'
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
    <script type="text/javascript">

        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#chkisredirect').selectpicker();


                }
            });
        };
    </script>
    
    <%-- <script type="text/javascript">
        $(function () {
            CKEDITOR.replace('<%=txtDescription.ClientID %>',
                { filebrowserImageUploadUrl: '../Upload.ashx' }); //path to "Upload.ashx"
            extraPlugins: 'imageuploader'
        });
    </script>--%>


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
