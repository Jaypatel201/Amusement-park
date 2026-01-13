<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="AatapiSite.Admin.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <meta name="description" content="">
    <meta name="author" content="">
    <%--<img src="images/favicon.jpg" />--%>
     <link rel="icon" type="image/jpg" href="images/Aatapi_Wonder_Land.png"/>
    <title>Aatapiwonderland : Log in </title>
  
	<!-- Vendors Style-->
	<link rel="stylesheet" href="css/vendors_css.css"/>
	  
	<!-- Style-->    
	<link rel="stylesheet" href="css/horizontal-menu.css"/> 
	<link rel="stylesheet" href="css/style.css"/>
	<link rel="stylesheet" href="css/skin_color.css"/>	
</head>

   <body id="bdy" class="hold-transition theme-primary bg-img" >
     
	
	<div class="container h-p100">
		<div class="row align-items-center justify-content-md-center h-p100">	
			
			<div class="col-12">
				<div class="row justify-content-center g-0">
					<div class="col-lg-5 col-md-5 col-12">
						<div class="bg-white rounded10 shadow-lg">
							<div class="content-top-agile p-20 pb-0">
                                <%--<img src="http://partners.installuxgulf.com/images/econnect-logo-psd.jpg" style="height: 100px;"/>--%>
                                <img src="images/Aatapi_Wonder_Land.png" style="height: 170px;"/>
								<!--<h2 class="text-primary fs-18">Login</h2>-->
								<!-- <p class="mb-0">Sign in to continue to CRMi.</p>							 -->
							</div>
							<div class="p-40">
								<form id="form1" runat="server">
									<div class="form-group">
										<div class="input-group mb-3">
											<span class="input-group-text bg-transparent"><i class="ti-user"></i></span>
                                            <asp:TextBox ID="txtUsername" runat="server" class="form-control ps-15 bg-transparent" placeholder="Username"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RFT" runat="server" ControlToValidate="txtUsername" ValidationGroup="LGV" ErrorMessage="Required!" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <%--<input id="txtUsername" type="text" class="form-control ps-15 bg-transparent" placeholder="Username">--%>
										</div>
									</div>
									<div class="form-group">
										<div class="input-group mb-3">
											<span class="input-group-text  bg-transparent"><i class="ti-lock"></i></span>
                                            <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" class="form-control ps-15 bg-transparent" placeholder="Password"></asp:TextBox>
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtPassword" ValidationGroup="LGV" ErrorMessage="Required!" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
											<%--<input id="txtPassword" type="password" class="form-control ps-15 bg-transparent" placeholder="Password">--%>
										</div>
									</div>
									  <div class="row">
										<div class="col-6">
										  <div class="checkbox">
											<%--<input type="checkbox" id="basic_checkbox_1" >
											<label for="basic_checkbox_1">Remember Me</label>--%>
										  </div>
										</div>
										<!-- /.col -->
										<div class="col-6">
										 <div class="fog-pwd text-end">
											<a href="forgot-password.aspx" class="hover-warning"><i class="ion ion-locked"></i> Forgot password?</a>
										  </div>
										</div>
										<!-- /.col -->
										<div class="col-12 text-center">
                                            <asp:LinkButton ID="lnkLogin" runat="server" class="btn btn-danger mt-10"  ValidationGroup="LGV" OnClick="lnkLogin_Click">SIGN IN</asp:LinkButton>
										  <%--<a id="loginbtn" class="btn btn-danger mt-10">SIGN IN</a>--%>
										</div>
										<!-- /.col -->
									  </div>
								</form>	
								<!-- <div class="text-center">
									<p class="mt-15 mb-0">Don't have an account? <a href="auth_register.html" class="text-warning ms-5">Sign Up</a></p>
								</div>	 -->
							</div>						
						</div>
						<!-- <div class="text-center">
						  <p class="mt-20 text-white">- Sign With -</p>
						  <p class="gap-items-2 mb-20">
							  <a class="btn btn-social-icon btn-round btn-facebook" href="#"><i class="fa fa-facebook"></i></a>
							  <a class="btn btn-social-icon btn-round btn-twitter" href="#"><i class="fa fa-twitter"></i></a>
							  <a class="btn btn-social-icon btn-round btn-instagram" href="#"><i class="fa fa-instagram"></i></a>
							</p>	
						</div> -->
					</div>
				</div>
			</div>
		</div>
	</div>


	<!-- Vendor JS -->
	<script src="js/vendors.min.js"></script>
	<script src="js/pages/chat-popup.js"></script>
    <script src="assets/icons/feather-icons/feather.min.js"></script>	
       <script>
$("#loginbtn" ).click(function() {
    if ($("#txtUsername").val() == "admin" && $("#txtPassword").val() == "admin") {
        window.location.replace("/dashboard.aspx");
    }
    else {
        alert("invalid login !");
    }
});
       </script>
       <script src="https://cdnjs.cloudflare.com/ajax/libs/three.js/r134/three.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/vanta@latest/dist/vanta.globe.min.js"></script>
<script>
VANTA.GLOBE({
  el: "#bdy",
 mouseControls: true,
  touchControls: true,
  gyroControls: false,
  minHeight: 200.00,
  minWidth: 200.00,
  scale: 1.00,
  scaleMobile: 1.00,
  color: 0xffffff,
  size: 1.10,
  backgroundColor: 0x42750
})
</script>
</body>

</html>
