<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ViewMapPointer.aspx.cs" Inherits="AatapiSite.Admin.ViewMapPointer" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">


        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">View Map Pointer</h3>

                </div>
            </div>
        </div>
        <!-- Main content -->




                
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
                                                        <a id="AnchorAdd" runat="server" href="AddMapPointer.aspx" class="btn btn-primary" style="display: none"><i></i>Add Map Pointer</a>
                                                        <!-- <label class="form-label d-block">Button:</label> -->
                                                        <%-- <button id="btnCreate" runat="server" type="button" class="btn btn-primary" onserverclick="btnSubmit_ServerClick">
                                                        <i class="ti-save-alt"></i> Create New Inquiry
                                                    </button>--%>
                                                    </div>
                                                </div>

                                            </div>

                                        </div>

                                    </div>

                                    <div id="DivAllAccess" runat="server" class="col-md-12" style="display: none">

                                        <div class="table-responsive">
                                            <asp:Repeater ID="rptrAllAccess" runat="server" OnItemCommand="rptr_ItemCommand">

                                                <HeaderTemplate>


                                                    <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                                        <thead>
                                                             <tr>
                                                            <th>Sr.No</th>
                                                            <th>Map Group</th>
                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>
                                                        </thead>
                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                        <td><%#  Container.ItemIndex + 1 %></td>

                                                    <td><%#Eval("MapGroupName")%></td>
                                                    <td><%#Eval("Name")%></td>
                                                    <td><%#Eval("Latitude")%></td>

                                                    <td><%#Eval("Longitude")%></td>
                                                        <td><%#Eval("Image")%></td>
                                                        <td>

                                                            <%-- <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>

<%--                                                           <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("MapPointerId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>

                                                              <a href='<%#"AddMapPointer.aspx?II="+Eval("MapPointerId")%>' class="btn btn-sm btn-outline-primary"><span class="fa fa-pencil"></span></a>

                                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("MapPointerId")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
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
                                                            <th>Map Group</th>

                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>

                                                    </tfoot>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>

                                        </div>

                                    </div>

                                    <div id="DivViewOnlyAccess" runat="server" class="col-md-12" style="display: none">

                                        <div class="table-responsive">
                                            <asp:Repeater ID="rptrViewOnly" runat="server" OnItemCommand="rptr_ItemCommand">

                                                <HeaderTemplate>


                                                    <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                                        <thead>
                                                             <tr>
                                                            <th>Sr.No</th>
                                                                                                                             <th>Map Group</th>

                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>
                                                        </thead>
                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                         <td><%#  Container.ItemIndex + 1 %></td>

                                                    <td><%#Eval("MapGroupName")%></td>
                                                    <td><%#Eval("Name")%></td>
                                                    <td><%#Eval("Latitude")%></td>
                                                    <td><%#Eval("Longitude")%></td>
                                                    <td><%#Eval("Image")%></td>

                        
                                                    </tr>

                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </tbody>
                                                    <tfoot>
                                                        <tr>
                                                            <th>Sr.No</th>                                                            <th>Map Group</th>

                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>

                                                    </tfoot>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>

                                        </div>

                                    </div>
                                    <div id="DivEditOnlyAccess" runat="server" class="col-md-12" style="display: none">

                                        <div class="table-responsive">
                                            <asp:Repeater ID="repeaterEditOnly" runat="server" OnItemCommand="rptr_ItemCommand">

                                                <HeaderTemplate>


                                                    <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                                        <thead>
                                                             <tr>
                                                            <th>Sr.No</th>
                                                                                                                             <th>Map Group</th>

                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>
                                                        </thead>
                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                       <td><%#  Container.ItemIndex + 1 %></td>

                                                    <td><%#Eval("MapGroupName")%></td>
                                                    <td><%#Eval("Name")%></td>
                                                    <td><%#Eval("Latitude")%></td>
                                                    <td><%#Eval("Longitude")%></td>
                                                    <td><%#Eval("Image")%></td>


                                                        <%-- <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>
<td>
                                                       <a href='<%#"AddMapPointer.aspx?II="+Eval("MapPointerId")%>' class="btn btn-sm btn-outline-primary"><span class="fa fa-pencil"></span></a>
                                                         <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("MapPointerId")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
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
                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>

                                                    </tfoot>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>

                                        </div>

                                    </div>
                                    <div id="DivDeleteOnlyAccess" runat="server" class="col-md-12" style="display: none">

                                        <div class="table-responsive">
                                            <asp:Repeater ID="rptrDeleteOnly" runat="server" OnItemCommand="rptr_ItemCommand">

                                                <HeaderTemplate>


                                                    <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                                        <thead>
                                                             <tr>
                                                            <th>Sr.No</th>                                                            <th>Map Group</th>

                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>
                                                        </thead>
                                                        <tbody>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <tr>
                                                         <td><%#  Container.ItemIndex + 1 %></td>

                                                    <td><%#Eval("MapGroupName")%></td>
                                                    <td><%#Eval("Name")%></td>
                                                    <td><%#Eval("Latitude")%></td>
                                                    <td><%#Eval("Longitude")%></td>
                                                    <td><%#Eval("Image")%></td>

                                                        <td>

                                                            <%-- <asp:LinkButton ID="lnkEdit" runat="server" ToolTip="Edit" CommandName="Edit" CommandArgument='<%#Eval("ArticleId")%>' class="btn btn-sm btn-outline-primary" datatoggle="modal" datatarget="#Edit">
                                                    <span class="fa fa-pencil">
                                                       
                                                    </span>
                                                        </asp:LinkButton>--%>

                                                            <%--                                                        <a href='<%#"AddArticle.aspx?II="+Eval("ArticleId")%>'class="btn btn-sm btn-outline-primary"><span class="fa fa-pencil">
                                                       
                                                    </span></a>--%>
                                                            

                                                               <a href='<%#"AddMapPointer.aspx?II="+Eval("MapPointerId")%>' class="btn btn-sm btn-outline-primary"><span class="fa fa-pencil"></span></a>
                                                            <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("MapPointerId")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
                                               <i class="tab-icon-trash ti-trash"></i>
                                                            </asp:LinkButton>

                                                        </td>
                                                    </tr>

                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </tbody>
                                                    <tfoot>
                                                         <tr>
                                                            <th>Sr.No</th>                                                            <th>Map Group</th>

                                                            <th>Name</th>
                                                            <th>Latitude</th>
                                                            <th>Longitude</th>
                                                            <th>Image</th>
                                                            <th>Action</th>


                                                        </tr>
                                                    </tfoot>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>

                                        </div>

                                    </div>
                                    <div id="DivNoAccess" runat="server" class="col-md-12" style="display: none">
                                        <h2 style="color: red">You do not have rights to view data on this page ! contact administrator.</h2>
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







    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
