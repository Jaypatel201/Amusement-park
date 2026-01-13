<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="ViewRidesWaitingTime.aspx.cs" Inherits="AatapiSite.Admin.ViewRidesWaitingTime" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="card">
        <div class="card-header" style="height: 60px">
            <h2>Filter
                               
            </h2>
        </div>


        <div class="card-body ">


            <div class="row">

                <div class="col-lg-3 col-md-3 col-sm-12">
                    <label>By Date</label>
                    <div class="form-group fg-line">
                        <asp:TextBox ID="txtDate" runat="server" TextMode="Date" class="form-control input-sm"></asp:TextBox>

                    </div>
                </div>
                <div class="col-lg-3 col-md-3 col-sm-12">
                    <div class="form-group">
                        <label>
                            By Ride
                        </label>
                        <asp:DropDownList ID="DrpRi" runat="server" class="form-control select2">
                        </asp:DropDownList>

                    </div>

                </div>
                <div class="col-lg-3 col-md-3 col-sm-12">
                    <div class="form-group">
                        <label>
                            By Employee
                        </label>
                        <asp:DropDownList ID="DrpEm" runat="server" class="form-control select2">
                        </asp:DropDownList>

                    </div>

                </div>



                <div class="col-lg-3 col-md-3 col-sm-12 pull-right without-label-checkbox ">
                    <div class="form-group" style="float: right; margin-top: 10px">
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

                    <h3 class="page-title">View Ride Waiting Time </h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Repors</li>
                                <li class="breadcrumb-item active" aria-current="page">View Ride Waiting Time </li>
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
                                                    <th>Employee Name</th>
                                                    <th>Ride </th>
                                                    <th>Applicable Date</th>
                                                    <th>Message</th>


                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>
                                    <ItemTemplate>

                                        <tr>
                                            <td><%#  Container.ItemIndex + 1 %></td>
                                            <td><%#Eval("DG.EmployeeName")%></td>
                                            <td><%#Eval("RC.ServiceTitle")%></td>
                                            <td><%#Eval("DG.ApplicableDateTime","{0:dd/MM/yyyy}")%></td>

                                            <td><%#Eval("DG.Message")%></td>

                                        </tr>


                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                <tfoot>
                                    <th>Sr.No</th>
                                    <th>Employee Name</th>
                                    <th>Ride </th>
                                    <th>Applicable Date</th>
                                    <th>Message</th>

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
