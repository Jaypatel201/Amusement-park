<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ViewEventWiseSchedule.aspx.cs" Inherits="AatapiSite.Admin.ViewEventWiseSchedule" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-header">
        <div class="d-flex align-items-center">
            <div class="me-auto">

                <h3 class="page-title">View Event Wise Schedule</h3>
            </div>

        </div>
    </div>

   <section class="content">

        <div class="row">
            <div class="col-12">
                <div>
                    <div class="box">
                        <div class="box-body">


                            <div class="row">
                                <div class="col-md-12 mb-4">

                                    <div>
                                        <div class="row">
                                            <div class="col-lg-12 col-md-12">
                                                <div class="form-group mt-4 float-end">
                                                    <a id="AnchorAdd" runat="server" href="ManageEventWiseSchedule.aspx" class="btn btn-primary" style="display:none"><i></i>Add Event Wise Schedule</a>
                                                    <!-- <label class="form-label d-block">Button:</label> -->
                                                    <%-- <button id="btnCreate" runat="server" type="button" class="btn btn-primary" onserverclick="btnSubmit_ServerClick">
                                                        <i class="ti-save-alt"></i> Create New Inquiry
                                                    </button>--%>
                                                </div>
                                            </div>

                                        </div>

                                    </div>

                                </div>

                                <div id="DivAllAccess" runat="server" class="col-md-12" style="display:none">

                                    <div class="table-responsive">
                                        <asp:Repeater ID="rptrAllAccess" runat="server" OnItemCommand="rptr_ItemCommand">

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

                                                   <td><%#Eval("ET.EventName")%></td>

                                            <td><%#Eval("ES.ScheduleDate","{0:dd/MM/yyyy}")%></td>
                                            <td><%#Eval("ES.ScheduleName")%></td>
                                            <td><%#Eval("ES.TimeFrom","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.TimeTo","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.VenuType").ToString() == "2" ? "Rides Wise":"Normal Wise" %></td>
                                            

                                                    <td>

                                                       <%-- <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>

                                                        <a href='<%#"ManageEventWiseSchedule.aspx?II="+Eval("ES.EventWiseScheduleId")%>'class="btn btn-sm btn-outline-primary"><span class="fa fa-pencil">
                                                       
                                                    </span></a>
                                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("ES.EventWiseScheduleId")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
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

                                <div id="DivViewOnlyAccess" runat="server" class="col-md-12" style="display:none">

                                    <div class="table-responsive">
                                        <asp:Repeater ID="rptrViewOnly" runat="server" OnItemCommand="rptr_ItemCommand">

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
                                                           
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <td><%#  Container.ItemIndex + 1 %></td>

                                                  <td><%#Eval("ET.EventName")%></td>

                                            <td><%#Eval("ES.ScheduleDate","{0:dd/MM/yyyy}")%></td>
                                            <td><%#Eval("ES.ScheduleName")%></td>
                                            <td><%#Eval("ES.TimeFrom","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.TimeTo","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.VenuType")%></td>
                                            

                                                  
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
                                                        </tr>

                                                    </tfoot>
                                                </table>
                                            </FooterTemplate>
                                        </asp:Repeater>

                                    </div>

                                </div>
                                <div id="DivEditOnlyAccess" runat="server" class="col-md-12" style="display:none">

                                    <div class="table-responsive">
                                        <asp:Repeater ID="repeaterEditOnly" runat="server" OnItemCommand="rptr_ItemCommand">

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

                                                     <td><%#Eval("ET.EventName")%></td>

                                            <td><%#Eval("ES.ScheduleDate","{0:dd/MM/yyyy}")%></td>
                                            <td><%#Eval("ES.ScheduleName")%></td>
                                            <td><%#Eval("ES.TimeFrom","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.TimeTo","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.VenuType")%></td>
                                            

                                                    <td>

                                                       <%-- <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>

                                                        <a href='<%#"ManageEventWiseSchedule.aspx?II="+Eval("ES.EventWiseScheduleId")%>'class="btn btn-sm btn-outline-primary"><span class="fa fa-pencil">
                                                       
                                                    </span></a>
                                                       <%-- <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
                                               <i class="tab-icon-trash ti-trash"></i>
                                                        </asp:LinkButton>--%>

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
                                <div  id="DivDeleteOnlyAccess" runat="server" class="col-md-12" style="display:none">

                                    <div class="table-responsive">
                                        <asp:Repeater ID="rptrDeleteOnly" runat="server" OnItemCommand="rptr_ItemCommand">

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
 <td><%#Eval("ET.EventName")%></td>

                                            <td><%#Eval("ES.ScheduleDate","{0:dd/MM/yyyy}")%></td>
                                            <td><%#Eval("ES.ScheduleName")%></td>
                                            <td><%#Eval("ES.TimeFrom","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.TimeTo","{0:HH:mm}")%></td>
                                            <td><%#Eval("ES.VenuType")%></td>
                                            

                                                    <td>

                                                       <%-- <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>

<%--                                                        <a href='<%#"AddArticle.aspx?II="+Eval("ArticleId")%>'class="btn btn-sm btn-outline-primary"><span class="fa fa-pencil">
                                                       
                                                    </span></a>--%>
                                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("ES.EventWiseScheduleId")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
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
                                 <div  id="DivNoAccess" runat="server" class="col-md-12" style="display:none">
                                     <h2 style="color:red"> You do not have rights to view data on this page ! contact administrator.</h2>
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
        </div>
        <!-- /.row -->
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
