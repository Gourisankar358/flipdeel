<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="products_image1.aspx.cs" Inherits="purushottamecommerce.products_image1" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

                 <script type="text/javascript">
                     function getValue() {


                         var qty2 = document.getElementById('qty2').textContent;

                         PageMethods.GetValue(qty2);

                     }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

 
    <div class="banner-top">
	<div class="container">
		<h1>Products</h1>
		<em></em>
		<h2><a href="index.html">Home</a><label>/</label>Products</h2>
	</div>
</div>
	<!--content-->
		<div >
			<div class="content-mid">


			
				<div class="mid-popular">


                    <asp:Repeater ID="rpt" runat="server">
                        <ItemTemplate>

                            
				<div class="col-md-3 item-grid simpleCart_shelfItem" style="margin-top:20px;">
					<div class=" mid-pop">
					<div class="pro-img">
						             <a href="single.aspx?pcode=<%#Eval("product_code") %>"><img src='<%# "../Admin/ProductPhoto/"+ Eval("ProPhoto1") %>' class="img-responsive center-block" alt="" style="width: 140px; height: 200px;"></a>
				
						</div>

                     
						<div class="mid-1">
                               <a href="single.aspx?pcode=<%#Eval("product_code") %>">

						<div class="women">
						<div class="women-top">
					
                            <div style="height:50px;overflow-y:auto;">

							<span style="font-size:12px;"><%#Eval("product_name") %><asp:Label ID="lblAv" runat="server" ForeColor="Red" /></span>

                            </div>
							<h6><asp:Label ID="Label1"   runat="server" Text='<%#Eval("size") %>' />
                                                                                                                        <asp:Label ID="lblStock" runat="server" Text='<%# Eval("stock") %>' Visible="false"></asp:Label>
                                      <asp:Label ID="lblStock2" runat="server" Text='<%# Eval("stock2") %>' Visible="false"></asp:Label>
                                <asp:Label ID="Label3"   runat="server" Text='<%#Eval("product_code") %>' Visible="false" />

							</h6>
							</div>
							<div class="img item_add">
								<%--<a href="#"><img src="images/ca.png" alt=""></a>--%>
							</div>
							<div class="clearfix"></div>
							</div>

      </a>

							<div class="mid-2">
						
                                <asp:Panel ID="mrpanel1" runat="server">

								<p ><label><i class="fa fa-inr" aria-hidden="true"></i><%#Eval("mrp") %></label>
                                    
                                    <em class="item_price"><i class="fa fa-inr" aria-hidden="true"></i>         <asp:Label ID="Label2"   runat="server" Text='<%#Eval("price") %>' /></em>
						

                                </p>
                                </asp:Panel>
                                           <asp:Panel ID="mrpanel2" runat="server">
              								<p ><%--<label><i class="fa fa-inr" aria-hidden="true"></i><%#Eval("mrp") %></label>--%>
                                    
                                    <em class="item_price"><i class="fa fa-inr" aria-hidden="true" style="color:#B4B4B4;"></i>      <asp:Label ID="Label4"   runat="server" Text='<%#Eval("mrp") %>' /></em>
						

                                </p>
     </asp:Panel>
                       	<div class="quantity1" style="width:100%;"> 
								<div class="quantity-select">                           
									<div class="entry value-minus">&nbsp;</div>
													<div class="entry value"  style="border:none;background:#E5E5E5;color:black;">

                                        <input type="text" value="1" id="qty" disabled  style="width:20px;border:0px solid #E5E5E5;background:#E5E5E5;color:black;text-align:center;cursor:none;"/>

									</div>
									<div class="entry value-plus active">&nbsp;</div>
								</div>
								</div>




        


								<div class="clearfix"></div>

                                
								<center>
                           

						

						
                                    		<asp:UpdatePanel id="up1" runat="server">
                       
                            <ContentTemplate>

                                	   <a id="id1" href="#" runat="server" class="btn btn-success add-cart" onclick="getValue()" onserverclick="Unnamed_ServerClick"  style="width:102px;margin-top:5px;">Add to Cart</a>

                                      
                                                <a id="id2" href="#" runat="server" class="btn btn-success add-cart" onclick="getValue()" onserverclick="Unnamed_ServerClick1"  style="margin-top:5px;width:102px;">Buy Now</a>
    
                                  
                            </ContentTemplate>


						</asp:UpdatePanel>
                                
                                
                                  </center>


							</div>
							
						</div>

                  






					</div>
					</div>
				
                        </ItemTemplate>

                    </asp:Repeater>

                           <input type="hidden" id="qty2" text="1" />
          
                   

					                         	<script>
					                         	    $('.value-plus').on('click', function () {
					                         	        var divUpd = $(this).parent().find('input').val();

					                         	        var newVal = parseFloat(divUpd) + 1;


					                         	        document.getElementById('qty2').textContent = newVal;



					                         	        $(this).parent().find('input').val(newVal);






					                         	    });

					                         	    $('.value-minus').on('click', function () {
					                         	        var divUpd = $(this).parent().find('input').val();

					                         	        if (divUpd > 1) {
					                         	            var newVal = parseFloat(divUpd) - 1;
					                         	        }
					                         	        else {

					                         	            newVal = 1;
					                         	        }

					                         	        document.getElementById('qty2').textContent = newVal;

					                         	        $(this).parent().find('input').val(newVal);



					                         	    });
	</script>





					<div class="clearfix"></div>
				</div>
			



	<%--		<div class="col-md-3 product-bottom">
			<!--categories-->
				<div class=" rsidebar span_1_of_left">
						<h4 class="cate">Categories</h4>
							 <ul class="menu-drop">
							<li class="item1"><a href="#">Men </a>
								<ul class="cute">
									<li class="subitem1"><a href="product.html">Cute Kittens </a></li>
									<li class="subitem2"><a href="product.html">Strange Stuff </a></li>
									<li class="subitem3"><a href="product.html">Automatic Fails </a></li>
								</ul>
							</li>
							<li class="item2"><a href="#">Women </a>
								<ul class="cute">
									<li class="subitem1"><a href="product.html">Cute Kittens </a></li>
									<li class="subitem2"><a href="product.html">Strange Stuff </a></li>
									<li class="subitem3"><a href="product.html">Automatic Fails </a></li>
								</ul>
							</li>
							<li class="item3"><a href="#">Kids</a>
								<ul class="cute">
									<li class="subitem1"><a href="product.html">Cute Kittens </a></li>
									<li class="subitem2"><a href="product.html">Strange Stuff </a></li>
									<li class="subitem3"><a href="product.html">Automatic Fails</a></li>
								</ul>
							</li>
							<li class="item4"><a href="#">Accessories</a>
								<ul class="cute">
									<li class="subitem1"><a href="product.html">Cute Kittens </a></li>
									<li class="subitem2"><a href="product.html">Strange Stuff </a></li>
									<li class="subitem3"><a href="product.html">Automatic Fails</a></li>
								</ul>
							</li>
									
							<li class="item4"><a href="#">Shoes</a>
								<ul class="cute">
									<li class="subitem1"><a href="product.html">Cute Kittens </a></li>
									<li class="subitem2"><a href="product.html">Strange Stuff </a></li>
									<li class="subitem3"><a href="product.html">Automatic Fails </a></li>
								</ul>
							</li>
						</ul>
					</div>
				<!--initiate accordion-->
						<script type="text/javascript">
						    $(function () {
						        var menu_ul = $('.menu-drop > li > ul'),
							           menu_a = $('.menu-drop > li > a');
						        menu_ul.hide();
						        menu_a.click(function (e) {
						            e.preventDefault();
						            if (!$(this).hasClass('active')) {
						                menu_a.removeClass('active');
						                menu_ul.filter(':visible').slideUp('normal');
						                $(this).addClass('active').next().stop(true, true).slideDown('normal');
						            } else {
						                $(this).removeClass('active');
						                $(this).next().stop(true, true).slideUp('normal');
						            }
						        });

						    });
						</script>
<!--//menu-->
 <section  class="sky-form">
					<h4 class="cate">Discounts</h4>
					 <div class="row row1 scroll-pane">
						 <div class="col col-4">
								<label class="checkbox"><input type="checkbox" name="checkbox" checked=""><i></i>Upto - 10% (20)</label>
						 </div>
						 <div class="col col-4">
								<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>40% - 50% (5)</label>
								<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>30% - 20% (7)</label>
								<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>10% - 5% (2)</label>
								<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Other(50)</label>
						 </div>
					 </div>
				 </section> 				 				 
				 
					
					 <!---->
					 <section  class="sky-form">
						<h4 class="cate">Type</h4>
							<div class="row row1 scroll-pane">
								<div class="col col-4">
									<label class="checkbox"><input type="checkbox" name="checkbox" checked=""><i></i>Sofa Cum Beds (30)</label>
								</div>
								<div class="col col-4">
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Bags  (30)</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Caps & Hats (30)</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Jackets & Coats   (30)</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Jeans  (30)</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Shirts   (30)</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Sunglasses  (30)</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Swimwear  (30)</label>
								</div>
							</div>
				   </section>
				   		<section  class="sky-form">
						<h4 class="cate">Brand</h4>
							<div class="row row1 scroll-pane">
								<div class="col col-4">
									<label class="checkbox"><input type="checkbox" name="checkbox" checked=""><i></i>Roadstar</label>
								</div>
								<div class="col col-4">
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Levis</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Persol</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Nike</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Edwin</label>
									<label class="checkbox"><input type="checkbox" name="checkbox" ><i></i>New Balance</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Paul Smith</label>
									<label class="checkbox"><input type="checkbox" name="checkbox"><i></i>Ray-Ban</label>
								</div>
							</div>
				   </section>		
		</div>--%>
			<div class="clearfix"></div>
			</div>
				<!--products-->
			
			<!--//products-->
		<!--brand-->

			</div>
			<!--//brand-->
			
			
		</div>

            <script src="https://cdnjs.cloudflare.com/ajax/libs/slick-carousel/1.6.0/slick.js"></script>
<div class="logo-slider" style="margin-top: 40px; margin-bottom: 40px;">
<div class="container">
 <div class="content-mid"><h3 style="margin-top: 60px; text-align: center;">Our Brands</h3></div>
 <label class="line"></label>
   <section class="customer-logos slider">
    <asp:Literal ID="ltrBrand" runat="server" />
   </section>

</div>
</div>
<script type="text/javascript">$(document).ready(function () {
    $('.customer-logos').slick({
        slidesToShow: 6,
        slidesToScroll: 1,
        autoplay: true,
        autoplaySpeed: 1500,
        arrows: false,
        dots: false,
        pauseOnHover: false,
        responsive: [{
            breakpoint: 768,
            settings: {
                slidesToShow: 4
            }
        }, {
            breakpoint: 520,
            settings: {
                slidesToShow: 3
            }
        }]
    });
});</script>
   
</asp:Content>
