<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ManageDailyBookingRequest.aspx.cs" Inherits="AatapiSite.Admin.ManageDailyBookingRequest" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title">View Daily Booking Requests</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Booking & Inquiries</li>
                                <li class="breadcrumb-item active" aria-current="page">View Daily Booking Requests</li>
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

                             <div id="DivViewOnlyAccess" runat="server" class="col-md-12" style="display:none">

                                            <div class="table-responsive">
                               <asp:Repeater ID="rptr" runat="server" OnItemDataBound="rptr_ItemDataBound">
                    <HeaderTemplate>
                        <table id="data-table-basic" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
                            <thead>
                                <tr>
                                    <th>Sr.No</th>
                                    <th>Transaction No</th>
                                    <th>Order No</th>
                                    <th>Booking Date</th>
                                    <%--<th>Package</th>--%>
                                    <th>Name/Mobile/Email</th>
                                    <th>Package Details</th>
                                    <%--  <th>Price/Guest</th>
                                    <th>No of Guests</th>--%>
                                    <th>Total Amount</th>
                                    <th>Payment Mode</th>
                                    <th>Status</th>
                                   
                                </tr>
                            </thead>

                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>

                        <tr>
                            <td><%#  Container.ItemIndex + 1 %></td>
                            <td><%#Eval("Txnid")%></td>
                            <td><%#Eval("OrderId")%></td>
                            <td><%#Eval("BookingDate","{0:dd/MM/yyyy }")%></td>


                            <%-- <td><%#Eval("PackageName")%></td>
                             <td><%#Eval("PackagePricePerUser")+" ₹"%></td>
                            <td><%#Eval("NoOfGuests")%></td>--%>
                            <td>
                                <ul>
                                    <li>
                                        <%#Eval("CustomerName")%>
                                    </li>
                                    <li>
                                        <%#Eval("Email")%>
                                    </li>
                                    <li>
                                        <%#Eval("Mobile")%>
                                    </li>
                                </ul>

                            </td>
                            <td>
                                <asp:HiddenField ID="HFPackageBookingId" runat="server" Value='<%#Eval("PackageBookingId")%>' />


<asp:Repeater ID="rptrPackages" runat="server">
                                    <HeaderTemplate>
                                        <table style="border: 1px solid;" class="innerTable">
                                            <tr>
                                                <th style="border: 1px solid;">Package</th>
                                                <th style="border: 1px solid;">Adults</th>
                                                <th style="border: 1px solid;">Kids</th>
                                            </tr>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr style="border: 1px dashed;">
                                            <td style="border: 1px solid;">
                                                <h5><%#Eval("PackageName")%></h5>
                                            </td>
                                            <td style="border: 1px solid;"><%#Eval("NoOfAdult")%></td>
                                            <td style="border: 1px solid;"> <%#Eval("NoOfChild")%></td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </td>
                            <td><%#Eval("TotalAmountPaid")+" ₹"%></td>
                            <td><%#Eval("PaymentFrom")+" ("+Eval("TransactionMode")+" )"%></td>

                            <td>
                                <%#Eval("TransactionStatus").ToString()=="Success" ||Eval("TransactionStatus").ToString()== "success"?"<span style='font-weight:bold;color:green'>"+Eval("TransactionStatus").ToString().ToUpper()+"</span>":"<span style='font-weight:bold;color:red'>"+Eval("TransactionStatus").ToString().ToUpper()+"</span>"%>
                               
                            </td>
                          <%--  <td>
                                <asp:LinkButton ID="lnkEdit" runat="server" CommandName="View Booking Detail" ToolTip="View" CommandArgument='<%#Eval("PackageBookingId")%>' class="btn btn-login btn-success btn-float "><i class="zmdi zmdi-eye"></i>
                                </asp:LinkButton>

                            </td>--%>
                        </tr>


                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>
                                <tfoot>
                                    <th>Sr.No</th>
                                    <th>Transaction No</th>
                                    <th>Order No</th>
                                    <th>Booking Date</th>
                                    <%--<th>Package</th>--%>
                                    <th>Name/Mobile/Email</th>
                                    <th>Package Details</th>
                                    <%--  <th>Price/Guest</th>
                                    <th>No of Guests</th>--%>
                                    <th>Total Amount</th>
                                    <th>Payment Mode</th>
                                    <th>Status</th>
                                   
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


                                    </div>
                                    
                               
                            </div>

                            <!-- /.box-body -->
                       
                        <!-- /.box -->

                   
                    </div>


                </div>

            
            <!-- /.row -->
            <%-- </section>--%>
            <!-- /.content -->
            <%--  </div>--%>
        </div>
   
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">

     <script type="text/javascript">
        $('#data-table-basic').DataTable();
        //On UpdatePanel Refresh
        var prm = Sys.WebForms.PageRequestManager.getInstance();
        if (prm != null) {
            prm.add_endRequest(function (sender, e) {
                if (sender._postBackSettings.panelsToUpdate != null) {
                    $('#data-table-basic').DataTable();
                }
            });
        };
    </script>
</asp:Content>
