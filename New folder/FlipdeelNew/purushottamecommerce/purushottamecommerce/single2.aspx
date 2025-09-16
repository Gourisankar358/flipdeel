<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="single2.aspx.cs" Inherits="purushottamecommerce.single2" %>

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
    
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
	<!-- menu style -->
	<!-- //Custom-Files -->

	<!-- web fonts -->
	<link href="https://fonts.googleapis.com/css?family=Lato:100,100i,300,300i,400,400i,700,700i,900,900i&amp;subset=latin-ext" rel="stylesheet">
	<link href="https://fonts.googleapis.com/css?family=Open+Sans:300,300i,400,400i,600,600i,700,700i,800,800i&amp;subset=cyrillic,cyrillic-ext,greek,greek-ext,latin-ext,vietnamese"
	    rel="stylesheet">
	<!-- //web fonts -->
   <%--     <script type="text/javascript">
            function check() {

                var search = document.getElementById('<%= txtSearch.ClientID%>').value;


            if (search == "") {

                alert("Please write search text");
                return;

            }

            var params = encodeURIComponent(search)


            window.location.href = ("search.aspx?pname=" + params);

        }
 
    </script>--%>
</head>

<body>
        
        
    <form id="form1" runat="server" >
              <asp:ScriptManager ID="MainSM" runat="server"  EnablePageMethods="true"  ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>


        <asp:Label ID="lblBatch" runat="server" Visible="false" />
      
                            
<div class="agile-main-top">
		<div class="container-fluid">

			



		</div>
	</div>

	

    <div class="clearfix"></div>
    
    
    <div class="header-bot header-bot-2">
		<div class="container">
			<div class="row header-bot_inner_wthreeinfo_header_mid">
		
				<div class="col-md-3 logo_agile">
				   <a href="index.aspx">	<h1 class="text-center">
			
                     <img src="images/logo4.png">
					</h1></a>
				</div>
		
				<div class="col-md-9 header mt-5 mb-md-0 mb-4">
					<div class="row">
			
						<div class="col-9 agileits_search">
								<div class="form-inline">
	<%--											<asp:TextBox class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search" ID="txtSearch" runat="server" />
                       <asp:autocompleteextender ID="AutoCompleteExtender32" runat="server"   TargetControlID="txtSearch"  MinimumPrefixLength="1"   EnableCaching="false"  FirstRowSelected="true"   ServiceMethod="GetCompletionList10"/>
                    
                    <button id="Button1" class="btn my-2 my-sm-0" type="submit" runat="server" onclick="check()"  >Search</button>--%>
							</div>
						</div>
				
                

                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2" id="div1" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
							<%--	
                                        
                                      <asp:LinkButton ID="lnk" runat="server" OnClick="lnk_click"  Style="text-decoration:none;border:none;">
									
                                          	</asp:LinkButton>--%>
                                          <a href="login.aspx" class="btn w3view-cart" style="color:black;">
                                          <i class="fa fa-user-o" aria-hidden="true" ></i>
                                        <p>Log In</p>
								
                                    </a>
								
							</div>
						</div>

                              <div class="col-1 top_nav_right text-center mt-sm-0 mt-2"  id="div2" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
								                  <a href="signup.aspx" class="btn w3view-cart" style="color:black;">
                                          <i class="fa fa-user-o" aria-hidden="true"></i>
                                        <p>Sign Up</p>
								
                                    </a>
                                    
								
							</div>
						</div>

                    

                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2"  id="div3" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
							<%--	
                                        
                                      <asp:LinkButton ID="lnk" runat="server" OnClick="lnk_click"  Style="text-decoration:none;border:none;">
									
                                          	</asp:LinkButton>--%>
                                          <a href="Account.aspx" class="btn w3view-cart" style="color:black;">
                                          <i class="fa fa-user-o" aria-hidden="true" ></i>
                                        <p>Account</p>
								
                                    </a>
								
							</div>
						</div>

                              <div class="col-1 top_nav_right text-center mt-sm-0 mt-2"  id="div4" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
								                  <a href="signout.aspx" class="btn w3view-cart" style="color:black;">
                                          <i class="fa fa-user-o" aria-hidden="true"></i>
                                        <p>Sign Out</p>
								
                                    </a>
                                    
								
							</div>
						</div>

                 



                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								<div class="last">

                                                      <a href="cart.aspx" class="btn w3view-cart" style="color:black;">
                                          <i class="fas fa-cart-arrow-down" aria-hidden="true"></i>
                                        <p>Cart</p>
								
                                    </a>


							<%--		<input type="hidden" name="cmd" value="_cart">
									<input type="hidden" name="display" value="1">
									<button class="btn w3view-cart" type="submit" name="submit" value="">
										<i class="fas fa-cart-arrow-down"></i>
                                        <p>CART</p>
									</button>--%>
                                    
								</div>
							</div>
						</div>
                        
                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							
						</div>
			
					</div>
				</div>
			</div>
		</div>
	</div>
    



	<nav class="navbar navbar-expand-lg navbar-light bg-light">
  <a class="navbar-brand" href="#"></a>
  <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
    <span class="navbar-toggler-icon"></span>
  </button>



  <div class="collapse navbar-collapse" id="navbarSupportedContent">
    <ul class="navbar-nav mr-auto ml-auto">
 


           <li class="nav-item dropdown">
        <a class="nav-link dropdown-toggle" href="#" id="A1" role="button" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
      Mobile
        </a>
        <div class="dropdown-menu" aria-labelledby="navbarDropdown">
            <asp:Repeater ID="rpt1" runat="server">
                <ItemTemplate>
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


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
       <a class="dropdown-item" href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>

   
        </div>
      </li>









     
    </ul>
    <!--<form class="form-inline my-2 my-lg-0">
      <input class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search">
      <button class="btn btn-outline-success my-2 my-sm-0" type="submit">Search</button>
    </form>-->
  </div>



</nav>

<script>$(document).ready(function () {
    var _mwi = 991;//width mobile menu enable
    function toggleDropdown(e) {
        //min width window 991px - hover menu show 
        if (window.innerWidth > _mwi) {
            var _d = $(e.target);
            setTimeout(function () {
                var shouldOpen = e.type !== 'click' && _d.is(':hover');
                _d.parents('.nav-item.dropdown').find('.dropdown-menu').toggleClass('show', shouldOpen);
                _d.parents('.nav-item.dropdown').toggleClass('show', shouldOpen);
                $(e.target).attr('aria-expanded', shouldOpen);
            }, e.type === 'mouseleave' ? 300 : 0);
        }
    }

    $(document)
        .on('mouseenter', '.nav-item.dropdown', toggleDropdown)
        .on('mouseleave', '.nav-item.dropdown.show', toggleDropdown);
});</script>

<div class="clearfix"></div>
		<div class="agile-main-top2" style="background:#324089; padding:5px;">

		<div class="container-fluid">
        <div class="row">
        <div class="col-3"><a href="index.aspx"><i class="fa fa-arrow-left" aria-hidden="true" style="color:#ffffff; margin-top:10px;"></i></a></div>
        <div class="col-9 text-left"><h3 style="color: #ffffff; font-size: 20px; text-align:left; padding: 10px;">Filpdeel</h3></div>
        
        </div>
        	


			
		</div>
	</div>
    
    	<%--<div class="header-bot new">
		<div class="container">
			<div class="row header-bot_inner_wthreeinfo_header_mid">
				
				<div class="col-md-12 header mb-md-0 mt-2 mb-2">
					<div class="row">
						<!-- search -->
						<div class="col-12 agileits_search">
							<form class="form-inline" action="#" method="post">
								<input class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search" >&nbsp;&nbsp;
								<button class="btn my-2 my-sm-0" type="submit">Search</button>
							</form>
						</div>
						
					</div>
				</div>
			</div>
		</div>
	</div>--%>



<div class="clearfix"></div>
    


	<div class="banner-bootom-w3-agileits py-5">
		<div class="container py-xl-4 py-lg-2">
	
     
			<div class="row">
				<div class="col-lg-6 col-md-8 single-right-left ">
					<!--<div class="grid images_3_of_2">
						<div class="flexslider">
							<ul class="slides">
								<li data-thumb="images/si1.jpg">
									<div class="thumb-image">
										<img src="images/si1.jpg" data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
                                
                                
                                
								<li data-thumb="images/si2.jpg">
									<div class="thumb-image">
										<img src="images/si2.jpg" data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
								<li data-thumb="images/si3.jpg">
									<div class="thumb-image">
										<img src="images/si3.jpg" data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
                                <li data-thumb="images/si4.jpg">
									<div class="thumb-image">
										<img src="images/si4.jpg" data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
                                <li data-thumb="images/si5.jpg">
									<div class="thumb-image">
										<img src="images/si5.jpg" data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
                                <li data-thumb="images/si6.jpg">
									<div class="thumb-image">
										<img src="images/si6.jpg" data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
                                <li data-thumb="images/si7.jpg">
									<div class="thumb-image">
										<img src="images/si7.jpg" data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
                                
                                
							</ul>
							<div class="clearfix"></div>
						</div>
					</div>-->
                    
              <asp:Repeater ID="rptim" runat="server" >

                                    <ItemTemplate>
                    <div class="show"  style="position:relative; z-index:99999999999999999!important;">

		<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto2") %>'  class="show-img" style="height:402px !important;">
								
					

</div>

                    
                  <div class="small-img">

 <!-- <img src="images/online_icon_right@2x.png" class="icon-left img-fluid" alt="" id="prev-img">
-->
  <div class="small-container">

    <div id="small-img-roll">

      



					

										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto2") %>'  class="show-small-img img-fluid">
								
					
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto3") %>'  class="show-small-img img-fluid"> 
							
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto4") %>'  class="show-small-img img-fluid"> 
							
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto5") %>' class="show-small-img img-fluid"> 
					
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto6") %>'  class="show-small-img img-fluid">
							
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto7") %>'  class="show-small-img img-fluid"> 
								
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto8") %>'  class="show-small-img img-fluid"> 
							
                                   
                                    </ItemTemplate>
                                </asp:Repeater>



    </div>

  </div>

<!--  <img src="images/online_icon_right@2x.png" class="icon-right img-fluid" alt="" id="next-img">-->

</div>

				</div>

				<div class="col-lg-6 single-right-left simpleCart_shelfItem">
						<h3 class="mb-3"><asp:Label ID="lblName" runat="server" /></h3>(<asp:Label ID="lblAvail" runat="server" />)
						<p class="mb-3">
							<span class="item_price"><asp:Label ID="lblPrice" runat="server" /></span>
						<del class="mx-2 font-weight-light"><asp:Label ID="lblMrp" runat="server" /></del>
						<span class="item_price">Seller:<asp:Label ID="Label1" runat="server" /></span>


                            <asp:Label ID="lblOpId" runat="server" Visible="false" />

                            <asp:TextBox ID="txtPin" runat="server" Visible="false" />
          

					</p>
                    	<ul>
                    	<div class="single-infoagile">
					

                                    <asp:Panel ID="pnlsize" runat="server">
							<li class="mb-3">
							Size:<asp:DropDownList ID="ddlSize" runat="server" />
							</li>
                         		</asp:Panel>

                                            <asp:Panel ID="pnlAge" runat="server">
							<li class="mb-3">
							Age:<asp:DropDownList ID="ddlAge" runat="server" />
							</li>
                         		</asp:Panel>




                            <asp:Panel ID="pnwe" runat="server">
						
						<li class="mb-3">
							Weight(in gms):<asp:Label ID="lblWeight" runat="server" />
							</li>
						</asp:Panel>
					
					</div>








                	</ul>
						<div class="single-infoagile">
						<ul>
							<li class="mb-3">
								Cash on Delivery Eligible.
							</li>
						
					
						</ul>
					</div>

					<div class="product-single-w3l">
						
						<div class="my-3" style="width:100%;word-wrap:break-word;">
			<asp:Label ID="lblAbout" runat="server" />
	<asp:Label ID="lblAbout2" runat="server" Visible="false" />
                            <br />
               <asp:Button type="button" class="btn btn-primary" id="btn" runat="server" OnClick="bt_click" Text="READ MORE"></asp:Button>       

                                 <asp:Button type="button" class="btn btn-primary" id="btn2" runat="server" OnClick="bt_click2" visible="false" Text="READ LESS"></asp:Button>       


</div>


                        
                        <div style="margin-top:20px;color:black !important;">

                          


                  


                        <div class="form-group">
  <label for="usr">Enter Quantity:</label>
<asp:TextBox class="form-control" id="txtQty"  runat="server" Width="120px"  Text="1" />




</div>


                            
                            
                        </div>
                        
                        <div class="buy">
                        
                   <asp:Button  class="btn btn-primary" id="btnCart" runat="server" OnClick="bt_click3" Text="ADD TO CART"></asp:Button>
                 
                               
<%--                        <button type="button" class="btn btn-primary" id="btnBuy" runat="server" onserverclick="bt_click4" style="background:orange;">BUY NOW</button>
                 
           --%>
                   <asp:Button  class="btn btn-primary" id="btnBuy" runat="server" OnClick="bt_click4" Text="BUY NOW" style="background:orange;"></asp:Button>
                 
                      
                        
                        </div>
                        
                        
					</div>
		











					</div>


















                               
  
  
  <style>
  
  show {

  width:400px;

  height:400px;
 
 

}

 

.small-img {

/* width:350px;*/
max-width:300px;
width:100%;

  height:70px;

  margin-top:10px;

  position:relative;

  /*left:25px;*/
 

}

 

.small-img .icon-left, .small-img .icon-right {

  width:12px;

  height:24px;

  cursor:pointer;

  position:absolute;

  top:0;

  bottom:0;

  margin:auto 0;

}

 

.small-img .icon-left { transform: rotate(180deg) }

 

.small-img .icon-right {right:0; }

 

.small-img .icon-left:hover, .small-img .icon-right:hover { opacity: .5; }

 

.small-container {

/* width:310px;*/

  height:70px;
  width:100%;
/*width:310px;*/

  overflow:hidden;

 /* position:absolute;*/

  left:0;

  right:0;

  margin:0 auto;

}

 

.small-container div {

  width:800%;

  position:relative;

}

 

.small-container .show-small-img {

  width:70px;

  height:70px;

  margin-right:6px;

  cursor:pointer;

  float:left;

}

 

.small-container .show-small-img:last-of-type {margin-right:0; }

</style>
  
  
  
  
  














          
            
                    
                    
        
        
        
        
        <script src="https://code.jquery.com/jquery-3.3.1.min.js"

        integrity="sha384-tsQFqpEReu7ZLhBV2VZlAu7zcOV+rXbYlF2cqB8txI/8aZajjp4Bqd+V6D5IgvKT"

        crossorigin="anonymous"></script>

<script src="js/zoom-image.js"></script>


<script>
    $('.show').zoomImage();
</script>

<script>

    $('.show-small-img:first-of-type').css({ 'border': 'solid 1px #951b25', 'padding': '2px' })

    $('.show-small-img:first-of-type').attr('alt', 'now').siblings().removeAttr('alt')

    $('.show-small-img').click(function () {

        $('#show-img').attr('src', $(this).attr('src'))

        $('#big-img').attr('src', $(this).attr('src'))

        $(this).attr('alt', 'now').siblings().removeAttr('alt')

        $(this).css({ 'border': 'solid 1px #951b25', 'padding': '2px' }).siblings().css({ 'border': 'none', 'padding': '0' })

        if ($('#small-img-roll').children().length > 4) {

            if ($(this).index() >= 3 && $(this).index() < $('#small-img-roll').children().length - 1) {

                $('#small-img-roll').css('left', -($(this).index() - 2) * 76 + 'px')

            } else if ($(this).index() == $('#small-img-roll').children().length - 1) {

                $('#small-img-roll').css('left', -($('#small-img-roll').children().length - 4) * 76 + 'px')

            } else {

                $('#small-img-roll').css('left', '0')

            }

        }

    })
</script> 


<script>
    $('#next-img').click(function () {

        $('#show-img').attr('src', $(".show-small-img[alt='now']").next().attr('src'))

        $('#big-img').attr('src', $(".show-small-img[alt='now']").next().attr('src'))

        $(".show-small-img[alt='now']").next().css({ 'border': 'solid 1px #951b25', 'padding': '2px' }).siblings().css({ 'border': 'none', 'padding': '0' })

        $(".show-small-img[alt='now']").next().attr('alt', 'now').siblings().removeAttr('alt')

        if ($('#small-img-roll').children().length > 4) {

            if ($(".show-small-img[alt='now']").index() >= 3 && $(".show-small-img[alt='now']").index() < $('#small-img-roll').children().length - 1) {

                $('#small-img-roll').css('left', -($(".show-small-img[alt='now']").index() - 2) * 76 + 'px')

            } else if ($(".show-small-img[alt='now']").index() == $('#small-img-roll').children().length - 1) {

                $('#small-img-roll').css('left', -($('#small-img-roll').children().length - 4) * 76 + 'px')

            } else {

                $('#small-img-roll').css('left', '0')

            }

        }

    })



    $('#prev-img').click(function () {

        $('#show-img').attr('src', $(".show-small-img[alt='now']").prev().attr('src'))

        $('#big-img').attr('src', $(".show-small-img[alt='now']").prev().attr('src'))

        $(".show-small-img[alt='now']").prev().css({ 'border': 'solid 1px #951b25', 'padding': '2px' }).siblings().css({ 'border': 'none', 'padding': '0' })

        $(".show-small-img[alt='now']").prev().attr('alt', 'now').siblings().removeAttr('alt')

        if ($('#small-img-roll').children().length > 4) {

            if ($(".show-small-img[alt='now']").index() >= 3 && $(".show-small-img[alt='now']").index() < $('#small-img-roll').children().length - 1) {

                $('#small-img-roll').css('left', -($(".show-small-img[alt='now']").index() - 2) * 76 + 'px')

            } else if ($(".show-small-img[alt='now']").index() == $('#small-img-roll').children().length - 1) {

                $('#small-img-roll').css('left', -($('#small-img-roll').children().length - 4) * 76 + 'px')

            } else {

                $('#small-img-roll').css('left', '0')

            }

        }

    })
</script> 
                    
                    
                    
 
  <script src="https://cdn.jsdelivr.net/npm/jquery@3.7.1/dist/jquery.slim.min.js"></script>
  <script src="https://cdn.jsdelivr.net/npm/popper.js@1.16.1/dist/umd/popper.min.js"></script>
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@4.6.2/dist/js/bootstrap.bundle.min.js"></script>









				</div>
			</div>
		</div>

	 <br><br>
    

    
    
     <div class="clearfix"></div>
 
 <div class="know animated wow fadeInUp" style="background:#313F88; padding:15px; text-align:center; color:#ffffff;">
    <h3>Know More about Flipdeel</h3>
    
    </div>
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
						<h3 class="text-white font-weight-bold mb-3">Categories</h3>
						<ul>
							<li class="mb-3">
								<a href="search2.aspx?id=5">Mobile </a>
							</li>
							<li class="mb-3">
								<a href="search2.aspx?id=6">TV</a>
							</li>
							<li class="mb-3">
								<a href="search2.aspx?id=7">Electronics</a>
							</li>
							<li class="mb-3">
								<a href="search2.aspx?id=8">Latest Collection</a>
							</li>
							<li class="mb-3">
								<a href="search2.aspx?id=9">Fashion</a>
							</li>
							<li>
								<a href="search2.aspx?id=10">Beauty</a>
							</li>



                            	<li class="mb-3">
								<a href="search2.aspx?id=11">Kitchen</a>
							</li>
							<li class="mb-3">
								<a href="search2.aspx?id=12">Furniture</a>
							</li>
							<li class="mb-3">
								<a href="search2.aspx?id=13">Travel</a>
							</li>
							<li>
								<a href="search2.aspx?id=14">Grocery</a>
							</li>









						</ul>
					</div>
					<!-- //footer categories -->
					<!-- quick links -->
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-sm-0 mt-4">
						<h3 class="text-white font-weight-bold mb-3">Quick Links</h3>
						<ul>
							<li class="mb-3">
								<a href="about.aspx">About Us</a>
							</li>
							<li class="mb-3">
								<a href="contact.aspx">Contact Us</a>
							</li>
							<li class="mb-3">
								<a href="privacy.html">Privacy Policy</a>
							</li>
							<li class="mb-3">
								<a href="Terms.html">Terms & Conditions</a>
							</li>
							<li class="mb-3">
								<a href="Return.html">Return & Refund Policy</a>
							</li>
							
						</ul>
					</div>
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-md-0 mt-4">
						<h3 class="text-white font-weight-bold mb-3">Get in Touch</h3>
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
						<!-- //social icons -->
					</div>
				</div>
				<!-- //quick links -->
			</div>
		</div>

	</footer>
	<div class="copy-right py-3">
		<div class="container">
			<p class="text-center" style="color:#ffffff;"> Design by:
				<a href="" style="color:#ffffff;">Zeon Technology Services </a>
			</p>
		</div>
	</div>
    
    
    
    
	<div class="footer-new text-center" style="padding-top: 5px; padding-bottom: 5px;">
<div class="container">
<div class="row">


    <div class="col-6">
        <button type="button" runat="server" onserverclick="bt_click3" class="btn btn-primary btn-lg btn-block" style="font-size: 15px;">ADD TO CART</button>






    </div>
    <div class="col-6">
        
        
        <button type="button" class="btn btn-primary btn-lg btn-block"  runat="server" onserverclick="bt_click4" style="font-size: 15px; background: #F0711C; border: #F0711C 1px solid;">BUY NOW</button>






    </div>
    
  


  
    </div>
    
    
     

</div>




</div>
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
        dropdown[i].addEventListener("click", function () {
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


	<script src="js/jquery-2.2.3.min.js"></script>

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


<%--	<script src="js/minicart.js"></script>
	<script>
	    paypals.minicarts.render();
	  
	    paypals.minicarts.cart.on('checkout', function (evt) {
	        var items = this.items(),
				len = items.length,
				total = 0,
				i;

	
	        for (i = 0; i < len; i++) {
	            total += items[i].get('quantity');
	        }

	        if (total < 3) {
	            alert('The minimum order quantity is 3. Please add more to your shopping cart before checking out');
	            evt.preventDefault();
	        }
	    });
	</script>--%>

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
	 
	    }
	</script>
	
	<script src="js/imagezoom.js"></script>
	
	<link rel="stylesheet" href="css/flexslider.css" type="text/css" media="screen" />

	<script src="js/jquery.flexslider.js"></script>
	<script>

	    $(window).load(function () {
	        $('.flexslider').flexslider({
	            animation: "slide",
	            controlNav: "thumbnails"
	        });
	    });
	</script>

	<script src="js/SmoothScroll.min.js"></script>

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
    
 <style>@media only screen and (max-width: 600px) {
	 
	  .agile-main-top{
		  display:none!important;
	  
	/*background:none!important;
	padding:0!important;*/
	 
  }
 
 
 }
 
 </style>


            <style>
    .flex-control-thumbs li{
		width:13.2%!important;
	}
	.btn-outline-dark:hover{
		background:none!important;
		color:#343A40;
	}
    
    </style>
    
    <style>@media only screen and (min-width: 600px) {
  .on-top{
   display:none;
  }
}

.btn-outline-dark{
	padding:0!important;
}



</style>
        </form>
</body>

</html>