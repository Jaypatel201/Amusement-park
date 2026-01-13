<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ViewReviews.aspx.cs" Inherits="AatapiSite.Admin.ViewReviews" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="content-header">
        <div class="d-flex align-items-center">
            <div class="me-auto">

                <h3>View Reviews</h3>
            </div>



        </div>
    </div>

    <!-- Main content -->
    <section class="content">
        <div class="col-12">
            <div>
                <div class="box">
                    <div class="box-body">
                        <div id="DivViewOnlyAccess" runat="server" class="col-md-12" style="display: none">
                            <div class="row">
                                <div class="col-md-12">

                                    <div class="table-responsive">

                                        <div class="table-responsive">
                                            <asp:Repeater ID="rptr" runat="server" OnItemCommand="rptr_ItemCommand">
                                                <HeaderTemplate>
                                                    <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                                        <thead>
                                                            <tr>

                                                                <th>Sr.No</th>
                                                                <th>User Name</th>
                                                                <th>Review Date</th>
                                                                <th>Rating</th>
                                                                <th>Review Remarks</th>
                                                                <th>Action</th>


                                                            </tr>
                                                        </thead>

                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>

                                                    <tr>
                                                        <td><%#  Container.ItemIndex + 1 %></td>
                                                        <td><%#Eval("Username")%></td>

                                                        <td><%#Eval("ReviewDate" , "{0:dd/MM/yyyy}")%></td>
                                                        <td><%#Eval("Rating")%></td>
                                                        <td><%#Eval("ReviewRemark")%></td>



                                                        <td>

                                                            <%--      <asp:LinkButton ID="lnkEdit" runat="server" CommandName="Edit" ToolTip="Edit" CommandArgument='<%#Eval("RestaurantreviewId")%>' class="btn btn-sm btn-outline-primary"><i class="tab-icon-pencil ti-pencil"></i>
                                </asp:LinkButton>--%>



                                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("RestaurantreviewId")%>' class="btn btn-sm btn-outline-danger " OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="tab-icon-trash ti-trash"></i>
                                </asp:LinkButton>
                                                        </td>
                                                    </tr>


                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </tbody>
                               
                                        <tfoot>
                                            <tr>
                                                <th>Sr.No</th>
                                                <th>User Name</th>
                                                <th>Review Date</th>
                                                <th>Rating</th>
                                                <th>Review Remarks</th>
                                                <th>Action</th>
                                            </tr>
                                        </tfoot>
                                                    </table>
                                   
                   
                                                </FooterTemplate>
                                            </asp:Repeater>

                                        </div>
                                    </div>

                                </div>


                            </div>
                            <!-- /.box-body -->
                        </div>

                        <div id="DivNoAccess" runat="server" class="col-md-12" style="display: none">
                            <h2 style="color: red">You do not have rights to view data on this page ! contact administrator.</h2>
                        </div>
                    </div>




                </div>


            </div>

        </div>
        <!-- /.row -->
        <%-- </section>--%>
        <!-- /.content -->
        <%--  </div>--%>
    </section>



</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
