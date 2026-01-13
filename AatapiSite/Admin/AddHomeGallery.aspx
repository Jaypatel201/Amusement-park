<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddHomeGallery.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.AddHomeGallery" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Home Gallery</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Admin Set Up</li>
                                <li class="breadcrumb-item active" aria-current="page">Home Gallery</li>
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
                        

                            <div class="col-lg-3 md-3 col-sm-6">
                                <label>Name<span style="color: red">*</span></label>
                                <div class="form-group fg-line textlimit">
                                    <asp:TextBox ID="txtName" runat="server" type="text" class="form-control input-sm" placeholder="ex:Name Here"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtName"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>
                             <div class="col-lg-2 col-md-2 col-sm-4">
                                <label>Upload Image<span style="color: red">*</span><span>(500*500)</span></label>
                                <div class="fileinput fileinput-new" data-provides="fileinput">
                                    <span class="btn btn-primary btn-file m-r-10">
                                        <span class="fileinput-new">Upload  Image </span>

                                        <asp:FileUpload ID="FileUpload1" runat="server" type="file" ClientIDMode="Static" accept="..jpg,.png,.PNG,.JPG,.jpeg,.JPEG" />
                                        <%--<input type="file" name="...">--%>
                                            </span>
                                    <span class="fileinput-filename"></span>

                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required Image" ControlToValidate="FileUpload1"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                            </div>
                           
                           

                          
                    


                        
                        <div class="col-lg-2 col-md-2 col-sm-2  without-lable-checkbox">
                                <asp:CheckBox ID="chkisdisplay" runat="server" Text="Is Display " CssClass="checkbox-inline"></asp:CheckBox>
                            </div>


                             <div class="col-lg-2 col-md-4 col-sm-6">
                                <asp:Image ID="img" runat="server" Visible="false" CssClass="img-responsive center-block" Style="height: 100px" />
                            </div>
                        <div class="col-lg-3 col-md-3 col-sm-12">
                            <div class="form-group without-lable-checkbox pull-right ">
                                <asp:Button ID="btnsubmit" class="btn btn-primary" ValidationGroup="CP" runat="server" Text="Submit" OnClick="btnsubmit_Click" />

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
