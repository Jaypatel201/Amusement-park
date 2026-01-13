<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ManageDailyBookingRequest1.aspx.cs" Inherits="AatapiSite.Admin.ManageDailyBookingRequest1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="card">
        <div class="card-header" style="height:60px">
            <h2>Filter
                               
            </h2>
        </div>
  

        <div class="card-body ">


            <div class="row">

                <div class="col-lg-2 col-md-4 col-sm-12">
                    <label>View Bookings of date</label>
                    <div class="form-group fg-line">
                        <asp:TextBox ID="txtBFromDate" runat="server" TextMode="Date" class="form-control input-sm"></asp:TextBox>

                    </div>
                </div>
                 <div class="col-lg-10 col-md-8 col-sm-12 pull-right ">
                                        <div class="form-group" style="float:right; margin-top:10px">
                                            <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" OnClick="btnsubmit_Click" runat="server" Text="Submit" />

                                           
                                            <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                                        </div>
                                    </div>
                                 
              
            </div>



        </div>
    </div>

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

                           
                                            <div class="table-responsive">
                                               <asp:Repeater ID="rptr" runat="server">
                    <HeaderTemplate>
                      <table id="example" class="table table-bordered table-hover display nowrap margin-top-10 w-p100">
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
                            <td><%#Eval("PBM.Txnid")%></td>
                            <td><%#Eval("PBM.OrderId")%></td>
                            <td><%#Eval("PBM.BookingDate").ToString().Replace("-","/")%></td>


                            <%-- <td><%#Eval("PackageName")%></td>
                             <td><%#Eval("PackagePricePerUser")+" ₹"%></td>
                            <td><%#Eval("NoOfGuests")%></td>--%>
                            <td>
                               
                                        <p><%#Eval("PBM.CustomerName")%></p>
                                   
                                        <p><%#Eval("PBM.Email")%></p>
                                   
                                        <p><%#Eval("PBM.Mobile")%></p>
                                  
                            </td>
                            <td>
                                <asp:HiddenField ID="HFPackageBookingId" runat="server" Value='<%#Eval("PBM.PackageBookingId")%>' />

                                <p><%#"Package : "+Eval("PBD.PackageName")%></p>
                                <p><%#"Adults : "+Eval("PBD.NoOfAdult")%></p>
                                <p><%#"Kids : "+Eval("PBD.NoOfChild")%></p>
                                
                            </td>
                            <td><%#Eval("PBM.TotalAmountPaid")+" ₹"%></td>
                            <td><%#Eval("PBM.PaymentFrom")+" ("+Eval("PBM.TransactionMode")+" )"%></td>

                            <td>
                                <%#Eval("PBM.TransactionStatus").ToString()=="Success" ||Eval("PBM.TransactionStatus").ToString()== "success"?"<span style='font-weight:bold;color:green'>"+Eval("PBM.TransactionStatus").ToString().ToUpper()+"</span>":"<span style='font-weight:bold;color:red'>"+Eval("PBM.TransactionStatus").ToString().ToUpper()+"</span>"%>
                               
                            </td>
                           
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
