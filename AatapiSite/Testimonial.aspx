<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="Testimonial.aspx.cs" Inherits="AatapiSite.Testimonial" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">Testimonial</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Testimonial</li>
                </ul>
            </div>
        </div>
    </section>
    <!--====== ROOM TYPE START ======-->

    <!--====== PLACES CONTENT START ======-->
    <section class="room-type-section pt-60 pb-60">
		<div class="container">
			<div class="row align-items-center">
				<div class="col-lg-6">
					<div class="section-title text-lg-left text-center">
						<!-- <span class="title-tag"></span> -->
						<h2></h2>
					</div>
				</div>
				<div class="col-lg-6">
					<ul class="room-filter nav nav-pills justify-content-center justify-content-lg-end" id="room-tab"
						role="tablist">
						<li class="nav-item">
							<a class="nav-link active" id="luxury-tab" data-toggle="pill" href="#luxury">
								Text
							</a>
						</li>
						<li class="nav-item">
							<a class="nav-link" id="family-tab" data-toggle="pill" href="#family">
								Video
							</a>
						</li>
					</ul>
				</div>
			</div>
			<div class="tab-content mt-65" id="room-tabContent">
				<div class="tab-pane fade show active" id="luxury" role="tabpanel">
					<section class="testimonial-section pb-0 pt-0">
                        <div class="container">
                            <!-- testimonials loop  -->
                            <div class="row testimonial-slider">

                                <asp:Repeater ID="rptrText" runat="server">
                                    <ItemTemplate>
                                         <div class="col-lg-4">
                                    <div class="testimonial-box">                                      
                                        <h3><%#Eval("TestimonialBy") %></h3>
                                        <p class="cc30">
                                           <%#Eval("TestimonialMessage") %></p>
                                    </div>
                                </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                               
                               <%-- <div class="col-lg-4">
                                    <div class="testimonial-box">
                                        <h3>Chirag Parekh</h3>
                                        <p class="cc30">
                                            Amazing place to visit for adults who are able to enjoy the rides. The rides are best for the ones who don't have height phobia. A typically friends place to visit as all the family members won't be able to enjoy the ride though if you are with your family then buy the tickets accordingly because you won't be able to enjoy all the rides. Overall an amazing place to visit.
                                        </p>
                                    </div>
                                </div>
                                <div class="col-lg-4">
                                    <div class="testimonial-box">
                                        <h3>Jay Patadiya</h3>
                                        <p class="cc30">
                                            Its a full to fun & entertainment place for one day picnic. It's nicely built and well maintained amusement park of Gujarat. I bet you'll love it. It has rides for adults as well as kids. Some of the thrilling rides are really amazing. I have been here twice and I wont feel bored going again. Tagada ride is the most entertaining for all the ahe groups to enjoy it together, don't miss it.
                                        </p>
                                    </div>
                                </div>--%>
                            </div>
                        </div>
                    </section>
				</div>
				<div class="tab-pane fade" id="family" role="tabpanel">
                    <div class="row justify-content-center room-gird-loop">
                         <asp:Repeater ID="rptrVideo" runat="server">
                                    <ItemTemplate>
                                           <div class="col-lg-6 col-md-12 col-sm-12">
                            <div class="room-box mb-30">
                                <div class="room-img-wrap">
                                    <iframe id="iframe" width="100%" height="340" src="<%#Eval("TestimonialVideoUrl") %>" frameborder="0" allow="accelerometer; autoplay; encrypted-media; gyroscope; picture-in-picture" allowfullscreen=""></iframe>
                                </div>
                            </div>
                        </div>    
                                    </ItemTemplate>
                                </asp:Repeater>
                     
                     <%--   <div class="col-lg-6 col-md-12 col-sm-12">
                            <div class="room-box mb-30">
                                <div class="room-img-wrap">
                                    <iframe id="iframe" width="100%" height="340" src="https://www.youtube.com/embed/00yFSqRm_eI" frameborder="0" allow="accelerometer; autoplay; encrypted-media; gyroscope; picture-in-picture" allowfullscreen=""></iframe>
                                </div>
                            </div>
                        </div>       --%>    
                    </div>
				</div>
			</div>
		</div>
	</section>
    <!--====== PLACES CONTENT END ======-->
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="ContentJS" runat="server">
      <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Swiper/4.3.5/js/swiper.min.js"></script>
    <script>
        function JSCODe() {
             var swiper = new Swiper('.blog-slider', {
            spaceBetween: 30,
            effect: 'fade',
            loop: false,
            mousewheel: {
                invert: false,
            },
            // autoHeight: true,
            pagination: {
                el: '.blog-slider__pagination',
                clickable: true,
            }
        });
        }
         var swiper = new Swiper('.blog-slider', {
            spaceBetween: 30,
            effect: 'fade',
            loop: false,
            mousewheel: {
                invert: false,
            },
            // autoHeight: true,
            pagination: {
                el: '.blog-slider__pagination',
                clickable: true,
            }
        });
       </script>
</asp:Content>
