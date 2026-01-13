<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ViewCarrierInquiries.aspx.cs" Inherits="AatapiSite.Admin.ViewCarrierInquiries" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">View Carrier Inquiries</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Booking & Inquiries</li>
                                <li class="breadcrumb-item active" aria-current="page">View Carrier Inquiries</li>
                            </ol>
                        </nav>
                    </div>
                </div>
               
            </div>
        </div>
        <!-- Main content -->
        <div class="row">
            <div class="col-12">
                <div>
                    <div class="box">
                        <div class="box-body">

                           
                                            <div class="table-responsive">
                                                  <asp:Repeater ID="rptr" runat="server" OnItemCommand="rptr_ItemCommand">

                                            <HeaderTemplate>
                                                <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                                                    <thead>
                                                        <tr>
                                                            <th>Sr.No</th>
                                                            <th>Name</th>
                                                            <th>Email</th>
                                                            <th>Mobile</th>
                                                               <th>Resume File</th>
                                                            <th>Applied On Date</th>
                                                            <th>Delete</th>

                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                                        </HeaderTemplate>
                                            <ItemTemplate>
                                                       <tr>
                                                    <td><%#  Container.ItemIndex + 1 %></td>

                                                  
                                                    <td><%#Eval("Name")%></td>
                                                    <td><%#Eval("Email")%></td>

                                                    <td><%#Eval("Mobile")%></td>

                                                    <td><a href='<%#"../"+Eval("Resumefile")%>' target="_blank">Click here..</a></td>

                                                      <td><%#Eval("AppliedonDate" ,"{0: dd/MM/yyyy}")%></td>

                                                           <td>

                                                        <asp:LinkButton ID="lnkDelete" runat="server" CommandName="Delete" ToolTip="Delete" CommandArgument='<%#Eval("CareerInquiryId")%>' class="btn btn-sm btn-outline-danger" datatoggle="modal" datatarget="#Delete" OnClientClick="javascript:return window.confirm('Are You Sure You Want To Delete?')"><i class="zmdi zmdi-delete"></i>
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
                                                            <th>Email</th>
                                                            <th>Mobile</th>
                                                               <th>Resume File</th>
                                                            <th>Applied On Date</th>
                                                            <th>Delete</th>

                                                        </tr>
                                                    </tfoot>
                                                </table>
                                                  </FooterTemplate>
                                        </asp:Repeater>
                                            </div>

                                        </div>

                    </div>


                </div>

            </div>
            <!-- /.row -->
            <%-- </section>--%>
            <!-- /.content -->
            <%--  </div>--%>
        </div>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
</asp:Content>
