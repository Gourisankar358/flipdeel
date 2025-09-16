<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="test.aspx.cs" Inherits="purushottamecommerce.test" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head>
<title>Purushottam Ayurveda</title>
<link href="css/bootstrap.css" rel="stylesheet" type="text/css" media="all" />
<!-- Custom Theme files -->
<!--theme-style-->
<link href="css/style.css" rel="stylesheet" type="text/css" media="all" />	
<!--//theme-style-->
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
<meta name="keywords" content="Shopin Responsive web template, Bootstrap Web Templates, Flat Web Templates, AndroId Compatible web template, 
Smartphone Compatible web template, free webdesigns for Nokia, Samsung, LG, SonyEricsson, Motorola web design" />
<script type="application/x-javascript"> addEventListener("load", function() { setTimeout(hideURLbar, 0); }, false); function hideURLbar(){ window.scrollTo(0,1); } </script>
<!--theme-style-->
<link href="css/style4.css" rel="stylesheet" type="text/css" media="all" />	
<!--//theme-style-->
<script src="js/jquery.min.js"></script>
<!--- start-rate---->
<script src="js/jstarbox.js"></script>
	<link rel="stylesheet" href="css/jstarbox.css" type="text/css" media="screen" charset="utf-8" />
		<script type="text/javascript">
		    jQuery(function () {
		        jQuery('.starbox').each(function () {
		            var starbox = jQuery(this);
		            starbox.starbox({
		                average: starbox.attr('data-start-value'),
		                changeable: starbox.hasClass('unchangeable') ? false : starbox.hasClass('clickonce') ? 'once' : true,
		                ghosting: starbox.hasClass('ghosting'),
		                autoUpdateAverage: starbox.hasClass('autoupdate'),
		                buttons: starbox.hasClass('smooth') ? false : starbox.attr('data-button-count') || 5,
		                stars: starbox.attr('data-star-count') || 5
		            }).bind('starbox-value-changed', function (event, value) {
		                if (starbox.hasClass('random')) {
		                    var val = Math.random();
		                    starbox.next().text(' ' + val);
		                    return val;
		                }
		            })
		        });
		    });
		</script>
		<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">

     <link href="css/form.css" rel="stylesheet" type="text/css" media="all" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.13.0/css/all.min.css" />
<link href="css/responsive.css" rel="stylesheet">
<!---//End-rate---->
  <%--  <style type="text/css">

.goog-logo-link {
    display:none !important;
} 
    
.goog-te-gadget {
   color: transparent !important;
}

.goog-te-gadget .goog-te-combo {
   color: blue !important;
       width: 100px;
    height: 17px;
    font-size: 10px;

}

body {
top: 0px !important; 
 overflow: hidden !important;
}
    </style>--%>



    
<style type="text/css">
    /*AutoComplete flyout */
.CompletionListCssClass
{

    font-size: 11px;
    color: yellow;
    padding: 3px 5px;
    border: 1px solid #999;
    background: #fff;
    width: 300px;
    float: left;
  z-index:2000 !important;
    position:absolute;
    margin-left:0px;
}
</style>


<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.13.0/css/all.min.css" />
</head>
<body>
    	
    <form id="form1" runat="server">

      <asp:ScriptManager EnablePageMethods="true" ID="MainSM" runat="server" ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>

<div class="header">
        <div class="container">
            <div class="head">
                <div class=" logo">
                    <a href="index.aspx">
                        <img src="images/logo.png" alt=""></a>
                </div>
            </div>
        </div>
        <div class="header-top">
            <div class="container">
             	<div class="col-sm-4 col-sm-offset-2">
					<!-- <ul >
						<li><a href="login.html">Sign In</a></li>
						<li><a href="#">Sign Up</a></li>
						


					</ul> -->
					<div class="main">

  
  <!-- Actual search box -->
  <div class="form-group has-feedback has-search">

  


                         <%--             <asp:LinkButton id="lnk"  runat="server" OnClick="lnk_click" style="text-decoration:none;color:#ccc;" class="glyphicon glyphicon-search"></asp:LinkButton>--%>
          <asp:LinkButton id="lnk" class="glyphicon glyphicon-search form-control-feedback" runat="server" style="text-decoration:none;color:#ccc;" OnClick="lnk_click" ></asp:LinkButton>

                         <asp:TextBox ID="txtSearch" type="text" runat="server" class="form-control" placeholder="Search" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged"/>
                           
        
          <asp:autocompleteextender ID="AutoCompleteExtender1" runat="server"  
  TargetControlID="txtSearch"  MinimumPrefixLength="1"   EnableCaching="false"  FirstRowSelected="true"   ServiceMethod="GetPrCompletionList" />
	
      

  
  
  </div>
  




				</div>
                     </div>
                	<div class="col-sm-4 text-right">









<div id="google_translate_element"></div>

<script src="https://translate.google.com/translate_a/element.js?cb=googleTranslateElementInit"></script>
  <script type="text/javascript">
      function googleTranslateElementInit() {
          new google.translate.TranslateElement({ pageLanguage: 'en' }, 'google_translate_element');
      }
  </script>

				</div>


                <div class="col-sm-2 text-right" >


                    <asp:Panel ID="panel1" runat="server">

                        

                    <a href="Login.aspx">
            
  <button class="btn btn-link" type="button"  style="color: #4cae4c; background: #ffffff; font-weight: bold;">
      

      
      <asp:Label ID="Label1" runat="server" Text="Log In"  />

</button>  
                    </a>
                    </asp:Panel>
                                        <asp:Panel ID="panel2" runat="server">

					<div class="dropdown">

                        

  <button class="btn btn-link dropdown-toggle" type="button" data-toggle="dropdown" style="color: #4cae4c; background: #ffffff; font-weight: bold;">
      

      
      <asp:Label ID="lblName" runat="server" Text=""  />


  <span class="caret" ></span></button>    
  <ul class="dropdown-menu" id="span1" runat="server">


    <li id="li1" runat="server"><a href="profile.aspx">My Profile</a></li>
    <li id="li2" runat="server"><a href="orderlist.aspx">My Order</a></li>
<%--    <li id="li3" runat="server"><a href="cancellist.aspx">Cancel List</a></li>
     <li id="li4" runat="server"><a href="deliverylist.aspx">Delivery List</a></li>--%>



              
                                   <li id="li5" runat="server">
                 
					<a href="signout.aspx">Sign Out</a></li>
              

 



  </ul>
</div>

     </asp:Panel>










 
</div>
        

        
         






         
                <div class="clearfix"></div>
            </div>
        </div>


        <div class="container">

            <div class="head-top">

                <div class="col-sm-8 col-md-offset-2 h_menu4">
                    <nav class="navbar nav_bottom" role="navigation">

                        <!-- Brand and toggle get grouped for better mobile display -->
                        <div class="navbar-header nav_2">
                            <button type="button" class="navbar-toggle collapsed navbar-toggle1" data-toggle="collapse" data-target="#bs-megadropdown-tabs">
                                <span class="sr-only">Toggle navigation</span>
                                <span class="icon-bar"></span>
                                <span class="icon-bar"></span>
                                <span class="icon-bar"></span>
                            </button>

                        </div>
                        <!-- Collect the nav links, forms, and other content for toggling -->
                        <div class="collapse navbar-collapse" id="bs-megadropdown-tabs">
                            <ul class="nav navbar-nav nav_1">
                                <li><a class="color" href="index.aspx">Home</a></li>

                                <li class="dropdown mega-dropdown active">
                                    <a class="color1" href="#" class="dropdown-toggle" data-toggle="dropdown">HERBAL<span class="caret"></span></a>
                                    <div class="dropdown-menu ">
                                        <div class="menu-top">
                                            <div class="col1">
                                                <div class="h_nav">
                                                    <!-- <h4>Submenu1</h4> -->
                                                    <ul>
                                      <asp:Literal ID="ltr1" runat="server"></asp:Literal>

                                                    </ul>
                                                </div>
                                            </div>
                                            <!-- <div class="col1">
							<div class="h_nav">
								<h4>Submenu2</h4>
								<ul>
										<li><a href="product.html">Jackets & Coats</a></li>
										<li><a href="product.html">Jeans</a></li>
										<li><a href="product.html">Jewellery</a></li>
										<li><a href="product.html">Jumpers & Cardigans</a></li>
										<li><a href="product.html">Leather Jackets</a></li>
										<li><a href="product.html">Long Sleeve T-Shirts</a></li>
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu3</h4>
									<ul>
										<li><a href="product.html">Shirts</a></li>
										<li><a href="product.html">Shoes, Boots & Trainers</a></li>
										<li><a href="product.html">Sunglasses</a></li>
										<li><a href="product.html">Sweatpants</a></li>
										<li><a href="product.html">Swimwear</a></li>
										<li><a href="product.html">Trousers & Chinos</a></li>
										
									</ul>	
								
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu4</h4>
								<ul>
									<li><a href="product.html">T-Shirts</a></li>
									<li><a href="product.html">Underwear & Socks</a></li>
									<li><a href="product.html">Vests</a></li>
									<li><a href="product.html">Jackets & Coats</a></li>
									<li><a href="product.html">Jeans</a></li>
									<li><a href="product.html">Jewellery</a></li>
								</ul>	
							</div>							
						</div>
						<div class="col1 col5">
						<img src="images/me.png" class="img-responsive" alt="">
						</div> -->
                                            <div class="clearfix"></div>
                                        </div>
                                    </div>
                                </li>
                                <li class="dropdown mega-dropdown active">
                                    <a class="color1" href="#" class="dropdown-toggle" data-toggle="dropdown">COSMETICS<span class="caret"></span></a>
                                    <div class="dropdown-menu ">
                                        <div class="menu-top">
                                            <div class="col1">
                                                <div class="h_nav">
                                                    <!-- <h4>Submenu1</h4> -->
                                                    <ul>
                                                  <asp:Literal ID="ltr2" runat="server"></asp:Literal>

                                                    </ul>
                                                </div>
                                            </div>
                                            <!-- <div class="col1">
							<div class="h_nav">
								<h4>Submenu2</h4>
								<ul>
										<li><a href="product.html">Jackets & Coats</a></li>
										<li><a href="product.html">Jeans</a></li>
										<li><a href="product.html">Jewellery</a></li>
										<li><a href="product.html">Jumpers & Cardigans</a></li>
										<li><a href="product.html">Leather Jackets</a></li>
										<li><a href="product.html">Long Sleeve T-Shirts</a></li>
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu3</h4>
									<ul>
										<li><a href="product.html">Shirts</a></li>
										<li><a href="product.html">Shoes, Boots & Trainers</a></li>
										<li><a href="product.html">Sunglasses</a></li>
										<li><a href="product.html">Sweatpants</a></li>
										<li><a href="product.html">Swimwear</a></li>
										<li><a href="product.html">Trousers & Chinos</a></li>
										
									</ul>	
								
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu4</h4>
								<ul>
									<li><a href="product.html">T-Shirts</a></li>
									<li><a href="product.html">Underwear & Socks</a></li>
									<li><a href="product.html">Vests</a></li>
									<li><a href="product.html">Jackets & Coats</a></li>
									<li><a href="product.html">Jeans</a></li>
									<li><a href="product.html">Jewellery</a></li>
								</ul>	
							</div>							
						</div>
						<div class="col1 col5">
						<img src="images/me.png" class="img-responsive" alt="">
						</div> -->
                                            <div class="clearfix"></div>
                                        </div>
                                    </div>
                                </li>
                                <li class="dropdown mega-dropdown active">
                                    <a class="color1" href="#" class="dropdown-toggle" data-toggle="dropdown">SKIN CARE<span class="caret"></span></a>
                                    <div class="dropdown-menu ">
                                        <div class="menu-top">
                                            <div class="col1">
                                                <div class="h_nav">
                                                    <!-- <h4>Submenu1</h4> -->
                                                    <ul>
                                               <asp:Literal ID="ltr3" runat="server"></asp:Literal>

                                                    </ul>
                                                </div>
                                            </div>
                                            <!-- <div class="col1">
							<div class="h_nav">
								<h4>Submenu2</h4>
								<ul>
										<li><a href="product.html">Jackets & Coats</a></li>
										<li><a href="product.html">Jeans</a></li>
										<li><a href="product.html">Jewellery</a></li>
										<li><a href="product.html">Jumpers & Cardigans</a></li>
										<li><a href="product.html">Leather Jackets</a></li>
										<li><a href="product.html">Long Sleeve T-Shirts</a></li>
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu3</h4>
									<ul>
										<li><a href="product.html">Shirts</a></li>
										<li><a href="product.html">Shoes, Boots & Trainers</a></li>
										<li><a href="product.html">Sunglasses</a></li>
										<li><a href="product.html">Sweatpants</a></li>
										<li><a href="product.html">Swimwear</a></li>
										<li><a href="product.html">Trousers & Chinos</a></li>
										
									</ul>	
								
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu4</h4>
								<ul>
									<li><a href="product.html">T-Shirts</a></li>
									<li><a href="product.html">Underwear & Socks</a></li>
									<li><a href="product.html">Vests</a></li>
									<li><a href="product.html">Jackets & Coats</a></li>
									<li><a href="product.html">Jeans</a></li>
									<li><a href="product.html">Jewellery</a></li>
								</ul>	
							</div>							
						</div>
						<div class="col1 col5">
						<img src="images/me.png" class="img-responsive" alt="">
						</div> -->
                                            <div class="clearfix"></div>
                                        </div>
                                    </div>
                                </li>
                                <li class="dropdown mega-dropdown active">
                                    <a class="color1" href="#" class="dropdown-toggle" data-toggle="dropdown">ALLOPATHY<span class="caret"></span></a>
                                    <div class="dropdown-menu ">
                                        <div class="menu-top">
                                            <div class="col1">
                                                <div class="h_nav">
                                                    <!-- <h4>Submenu1</h4> -->
                                                    <ul>
                                            <asp:Literal ID="ltr4" runat="server"></asp:Literal>

                                                    </ul>
                                                </div>
                                            </div>
                                            <!-- <div class="col1">
							<div class="h_nav">
								<h4>Submenu2</h4>
								<ul>
										<li><a href="product.html">Jackets & Coats</a></li>
										<li><a href="product.html">Jeans</a></li>
										<li><a href="product.html">Jewellery</a></li>
										<li><a href="product.html">Jumpers & Cardigans</a></li>
										<li><a href="product.html">Leather Jackets</a></li>
										<li><a href="product.html">Long Sleeve T-Shirts</a></li>
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu3</h4>
									<ul>
										<li><a href="product.html">Shirts</a></li>
										<li><a href="product.html">Shoes, Boots & Trainers</a></li>
										<li><a href="product.html">Sunglasses</a></li>
										<li><a href="product.html">Sweatpants</a></li>
										<li><a href="product.html">Swimwear</a></li>
										<li><a href="product.html">Trousers & Chinos</a></li>
										
									</ul>	
								
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu4</h4>
								<ul>
									<li><a href="product.html">T-Shirts</a></li>
									<li><a href="product.html">Underwear & Socks</a></li>
									<li><a href="product.html">Vests</a></li>
									<li><a href="product.html">Jackets & Coats</a></li>
									<li><a href="product.html">Jeans</a></li>
									<li><a href="product.html">Jewellery</a></li>
								</ul>	
							</div>							
						</div>
						<div class="col1 col5">
						<img src="images/me.png" class="img-responsive" alt="">
						</div> -->
                                            <div class="clearfix"></div>
                                        </div>
                                    </div>
                                </li>
                                <li class="dropdown mega-dropdown active">
                                    <a class="color1" href="#" class="dropdown-toggle" data-toggle="dropdown">AYURVEDIC<span class="caret"></span></a>
                                    <div class="dropdown-menu ">
                                        <div class="menu-top">
                                            <div class="col1">
                                                <div class="h_nav">
                                                    <!-- <h4>Submenu1</h4> -->
                                                    <ul>
                                              <asp:Literal ID="ltr5" runat="server"></asp:Literal>

                                                    </ul>
                                                </div>
                                            </div>
                                            <!-- <div class="col1">
							<div class="h_nav">
								<h4>Submenu2</h4>
								<ul>
										<li><a href="product.html">Jackets & Coats</a></li>
										<li><a href="product.html">Jeans</a></li>
										<li><a href="product.html">Jewellery</a></li>
										<li><a href="product.html">Jumpers & Cardigans</a></li>
										<li><a href="product.html">Leather Jackets</a></li>
										<li><a href="product.html">Long Sleeve T-Shirts</a></li>
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu3</h4>
									<ul>
										<li><a href="product.html">Shirts</a></li>
										<li><a href="product.html">Shoes, Boots & Trainers</a></li>
										<li><a href="product.html">Sunglasses</a></li>
										<li><a href="product.html">Sweatpants</a></li>
										<li><a href="product.html">Swimwear</a></li>
										<li><a href="product.html">Trousers & Chinos</a></li>
										
									</ul>	
								
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu4</h4>
								<ul>
									<li><a href="product.html">T-Shirts</a></li>
									<li><a href="product.html">Underwear & Socks</a></li>
									<li><a href="product.html">Vests</a></li>
									<li><a href="product.html">Jackets & Coats</a></li>
									<li><a href="product.html">Jeans</a></li>
									<li><a href="product.html">Jewellery</a></li>
								</ul>	
							</div>							
						</div>
						<div class="col1 col5">
						<img src="images/me.png" class="img-responsive" alt="">
						</div> -->
                                            <div class="clearfix"></div>
                                        </div>
                                    </div>
                                </li>
                                <li class="dropdown mega-dropdown active">
                                    <a class="color1" href="#" class="dropdown-toggle" data-toggle="dropdown">OTHERS<span class="caret"></span></a>
                                    <div class="dropdown-menu ">
                                        <div class="menu-top">
                                            <div class="col1">
                                                <div class="h_nav">
                                                    <!-- <h4>Submenu1</h4> -->
                                                    <ul>
                                                    <asp:Literal ID="ltr6" runat="server"></asp:Literal>

                                                    </ul>
                                                </div>
                                            </div>
                                            <!-- <div class="col1">
							<div class="h_nav">
								<h4>Submenu2</h4>
								<ul>
										<li><a href="product.html">Jackets & Coats</a></li>
										<li><a href="product.html">Jeans</a></li>
										<li><a href="product.html">Jewellery</a></li>
										<li><a href="product.html">Jumpers & Cardigans</a></li>
										<li><a href="product.html">Leather Jackets</a></li>
										<li><a href="product.html">Long Sleeve T-Shirts</a></li>
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu3</h4>
									<ul>
										<li><a href="product.html">Shirts</a></li>
										<li><a href="product.html">Shoes, Boots & Trainers</a></li>
										<li><a href="product.html">Sunglasses</a></li>
										<li><a href="product.html">Sweatpants</a></li>
										<li><a href="product.html">Swimwear</a></li>
										<li><a href="product.html">Trousers & Chinos</a></li>
										
									</ul>	
								
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu4</h4>
								<ul>
									<li><a href="product.html">T-Shirts</a></li>
									<li><a href="product.html">Underwear & Socks</a></li>
									<li><a href="product.html">Vests</a></li>
									<li><a href="product.html">Jackets & Coats</a></li>
									<li><a href="product.html">Jeans</a></li>
									<li><a href="product.html">Jewellery</a></li>
								</ul>	
							</div>							
						</div>
						<div class="col1 col5">
						<img src="images/me.png" class="img-responsive" alt="">
						</div> -->
                                            <div class="clearfix"></div>
                                        </div>
                                    </div>
                                </li>

                                <!-- <li class="dropdown mega-dropdown active">
			    <a class="color2" href="#" class="dropdown-toggle" data-toggle="dropdown">Cosmetics<span class="caret"></span></a>				
				<div class="dropdown-menu mega-dropdown-menu">
                    <div class="menu-top">
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu1</h4>
									<ul>
										<li><a href="product.html">Accessories</a></li>
										<li><a href="product.html">Bags</a></li>
										<li><a href="product.html">Caps & Hats</a></li>
										<li><a href="product.html">Hoodies & Sweatshirts</a></li>
										
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu2</h4>
								<ul>
										<li><a href="product.html">Jackets & Coats</a></li>
										<li><a href="product.html">Jeans</a></li>
										<li><a href="product.html">Jewellery</a></li>
										<li><a href="product.html">Jumpers & Cardigans</a></li>
										<li><a href="product.html">Leather Jackets</a></li>
										<li><a href="product.html">Long Sleeve T-Shirts</a></li>
									</ul>	
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu3</h4>
								
<ul>
										<li><a href="product.html">Shirts</a></li>
										<li><a href="product.html">Shoes, Boots & Trainers</a></li>
										<li><a href="product.html">Sunglasses</a></li>
										<li><a href="product.html">Sweatpants</a></li>
										<li><a href="product.html">Swimwear</a></li>
										<li><a href="product.html">Trousers & Chinos</a></li>
										
									</ul>	
								
							</div>							
						</div>
						<div class="col1">
							<div class="h_nav">
								<h4>Submenu4</h4>
								<ul>
									<li><a href="product.html">T-Shirts</a></li>
									<li><a href="product.html">Underwear & Socks</a></li>
									<li><a href="product.html">Vests</a></li>
									<li><a href="product.html">Jackets & Coats</a></li>
									<li><a href="product.html">Jeans</a></li>
									<li><a href="product.html">Jewellery</a></li>
								</ul>	
							</div>							
						</div>
						<div class="col1 col5">
						<img src="images/me1.png" class="img-responsive" alt="">
						</div>
						<div class="clearfix"></div>
					</div>                  
				</div>				
			</li> -->
                                <!-- <li><a class="color3" href="product.html">Cosmetics</a></li>
			<li><a class="color3" href="product.html">Skin Care</a></li>
			<li><a class="color4" href="404.html">Allopathy</a></li>
            <li><a class="color5" href="typo.html">Ayurvadic</a></li>
            <li ><a class="color6" href="contact.aspx">Others</a></li>-->
                      <%--          <li><a class="color6" href="#">Contact</a></li>--%>
                            </ul>
                        </div>
                        <!-- /.navbar-collapse -->

                    </nav>
                </div>
                <div class="col-sm-2 search-right">
         
                    <div class="cart box_1">
              		<a href="cart.aspx" style="text-decoration:none;color:black;">
                            <h3>
                                <div class="total">
                                    <!-- <span class="simpleCart_total"></span></div> -->


                                    <span><i class="fa fa-inr" aria-hidden="true"></i><asp:Label ID="lblAmt"  runat="server"/></span>
                                </div>
                                <img src="images/cart.png" alt="" />(<asp:Label ID="lblQty"  runat="server" Style="color:black;font-weight:bold;"/>)</h3>
                        </a>
<%--                        <p><a href="javascript:;" class="simpleCart_empty">Empty Cart</a></p>--%>

                    </div>
                    <div class="clearfix"></div>

                    <!----->

                    <!---pop-up-box---->
                    <link href="css/popuo-box.css" rel="stylesheet" type="text/css" media="all" />
                    <script src="js/jquery.magnific-popup.js" type="text/javascript"></script>
                    <!---//pop-up-box---->
    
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
                    <!----->
                </div>
                <div class="clearfix"></div>
            </div>
        </div>
    </div>




    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link href="https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css"
        rel="stylesheet" type="text/css" />
    <asp:TextBox ID = "txtPassword" runat="server" TextMode = "Password" />
    <span id="toggle_pwd" class="fa fa-fw fa-eye field_icon"></span>
    <script type="text/javascript">
        $(function () {
            $("#toggle_pwd").click(function () {
                $(this).toggleClass("fa-eye fa-eye-slash");
                var type = $(this).hasClass("fa-eye-slash") ? "text" : "password";
                $("[id*=txtPassword]").attr("type", type);
            });
        });
    </script>


	<div class="footer">
	<div class="footer-middle">
				<div class="container">
					<!-- <div class="col-md-4 footer-middle-in">
						<a href="index.html"><img src="images/logo.png" alt=""></a>
						<p>Suspendisse sed accumsan risus. Curabitur rhoncus, elit vel tincidunt elementum, nunc urna tristique nisi, in interdum libero magna tristique ante. adipiscing varius. Vestibulum dolor lorem.</p>
					</div> -->
					
					<div class="col-md-8 footer-middle-in">
						<h6>Information</h6>
						<ul class=" in">
							<li><a href="about.aspx">About</a></li>
							<li><a href="gallery.aspx">Gallery</a></li>
							<li><a href="video.aspx">Videos</a></li>

							<li><a href="contact.aspx">Contact Us</a></li>
							<li><a href="#">Return Policy</a></li>
							<li><a href="#">FAQ</a></li>
							<li><a href="terms.aspx">Terms & Condition</a></li>
						</ul>

						
						<!-- <ul class="in in1">
							<li><a href="#">Order History</a></li>
							<li><a href="wishlist.html">Wish List</a></li>
							<li><a href="login.html">Login</a></li>
						</ul> -->
						<div class="clearfix"></div>
						<div class="app">
							<a href="Commander/index.html" target="_blank" style="color: #ffffff;">
							<button type="button" class="btn btn-success">Commander Login</button></a>&nbsp;<a href="Retailer/index.html" target="_blank" style="color: #ffffff;"><button type="button" class="btn btn-success" >Retailer Login</button></a>&nbsp;<a href="SignUp.aspx" style="color: #ffffff;"><button type="button" class="btn btn-success">&nbsp;Commander/Retailer Sign Up</button></a>


							<!-- Commander Login / Retailer Login -->

						</div>
						 				</div>
					<div class="col-md-2"><img src="images/download.jpg" class="img-responsive" style="width: 124px;">
					</div>

						<div class="col-md-2"><img src="images/footer-logo.png" class="img-responsive" style="margin-top: 10px;">


						</div>
						<p style="float: right; color: #ffffff;">Promoted By: Thakur Anukul Chandra Satsang Mission Sadhanpith</p>
						<div class="clearfix"></div>

						<div class="header-social">
				


					<ul>
						<li><button type="button" class="btn btn-success" style="background: #1B5F1E;">Visited By:<asp:Label ID="lblVisit" runat="server" /></button></li>
						<li><a href="#"></a></li>
						<li><a href="#"><i></i></a></li>
						<li><a href="#"><i class="ic1"></i></a></li>
						<!-- <li><a href="#"><i class="ic2"></i></a></li> -->
						<li><a href="#"><i class="ic3"></i></a></li>
						<!-- <li><a href="#"><i class="ic4"></i></a></li> -->
					</ul>
					
			</div>



					<!-- <div class="col-md-4 footer-middle-in">
						<h6>Tags</h6>
						<ul class="tag-in">
							<li><a href="#">Lorem</a></li>
							<li><a href="#">Sed</a></li>
							<li><a href="#">Ipsum</a></li>
							<li><a href="#">Contrary</a></li>
							<li><a href="#">Chunk</a></li>
							<li><a href="#">Amet</a></li>
							<li><a href="#">Omnis</a></li>
						</ul>
					</div> -->
					<!-- <div class="col-md-3 footer-middle-in">
						<h6>Newsletter</h6>
						<span>Sign up for News Letter</span>
							<form>
								<input type="text" value="Enter your E-mail" onfocus="this.value='';" onblur="if (this.value == '') {this.value ='Enter your E-mail';}">
								<input type="submit" value="Subscribe">	
							</form>
					</div> -->
					<div class="clearfix"> </div>
				</div>
			</div>
			<div class="footer-bottom">
				<div class="container">
					<ul class="footer-bottom-top">
						<li><img src="images/f1.png" class="img-responsive" alt=""></li>
						<li><img src="images/f2.png" class="img-responsive" alt=""></li>
						<li><img src="images/f3.png" class="img-responsive" alt=""></li>
					</ul>
					<p class="footer-class">Design by  Zeon Technology Services</p>
					<div class="clearfix"> </div>
				</div>
			</div>
		</div>
		<!--//footer-->
<!-- jQuery (necessary for Bootstrap's JavaScript plugins) -->
<script src="js/simpleCart.min.js"> </script>
<!-- slide -->
<script src="js/bootstrap.min.js"></script>
<!--light-box-files -->
		<script src="js/jquery.chocolat.js"></script>
		<link rel="stylesheet" href="css/chocolat.css" type="text/css" media="screen" charset="utf-8">
		<!--light-box-files -->
		<script type="text/javascript" charset="utf-8">
		    $(function () {
		        $('a.picture').Chocolat();
		    });
		</script>
		<script type="text/javascript">
		    $('ul.nav li.dropdown').hover(function () {
		        $(this).find('.dropdown-menu').stop(true, true).delay(200).fadeIn(500);
		    }, function () {
		        $(this).find('.dropdown-menu').stop(true, true).delay(200).fadeOut(500);
		    });
		</script>
	<%--	<script type="text/javascript">$(document).ready(function () {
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
});</script>--%>
</form>

</body>
</html>

