<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ManageEventWiseSchedule.aspx.cs" ValidateRequest="false" Inherits="AatapiSite.Admin.ManageEventWiseSchedule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">Add Event Wise Schedule </h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page"> Event Management</li>
                                <li class="breadcrumb-item active" aria-current="page">Event Wise Schedule </li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>

    </div>
    <div class="container-fluid">
        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Always" ChildrenAsTriggers="true">
            <ContentTemplate>
              
                <div class="card" id="DivAdd" runat="server">


                    <div class="card-body card-padding">
                        <div class="row">
                            <div class="col-lg-2 col-md-4 col-sm-12">
                                        <div class="form-group">
                                                                <label>
                                                                    Select Event <span style="color: red">*</span>
                                                                </label>
                                                                <asp:DropDownList ID="DrpGC" runat="server" class="form-control select2" >
                                                                    
                                                                </asp:DropDownList>
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Event Type" ControlToValidate="DrpGC" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                                            </div>
                                    
                                    </div>

                            <div class="col-lg-2 col-md-4 col-sm-12">
                                <label>Date <span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtdate" runat="server" TextMode="Date" class="form-control input-sm "></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtdate"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>

                            <div class="col-lg-2 col-md-4 col-sm-12">
                                <label> Schedule Name <span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtName" runat="server" type="text" class="form-control input-sm " placeholder="ex: Schedule Name Here"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtName"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>

                            

                            <div class="col-lg-1 col-sm-12 col-md-4">
                                <label>Time From <span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txttimefrom" runat="server" TextMode="Time" class="form-control input-sm "></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txttimefrom"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>

                             <div class="col-lg-1 col-sm-12 col-md-4">
                                <label>Time To <span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txttimeto" runat="server" TextMode="Time" class="form-control input-sm "></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="Required" ControlToValidate="txttimeto"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>

                               <div class="col-lg-2 col-md-4 col-sm-12">
                                        <div class="form-group">
                                                                <label>
                                                                    Select Venue Type<span style="color: red">*</span>
                                                                </label>
                                                                <asp:DropDownList ID="drpVenutype" runat="server" class="form-control select2" AutoPostBack="true" OnSelectedIndexChanged="drpVenutype_SelectedIndexChanged">
                                                                     <asp:ListItem Value="0">Select Venue Type </asp:ListItem>
                                                   <asp:ListItem  Value="1">Normal Wise</asp:ListItem>
                                                   <asp:ListItem  Value="2">Rides Wise</asp:ListItem>
                                                                </asp:DropDownList>
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Select Venue Type" ControlToValidate="drpVenutype" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                                            </div>
                                    
                                    </div>
                            <div class="col-lg-2 col-md-4 col-sm-12 " ID="test1" runat="server" >
                                    <asp:Panel ID="drp" runat="server"  Style="display: none">
                                        <asp:Label runat="server"> Ride<span style="color: red">*</span></asp:Label>
                                        <div class="form-group fg-line   ">
                                           <asp:DropDownList ID="drpride" runat="server" class="form-control select2" >
                                                                   
                                                                </asp:DropDownList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required" ControlToValidate="drpride"
                                                Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>
                                        </div>
                                    </asp:Panel>
                                </div>

                            <div class="col-lg-2 col-md-4 col-sm-12">
                                <label>Schedule Sequence <span style="color: red">*</span></label>
                                <div class="form-group fg-line">
                                    <asp:TextBox ID="txtschedulesequences" runat="server" type="text" class="form-control input-sm " placeholder="ex: Schedule Sequence Here"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtschedulesequences"
                                        Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                                </div>
                            </div>

                       
                               <div class="col-lg-12  col-md-12 col-sm-12">
                            <label>Description<span style="color: red">*</span></label>
                            <div class="form-group fg-line">
                                <asp:TextBox ID="txtDescription" TextMode="MultiLine" ClientIDMode="Static" runat="server" type="text" class="form-control input-sm ckeditor"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage=" Required " ControlToValidate="txtDescription"
                                    Style="color: red" Display="Dynamic" ValidationGroup="CP"></asp:RequiredFieldValidator>

                            </div>
                        </div>
                               <div class="col-lg-2  col-md-4 col-sm-12">
                                <div class="form-group without-lable-checkbox ">
                                    <asp:CheckBox ID="chkDisplay" runat="server" Text="Is Display" class="filled-in" />
                                </div>
                            </div>
                                 <div class="col-lg-10  col-md-12 col-sm-12">
                            <div class="form-group pull-right without-lable-checkbox">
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
             
                   <asp:AsyncPostBackTrigger ControlID="drpVenutype" EventName="SelectedIndexChanged" />
                <asp:PostBackTrigger ControlID="rptr"  />
            </Triggers>
        </asp:UpdatePanel>
    </div>

        <div class="content-header">
        <div class="d-flex align-items-center">
            <div class="me-auto">

                <h3>View Already Added Event Wise Schedule </h3>
            </div>



        </div>
    </div>

 
  

     <div class="row">
            <div class="col-12">
                <div>
                    <div class="box">
                        <div class="box-body">

                                        <div class="col-md-12">

                                           <div class="table-responsive">
                                <asp:Repeater ID="rptr" runat="server" OnItemCommand="rptr_ItemCommand">
                                    <HeaderTemplate>
                                        <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                            <thead>
                                                <tr>
                                                    <th>Sr.No</th>
                                                    <th>Event Type</th>
                                                    <th>Date</th>
                                                    <th>Schedule Name </th>
                                                    <th>Time From</th>
                                                    <th>Time To  </th>
                                                    <th>Venue Type</th>
                                                    <th>Action</th>

                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>

                                        <tr>
                                            <td><%#  Container.ItemIndex + 1 %></td>
                                            <td><%#Eval("EventId")%></td>

                                            <td><%#Eval("ScheduleDate")%></td>
                                            <td><%#Eval("ScheduleName")%></td>
                                            <td><%#Eval("TimeFrom")%></td>
                                            <td><%#Eval("TimeTo")%></td>
                                            <td><%#Eval("VenuType").ToString() == "2" ? "Rides Wise":"Normal Wise" %></td>
                                            

                                            <td>

                                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" ToolTip="Edit" CommandArgument='<%#Eval("EventWiseScheduleId")%>' class="btn btn-sm btn-outline-primary "> <span class="fa fa-pencil">
                                                       
                                                    </span>
                                </asp:LinkButton>



                                                <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("EventWiseScheduleId")%>' class="btn btn-sm btn-outline-danger" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')">  <i class="tab-icon-trash ti-trash"></i>
                                </asp:LinkButton>
                                            </td>
                                        </tr>


                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                               
                                        <tfoot>
                                            <tr>
                                                    <th>Sr.No</th>
                                                    <th>Event Type</th>
                                                    <th>Date</th>
                                                    <th>Schedule Name </th>
                                                    <th>Time From</th>
                                                    <th>Time To  </th>
                                                    <th>Venue Type</th>
                                                    <th>Action</th>

                                                </tr>
                                        </tfoot>
                                        </table>
                                   
                   
                                    </FooterTemplate>
                                </asp:Repeater>

                            </div>

                                        </div>


                                    </div>
                                    <!-- /.box-body -->
                                </div>

                        



                    </div>


                </div>

            </div>
            <!-- /.row -->
            <%-- </section>--%>
            <!-- /.content -->
            <%--  </div>--%>
        
        <!-- /.row -->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">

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

        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#drpVenutype').selectpicker();
                    $(function () {
                        CKEDITOR.replace('<%=txtDescription.ClientID %>',
                       { filebrowserImageUploadUrl: '../Upload.ashx' }); //path to "Upload.ashx"
                        extraPlugins: 'imageuploader'
                    });
                }
            });
        };
    </script>
    <script type="text/javascript">
        $(function () {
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
  <%--   <script type="text/javascript">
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
    </script>--%>
</asp:Content>
