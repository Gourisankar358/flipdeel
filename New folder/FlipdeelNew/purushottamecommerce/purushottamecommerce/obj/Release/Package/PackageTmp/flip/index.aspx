<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="purushottamecommerce.flip.index" %>

<!--
Author: W3layouts
Author URL: http://w3layouts.com
License: Creative Commons Attribution 3.0 Unported
License URL: http://creativecommons.org/licenses/by/3.0/
-->
<!DOCTYPE html>
<html lang="zxx">

<head>
	<title>Flipdeel</title>
	<!-- Meta tag Keywords -->
	<meta name="viewport" content="width=device-width, initial-scale=1">
	<meta charset="UTF-8" />
	<meta name="keywords" content="Flipdeel"
	/>
	<script>
	    addEventListener("load", function () {
	        setTimeout(hideURLbar, 0);
	    }, false);

	    function hideURLbar() {
	        window.scrollTo(0, 1);
	    }
	</script>
	<!-- //Meta tag Keywords -->

	<!-- Custom-Files -->
	<link href="css/bootstrap.css" rel="stylesheet" type="text/css" media="all" />
	<!-- Bootstrap css -->
	<link href="css/style.css" rel="stylesheet" type="text/css" media="all" />
	<!-- Main css -->
	<link rel="stylesheet" href="css/fontawesome-all.css">
	<!-- Font-Awesome-Icons-CSS -->
	<link href="css/popuo-box.css" rel="stylesheet" type="text/css" media="all" />
	<!-- pop-up-box -->
	<link href="css/menu.css" rel="stylesheet" type="text/css" media="all" />
	<!-- menu style -->
	<!-- //Custom-Files -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    

    <link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link href="https://fonts.googleapis.com/css2?family=Great+Vibes&display=swap" rel="stylesheet">
     <link href="css/animate.min.css" rel="stylesheet"> 
    
    <script src="js/wow.min.js"></script>
<script>
    new WOW().init();
</script>
    	<link rel="stylesheet" href="../css/fontawesome-all.css">


	<!-- web fonts -->
	<link href="https://fonts.googleapis.com/css?family=Lato:100,100i,300,300i,400,400i,700,700i,900,900i&amp;subset=latin-ext" rel="stylesheet">
	<link href="https://fonts.googleapis.com/css?family=Open+Sans:300,300i,400,400i,600,600i,700,700i,800,800i&amp;subset=cyrillic,cyrillic-ext,greek,greek-ext,latin-ext,vietnamese"
	    rel="stylesheet">
	<!-- //web fonts -->
    <script type="text/javascript">
        function check() {

            var search = document.getElementById('<%= txtSearch.ClientID%>').value;


                if (search == "") {

                    alert("Please write search text");
                    return;

                }

                var params = encodeURIComponent(search)


                window.location.href = ("../search.aspx?pname=" + params);

            }
    </script>
</head>

<body style="background:#f2f2f2;">


            <form id="form1" runat="server" >
              <asp:ScriptManager ID="MainSM" runat="server"  EnablePageMethods="true"  ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>





                <div class="top_20" style="background:#2F3E86;padding: 20px;">
		<div class="container">
			<div class="row">
				<div class="col-md-6"><div class="text-right form-inline my-2 my-lg-0">
      


                    									<asp:TextBox class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search" ID="txtSearch" runat="server" style="border-radius: 15px;"/>
                       <asp:autocompleteextender ID="AutoCompleteExtender32" runat="server"   TargetControlID="txtSearch"  MinimumPrefixLength="1"   EnableCaching="false"  FirstRowSelected="true"   ServiceMethod="GetCompletionList10"/>
                    
                    <button id="Button1" class="btn btn-outline-success my-2 my-sm-0" type="reset" runat="server" onclick="check()"  >Search</button>

    </div></div>
				<div class="col-md-6 text-center">
                    
                         <a  href="../login.aspx">
                    <button type="button" class="btn btn-primary" id="div1" runat="server" style="font-size: 12px;"><i class="fa fa-user-circle-o" aria-hidden="true" ></i>&nbsp;Log In</button>
                    </a>

                                          <a  href="../signup.aspx">
                    &nbsp;<button type="button" class="btn btn-primary"  id="div2" runat="server" style="font-size: 12px;"><i class="fa fa-user-circle-o" aria-hidden="true"></i>&nbsp;Sign Up</button>
                      </a>

                      <a  href="../account.aspx">
                       <button type="button" class="btn btn-primary"  id="div3" runat="server" style="font-size: 12px;"><i class="fa fa-user-circle-o" aria-hidden="true" ></i>&nbsp;Account</button>
                      </a>


                                                <a  href="../signout.aspx">
                    &nbsp;<button type="button" class="btn btn-primary"  id="div4" runat="server" style="font-size: 12px;"><i class="fa fa-user-circle-o" aria-hidden="true"></i>&nbsp;Sign Out</button>
                      </a>


                      <a  href="../cart.aspx">
              <button type="button" class="btn btn-primary"  id="div5" runat="server" style="font-size: 12px;"><i class="fa fa-user-circle-o" aria-hidden="true"></i><i class="fa fa-cart-arrow-downfa fa-cart-arrow-down" aria-hidden="true"></i>&nbsp;Cart</button>
                            </a>




				</div>
		
			</div>

		</div>
	</div>







	<!-- top-header -->
<nav class="navbar navbar-expand-lg navbar-light bg-light">
  <a class="navbar-brand" href="#"><img src="images/logo2.png" class="img-fluid"></a>
  <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
    <span class="navbar-toggler-icon"></span>
  </button>

  <div class="collapse navbar-collapse" id="navbarSupportedContent">
    <ul class="navbar-nav mr-auto">
    
        
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A1" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
      Mobile
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt1" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>



        
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A2" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
TV
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt2" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>


              
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A3" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
Electronics
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt3" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>
      
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A4" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
Latest Collection
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt4" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>


              
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A5" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
Fashion
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt5" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>

              
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A6" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
Beauty
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt6" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>


              
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A7" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
    Kitchen
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt7" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>


              
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A8" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
Furniture
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt8" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>

        

              
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A9" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
Travel
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt9" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>



              
           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A10" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
Grocery
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt10" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="../product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>




     <!-- <li class="nav-item">
        <a class="nav-link disabled" href="#">Disabled</a>
      </li>-->
    </ul>




<%--
    <div class="form-inline my-2 my-lg-0">



    </div>--%>
  </div>





</nav>
<div class="clearfix"></div>
        
        
        <div class="clearfix"></div>
        
        
        <img src="images/Comp-1_1.gif" class="img-fluid" style="width:100%;">
	
	<div id="demo" class="carousel slide animated wow fadeInUp" data-ride="carousel">

  <!-- Indicators -->
 <%-- <ul class="carousel-indicators">--%>
      <asp:Literal ID="ltrStart" runat="server" />

  <%--    <li data-target="#demo" data-slide-to="0" class="active"></li>
      <li data-target="#demo" data-slide-to="1"></li>
      <li data-target="#demo" data-slide-to="2"></li>--%>
<%--  </ul>--%>

  <!-- The slideshow -->
  <div class="carousel-inner">

            <asp:Literal ID="ltrBanner" runat="server" />
  <%--  <div class="carousel-item active">


      <img src="images/41.png" alt="Los Angeles" class="img-fluid" style="width:100%;">
    </div>
    <div class="carousel-item">
       <img src="images/31.png" alt="Los Angeles" class="img-fluid" style="width:100%;">
    </div>
    <div class="carousel-item">
      <img src="images/11.png" alt="Los Angeles" class="img-fluid" style="width:100%;">
    </div>--%>


  </div>

  <!-- Left and right controls -->
  <a class="carousel-control-prev" href="#demo" data-slide="prev">
    <span class="carousel-control-prev-icon"></span>
  </a>
  <a class="carousel-control-next" href="#demo" data-slide="next">
    <span class="carousel-control-next-icon"></span>
  </a>

</div>

<div class="clearfix"></div>

<!--<img src="images/banner3.png" class="img-fluid" style="width:100%;">
<img src="images/banner6.png" class="img-fluid" style="width:100%;">-->



        
        
        
        
        
        
        
        
        



















<!--<div class="essential animated wow fadeInUp" style="margin-top: 10px;">

	<div class="container">

		<h3 style="text-align:center; font-weight: bold; margin-bottom: 30px; ">FlipdeelEssentials</h3>

		<div class="row">
			<div class="col-md-1"></div>
			<div class="col-md-5 col-6"><img src="images/2.png" class="img-fluid"></div>
			<div class="col-md-5 col-6"><img src="images/1.png" class="img-fluid"></div>
			<div class="col-md-1"></div>

		</div>

	</div>

	</div>

	<style type="text/css">.essential img
	{
		border-radius: 10px;
	}



	</style>
    -->
    
    
    
   <!-- <div class="him-her">
    	<div class="container">
    	<div class="row">
        	<div class="col-6"><img src="images/him.png" class="img-fluid"></div>
            <div class="col-6"><img src="images/her.png" class="img-fluid"></div>
        </div>
       </div>
    </div>
    -->
    
    
                                      
                             <asp:Repeater ID="rptsec" runat="server">
        <ItemTemplate>
    
<section class="blog_section first animated wow fadeInUp">
            <div class="container-fluid">
   

            <h3 style="text-align:left; margin-top:10px;font-weight:bold; margin-bottom:10px; font-size: 20px; "><asp:Label ID="lblCat" runat="server" Text=' <%#Eval("catname") %>' /></h3>
                <div class="blog_content">
                    <div id="owl-<%#Eval("id") %>" class="owl-carousel owl-theme">
                 
                            <asp:Repeater ID="rptdet" runat="server">

                                    <ItemTemplate>

                   
                                                    <div class="blog_item">
                                                 <a href="../single.aspx?id=<%#Eval("id") %>">
                            <div class="men-thumb-item text-center">
											<img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt="" class="img-fluid">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
												    <a href="../single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										</a>

                        </div> 







<%--	<a href="single.aspx?id=<%#Eval("id") %>">--%>
                     <%--   <div class="blog_item">
                            
                            <div class="men-thumb-item text-center">
											<img src='<%#"../../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt="" class="img-fluid">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>  --%>
                      <%--          </a>        
                                      --%>  
                           
                              </ItemTemplate>
                                </asp:Repeater>
                        
                                     
                                        
                                                              
             

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
        
            </ItemTemplate>
                                </asp:Repeater>
                        
        
        <div class="clearfix"></div>
        
        
        <div class="essential animated wow fadeInUp" style="overflow:hidden; margin-top:10px; margin-bottom:10px;">

	<div class="container">

		<h3 style="text-align: center;
    margin-top: 20px;
     font-weight: bold;
    margin-bottom: 20px;
    font-size: 20px;
   ">Shop By Colour</h3>

		<div class="row">
        
        <div class="col-md-6">
        <div class="row">
			
			<div class="col-md-6 col-6">
                <a href="../search2.aspx?id=7"><asp:Image ID="im1" runat="server"  class="img-fluid"/>
                    </a>
                    </div>
			<div class="col-md-6 col-6">
                         <a href="../search2.aspx?id=8">
                <asp:Image ID="im2" runat="server"  class="img-fluid"/>
 </a>
			</div>
		
            <div class="clearfix"></div>
            
		
			<div class="col-md-6 col-6">

                         <a href="../search2.aspx?id=9">
                <asp:Image ID="im3" runat="server"  class="img-fluid"/>
 </a>
			</div>
			<div class="col-md-6 col-6">

                         <a href="../search2.aspx?id=10">
                <asp:Image ID="im4" runat="server"  class="img-fluid"/>
 </a>
			</div>
			
            </div>
            
            
            
            </div>
            
            
                 <div class="col-md-6">
                 <div class="row">
		
			<div class="col-md-6 col-6">
                         <a href="../search2.aspx?id=11">
                <asp:Image ID="im5" runat="server"  class="img-fluid"/>
 </a>
			</div>
			<div class="col-md-6 col-6">
                         <a href="../search2.aspx?id=12">
                <asp:Image ID="im6" runat="server"  class="img-fluid"/>
 </a>
			</div>
		
            <div class="clearfix"></div>
            
		
			<div class="col-md-6 col-6">
                         <a href="../search2.aspx?id=13">
                <asp:Image ID="im7" runat="server"  class="img-fluid"/>
 </a>
			</div>

			<div class="col-md-6 col-6">
                         <a href="../search2.aspx?id=14">
                <asp:Image ID="im8" runat="server"  class="img-fluid"/>
 </a>
			</div>
		
            
            </div>
            
            
            </div>



		</div>

	</div>

	</div>
    </div>


	<div class="clearfix"></div>

	

	<style type="text/css">.essential img
	{
		border-radius: 30px;
		box-shadow: rgba(0, 0, 0, 0.24) 0px 3px 8px;
		
		margin-bottom:10px;
	}



	</style>
    
    
    
    <div class="clearfix"></div>
        
        
        
        
        
       


	<!-- top Products -->
	<!--<div class="ads-grid py-sm-5 py-4">
		<div class="container py-xl-4 py-lg-2">
			
			<h3 class="tittle-w3l text-center">
				Recomended for you
				</h3>
			
			<div class="row">
			
				<div class="agileinfo-ads-display col-lg-12">
					<div class="wrapper">
					
						<div class="product-sec1 px-sm-4 px-3 py-sm-5  py-3 mb-4">
							
							<div class="row">
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/aa.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Samsung Galaxy J7</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>


								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/aa.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Samsung Galaxy J7</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/aa.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
											<span class="product-new-top">New</span>

										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">OPPO A37f</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$230.00</span>
												<del>$250.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="OPPO A37f" />
														<input type="hidden" name="amount" value="230.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>

										</div>
									</div>
								</div>
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/aa.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
											<span class="product-new-top">New</span>

										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Apple iPhone X</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$280.00</span>
												<del>$300.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Apple iPhone X" />
														<input type="hidden" name="amount" value="280.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>
							</div>
						</div>-->



					<!--<div class="shop animated wow fadeInUp" style="margin-top: 20px;">
						<h3 style="text-align: center; font-weight: bold; margin-bottom:30px;">Shop by Recipient</h3>

						<div class="container">
							<div class="row">
							<div class="col-md-3"></div>
							<div class="col-md-3 col-6"><img src="images/3.png" class="img-fluid"></div>
							<div class="col-md-3 col-6"><img src="images/4.png" class="img-fluid"></div>
							<div class="col-md-3"></div>
						</div>
						</div>


					</div>

					<div class="clearfix"></div>

					<div class="rakhi animated wow fadeInUp" style="margin-top:100px;">
						
						<div class="container">

					<h3 style="text-align:center; margin-bottom: 50px; font-weight: bold;">Personalised Rakhis</h3>

							<div class="row">
							
							<div class="col-4"><img src="images/5.png" class="img-fluid"></div>
							<div class="col-4"><img src="images/6.png" class="img-fluid"></div>
							<div class="col-4"><img src="images/7.png" class="img-fluid"></div>
						</div>


						</div>

					</div>


					<div class="clearfix"></div>

					<div class="rakhi animated wow fadeInUp" style="margin-top:100px;">
						
						<div class="container">

					<h3 style="text-align:center; margin-bottom:40px; font-weight: bold;">Shop By Price</h3>

							<div class="row no-gutters">
							
							<div class="col-3"><img src="images/8.png" class="img-fluid"></div>
							<div class="col-3"><img src="images/13.png" class="img-fluid"></div>
							<div class="col-3"><img src="images/12.png" class="img-fluid"></div>

							<div class="col-3"><img src="images/14.png" class="img-fluid"></div>

						</div>


						</div>

					</div>-->

						<!-- //first section -->
						<!-- second section -->
						<!--<div class="product-sec1 px-sm-4 px-3 py-sm-5  py-3 mb-4">
							<h3 class="heading-tittle text-center font-italic">Most Gifted</h3>
							<div class="row">
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/15.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Sony 80 cm (32 inches)</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$320.00</span>
												<del>$340.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Sony 80 cm (32 inches)" />
														<input type="hidden" name="amount" value="320.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>

								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/15.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Sony 80 cm (32 inches)</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$320.00</span>
												<del>$340.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Sony 80 cm (32 inches)" />
														<input type="hidden" name="amount" value="320.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/15.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
											<span class="product-new-top">New</span>

										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Artis Speaker</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$349.00</span>
												<del>$399.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Artis Speaker" />
														<input type="hidden" name="amount" value="349.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>

										</div>
									</div>
								</div>
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/15.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Philips Speakers</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$249.00</span>
												<del>$300.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Philips Speakers" />
														<input type="hidden" name="amount" value="249.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>
							</div>
						</div>
						<!-- //second section -->
						<!-- third section -->
                        
                        
                        
                        
                        
                      <asp:Repeater ID="rptsec2" runat="server">
        <ItemTemplate>
    
<section class="blog_section first animated wow fadeInUp">
            <div class="container-fluid">
   

            <h3 style="text-align:left; margin-top:10px;font-weight:bold; margin-bottom:10px; font-size: 20px; "><asp:Label ID="lblCat" runat="server" Text=' <%#Eval("catname") %>' /></h3>
                <div class="blog_content">
                    <div id='owl-<%#Eval("id") %>' class="owl-carousel owl-theme">
                 
                            <asp:Repeater ID="rptdet2" runat="server">

                                    <ItemTemplate>

                   
                                                    <div class="blog_item">
                                                 <a href="../single.aspx?id=<%#Eval("id") %>">
                            <div class="men-thumb-item text-center">
											<img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt="" class="img-fluid">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
												    <a href="../single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										</a>

                        </div> 







<%--	<a href="single.aspx?id=<%#Eval("id") %>">--%>
                     <%--   <div class="blog_item">
                            
                            <div class="men-thumb-item text-center">
											<img src='<%#"../../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt="" class="img-fluid">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>  --%>
                      <%--          </a>        
                                      --%>  
                           
                              </ItemTemplate>
                                </asp:Repeater>
                        
                                     
                                        
                                                              
             

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
        
            </ItemTemplate>
                                </asp:Repeater>
						




						<!--<div class="product-sec1 product-sec2 px-sm-5 px-3">
							<div class="row">
								<h3 class="col-md-4 effect-bg">Summer Carnival</h3>
								<p class="w3l-nut-middle">Get Extra 10% Off</p>
								<div class="col-md-8 bg-right-nut">
									<img src="images/image1.png" alt="">
								</div>
							</div>
						</div>-->
						<!-- //third section -->
						<!-- fourth section -->
						<!--<div class="product-sec1 px-sm-4 px-3 py-sm-5  py-3 mt-4">
							<h3 class="heading-tittle text-center font-italic">Large Appliances</h3>
							<div class="row">
								<div class="col-md-4 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/m7.jpg" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<span class="product-new-top">New</span>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Whirlpool 245</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$230.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Whirlpool 245" />
														<input type="hidden" name="amount" value="230.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>

										</div>
									</div>
								</div>
								<div class="col-md-4 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/m8.jpg" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">BPL Washing Machine</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$180.00</span>
												<del>$200.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="BPL Washing Machine" />
														<input type="hidden" name="amount" value="180.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>

										</div>
									</div>
								</div>
								<div class="col-md-4 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/m9.jpg" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Microwave Oven</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$199.00</span>
												<del>$299.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Microwave Oven" />
														<input type="hidden" name="amount" value="199.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>
							</div>
						</div>-->
						<!-- //fourth section -->
					</div>
				</div>





				<!-- //product left -->

				<!-- product right -->
<!-- 				<div class="col-lg-3 mt-lg-0 mt-4 p-lg-0">
					<div class="side-bar p-sm-4 p-3">
						<div class="search-hotel border-bottom py-2">
							<h3 class="agileits-sear-head mb-3">Search Here..</h3>
							<form action="#" method="post">
								<input type="search" placeholder="Product name..." name="search" required="">
								<input type="submit" value=" ">
							</form>
						</div>
												<div class="range border-bottom py-2">
							<h3 class="agileits-sear-head mb-3">Price</h3>
							<div class="w3l-range">
								<ul>
									<li>
										<a href="#">Under $1,000</a>
									</li>
									<li class="my-1">
										<a href="#">$1,000 - $5,000</a>
									</li>
									<li>
										<a href="#">$5,000 - $10,000</a>
									</li>
									<li class="my-1">
										<a href="#">$10,000 - $20,000</a>
									</li>
									<li>
										<a href="#">$20,000 $30,000</a>
									</li>
									<li class="mt-1">
										<a href="#">Over $30,000</a>
									</li>
								</ul>
							</div>
						</div>
					
						<div class="left-side border-bottom py-2">
							<h3 class="agileits-sear-head mb-3">Discount</h3>
							<ul>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">5% or More</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">10% or More</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">20% or More</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">30% or More</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">50% or More</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">60% or More</span>
								</li>
							</ul>
						</div>

						
						<div class="customer-rev border-bottom left-side py-2">
							<h3 class="agileits-sear-head mb-3">Customer Review</h3>
							<ul>
								<li>
									<a href="#">
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<span>5.0</span>
									</a>
								</li>
								<li>
									<a href="#">
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<span>4.0</span>
									</a>
								</li>
								<li>
									<a href="#">
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star-half"></i>
										<span>3.5</span>
									</a>
								</li>
								<li>
									<a href="#">
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<span>3.0</span>
									</a>
								</li>
								<li>
									<a href="#">
										<i class="fas fa-star"></i>
										<i class="fas fa-star"></i>
										<i class="fas fa-star-half"></i>
										<span>2.5</span>
									</a>
								</li>
							</ul>
						</div>
					
						<div class="left-side border-bottom py-2">
							<h3 class="agileits-sear-head mb-3">Electronics</h3>
							<ul>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Accessories</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Cameras & Photography</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Car & Vehicle Electronics</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Computers & Accessories</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">GPS & Accessories</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Headphones</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Home Audio</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Home Theater, TV & Video</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Mobiles & Accessories</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Portable Media Players</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Tablets</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Telephones & Accessories</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Wearable Technology</span>
								</li>
							</ul>
						</div>
						
						<div class="left-side border-bottom py-2">
							<h3 class="agileits-sear-head mb-3">Cash On Delivery</h3>
							<ul>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Eligible for Cash On Delivery</span>
								</li>
							</ul>
						</div>
						
						<div class="left-side border-bottom py-2">
							<h3 class="agileits-sear-head mb-3">New Arrivals</h3>
							<ul>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Last 30 days</span>
								</li>
								<li>
									<input type="checkbox" class="checked">
									<span class="span">Last 90 days</span>
								</li>
							</ul>
						</div>
						
						<div class="f-grid py-2">
							<h3 class="agileits-sear-head mb-3">Best Seller</h3>
							<div class="box-scroll">
								<div class="scroll">
									<div class="row">
										<div class="col-lg-3 col-sm-2 col-3 left-mar">
											<img src="images/k1.jpg" alt="" class="img-fluid">
										</div>
										<div class="col-lg-9 col-sm-10 col-9 w3_mvd">
											<a href="">Samsung Galaxy On7 Prime (Gold, 4GB RAM + 64GB Memory)</a>
											<a href="" class="price-mar mt-2">$12,990.00</a>
										</div>
									</div>
									<div class="row my-4">
										<div class="col-lg-3 col-sm-2 col-3 left-mar">
											<img src="images/k2.jpg" alt="" class="img-fluid">
										</div>
										<div class="col-lg-9 col-sm-10 col-9 w3_mvd">
											<a href="">Haier 195 L 4 Star Direct-Cool Single Door Refrigerator</a>
											<a href="" class="price-mar mt-2">$12,499.00</a>
										</div>
									</div>
									<div class="row">
										<div class="col-lg-3 col-sm-2 col-3 left-mar">
											<img src="images/k3.jpg" alt="" class="img-fluid">
										</div>
										<div class="col-lg-9 col-sm-10 col-9 w3_mvd">
											<a href="">Ambrane 13000 mAh Power Bank (P-1310 Premium)</a>
											<a href="" class="price-mar mt-2">$1,199.00 </a>
										</div>
									</div>
								</div>
							</div>
					
					</div>
				
				</div> 
			</div>-->
		</div>
	</div>
    
    
      
  
    
    
    
    <div class="clearfix"></div>
    
    
    
    
    
    
        <div class="clearfix"></div>



<div class="hot-deals" style="background:#F1F2F4; padding-top:10px; padding-bottom:10px;">
    	<div class="container-fluid">
        <div class="row">
        	<div class="col-md-4">
            <div class="fashion">
            <h3 style="text-align:left; font-size:20px;">Hot Deals On Fashion</h3>
            	<div class="row">

                    <asp:Repeater ID="rptnew1" runat="server">
                        <ItemTemplate>

                   

                         
                	<div class="col-6">
                             <a href="../single.aspx?id=<%#Eval("id") %>">
                        
                        <div class="fashion-1"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' class="img-fluid"><p><%#Eval("product_name") %></p><p style="color:#108934;"><%#Eval("price") %></p></div>
      </a>


                	</div>

                    </ItemTemplate>
                    </asp:Repeater>
                    
                     </div>
            </div>
            
            
            
            </div>
            <div class="col-md-4"><div class="fashion">
             <h3 style="text-align:left; font-size:20px;">Trending Products</h3>
            	<div class="row">
                                     <asp:Repeater ID="rptnew2" runat="server">
                        <ItemTemplate>



                	<div class="col-6">
                                <a href="../single.aspx?id=<%#Eval("id") %>">
                        
                        <div class="fashion-1"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' class="img-fluid"><p><%#Eval("product_name") %></p><p style="color:#108934;"><%#Eval("price") %></p></div>
                                    </a>
                                    </div>
      
                        </ItemTemplate>
                    </asp:Repeater>
                
                
                </div>
            </div>
            </div>
            <div class="col-md-4"><img src="images/hh.png" class="img-fluid" style="width:100%;"></div>
            </div>
        
        
        </div>
     
    
    </div>
    
    
    <style>
    .fashion{
		background:#ffffff;
		
	}
	
	.fashion-1{
	    box-shadow: rgba(0, 0, 0, 0.05) 0px 6px 24px 0px, rgba(0, 0, 0, 0.08) 0px 0px 0px 1px;
		padding:10px;
		margin-bottom:10px;
		border-radius:10px;
		
		
	}
    </style>
    <div class="clearfix"></div>

    
  
    
    <!--<div class="container">
    
    <div class="product-sec1 px-sm-4 px-3 py-sm-5  py-3 mb-4">
							<h3 class="heading-tittle text-center font-italic">Trending</h3>
							<div class="row">
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/20.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Sony 80 cm (32 inches)</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$320.00</span>
												<del>$340.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Sony 80 cm (32 inches)" />
														<input type="hidden" name="amount" value="320.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>

								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/21.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Sony 80 cm (32 inches)</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$320.00</span>
												<del>$340.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Sony 80 cm (32 inches)" />
														<input type="hidden" name="amount" value="320.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/22.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
											<span class="product-new-top">New</span>

										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Artis Speaker</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$349.00</span>
												<del>$399.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Artis Speaker" />
														<input type="hidden" name="amount" value="349.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>

										</div>
									</div>
								</div>
								<div class="col-md-3 product-men mt-5">
									<div class="men-pro-item simpleCart_shelfItem">
										<div class="men-thumb-item text-center">
											<img src="images/23.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart">Quick View</a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top mt-4">
											<h4 class="pt-1">
												<a href="single.html">Philips Speakers</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$249.00</span>
												<del>$300.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Philips Speakers" />
														<input type="hidden" name="amount" value="249.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>
									</div>
								</div>
							</div>
						</div>
                        
                        </div>-->
    
	<!-- //top products -->
    
    
    <div class="clearfix"></div>
    
    
    
    	<!--<div class="container text-center">
        <div class="gift-guide animated wow fadeInUp">
        
        	<h3 style="text-align:center; margin-top:10px; margin-bottom:10px;">Flipdeel Gift Guide</h3>
            
            <div class="row no-gutters">
            
            
          <div class="col-md-4 col-4">
          <img src="images/stster.png" class="img-fluid">
          </div>
           <div class="col-md-4 col-4"><img src="images/mother.png" class="img-fluid"></div>
            <div class="col-md-4 col-4"><img src="images/24.png" class="img-fluid"></div>
             <div class="col-md-4 col-4"><img src="images/wife.png" class="img-fluid"></div>
              <div class="col-md-4 col-4"><img src="images/husband.png" class="img-fluid"></div>
               <div class="col-md-4 col-4"><img src="images/friends.png" class="img-fluid"></div>
       
            
            </div>
        	
        
        </div>
    
    </div>
    
    <style>
	.gift-guide img{
		
	margin-bottom:20px;	
	}
	
	</style>
    -->
   
   
   <div class="clearfix"></div>
   
   <style>
   
   .pocket img{
	   border-radius:10px;
   }
  
   </style>
   <!--<div class="pocket" style="background:url(images/rr.jpg); padding-top:40px; padding-bottom:40px;">
   
   
   	<div class="container-fluid">
    <h3 style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 35px;
    color: #880D30;">Pocket Friendly Bargains</h3>
   <p style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 20px;
    color: #880D30;">Where fashion meets savings!</p>
    
    <div class="row">
    <div class="col-3 col-md-2"><img src="images/j1.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j2.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j3.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j4.png" class="img-fluid"></div>
     <div class="col-3 col-md-2"><img src="images/j5.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j6.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j7.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j8.png" class="img-fluid"></div>
     <div class="col-3 col-md-2"><img src="images/j1.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j2.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j3.png" class="img-fluid"></div>
    <div class="col-3 col-md-2"><img src="images/j4.png" class="img-fluid"></div>
    
    </div>
    
    
    
    </div>
   
   
   </div>
   
   <style>
   .pocket img{
	   margin-bottom:20px;
	   
	
   }
   </style>-->
   
         <asp:Repeater ID="rptsec3" runat="server">
        <ItemTemplate>
    
<section class="blog_section first animated wow fadeInUp">
            <div class="container-fluid">
   

            <h3 style="text-align:left; margin-top:10px;font-weight:bold; margin-bottom:10px; font-size: 20px; "><asp:Label ID="lblCat" runat="server" Text=' <%#Eval("catname") %>' /></h3>
                <div class="blog_content">
                    <div id='owl-<%#Eval("id") %>' class="owl-carousel owl-theme">
                 
                            <asp:Repeater ID="rptdet3" runat="server">

                                    <ItemTemplate>

                   
                                                    <div class="blog_item">
                                                 <a href="../single.aspx?id=<%#Eval("id") %>">
                            <div class="men-thumb-item text-center">
											<img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt="" class="img-fluid">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
												    <a href="../single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										</a>

                        </div> 







<%--	<a href="single.aspx?id=<%#Eval("id") %>">--%>
                     <%--   <div class="blog_item">
                            
                            <div class="men-thumb-item text-center">
											<img src='<%#"../../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt="" class="img-fluid">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>  --%>
                      <%--          </a>        
                                      --%>  
                           
                              </ItemTemplate>
                                </asp:Repeater>
                        
                                     
                                        
                                                              
             

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
        
            </ItemTemplate>
                                </asp:Repeater>
						


    <div class="clearfix"></div>
    
    
                      
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
        
   
                        
                        
                        
                       
                        
                       <!-- 
                        <div class="latest-collection">
                        	<div class="container">
                            <h3 style="text-align:center; font-weight:bold; margin-top:100px; margin-bottom:50px;">Latest Collections</h3>
                            	<div class="row">
                                	<div class="col-md-4">
                                    <img src="images/lc1.png" class="img-fluid">
                                    
                                    <div class="bottom">
                                    	<div class="row">
                                        	<div class="col-4"><img src="images/b1.png" class="img-fluid"></div>
                                            <div class="col-4"><img src="images/b2.png" class="img-fluid"></div>
                                            <div class="col-4"><img src="images/b3.png" class="img-fluid"></div>
                                        
                                        </div>
                                    
                                    </div>
                                    
                                    
                                    </div>
                                    	<div class="col-md-4"> <img src="images/cl2.png" class="img-fluid">
                                     <div class="bottom">
                                    	<div class="row">
                                        	<div class="col-4"><img src="images/b4.png" class="img-fluid"></div>
                                            <div class="col-4"><img src="images/b5.png" class="img-fluid"></div>
                                            <div class="col-4"><img src="images/b6.png" class="img-fluid"></div>
                                        
                                        </div>
                                    
                                    </div>   
                                        
                                        
                                        </div>
                                        	<div class="col-md-4"> <img src="images/cl3.png" class="img-fluid">
                                            
                                            <div class="bottom">
                                    	<div class="row">
                                        	<div class="col-4"><img src="images/b7.png" class="img-fluid"></div>
                                            <div class="col-4"><img src="images/b8.png" class="img-fluid"></div>
                                            <div class="col-4"><img src="images/b9.png" class="img-fluid"></div>
                                        
                                        </div>
                                            
                                            
                                            
                                            </div>
                                </div>
                            
                            </div>
                        
                        
                        </div>
    -->
    
  <!--  <style>
    .bottom{
		margin-top:-20px;
		padding:10px;
	}
	.bottom img{
		box-shadow: rgba(0, 0, 0, 0.35) 0px 5px 15px;
	}
    
    </style>-->
    
    
    
    
        <div class="clearfix"></div>
        
        
        <!--<link href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.2.1/assets/owl.carousel.min.css" rel="stylesheet"/>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script><script src="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.2.1/owl.carousel.min.js"></script>
<div class="container" style="margin-top:30px;"><h3 style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 35px;
    color: #880D30;">Flipdeel Unique</h3><p style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 21px;
    color: #880D30;">The Brand you won't find anywhere</p></div>
<div class="owl-carousel owl-theme">

    <div class="item">
      <div class="flex-container">
  <div><img src="images/j1.png" class="img-fluid"></div>
  <div><img src="images/j2.png" class="img-fluid"></div>
  <div><img src="images/j3.png" class="img-fluid"></div>  
  <div><img src="images/j4.png" class="img-fluid"></div>
  <div><img src="images/j4.png" class="img-fluid"></div>
  
</div>
<div class="flex-container">
  <div><img src="images/j5.png" class="img-fluid"></div>
  <div><img src="images/j6.png" class="img-fluid"></div>
  <div><img src="images/j7.png" class="img-fluid"></div>  
  <div><img src="images/j8.png" class="img-fluid"></div>
  <div><img src="images/j4.png" class="img-fluid"></div>
  
</div>
      
    </div>
    <div class="item">
      <div class="flex-container">
  <div><img src="images/j1.png" class="img-fluid"></div>
  <div><img src="images/j2.png" class="img-fluid"></div>
  <div><img src="images/j3.png" class="img-fluid"></div>  
  <div><img src="images/j4.png" class="img-fluid"></div>
  <div><img src="images/j4.png" class="img-fluid"></div>
  
</div>
<div class="flex-container">
  <div><img src="images/j5.png" class="img-fluid"></div>
  <div><img src="images/j6.png" class="img-fluid"></div>
  <div><img src="images/j7.png" class="img-fluid"></div>  
  <div><img src="images/j8.png" class="img-fluid"></div>
  <div><img src="images/j4.png" class="img-fluid"></div>
  
  
</div>
      
    </div>
</div>

<style>.owl-carousel .item {
   /* background: #4DC7A0;*/
    padding: 1rem;

}

.owl-carousel .item img{
	border-radius:15px;
	
}


.flex-container {
  display: flex;
  flex-wrap: nowrap;
/*  background-color: DodgerBlue;*/
}

.flex-container > div {
  background-color: #f1f1f1;
  width: 295px;
  margin: 10px;
  text-align: center;
  line-height: 75px;
  font-size: 30px;
}</style>

<script>$('.owl-carousel').owlCarousel({
    loop:true,
    margin:10,
    items:1,
   
})</script>


        
        
        
     
        
        <style>
   
   .pocket img{
	   border-radius:10px;
	   height:275px;
	   width:100%;
   }
  
   </style>
   <div class="pocket" style="padding-top:40px; padding-bottom:40px;">
   
   
   	<div class="container-fluid">
    <h3 style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 35px;
    color: #C56112;">Discover Our Latest Product</h3>
   <p style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 20px; 
    color: #880D30;">Where fashion meets savings!</p>
    
    <div class="row">
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j1.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j2.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j3.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j4.png" class="img-fluid"></div>
     <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j5.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j6.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j7.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j8.png" class="img-fluid"></div>
    
     <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j1.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j2.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j3.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j4.png" class="img-fluid"></div>
     <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j5.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j6.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j7.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j8.png" class="img-fluid"></div>
     
     <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j1.png" class="img-fluid"></div>
    <div class="col-6 col-sm-2" style="padding:5px;"><img src="images/j2.png" class="img-fluid"></div>
    
    </div>
    
    
    
    </div>
   
   
   </div>
   -->
 
   
        
        
        
    
  <!--  <section class="blog_section first animated wow fadeInUp">
            <div class="container">
            <h3 style="text-align:center; font-weight:bold; margin-top: 10px; margin-bottom:10px; font-size: 20px;">Best Fashion Brand For You!</h3>
                <div class="blog_content">
                    <div id="owl-seven" class="owl-carousel owl-theme">
                        <div class="blog_item">
                           
                            <div class="men-thumb-item text-center">
											<img src="images/210.png" alt="">
                                            <p>Kurti</p>
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										
                        </div>                        
                        <div class="blog_item">
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/211.png" alt="">
                                            <p>Top</p>
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										
                        </div>                        
                        <div class="blog_item">
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/200.png" alt="">
                                            <p>Belt</p>
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										
                        </div>
                        
                         <div class="blog_item">
                          
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/201.png" alt="">
                                            <p>Shoes</p>
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>
                         <div class="blog_item">
                           
                            <div class="men-thumb-item text-center">
											<img src="images/208.png" alt="">
                                            <p>Kids Were</p>
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>
                         <div class="blog_item">
                            

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>-->
        
        
        
        
        
<!--        <section class="blog_section first animated wow fadeInUp">
            <div class="container">
            <h3 style="text-align:center; font-weight:bold; margin-bottom:10px; margin-top:10px; font-size: 20px;">Trending</h3>
                <div class="blog_content">
                    <div id="owl-ten" class="owl-carousel owl-theme">
                        <div class="blog_item">
                            
                            <div class="men-thumb-item text-center">
											<img src="images/205.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/206.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">TV</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                          
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Kurti</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/201.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Shoes</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                          
                            
                            <div class="men-thumb-item text-center">
											<img src="images/200.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Samsung Galaxy J7</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>-->
    
  
        
        
   
    
   <!-- <div class="gold text-center">
    	<div class="container">
        <h3 style="text-align:center; margin-top:100px; margin-bottom:50px; font-weight:bold;">Gold Jewellery</h3>
    		<div class="row">
            	<div class="col-md-3">
                <img src="images/g1.png" class="img-fluid">
                <h3>Gold Pendants</h3>
                </div>
                <div class="col-md-3"> <img src="images/g2.png" class="img-fluid">
                
                <h3>Gold Rings</h3>
                </div>
                <div class="col-md-3"> <img src="images/g3.png" class="img-fluid">
                <h3>Gold Earrings</h3>
                </div>
                <div class="col-md-3"> <img src="images/g4.png" class="img-fluid">
                
                <h3>Gold Nose Pins</h3>
                </div>
            </div>    
        
        </div>
      
    </div>
    -->
    <style>
    
    .gold h3{
		font-size: 25px;
	}
	
	.gold p{
		
		font-size:12px;
	}
    
    </style>
    
    
    
    <div class="clearfix"></div>
    
    
  <!--  <div class="banner2 animated wow fadeInUp">
    
    <img src="images/slider3.jpg" class="img-fluid" style="width:100%;">
    
    </div>-->
    
    <style>
	.banner2{
		margin-top:10px;
		margin-bottom:30px;
		
		
	}
	
	</style>
    
    
    
    <!--<div class="gift-of-gold animated wow fadeInUp">
    	<div class="container">
        <div class="row">
        	<div class="col-md-6">
            <div class="adv1">
            <img src="images/ad1.png" class="img-fluid">
            <img src="images/ad2.png" class="img-fluid">
            </div>
            
            </div>
            <div class="col-md-6">
            <div class="adv2">
             <img src="images/ad3.png" class="img-fluid" style="height:100px; width:100%;">
               <img src="images/ad4.png" class="img-fluid" style="height:100px; width:100%;">
                 <img src="images/ad5.png" class="img-fluid" style="height:100px; width:100%;">
            </div>
            </div>
        </div>
        
        </div>
       
    </div>
    -->
    
    
     <div class="clearfix"></div>
     
     
<!--     <section class="blog_section first animated wow fadeInUp">
            <div class="container">
            <h3 style="text-align:center; font-size: 20px; font-weight:bold; margin-top:10px; margin-bottom:10px;">Trending</h3>
                <div class="blog_content">
                    <div id="owl-eleven" class="owl-carousel owl-theme">
                        <div class="blog_item">
                           
                            <div class="men-thumb-item text-center">
											<img src="images/205.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                           
                            
                            <div class="men-thumb-item text-center">
											<img src="images/206.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">TV</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Kurti</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                         <div class="blog_item">
                            
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/201.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Shoes</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/200.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                                                  
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Samsung Galaxy J7</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>-->
     
     
     
    
   
        
        <div class="clearfix"></div>
        
        <!--
        
        
             
     <section class="blog_section first animated wow fadeInUp">
            <div class="container">
            <h3 style="text-align:center; font-size: 20px; 
            font-weight:bold; margin-bottom:10px; margin-top:10px;">Trending</h3>
                <div class="blog_content">
                    <div id="owl-twelve" class="owl-carousel owl-theme">
                        <div class="blog_item">
                                                  <div class="men-thumb-item text-center">
											<img src="images/205.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                              
                            <div class="men-thumb-item text-center">
											<img src="images/206.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">TV</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                            
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Kurti</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/201.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Shoes</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/200.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                            
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Samsung Galaxy J7</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
     -->
     
     
    
   
        
        <div class="clearfix"></div>
        
        
             
    <!-- <section class="blog_section first animated wow fadeInUp">
            <div class="container">
            <h3 style="text-align:center; font-size: 20px; font-weight:bold; margin-bottom:10px; margin-top:10px;">Trending</h3>
                <div class="blog_content">
                    <div id="owl-thirteen" class="owl-carousel owl-theme">
                        <div class="blog_item">
                                                   <div class="men-thumb-item text-center">
											<img src="images/205.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/206.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">TV</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>                        
                        <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Kurti</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                         <div class="blog_item">
                           
                            
                            <div class="men-thumb-item text-center">
											<img src="images/201.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Shoes</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                           
                            
                            <div class="men-thumb-item text-center">
											<img src="images/200.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Belt</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                         <div class="blog_item">
                          
                            
                            <div class="men-thumb-item text-center">
											<img src="images/202.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html">Samsung Galaxy J7</a>
											</h4>
											<div class="info-product-price my-2">
												<span class="item_price">$200.00</span>
												<del>$280.00</del>
											</div>
											<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
												<form action="#" method="post">
													<fieldset>
														<input type="hidden" name="cmd" value="_cart" />
														<input type="hidden" name="add" value="1" />
														<input type="hidden" name="business" value=" " />
														<input type="hidden" name="item_name" value="Samsung Galaxy J7" />
														<input type="hidden" name="amount" value="200.00" />
														<input type="hidden" name="discount_amount" value="1.00" />
														<input type="hidden" name="currency_code" value="USD" />
														<input type="hidden" name="return" value=" " />
														<input type="hidden" name="cancel_return" value=" " />
														<input type="submit" name="submit" value="Add to cart" class="button btn" />
													</fieldset>
												</form>
											</div>
										</div>

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
     
     -->
     
    
   
        
        <div class="clearfix"></div>
        
        
            
    <!-- <section class="blog_section first animated wow fadeInUp">
            <div class="container-fluid">
            <h3 style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 35px;
    color: #880D30;">Trending</h3>
                <div class="blog_content">
                    <div id="owl-fourteen" class="owl-carousel owl-theme">
                        <div class="blog_item">
                           
                            <div class="men-thumb-item text-center">
											<img src="images/gg1.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										
                        </div>                        
                        <div class="blog_item">
                           
                            
                            <div class="men-thumb-item text-center">
											<img src="images/gg2.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>                        
                        <div class="blog_item">
                           
                            
                            <div class="men-thumb-item text-center">
											<img src="images/gg3.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>
                        
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/gg4.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/gg5.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>
                         <div class="blog_item">
                            
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/gg6.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
	
                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
   
     
     -->
    
   
        
        <div class="clearfix"></div>
        
        
        
<!--        
        <div class="container animated wow fadeInUp">
	<div class="row">
		<div class="col-md-8 col-center m-auto">
			<h2 style="text-align:center; font-weight:bold;">Testimonials</h2>
			<div id="myCarousel" class="carousel slide" data-ride="carousel">
			
				<div class="carousel-inner">
					<div class="item carousel-item active">
						<div class="img-box"><img src="images/img1.jpg" alt=""></div>
						<p class="testimonial">Lorem ipsum dolor sit amet, consectetur adipiscing elit. Nam eu sem tempor, varius quam at, luctus dui. Mauris magna metus, dapibus nec turpis vel, semper malesuada ante. Idac bibendum scelerisque non non purus. Suspendisse varius nibh non aliquet.</p>
						<p class="overview"><b>Jennifer Smith</b>, Office Worker</p>
					</div>
					<div class="item carousel-item">
						<div class="img-box"><img src="images/img2.jpg" alt=""></div>
						<p class="testimonial">Vestibulum quis quam ut magna consequat faucibus. Pellentesque eget nisi a mi suscipit tincidunt. Utmtc tempus dictum risus. Pellentesque viverra sagittis quam at mattis. Suspendisse potenti. Aliquam sit amet gravida nibh, facilisis gravida odio.</p>
						<p class="overview"><b>Dauglas McNun</b>, Financial Advisor</p>
					</div>
					<div class="item carousel-item">
						<div class="img-box"><img src="images/img3.jpg" alt=""></div>
						<p class="testimonial">Phasellus vitae suscipit justo. Mauris pharetra feugiat ante id lacinia. Etiam faucibus mauris id tempor egestas. Duis luctus turpis at accumsan tincidunt. Phasellus risus risus, volutpat vel tellus ac, tincidunt fringilla massa. Etiam hendrerit dolor eget rutrum.</p>
						<p class="overview"><b>Hellen Wright</b>, Athelete</p>
					</div>
				</div>
			
				<a class="carousel-control left carousel-control-prev" href="#myCarousel" data-slide="prev">
					<i class="fa fa-angle-left"></i>
				</a>
				<a class="carousel-control right carousel-control-next" href="#myCarousel" data-slide="next">
					<i class="fa fa-angle-right"></i>
				</a>
			</div>
		</div>
	</div>
</div>

<style>.col-center {
	margin: 0 auto;
	float: none !important;
}

.carousel-item {
	color: #999;
	font-size: 14px;
    text-align: center;
	overflow: hidden;
  
}
.carousel .item .img-box {
	width: 135px;
	height: 135px;
	margin: 0 auto;
	padding: 5px;
	border: 1px solid #ddd;
	border-radius: 50%;
}
.carousel .img-box img {
	width: 100%;
	height: 100%;
	display: block;
	border-radius: 50%;
}
.carousel .testimonial {
	padding: 30px 0 10px;
}
.carousel .overview {	
	font-style: italic;
}
.carousel .overview b {
	text-transform: uppercase;
	color: #db584e;
}
.carousel .carousel-control {
	width: 40px;
    height: 40px;
    margin-top: -20px;
    top: 50%;
	background: none;
}
.carousel-control i {
    font-size: 68px;
	line-height: 42px;
    position: absolute;
    display: inline-block;
	color: rgba(0, 0, 0, 0.8);
    text-shadow: 0 3px 3px #e6e6e6, 0 0 0 #000;
}
.carousel .carousel-indicators {
	bottom: -40px;
}
.carousel-indicators li, .carousel-indicators li.active {
	width: 10px;
	height: 10px;
	margin: 1px 3px;
	border-radius: 50%;
}
.carousel-indicators li {	
	background: #999;
	border-color: transparent;
	box-shadow: inset 0 2px 1px rgba(0,0,0,0.2);
}
.carousel-indicators li.active {	
	background: #555;		
	box-shadow: inset 0 2px 1px rgba(0,0,0,0.2);
}

</style>
        -->
        
    
   
    
    
    <!--<div class="essential-for-you">
    	<div class="container">
        
        <h3 style="text-align:center; margin-top:50px; margin-bottom:50px;">Essentials For You</h3>
        	<div class="row">
            	<div class="col-md-3"><img src="images/ef1.png" class="img-fluid"></div>
                <div class="col-md-3"><img src="images/ef2.png" class="img-fluid"></div>
                <div class="col-md-3"><img src="images/ef3.png" class="img-fluid"></div>
                <div class="col-md-3"><img src="images/ef4.png" class="img-fluid"></div>
            </div>
        </div>
    
    
    </div>
    
    -->
    <style>
    .gift-of-gold img{
		
		border-radius:5px;
		margin-top:10px;
	}
    
    
    </style>
    
    
    <div class="clearfix"></div>
    
    
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.3.4/assets/owl.carousel.min.css">
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.3.4/assets/owl.theme.default.css">

<!--<section class="blog_section">
            <div class="container">
                <div class="blog_content">
                    <div class="owl-carousel owl-theme">
                        <div class="blog_item">
                            <div class="blog_image">
                                <img class="img-fluid" src="https://cdn.pixabay.com/photo/2019/03/10/18/31/hong-kong-4046913_960_720.jpg" alt="images not found">
                                <span><i class="icon ion-md-create"></i></span>
                            </div>
                            <div class="blog_details">
                                <div class="blog_title">
                                    <h5><a href="#">We are best for any industrial & business solution.</a></h5>
                                </div>
                                <ul>
                                    <li><i class="icon ion-md-person"></i>Alex</li>
                                    <li><i class="icon ion-md-calendar"></i>August 1, 2018</li>
                                </ul>
                                <p>Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem...</p>
                                <a href="#">Read More<i class="icofont-long-arrow-right"></i></a>
                            </div>
                        </div>                        
                        <div class="blog_item">
                            <div class="blog_image">
                                <img class="img-fluid" src="https://cdn.pixabay.com/photo/2015/07/09/22/45/tree-838667_960_720.jpg" alt="images not found">
                                <span><i class="icon ion-md-create"></i></span>
                            </div>
                            <div class="blog_details">
                                <div class="blog_title">
                                    <h5><a href="#">We are best for any industrial & business solution.</a></h5>
                                </div>
                                <ul>
                                    <li><i class="icon ion-md-person"></i>Alex</li>
                                    <li><i class="icon ion-md-calendar"></i>August 1, 2018</li>
                                </ul>
                                <p>Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem...</p>
                                <a href="#">Read More<i class="icofont-long-arrow-right"></i></a>
                            </div>
                        </div>                        
                        <div class="blog_item">
                            <div class="blog_image">
                                <img class="img-fluid" src="https://cdn.pixabay.com/photo/2015/10/30/20/13/sunrise-1014712_960_720.jpg" alt="images not found">
                                <span><i class="icon ion-md-create"></i></span>
                            </div>
                            <div class="blog_details">
                                <div class="blog_title">
                                    <h5><a href="#">We are best for any industrial & business solution.</a></h5>
                                </div>
                                <ul>
                                    <li><i class="icon ion-md-person"></i>Alex</li>
                                    <li><i class="icon ion-md-calendar"></i>August 1, 2018</li>
                                </ul>
                                <p>Lorem Ipsum is simply dummy text of the printing and typesetting industry. Lorem...</p>
                                <a href="#">Read More<i class="icofont-long-arrow-right"></i></a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>-->
        
        <!-- Jquery -->
        <script src="https://code.jquery.com/jquery-3.3.1.js"></script>
        
        <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.3.4/owl.carousel.js"></script>
        
        <style>
		.blog_section {
  /*padding-top: 10px;
  padding-bottom: 1rem;*/
  
}
.blog_section .blog_content .blog_item {
/*  margin-bottom: 30px;*/
  /*box-shadow: 0 0 11px 0 rgba(6, 22, 58, 0.14);*/
 box-shadow: 0 0 11px 0 rgba(6, 22, 58, 0.14);
  position: relative;
  border-radius: 2px;
  overflow: hidden;
/*  padding-top:5px;*/
  
 border:#eeeeee 1px solid;
 border-radius:10px;
/* padding:5px;*/
 
}
.blog_section .blog_content .blog_item:hover .blog_image img {
  transform: scale(1.1);
}
.blog_section .blog_content .blog_item .blog_image {
  overflow: hidden;
  padding: 0;
}
.blog_section .blog_content .blog_item .blog_image img {
  width: 100%;
  transition: transform 0.5s ease-in-out;
}
.blog_section .blog_content .blog_item .blog_image span i {
  position: absolute;
  z-index: 2;
  color: #fff;
  font-size: 18px;
  width: 38px;
  height: 45px;
  padding-top: 7px;
  text-align: center;
  right: 20px;
  top: 0;
  -webkit-clip-path: polygon(0 0, 100% 0, 100% 100%, 50% 79%, 0 100%);
  clip-path: polygon(0 0, 100% 0, 100% 100%, 50% 79%, 0 100%);
  background-color: #ff5e14;
}
.blog_section .blog_content .blog_item .blog_details {
  padding: 25px 20px 30px 20px;
}
.blog_section .blog_content .blog_item .blog_details .blog_title h5 a {
  color: #020d26;
  margin-top: 0;
  margin-bottom: 10px;
  font-size: 25px;
  line-height: 32px;
  font-weight: 400;
  transition: all 0.3s;
  text-decoration: none;
}
.blog_section .blog_content .blog_item .blog_details .blog_title h5 a:hover {
  color: #ff5e14;
}
.blog_section .blog_content .blog_item .blog_details ul {
  padding: 0 3px 10px 0;
  margin: 0;
}
.blog_section .blog_content .blog_item .blog_details ul li {
  display: inline-block;
  padding-right: 15px;
  position: relative;
  color: #7f7f7f;
}
.blog_section .blog_content .blog_item .blog_details ul li i {
  padding-right: 7px;
}
.blog_section .blog_content .blog_item .blog_details p {
  border-top: 1px solid #e5e5e5;
  margin-top: 4px;
  padding: 20px 0 4px;
}
.blog_section .blog_content .blog_item .blog_details a {
  font-size: 16px;
  display: inline-block;
  color: #ff5e14;
  font-weight: 600;
  text-decoration: none;
  transition: all 0.3s;
}
.blog_section .blog_content .blog_item .blog_details a:hover {
  color: #020d26;
}
.blog_section .blog_content .blog_item .blog_details a i {
  vertical-align: middle;
  font-size: 20px;
}
.blog_section .blog_content .owl-nav {
  display: block;
}
.blog_section .blog_content .owl-nav .owl-prev {
  position: absolute;
  left: -27px;
  top: 33%;
  border: 5px solid #fff;
  text-align: center;
  z-index: 5;
  width: 40px;
  height: 40px;
  border-radius: 50%;
  outline: 0;
  background: #324089;
  transition: all 0.3s;
  color: #fff;
}
.blog_section .blog_content .owl-nav .owl-prev span {
  font-size: 25px;
  margin-top: -6px;
  display: inline-block;
}
.blog_section .blog_content .owl-nav .owl-prev:hover {
  background: #fff;
  border-color: #324089;
  color: #324089;
}
.blog_section .blog_content .owl-nav .owl-next {
  position: absolute;
  right: -27px;
  top: 33%;
  border: 5px solid #fff;
  text-align: center;
  z-index: 5;
  width: 40px;
  height: 40px;
  border-radius: 50%;
  outline: 0;
  background: #324089;
  color: #fff;
  transition: all 0.3s;
}
.blog_section .blog_content .owl-nav .owl-next span {
  font-size: 25px;
  margin-top: -6px;
  display: inline-block;
}
.blog_section .blog_content .owl-nav .owl-next:hover {
  background: #fff;
  border-color: #324089;
  color: #324089;
}

.owl-theme .owl-nav{
	margin: 0!important;
}

@media only screen and (max-width: 577px) {
  .blog_section .owl-nav .owl-prev {
    left: -17px !important;
  }
  .blog_section .owl-nav .owl-next {
    right: -17px !important;
  }
}
</style>
<script>

    for (var i = 0; i < 200; i++) {
        $('#owl-' + i + '').owlCarousel({
            loop: true,
            margin: 10,
            dots: false,
            nav: true,
            autoplay: false,
            smartSpeed: 3000,
            autoplayTimeout: 7000,
            responsive: {
                0: {
                    items: 2
                },
                600: {
                    items: 2
                },
                1000: {
                    items: 5
                }
            }
        })
    }

</script>

<script>
    $('#owl-two').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 2
            },
            600: {
                items: 2
            },
            1000: {
                items: 5
            }
        }
    })</script>





<script>
    $('#owl-zero').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 4
            },
            600: {
                items: 4
            },
            1000: {
                items: 7
            }
        }
    })</script>





<script>
    $('#owl-eight').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 2
            },
            600: {
                items: 2
            },
            1000: {
                items: 3
            }
        }
    })</script>


<script>
    $('#owl-seven').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 4
            },
            600: {
                items: 4
            },
            1000: {
                items: 5
            }
        }
    })</script>

<script>
    $('#owl-three').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 2
            },
            600: {
                items: 2
            },
            1000: {
                items: 6
            }
        }
    })</script>



<script>
    $('#owl-four').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 5000,
        dragEndSpeed: 2000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 2
            },
            600: {
                items: 2
            },
            1000: {
                items: 6
            }
        }
    })</script>


<script>
    $('#owl-five').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 2
            },
            600: {
                items: 2
            },
            1000: {
                items: 6
            }
        }
    })</script>



<script>
    $('#owl-one').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 1
            },
            600: {
                items: 2
            },
            1000: {
                items: 3
            }
        }
    })</script>

<script>
    $('#owl-ten').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 3
            },
            600: {
                items: 3
            },
            1000: {
                items: 5
            }
        }
    })</script>


<script>
    $('#owl-eleven').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 3
            },
            600: {
                items: 3
            },
            1000: {
                items: 5
            }
        }
    })</script>


<script>
    $('#owl-twelve').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 3
            },
            600: {
                items: 3
            },
            1000: {
                items: 5
            }
        }
    })</script>

<script>
    $('#owl-thirteen').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 3
            },
            600: {
                items: 3
            },
            1000: {
                items: 5
            }
        }
    })</script>


<script>
    $('#owl-fourteen').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: true,
        autoplay: false,
        smartSpeed: 5000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 2
            },
            600: {
                items: 2
            },
            1000: {
                items: 5
            }
        }
    })</script>

<style>
@media only screen and (max-width: 600px){
#owl-thirty h3 {
    font-size: 14px;
}

}

#owl-thirty h3 {
    font-size: 14px;
}



</style>



<script>
    $('#owl-twenty').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: false,
        navigation: false,
        autoplay: false,
        navText: [
        "",
        ""
        ],

        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 5
            },
            600: {
                items: 5
            },
            1000: {
                items: 12
            }
        }
    })</script>



<script>
    $('#owl-thirty').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: false,
        navigation: false,
        autoplay: false,
        navText: [
        "",
        ""
        ],

        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 5
            },
            600: {
                items: 5
            },
            1000: {
                items: 12
            }
        }
    })</script>

<script>
    $('#owl-twenty-one').owlCarousel({
        loop: true,
        margin: 10,
        dots: false,
        nav: false,
        navigation: false,
        autoplay: false,
        navText: [
        "",
        ""
        ],

        smartSpeed: 3000,
        autoplayTimeout: 7000,
        responsive: {
            0: {
                items: 6
            },
            600: {
                items: 6
            },
            1000: {
                items: 12
            }
        }
    })</script>







	<!-- middle section -->
	<!--<div class="join-w3l1 py-sm-5 py-4">
		<div class="container py-xl-4 py-lg-2">
			<div class="row">
				<div class="col-lg-6">
					<div class="join-agile text-left p-4">
						<div class="row">
							<div class="col-sm-7 offer-name">
								<h6>Smooth, Rich & Loud Audio</h6>
								<h4 class="mt-2 mb-3">Branded Headphones</h4>
								<p>Sale up to 25% off all in store</p>
							</div>
							<div class="col-sm-5 offerimg-w3l">
								<img src="images/off1.png" alt="" class="img-fluid">
							</div>
						</div>
					</div>
				</div>
				<div class="col-lg-6 mt-lg-0 mt-5">
					<div class="join-agile text-left p-4">
						<div class="row ">
							<div class="col-sm-7 offer-name">
								<h6>A Bigger Phone</h6>
								<h4 class="mt-2 mb-3">Smart Phones 5</h4>
								<p>Free shipping order over $100</p>
							</div>
							<div class="col-sm-5 offerimg-w3l">
								<img src="images/off2.png" alt="" class="img-fluid">
							</div>
						</div>
					</div>
				</div>
			</div>
		</div>
	</div>-->
	<!-- middle section -->

	<!-- footer -->
    <br><br>
    
    <!-- <div class="know animated wow fadeInUp" style="background:#313F88; padding:15px; text-align:center; color:#ffffff;">
    <h3>Know More about Flipdeel</h3>
    
    </div> -->


<!-- 
    <div class="footer-new text-center">

    	<div class="container">
    		<div class="row">

    			<div class="col-3"><i class="fa fa-home" aria-hidden="true"></i>
    				<p>Home</p>
    			</div>
    			<div class="col-3"><i class="fa fa-arrows" aria-hidden="true"></i>
<p>Category</p>
    			</div>
    			<div class="col-3"><i class="fa fa-user-circle" aria-hidden="true"></i><p>Account</p></div>
    			<div class="col-3">https://paymitra.net/privacy.html</div>

    		</div>
    	</div>




    </div>
 -->
 

 
 <!--<div class="clearfix"></div>
 
<div class="pocket" style="padding-top:40px; padding-bottom:40px;">
   
   
   	<div class="container-fluid">
    <h3 style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 35px;
    color: #C56112;">Discover Our Latest Product</h3>
   <p style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 20px; 
    color: #880D30;">Where fashion meets savings!</p>
    
    <div class="row">
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j1.png" class="img-fluid"></div>
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j2.png" class="img-fluid" style="margin-top:30px;"></div>
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j3.png" class="img-fluid"></div>
    
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/72.png" class="img-fluid" style="margin-top:30px;"></div>
     <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j5.png" class="img-fluid"></div>
     
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j6.png" class="img-fluid" style="margin-top:30px;"></div>
    
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j7.png" class="img-fluid"></div>
    
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j8.png" class="img-fluid" style="margin-top:30px;"></div>
    
     <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j1.png" class="img-fluid"></div>
     
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j2.png" class="img-fluid" style="margin-top:30px;"></div>
    
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j3.png" class="img-fluid"></div>
    
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/71.png" class="img-fluid" style="margin-top:30px;"></div>
     <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j5.png" class="img-fluid"></div>
     
     
     
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j6.png" class="img-fluid" style="margin-top:30px;"></div>
    
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j7.png" class="img-fluid"></div>
    
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j8.png" class="img-fluid" style="margin-top:30px;"></div>
     
     <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j1.png" class="img-fluid"></div>
    <div class="col-6 col-md-2" style="padding:5px;"><img src="images/j2.png" class="img-fluid" style="margin-top:30px;"></div>
    
    </div>
    
    
    
    </div>
   
   
   </div>
   
-->






<!--<div class="shop animated wow fadeInUp">
<div class="container-fluid">
     <h3 style="text-align:left; font-size:20px; font-weight:bold;margin-bottom:10px; color:#282C3F;" class="animated wow fadeInUp">SHOP BY CATEGORY</h3>
<div class="row text-center">
	<div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh1.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh2.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh3.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh4.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh5.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh6.png" class="img-fluid" style="width:100%;"></div>-->
      <!--<div class="clearfix"></div>
   <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh7.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh8.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh9.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh10.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh11.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh1.png" class="img-fluid" style="width:100%;"></div>
    <div class="clearfix"></div>
       <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh7.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh8.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh9.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh10.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh11.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh1.png" class="img-fluid"></div>-->

<!--</div>


</div>

</div>

<style>
.shop img{
	margin-bottom:20px;
}

</style>
-->


<div class="hot-deals" style="background:#F1F2F4; padding-top:20px; padding-bottom:20px;">
    	<div class="container-fluid">
        <div class="row">
        	<div class="col-md-4">
            <div class="fashion">
            <h3 style="text-align:left; font-size:20px;">Hot Deals On Fashion</h3>
            	<div class="row">
                   <asp:Repeater ID="rptnew3" runat="server">
                        <ItemTemplate>

                   


                	<div class="col-6">
                                <a href="../single.aspx?id=<%#Eval("id") %>">
                        <div class="fashion-1"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' class="img-fluid"><p><%#Eval("product_name") %></p><p style="color:#108934;"><%#Eval("price") %></p></div>
                                    </a>
                                    </div>
      
                    </ItemTemplate>
                    </asp:Repeater>
                    
                     </div>
            </div>
            
            
            
            </div>
            <div class="col-md-4"><div class="fashion">
             <h3 style="text-align:left; font-size:20px;">Trending Products</h3>
            	<div class="row">
                      <asp:Repeater ID="rptnew4" runat="server">
                        <ItemTemplate>

                   


                	<div class="col-6">
                        
                                <a href="../single.aspx?id=<%#Eval("id") %>">
                        <div class="fashion-1"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' class="img-fluid"><p><%#Eval("product_name") %></p><p style="color:#108934;"><%#Eval("price") %></p></div>
                                    </a>
                                    
                                    </div>
      
                    </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
            </div>
            <div class="col-md-4"><img src="images/hh.png" class="img-fluid" style="width:100%;"></div>
            </div>
        
        
        </div>
     
    
    </div>
    
    
    <style>
    .fashion{
		background:#ffffff;
		
	}
	
	.fashion-1{
	    box-shadow: rgba(0, 0, 0, 0.05) 0px 6px 24px 0px, rgba(0, 0, 0, 0.08) 0px 0px 0px 1px;
		padding:10px;
		margin-bottom:10px;
		border-radius:10px;
		
		
	}
    </style>
 
 
 <div class="clearfix"></div>
 
 
 <div class="clearfix"></div>

<div class="shop animated wow fadeInUp">
<div class="container-fluid">
     <h3 style="text-align:left; font-size:20px; font-weight:bold;margin-bottom:20px; color:#282C3F;" class="animated wow fadeInUp">NEW ARRIVALS</h3>
<div class="row text-center">
	<!--<div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh1.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh2.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh3.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh4.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh5.png" class="img-fluid" style="width:100%;"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh6.png" class="img-fluid" style="width:100%;"></div>-->
  <div class="clearfix"></div>



        <asp:Repeater ID="rptnew5" runat="server">
                        <ItemTemplate>

          

   <div class="col-md-2 col-4 animated wow fadeInUp">
                  <a href="../single.aspx?id=<%#Eval("id") %>">
       <img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' class="img-fluid" style="width:100%;">

    </a>

   &nbsp;</div>

             </ItemTemplate>               

                     </asp:Repeater>       
                            
                             <div class="clearfix"></div>
          <!-- <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh7.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh8.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh9.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh10.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh11.png" class="img-fluid"></div>
    <div class="col-md-2 col-6 animated wow fadeInUp"><img src="images/sh1.png" class="img-fluid"></div>-->

</div>


</div>

</div>
<style>
.shop img{
	margin-bottom:10px;
}

</style>

 
<!-- <div class="know animated wow fadeInUp" style="background:#313F88; padding:15px; text-align:center; color:#ffffff;">
    <h3>Know More about Flipdeel</h3>
    
    </div>-->
<footer>
		<!--<div class="footer-top-first">
			<div class="container py-md-5 py-sm-4 py-3">
			
				
				
			</div>
		</div>-->
		<!-- footer third section -->
		<div class="w3l-middlefooter-sec animated wow fadeInUp">
			<div class="container py-md-5 py-sm-4 py-3">
				<div class="row footer-info w3-agileits-info">
					<!-- footer categories -->
					<div class="col-md-3 col-sm-6 col-6 footer-grids">
						<h3 class="text-black font-weight-bold mb-3">Categories
						<ul>
							<li class="mb-3">
								<a href="../search2.aspx?id=5">Mobile </a>
							</li>
							<li class="mb-3">
								<a href="../search2.aspx?id=6">TV</a>
							</li>
							<li class="mb-3">
								<a href="../search2.aspx?id=7">Electronics</a>
							</li>
							<li class="mb-3">
								<a href="../search2.aspx?id=8">Latest Collection</a>
							</li>
							<li class="mb-3">
								<a href="../search2.aspx?id=9">Fashion</a>
							</li>
							<li class="mb-3">
								<a href="../search2.aspx?id=10">Beauty</a>
							</li>



                            	<li class="mb-3">
								<a href="../search2.aspx?id=11">Kitchen</a>
							</li>
							<li class="mb-3">
								<a href="../search2.aspx?id=12">Furniture</a>
							</li>
							<li class="mb-3">
								<a href="../search2.aspx?id=13">Travel</a>
							</li>
							<li>
								<a href="../search2.aspx?id=14">Grocery</a>
							</li>









						</ul>
					</div>
					<!-- //footer categories -->
					<!-- quick links -->
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-sm-0 mt-4">
						<h3 class="text-black font-weight-bold mb-3">Quick Links</h3>
						<ul>
							<li class="mb-3">
								<a href="../about.aspx">About Us</a>
							</li>
							<li class="mb-3">
								<a href="../contact.aspx">Contact Us</a>
							</li>
							<li class="mb-3">
								<a href="../privacy.html">Privacy Policy</a>
							</li>
							<li class="mb-3">
								<a href="../Terms.html">Terms & Conditions</a>
							</li>
							<li class="mb-3">
								<a href="../Return.html">Return & Refund Policy</a>
							</li>
							
						</ul>
					</div>
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-md-0 mt-4">
						<h3 class="text-black font-weight-bold mb-3">Get in Touch</h3>
						<ul>
							<li class="mb-3">
								<i class="fas fa-map-marker"></i>BAIJU HOUSE<br />261/6 PRINCE ANWAR SHAH ROAD<br />LP-50/1/3<br />KOLKATA-700033</li>
							<li class="mb-3">
								<i class="fas fa-mobile"></i> 8274079176 </li>
						
							<li class="mb-3">
								<i class="fas fa-envelope-open"></i>
						info@flipdeel.com</a>
							</li>
						
						</ul>
					</div>
					<div class="col-md-3 col-sm-6 col-6 footer-grids w3l-agileits mt-md-0 mt-4">
						<!-- newsletter -->
					
						<!-- //newsletter -->
						<!-- social icons -->
						<div class="footer-grids  w3l-socialmk mt-3 animated wow fadeInUp">
							<h3 class="text-black font-weight-bold mb-3">Follow Us on</h3>
							<div class="social">
								<ul>
									<li>
										<a class="icon fb" href="#">
											<i class="fab fa-facebook-f"></i>
										</a>
									</li>
									<li>
										<a class="icon tw" href="#">
											<i class="fab fa-twitter"></i>
										</a>
									</li>
									<li>
										<a class="icon gp" href="#">
											<i class="fab fa-google-plus-g"></i>
										</a>
									</li>
								</ul>
							</div>


                                                     <div class="text-left"><a href="../flipdeel.apk"><img src="images/playstore.png" class="img-fluid" style="margin-top:20px;"><br>
                                                         <p>Download App</p></a>


                                                     </div>
						</div>
						<!-- //social icons -->
					</div>
				</div>
				<!-- //quick links -->
			</div>
		</div>

	</footer>
	<!-- //footer -->
	<!-- copyright -->

 
 
 
 <div class="clearfix"></div>












     <%--<a href="search2.aspx?id=5"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Mobile</a>--%>




    
    
	<!-- //footer -->
	<!-- copyright -->
	<div class="copy-right py-3">
		<div class="container">
			<p class="text-center" style="color:#ffffff;"> Design by:
				<a href="" style="color:#ffffff;">Zeon Technology Services </a>
			</p>
		</div>
	</div>
 
 
 
 <div class="clearfix"></div>

 <!--<div class="footer-new text-center">
<div class="container">
<div class="row">


    
    
  <div class="col-3">
  
  <a href="index.html"><i class="fa fa-home active" aria-hidden="true" style="font-size:20px;  padding-top: 5px;
     padding-bottom: 5px;"></i><p>Home</p></a>
    
    </div>

 
   

    <div class="col-3">
    
    <a href="cart.html" style="color:#9E9E9E;"><i class="fa fa-cart-arrow-down" aria-hidden="true" style="color: #5F259E;
    font-size: 20px;

    padding-top: 5px;
     padding-bottom: 5px;
    border-radius: 19px;"></i><p>Cart</p></a></div>
    
    
   <div class="col-3">
   <a href="account.html">
   <i class="fa fa-user-o"
    style="color:#5F259E;
    font-size: 20px;
    padding-top: 5px;
     padding-bottom: 5px;
    border-radius: 19px;" aria-hidden="true"></i>
    <p>Account</p></a>
    </div>
    
    <div class="col-3">
     <div id="main">
 
  <span style="font-size:30px; color:#60026E;cursor:pointer" onclick="openNav()">☰</span>
</div>

<div id="mySidenav" class="sidenav">
  <a href="javascript:void(0)" class="closebtn" onclick="closeNav()">×</a>
  <a href="d"><i class="fa fa-square" aria-hidden="true"></i>&nbsp;Grocery</a>
   <a href="#"><i class="fa fa-mobile" aria-hidden="true"></i>&nbsp;Mobiles</a>
  <a href="#"><i class="fa fa-square" aria-hidden="true"></i>&nbsp;Fashion</a>
  <a href="#"><i class="fa fa-square" aria-hidden="true"></i>&nbsp;Electronics</a>
  <a href="#"><i class="fa fa-square" aria-hidden="true"></i>&nbsp;Appliances</a>
  <a href="#"><i class="fa fa-plane" aria-hidden="true"></i>&nbsp;Travel</a>
  <a href="#"><i class="fa fa-square" aria-hidden="true"></i>&nbsp;Beauty</a>
   <a href="#"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Privacy Policy</a>
    <a href="#"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Refund Policy</a>
     <a href="#"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Terms & Conditions</a>


  <button class="dropdown-btn">Payment Gateway 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  
  <button class="dropdown-btn">Virtual Account 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">eKYC_ICICI) 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Margin List
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Dispute Sattlement 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Raise Sattlement
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Offer & Cashback 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">About Paymitra 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Changer Password 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Change MPIN 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Customer Support 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Complaint Report 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Contact 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  <button class="dropdown-btn">Logout 
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
    <a href="#">Link 1</a>
    <a href="#">Link 2</a>
    <a href="#">Link 3</a>
  </div>
  
</div>


  
    </div>
    
    
     

</div>



</div>
</div>

<div class="clearfix"></div>

<script>
function openNav() {
    document.getElementById("mySidenav").style.width = "250px";
    document.getElementById("main").style.marginLeft = "0";
}


function closeNav() {
    document.getElementById("mySidenav").style.width = "0";
    document.getElementById("main").style.marginLeft = "0";
}</script>


<script>
/* Loop through all dropdown buttons to toggle between hiding and showing its dropdown content - This allows the user to have multiple dropdowns without any conflict */
var dropdown = document.getElementsByClassName("dropdown-btn");
var i;

for (i = 0; i < dropdown.length; i++) {
  dropdown[i].addEventListener("click", function() {
    this.classList.toggle("active");
    var dropdownContent = this.nextElementSibling;
    if (dropdownContent.style.display === "block") {
      dropdownContent.style.display = "none";
    } else {
      dropdownContent.style.display = "block";
    }
  });
}
</script>

<style type="text/css">.sidenav {
    height: 100%;
    width: 0;
    position: fixed;
    z-index: 1;
    top: 0;
    right: 0;
    background-color: #5F259E;
    overflow-x: hidden;
    transition: 0.5s;
    padding-top: 60px;
}

.sidenav a {
    padding: 8px 8px 8px 32px;
    text-decoration: none;
    font-size: 25px;
    color: #fff;
    display: block;
    transition: 0.3s;
}

.sidenav a:hover {
    color: #f1f1f1;
}

.sidenav .closebtn {
    position: absolute;
    top: 0;
    right: -201px;
    font-size: 36px;
    margin-left: 50px;
}

#main {
    transition: margin-left .5s;
   
}

@media screen and (max-height: 450px) {
  .sidenav {padding-top: 15px;}
  .sidenav a {font-size: 18px;}
}


.sidenav a, .dropdown-btn {
  padding: 6px 8px 6px 16px;
  text-decoration: none;
  font-size: 20px;
  color: #f2f2f2;
  display: block;
  border: none;
  background: none;
  width: 100%;
  text-align: left;
  cursor: pointer;
  outline: none;
}

/* On mouse-over */
.sidenav a:hover, .dropdown-btn:hover {
  color: #f1f1f1;
}

.dropdown-container {
  display: none;
  background-color: #262626;
  padding-left: 8px;
}
</style>
-->

	<!-- <footer>
		
		<div class="w3l-middlefooter-sec animated wow fadeInUp">
			<div class="container py-md-5 py-sm-4 py-3">
				<div class="row footer-info w3-agileits-info">
										<div class="col-md-3 col-sm-6 col-6 footer-grids">
						<h3 class="text-white font-weight-bold mb-3">Categories</h3>
						<ul>
							<li class="mb-3">
								<a href="product.html">Ring </a>
							</li>
							<li class="mb-3">
								<a href="product.html">Bracelets</a>
							</li>
							<li class="mb-3">
								<a href="product.html">Necklaces</a>
							</li>
							<li class="mb-3">
								<a href="product2.html">Earrings</a>
							</li>
							<li class="mb-3">
								<a href="product.html">Anklets</a>
							</li>
							<li>
								<a href="product2.html">Chains</a>
							</li>
						</ul>
					</div>
					
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-sm-0">
						<h3 class="text-white font-weight-bold mb-3">Quick Links</h3>
						<ul>
							<li class="mb-3">
								<a href="about.html">About Us</a>
							</li>
							<li class="mb-3">
								<a href="contact.html">Contact Us</a>
							</li>
							<li class="mb-3">
								<a href="help.html">Help</a>
							</li>
							<li class="mb-3">
								<a href="faqs.html">Faqs</a>
							</li>
							<li class="mb-3">
								<a href="terms.html">Terms of use</a>
							</li>
							<li>
								<a href="privacy.html">Privacy Policy</a>
							</li>
						</ul>
					</div>
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-md-0">
						<h3 class="text-white font-weight-bold mb-3">Get in Touch</h3>
						<ul>
							<li class="mb-3">
								<i class="fas fa-map-marker"></i> 123 Sebastian, USA.</li>
							<li class="mb-3">
								<i class="fas fa-mobile"></i> 333 222 3333 </li>
							<li class="mb-3">
								<i class="fas fa-phone"></i> +222 11 4444 </li>
							<li class="mb-3">
								<i class="fas fa-envelope-open"></i>
								<a href="mailto:example@mail.com"> mail 1@example.com</a>
							</li>
							<li>
								<i class="fas fa-envelope-open"></i>
								<a href="mailto:example@mail.com"> mail 2@example.com</a>
							</li>
						</ul>
					</div>
					<div class="col-md-3 col-sm-6 col-6 footer-grids w3l-agileits mt-md-0">
						
						<h3 class="text-white font-weight-bold mb-3">Newsletter</h3>
						<p class="mb-3">Free Delivery on your first order!</p>
						<form action="#" method="post">
							<div class="form-group">
								<input type="email" class="form-control" placeholder="Email" name="email" required>
								<input type="submit" value="Go">
							</div>
						</form>
						
						<div class="footer-grids  w3l-socialmk mt-3 animated wow fadeInUp">
							<h3 class="text-white font-weight-bold mb-3">Follow Us on</h3>
							<div class="social">
								<ul>
									<li>
										<a class="icon fb" href="#">
											<i class="fab fa-facebook-f"></i>
										</a>
									</li>
									<li>
										<a class="icon tw" href="#">
											<i class="fab fa-twitter"></i>
										</a>
									</li>
									<li>
										<a class="icon gp" href="#">
											<i class="fab fa-google-plus-g"></i>
										</a>
									</li>
								</ul>
							</div>
						</div>
					
					</div>
				</div>
				
			</div>
		</div>
		

		
	</footer> -->


	<!-- //footer -->
	<!-- copyright -->
	<!-- <div class="copy-right py-3">
		<div class="container">
			<p class="text-center" style="color:#ffffff;"> Design by:
				<a href="" style="color:#ffffff;">Zeon Technology Services </a>
			</p>
		</div>
	</div> -->
	<!-- //copyright -->

	<!-- js-files -->
	<!-- jquery -->
	<script src="js/jquery-2.2.3.min.js"></script>
	<!-- //jquery -->

	<!-- nav smooth scroll -->
	<script>
	    $(document).ready(function () {
	        $(".dropdown").hover(
				function () {
				    $('.dropdown-menu', this).stop(true, true).slideDown("fast");
				    $(this).toggleClass('open');
				},
				function () {
				    $('.dropdown-menu', this).stop(true, true).slideUp("fast");
				    $(this).toggleClass('open');
				}
			);
	    });
	</script>
	<!-- //nav smooth scroll -->

	<!-- popup modal (for location)-->
	<script src="js/jquery.magnific-popup.js"></script>
	<script>
	    $(document).ready(function () {
	        $('.popup-with-zoom-anim').magnificPopup({
	            type: 'inline',
	            fixedContentPos: false,
	            fixedBgPos: true,
	            overflowY: 'auto',
	            closeBtnInside: true,
	            preloader: false,
	            midClick: true,
	            removalDelay: 300,
	            mainClass: 'my-mfp-zoom-in'
	        });

	    });
	</script>
	<!-- //popup modal (for location)-->

	<!-- cart-js -->
	<script src="js/minicart.js"></script>
	<script>
	    paypals.minicarts.render(); //use only unique class names other than paypals.minicarts.Also Replace same class name in css and minicart.min.js

	    paypals.minicarts.cart.on('checkout', function (evt) {
	        var items = this.items(),
				len = items.length,
				total = 0,
				i;

	        // Count the number of each item in the cart
	        for (i = 0; i < len; i++) {
	            total += items[i].get('quantity');
	        }

	        if (total < 3) {
	            alert('The minimum order quantity is 3. Please add more to your shopping cart before checking out');
	            evt.preventDefault();
	        }
	    });
	</script>
	<!-- //cart-js -->

	<!-- password-script -->
	<script>
	    window.onload = function () {
	        document.getElementById("password1").onchange = validatePassword;
	        document.getElementById("password2").onchange = validatePassword;
	    }

	    function validatePassword() {
	        var pass2 = document.getElementById("password2").value;
	        var pass1 = document.getElementById("password1").value;
	        if (pass1 != pass2)
	            document.getElementById("password2").setCustomValidity("Passwords Don't Match");
	        else
	            document.getElementById("password2").setCustomValidity('');
	        //empty string means no validation error
	    }
	</script>
	<!-- //password-script -->
	
	<!-- scroll seller -->
	<script src="js/scroll.js"></script>
	<!-- //scroll seller -->

	<!-- smoothscroll -->
	<script src="js/SmoothScroll.min.js"></script>
	<!-- //smoothscroll -->

	<!-- start-smooth-scrolling -->
	<script src="js/move-top.js"></script>
	<script src="js/easing.js"></script>
	<script>
	    jQuery(document).ready(function ($) {
	        $(".scroll").click(function (event) {
	            event.preventDefault();

	            $('html,body').animate({
	                scrollTop: $(this.hash).offset().top
	            }, 1000);
	        });
	    });
	</script>
	<!-- //end-smooth-scrolling -->

	<!-- smooth-scrolling-of-move-up -->
	<script>
	    $(document).ready(function () {
	        /*
			var defaults = {
				containerID: 'toTop', // fading element id
				containerHoverID: 'toTopHover', // fading element hover id
				scrollSpeed: 1200,
				easingType: 'linear' 
			};
			*/
	        $().UItoTop({
	            easingType: 'easeOutQuart'
	        });

	    });
	</script>
	<!-- //smooth-scrolling-of-move-up -->

	<!-- for bootstrap working -->
	<script src="js/bootstrap.js"></script>
	<!-- //for bootstrap working -->
	<!-- //js-files -->
    
    <!-- <style>
	
	@media only screen and (max-width: 600px) {
  .carousel-item img{
		height:240px!important;
	}
}
      
    </style> -->
</body>

<style>
.first.blog_section .blog_content .owl-nav .owl-next{
	
	display:none!important;
}


.first.blog_section .blog_content .owl-nav .owl-prev{
	display:none!important;
}


.first.blog_section .blog_content .blog_item{
	box-shadow:none!important;
}

.first.blog_section .blog_content .blog_item{
	border:none;
}


#owl-twenty h3{
	font-size:14px;
}

@media only screen and (max-width: 600px) {
 #owl-twenty h3{
	font-size:10px;
}
}



#owl-twenty-one h3{
	font-size:14px;
}

@media only screen and (max-width: 600px) {
 #owl-twenty-one h3{
	font-size:10px;
}
}

</style>
<style>


/*.container-fluid {
max-width: 1230px;
}*/

.owl-theme .owl-dots .owl-dot span{
	display:none!important;
}





</style>


<!--<style type="text/css">


	@media only screen and (max-width: 600px) {
  .carousel-inner img{
		height: 300px;
	}

	

	.banner12 img{
		height: 250px;

	}

}

	
</style>-->

<!--<style>@media only screen and (min-width: 600px) {
  .on-top{
   display:none;
  }
}

.btn-outline-primary:hover{
	background:#ffffff!important;
}



</style>-->

    </form>

</html>