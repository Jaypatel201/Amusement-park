<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="AatapiSite.test" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .profile-card {
  display: flex;
  flex-direction: column;
  align-items: center;

  width: 100%;
  background: #fff;
  border-radius: 24px;
  padding: 0;
  position: relative;
}
.profile-card::before {
  content: "";
  position: absolute;
  top: 0;
  left: 0;
  height: 25%;
  width: 100%;
  background-color: #191f48;
}
.modal .image {
  position: relative;
  height: 150px;
  width: 150px;
  border-radius: 50%;
  background-color: #191f48;
  padding: 0px;
  margin-bottom: 10px;
}
.modal .image .profile-img {
  height: 100%;
  width: 100%;
  object-fit: cover;
  border-radius: 50%;
  border: 3px solid #fff;
}
.modal .profile-card .text-data {
  display: flex;
  flex-direction: column;
  align-items: center;
  color: #333;
}
.modal .text-data .name {
  font-size: 30px;
  font-weight: 500;
}
.modal .text-data .job {
    font-size: 24px;
    font-weight: 600;
    margin: 5px 0;
}
.modal .profile-card .media-buttons {
  display: flex;
  align-items: center;
  margin-top: 15px;
}
span {cursor:pointer; }
		.number{
			margin:0px;
		}
		.minus, .plus{
            width: 28px;

    background: #f2f2f2;
    border-radius: 4px;
    padding: 0 0;
    border: 1px solid #ddd;
    display: inline-block;
    vertical-align: middle;
    text-align: center;
		}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Our Executive Package</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Packages</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== BREADCRUMB PART END ======-->
    <section class="booking-form boxed-layout">
		<div class="container">
			<div class="row justify-content-center">
				<div class="col-xl-5 col-lg-5">
					<div class="booking-form-inner">
						<div id="form">
							<div class="row align-items-end">
								<div class="col-12">
									<div class="inputs-filed text-center">
										<h2 class="animate-charcter" style="font-size: 30px;">Select Park Visit Date</h2>
										<div class="icon cc32"><i class="fal fa-calendar-alt"></i></div>
										<input class="cc32" type="text" placeholder="Select Date" name="arrival-date" id="arrival-date">
                                        <a href="ViewCart.aspx" class="blog-slider__button float-center cc31">Proceed To Checkout</a>
									</div>
								</div>
							
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
	</section>
    <!--====== ROOM SLIDER START ======-->


 <section style="padding-top: 60px;">
        <div class="container">
            <div class="row" style="position: relative;margin: auto;background: #fff;box-shadow: 0px 0px 25px 10px rgb(34 35 58 / 30%);padding: 25px;border-radius: 25px;transition: all 0.3s;">
                <div class="col-lg-3 col-md-4 col-sm-4 col-xs-6 col-12" style="position: relative;align-items: center;display: flex;">
                    <div class="cc1" style="box-shadow: 0px 0px 20px 0px rgb(25 31 72 / 30%);border-radius: 20px;transform: translateX(-80px);background-color: #fff;">
                    <img src="1.png" class="w-100" style="border-radius: 20px;" alt="">
                </div>
                </div>
                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-10" >
                    <div class="blog-slider__content">
                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                        <div class="blog-slider__title">Fast Track Package</div>                       
                        <div class="blog-slider__text">In this time period, We're offering single time entry on each and every rides</div> 
                        <div class="blog-slider__red">Note: Height between 32” (2.7ft) to 48” will be considered for kid’s tickets and above 48” (4ft) will be considered for adult tickets.</div>
                        <a href="#" class="blog-slider__button float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>
                        <p class="animate-charcter cc9">1,900 ₹<span>/Adult</span></p>,   
                        <p class="animate-charcter cc9">1,300 ₹<span>/Kids</span></p>
                        <p class="cc9"><span>Incl. all taxes</span></p>
                    </div>
                </div>
            </div>
        </div>
    </section>


    <!--====== ROOM SLIDER END ======-->
    <section class="places-wrapper pt-20 pb-80">
        <div class="container">
            <div class="places-details">
                <p class="mb-15 cc11">
                </p><ul class="cc19">
                    <li>Adult Ticket : For Guests Above 48 inches height</li>
                    <li>Kids Ticket : For Guests between 32 inches &amp; 48 inches height</li>
                    <li>NOTE : Free Entry for kids below 32 inches (They are not eligible for any ride)</li>
                </ul>
            </div>
        </div>
    </section>


    <!-- Modal -->
    <div class="modal fade" id="exampleModalCenter" tabindex="-1" role="dialog" aria-labelledby="exampleModalCenterTitle" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered" role="document">
          <div class="modal-content">
            <div class="modal-header" style="padding: 3px 10px;background: #191f48; border: 0;">
              <button type="button" class="close" data-dismiss="modal" aria-label="Close" style="font-size: 25px;color: #fff;opacity: 1;">
                <span aria-hidden="true">&times;</span>
              </button>
            </div>
            <div class="modal-body">                
                <div class="profile-card">
                    <div class="image">
              <img alt="" border="0" height="150"width="150" src="assets/img/packages/1.png" style="border-radius: 75px;" />
                    </div>
                    <div class="text-data">
                      <span class="name animate-charcter" style="text-transform: capitalize;margin-bottom: 10px;">Fast Track Package</span>
                      <span class="job">
                        <div class="cc41"><span class="cc41s1">1,900 ₹</span><span class="cc41s2">/adult</span></div>
                        <div class="cc41"><span class="cc41s1">1,300 ₹</span><span class="cc41s2">/kid</span></div>
                      </span>
                      <span class="job">
                        <div class="cc41"><div class="number">
                            <span class="minus">-</span>
                            <input type="text" style="width: 66px;padding: 0 25px;color: #000;" value="0">
                            <span class="plus">+</span>
                        </div></div>
                        <div class="cc41"><div class="number">
                            <span class="minus">-</span>
                            <input type="text" style="width: 66px;padding: 0 25px;color: #000;" value="0">
                            <span class="plus">+</span>
                        </div></div>
                      </span>
                    </div>
              
              
                    
                  </div>
            </div>
            <div class="modal-footer">
              <!-- <button type="button" class="btn btn-secondary" data-dismiss="modal">Close</button> -->
              <!-- <button type="button" class="btn btn-primary">Save changes</button> -->
              <a href="#" class="blog-slider__button addTocart float-right" data-toggle="modal" data-target="#exampleModalCenter">Add To Cart</a>
            </div>
          </div>
        </div>
      </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
     <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Swiper/4.3.5/js/swiper.min.js"></script>
    <script>
        var swiper = new Swiper('.blog-slider', {
            spaceBetween: 30,
            effect: 'fade',
            loop: false,
            observer: true,
            observeParents: true,
            // autoHeight: true,
            pagination: {
              el: '.blog-slider__pagination',
              clickable: true,
            }
          });
          
        </script>
    <script>
        $(document).ready(function () {
            $(".addTocart").click(function () {
                $(".cc32").css({ "display": "none"});
                $(".cc31").css({ "display": "inline-flex"});
            });
        });
    </script>
    <script>	$(document).ready(function() {
        $('.minus').click(function () {
            var $input = $(this).parent().find('input');
            var count = parseInt($input.val()) - 1;
            count = count < 0 ? 0 : count;
            $input.val(count);
            $input.change();
            return false;
        });
        $('.plus').click(function () {
            var $input = $(this).parent().find('input');
            $input.val(parseInt($input.val()) + 1);
            $input.change();
            return false;
        });
    });
            </script>
</asp:Content>
