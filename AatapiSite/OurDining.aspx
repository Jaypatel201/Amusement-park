<%@ Page Title="" Language="C#" MasterPageFile="~/ClientMaster.Master" AutoEventWireup="true" CodeBehind="OurDining.aspx.cs" Inherits="AatapiSite.OurDining" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .blog-slider {
    height: auto !important;
}
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!--====== BREADCRUMB PART START ======-->
    <section class="breadcrumb-area" style="background-image: url(assets/img/bg/04.jpg);">
        <div class="container">
            <div class="breadcrumb-text">
                <span>Let your inner kid play.</span>
                <h2 class="page-title">AATAPI Dining</h2>

                <ul class="breadcrumb-nav">
                    <li><a href="default.aspx">Home</a></li>
                    <li class="active">Dining</li>
                </ul>
            </div>
        </div>
    </section>

    <section class="room-type-section pt-60 pb-60">
        <div class="container">
            <div class="row align-items-center">
                <div class="col-lg-6">
                    <div class="section-title text-lg-left text-center">
                        <!-- <span class="title-tag"></span> -->
                        <h2>Food Variety</h2>
                    </div>
                </div>
                <div class="col-lg-6">
                    <ul class="room-filter nav nav-pills justify-content-center justify-content-lg-end" id="room-tab"
                        role="tablist">
                        <%--	<li class="nav-item">
							<a class="nav-link active" id="luxury-tab" data-toggle="pill" href="#luxury">
								All
							</a>
						</li>--%>
                        <li class="nav-item">
                            <a class="nav-link active" id="family-tab" data-toggle="pill" href="#FoodCourt">Food court
                            </a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" id="doublebed-tab" data-toggle="pill" href="#Kiosk">Kiosk
                            </a>
                        </li>
                        <li class="nav-item">
                            <a class="nav-link" id="relex-tab" data-toggle="pill" href="#Carnival">Carnival
                            </a>
                        </li>
                    </ul>
                </div>
            </div>
            <div class="tab-content mt-65" id="room-tabContent">
                <%--	<div class="tab-pane fade show active" id="luxury" role="tabpanel">
					<div class="room-items pt-30 pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/f1.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Chilli Tadka</div>                       
                                        <div class="blog-slider__text">Dive into the diverse delicacies from Delhi served specially for you. Enjoy the complete combo along with mouth watering Gulab Jamun.</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Matka Chole 2 piece Kulcha, Matka Biryani with Raita, Salad,Papad & Gulab Jamun. Soft drinks, Baby Food & Baby Milk available</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Court at Center Plaza</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg <i class="fas fa-circle fa-circle-orange"></i> Jain</div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/f2.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Vadilal Ice Cream</div>                       
                                        <div class="blog-slider__text">Beat the Summer Heat with Vadilal’s Ice Cream treat. From Chowpatty Kulfi to Black Forest Ice Cream Cake, all are super cool choices to make.</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :American Nuts Ice Cream, Choco Chips Ice Cream, Chowpatty Kulfi, Chocolate Disc Cone, Mango Badabite, Black Forest Ice Cream Cake, Flavoured milk and many more.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Court at Center Plaza</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg </div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/f3.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Dragon Spice</div>                       
                                        <div class="blog-slider__text">Here Chinese cuisine is served with an Indian twist. Try the best noodles & soup combination to tease your taste buds.</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Hakka Noodels,Manchurian Noodels,Manchurian Dry,Fried Rice,Paneer Chilly,Manchurian Rice,Chinese Bhel available.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Court at Center Plaza</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg <i class="fas fa-circle fa-circle-orange"></i> Jain</div>
                                        
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/f4.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Banana Leaves</div>                       
                                        <div class="blog-slider__text">Here South Indian cuisine is served with an Indian twist.</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Sada Dosa,Masala Dosa,Mysure Sada Dosa,Mysure Masala Dosa,Cheese Dosa,Cheese Masala Dosa, Onion Uttapa,Tomato Uttapa,Masala Uttapa,Cheese masala Uttapa, Idli sambhar,Medu Vada,Dahi Vada,Masala fry idli,Cheese masala fry idli</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Court at Center Plaza</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg <i class="fas fa-circle fa-circle-orange"></i> Jain</div>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>

                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/f2.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Vadilal Ice Cream</div>                       
                                        <div class="blog-slider__text">Beat the Summer Heat with Vadilal’s Ice Cream treat. From Chowpatty Kulfi to Black Forest Ice Cream Cake, all are super cool choices to make.</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :American Nuts Ice Cream, Choco Chips Ice Cream, Chowpatty Kulfi, Chocolate Disc Cone, Mango Badabite, Black Forest Ice Cream Cake, Flavoured milk and many more.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Court at Center Plaza</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg</div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/k1.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Crispy Mania</div>                       
                                        <div class="blog-slider__text">Salted French Fries to tasty Cheese balls, many crispy options to make you go crazy!</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Crispy Salted Fries, Masala French Fries, Crispy Cheese Ball, Aloo Tikki with Dip, Mayo Tango Smiles, Veggie Finger & many more. Soft Drinks available.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Kiosk at Net Cricket</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg</div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/k2.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Earth Food Popcorn & Nachos</div>                       
                                        <div class="blog-slider__text">Enjoy Salted Popcorn or Nachos Bhel with Cheese. A fun snack option you can select with ease.</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Salted Popcorn, Cheese Popcorn, Masala Popcorn, Chilli Nachos, Cheese Nachos, Nachos Bhel & many more.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Kiosk at Cruzer Ride</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg <i class="fas fa-circle fa-circle-orange"></i> Jain</div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/k3.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Earth Tea House</div>                       
                                        <div class="blog-slider__text">Choose from a wide variety of Chai. Gather here with friends for coffee, while Maggie & Muska Bun takes the masti high.</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Ice Tea, Cold Coffee, Milk Shake, Maggi, Muska Bun & many more.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Kiosk outside Food Court</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg </div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/k4.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Darshan My Frankie</div>                       
                                        <div class="blog-slider__text">Grab your favourite Frankie for a fresh bite. Try the Frankie that your Tummy finds Yummy!</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Mayo Frankie, Cheese Frankie, Schezwan Frankie, Cheese Puff, Schezwan Puff & many more.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Food Kiosk near Bubble Soccer</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg </div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/k5.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title cc23" >Agarwal Foods</div>                       
                                        <div class="blog-slider__text">Agarwal Foods</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> : Agarwal Foods</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> : Food Kiosk</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg </div>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/k5.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title cc22">Viram Food</div>                       
                                        <div class="blog-slider__text">Viram Food</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> : Viram Food</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> : Food Kiosk</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg </div>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>

                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/c1.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title">Amrit fresh fruits & Juice centre</div>                       
                                        <div class="blog-slider__text">Recharge your senses here with a refreshing Juice. The healthiest option in our Park you can’t refuse!</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> :Fresh Fruit juices, Milk shakes, Fresh cut fruits & Lassi.</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> :Carnival Street</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg </div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
                    <div class="room-items pb-30">
                        <div class="blog-slider">
                            <div class="blog-slider__wrp swiper-wrapper">
                                <div class="blog-slider__item swiper-slide">
                                    <div class="blog-slider__img">
                    
                                        <img src="assets/img/food/c2.jpg"
                                            alt="">
                                    </div>
                                    <div class="blog-slider__content">
                                        <!-- <span class="blog-slider__code">26 December 2019</span> -->
                                        <div class="blog-slider__title cc21">7dp's</div>                       
                                        <div class="blog-slider__text">-</div> 
                                        <div class="blog-slider__text"><span class="cc20">Specials</span> : -</div>
                                        <div class="blog-slider__text"><span class="cc20">Location</span> : Carnival Street</div>
                                        <div class="blog-slider__text"><span class="cc20">Food Type</span> : <i class="fas fa-circle fa-circle-green"></i> Veg </div>
                                        <a href="ViewDiningGallery.aspx" class="blog-slider__button float-right" style="margin-left: 20px;">View Dining Gallery</a>
                                        <a href="assets/menu.pdf" target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                   
                            </div>
                            <div class="blog-slider__pagination"></div>
                        </div>
					</div>
				</div>--%>

                <div class="tab-pane fade show active" id="FoodCourt" role="tabpanel">
                    <asp:Repeater ID="rptr" runat="server" OnItemDataBound="rptr_ItemDataBound">
                <ItemTemplate>
                    <asp:HiddenField id="HFDID" runat="server" Value='<%#Eval("RestaurantId") %>'/>
                    <section id="SECFull" runat="server" class="pt-60">
                        <div class="container">
                            <div class="row cc51">
                                <div class="col-lg-4 col-md-4 col-sm-4 col-xs-6 col-12 cc53">
                                    <div class="cc54">
                                        <img src='<%#Eval("Image") %>' class="w-100" style="border-radius: 20px;" alt="">
                                    </div>
                                </div>
                                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                                    <div class="box-content">
                                        <div class="div-title"><%#Eval("RestaurantName") %></div>
                                        <div class="div-text"><%#Eval("Description") %></div>
                                        <div class="div-text"><span class="cc20">Specials</span> : <%#Eval("Specials") %></div>
                                        <div class="div-text"><span class="cc20">Location</span> : <%#Eval("Location") %></div>
                                        <div class="div-text"><span class="cc20">Food Type</span> : 
                                            <%#Eval("IsNonVeg").ToString()=="True"?"<i class='fas fa-circle fa-circle-red' style='color:#900;'></i> Non-Veg ":" "%>
                                        <%#Eval("IsVeg").ToString()=="True"?"<i class='fas fa-circle fa-circle-green'></i> Veg":" "%>
                                        <%#Eval("IsJain").ToString()=="True"?"<i class='fas fa-circle fa-circle-orange'></i> Jain ":" "%>
                                        <%#Eval("IsAlchohol").ToString()=="True"?"<i class='fas fa-glass fa-circle-orange'></i> Alcohol ":" "%>
                                           <%-- <i class="fas fa-circle fa-circle-red"></i>Veg <i class="fas fa-circle fa-circle-orange"></i>Jain--%>


                                        </div>
                                        
                                        <a id="PDetails" runat="server" href='<%#"ViewDiningGallery.aspx?DID="+Eval("RestaurantId") %>' class="blog-slider__button float-right" style="display:none;margin-left: 20px;">View Dining Gallery</a>
                                                <a href='<%#Eval("MenuCard") %>' target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </section>
                </ItemTemplate>
</asp:Repeater>
                </div>
                <div class="tab-pane fade" id="Kiosk" role="tabpanel">
                     <asp:Repeater ID="Repeater1" runat="server" OnItemDataBound="rptr1_ItemDataBound">
                <ItemTemplate>
                    <asp:HiddenField id="HFDID1" runat="server" Value='<%#Eval("RestaurantId") %>'/>
                    <section id="SECFull" runat="server" class="pt-60">
                        <div class="container">
                            <div class="row cc51">
                                <div class="col-lg-4 col-md-4 col-sm-4 col-xs-6 col-12 cc53">
                                    <div class="cc54">
                                        <img src='<%#Eval("Image") %>' class="w-100" style="border-radius: 20px;" alt="">
                                    </div>
                                </div>
                                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                                    <div class="box-content">
                                        <div class="div-title"><%#Eval("RestaurantName") %></div>
                                        <div class="div-text"><%#Eval("Description") %></div>
                                        <div class="div-text"><span class="cc20">Specials</span> : <%#Eval("Specials") %></div>
                                        <div class="div-text"><span class="cc20">Location</span> : <%#Eval("Location") %></div>
                                        <div class="div-text"><span class="cc20">Food Type</span> : 
                                            <%#Eval("IsNonVeg").ToString()=="True"?"<i class='fas fa-circle fa-circle-red' style='color:#900;'></i> Non-Veg ":" "%>
                                        <%#Eval("IsVeg").ToString()=="True"?"<i class='fas fa-circle fa-circle-green'></i> Veg":" "%>
                                        <%#Eval("IsJain").ToString()=="True"?"<i class='fas fa-circle fa-circle-orange'></i> Jain ":" "%>
                                        <%#Eval("IsAlchohol").ToString()=="True"?"<i class='fas fa-glass fa-circle-orange'></i> Alcohol ":" "%>
                                           <%-- <i class="fas fa-circle fa-circle-red"></i>Veg <i class="fas fa-circle fa-circle-orange"></i>Jain--%>


                                        </div>
                                        
                                        <a id="PDetails1" runat="server" href='<%#"ViewDiningGallery.aspx?DID="+Eval("RestaurantId") %>' class="blog-slider__button float-right" style="display:none;margin-left: 20px;">View Dining Gallery</a>
                                                <a href='<%#Eval("MenuCard") %>' target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </section>
                </ItemTemplate>
</asp:Repeater>
                </div>
                <div class="tab-pane fade" id="Carnival" role="tabpanel">
                     <asp:Repeater ID="Repeater2" runat="server" OnItemDataBound="rptr2_ItemDataBound">
                <ItemTemplate>
                    <asp:HiddenField id="HFDID2" runat="server" Value='<%#Eval("RestaurantId") %>'/>
                    <section id="SECFull" runat="server" class="pt-60">
                        <div class="container">
                            <div class="row cc51">
                                <div class="col-lg-4 col-md-4 col-sm-4 col-xs-6 col-12 cc53">
                                    <div class="cc54">
                                        <img src='<%#Eval("Image") %>' class="w-100" style="border-radius: 20px;" alt="">
                                    </div>
                                </div>
                                <div class="col-lg-8 col-md-7 col-sm-7 col-xs-8">
                                    <div class="box-content">
                                        <div class="div-title"><%#Eval("RestaurantName") %></div>
                                        <div class="div-text"><%#Eval("Description") %></div>
                                        <div class="div-text"><span class="cc20">Specials</span> : <%#Eval("Specials") %></div>
                                        <div class="div-text"><span class="cc20">Location</span> : <%#Eval("Location") %></div>
                                        <div class="div-text"><span class="cc20">Food Type</span> : 
                                            <%#Eval("IsNonVeg").ToString()=="True"?"<i class='fas fa-circle fa-circle-red' style='color:#900;'></i> Non-Veg ":" "%>
                                        <%#Eval("IsVeg").ToString()=="True"?"<i class='fas fa-circle fa-circle-green'></i> Veg":" "%>
                                        <%#Eval("IsJain").ToString()=="True"?"<i class='fas fa-circle fa-circle-orange'></i> Jain ":" "%>
                                        <%#Eval("IsAlchohol").ToString()=="True"?"<i class='fas fa-glass fa-circle-orange'></i> Alcohol ":" "%>
                                           <%-- <i class="fas fa-circle fa-circle-red"></i>Veg <i class="fas fa-circle fa-circle-orange"></i>Jain--%>


                                        </div>
                                        
                                        <a id="PDetails2" runat="server" href='<%#"ViewDiningGallery.aspx?DID="+Eval("RestaurantId") %>' class="blog-slider__button float-right" style="display:none;margin-left: 20px;">View Dining Gallery</a>
                                                <a href='<%#Eval("MenuCard") %>' target="_blank" class="blog-slider__button float-right">View Menu</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </section>
                </ItemTemplate>
</asp:Repeater>
                </div>
            </div>
        </div>
    </section>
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
</asp:Content>
