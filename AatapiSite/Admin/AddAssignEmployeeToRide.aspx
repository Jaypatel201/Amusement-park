<%@ Page Title="" Language="C#" MasterPageFile="~/Admin/Site1.Master" AutoEventWireup="true" CodeBehind="AddAssignEmployeeToRide.aspx.cs" Inherits="AatapiSite.Admin.AddAssignEmployeeToRide" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-full">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="d-flex align-items-center">
                <div class="me-auto">

                    <h3 class="page-title"> Assign Ride to Employee</h3>
                    <div class="d-inline-block align-items-center">
                        <nav>
                            <ol class="breadcrumb">
                                <li class="breadcrumb-item"><a href="#"><i class="mdi mdi-home-outline"></i></a></li>
                                <li class="breadcrumb-item" aria-current="page">Master</li>
                                <li class="breadcrumb-item active" aria-current="page">Assign Ride to Employee</</li>
                            </ol>
                        </nav>
                    </div>
                </div>

            </div>
        </div>


        <asp:UpdatePanel ID="UpClients" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
            <ContentTemplate>
                <div class="row">
                    <div class="card" id="DivAdd" runat="server">
                        <div class="card-body card-padding">
                            <div class="row ">

                                <div class="col-lg-3 col-sm-3">
                                    <div class="form-group">
                                        <label>Select Employee<span style="color: red">*</span></label>

                                        <asp:DropDownList ID="Drpemp" runat="server" class="form-control select2" AutoPostBack="true" OnSelectedIndexChanged="DrpDn_SelectedIndexChanged">
                                        </asp:DropDownList>


                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="Select Department Name" ControlToValidate="Drpemp" InitialValue="0" Display="Dynamic" ValidationGroup="CP" Style="color: red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-lg-2 col-sm-2">

                                
                                </div>
                                <div class="col-lg-7 col-sm-7">

                                    <div class="form-group without-lable-checkbox  pull-right">
                                        <asp:Button ID="btnsubmit" class="btn btn-primary  " ValidationGroup="CP" runat="server" Text="Submit" style="display:none" OnClick="btnsubmit_Click"/>

                                        <asp:HiddenField id="HFStringgg" ClientIDMode="Static" runat="server"/>
                                        <asp:Label ID="btnid" runat="server" Visible="false"></asp:Label>
                                    </div>
                                </div>

                               
                                <div id="ltrlChk" runat="server" class="form-group col-lg-12 col-sm-12">
                                    
                                </div>

                            </div>
                        </div>
                    </div>
                </div>



            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="Drpemp" EventName="SelectedIndexChanged" />
            </Triggers>
        </asp:UpdatePanel>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
      <script>
        function funcheck(chk) {
           
            var c = $(chk).attr("class").replace("chkmain ","");
            if ($(chk).is(":checked")) { debugger;
                //$("." + c).attr("checked", true);
                $("." + c).prop('checked', true); 
            } else { 
                //$("." + c).removeAttr("checked");

                   $("." + c).prop('checked', false); 
            }

            checkstring();


            //if (chk) {

            //}
        }

        function funSubcheck(chk) {
            checkstring();
        }

        
    </script>
    <script>
//        $("input[type='checkbox']").change(function(){
//   checkstring();
//});
//        $( document ).ready(function() {
//    checkstring();
//});
        function checkstring() {

         debugger;
         $("#HFStringgg").val('');
        var stringlist='';
      
        $("input[type='checkbox']").each(function(){
             debugger;
            if ($(this).is(":checked")) {
                stringlist += $(this).attr("id")+',';
            }
  
            })
            if (stringlist != '') {
                $("#HFStringgg").val(stringlist.slice(0, -1).replace(/\PR/g, ''));
                $("#btnsubmit").removeAttr('disabled');
            }
            else {
                $("#HFStringgg").val('');
                $("#btnsubmit").attr('disabled', 'disabled');
            }
           
             }
    </script>
</asp:Content>
