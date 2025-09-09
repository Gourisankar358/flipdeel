<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="indexold.aspx.cs" Inherits="purushottamecommerce.indexold" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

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


           window.location.href = ("search.aspx?pname=" + params);

       }
       function check2() {

           var search = document.getElementById('<%= txtSearch2.ClientID%>').value;


           if (search == "") {

               alert("Please write search text");
               return;

           }
           var params = encodeURIComponent(search)


           window.location.href = ("search.aspx?pname=" + params);

       }
    </script>
       
   <style>
   
   .pocket img{
	  width:100%;
      height:245px !important;
   }
  
     .fashion img{
	   border-radius:10px;
	   height: 245px;
	   width: 100%;
   }


     .discover img{
	   border-radius:10px;
	   height: 245px;
	   width: 100%;
   }

   </style>


</head>

<body style="background:#f2f2f2;">

            <form id="form1" runat="server" >
              <asp:ScriptManager ID="MainSM" runat="server"  EnablePageMethods="true"  ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>

	<!-- top-header -->
	<div class="agile-main-top" style="background:#324089; padding:5px;">
		<div class="container">

			<div class="top">
            <img src="images/logo8.png" class="img-fluid">
				<!--<h3 style="text-align: center; font-size: 15px; padding: 15px;">Giva End of season Sale</h3>-->
			</div>


			<!-- <div class="row main-top-w3l py-2">
				<div class="col-lg-4 header-most-top">
					<p class="text-white text-lg-left text-center">Offer Zone Top Deals & Discounts
						<i class="fas fa-shopping-cart ml-1"></i>
					</p>
				</div>
				<div class="col-lg-8 header-right mt-lg-0 mt-2">
					
					<ul>
						<li class="text-center border-right text-white">
							<a class="play-icon popup-with-zoom-anim text-white" href="#small-dialog1">
								<i class="fas fa-map-marker mr-2"></i>Select Location</a>
						</li>
						<li class="text-center border-right text-white">
							<a href="#" data-toggle="modal" data-target="#exampleModal" class="text-white">
								<i class="fas fa-truck mr-2"></i>Track Order</a>
						</li>
						<li class="text-center border-right text-white">
							<i class="fas fa-phone mr-2"></i> 001 234 5678
						</li>
						<li class="text-center border-right text-white">
							<a href="#" data-toggle="modal" data-target="#exampleModal" class="text-white">
								<i class="fas fa-sign-in-alt mr-2"></i> Log In </a>
						</li>
						<li class="text-center text-white">
							<a href="#" data-toggle="modal" data-target="#exampleModal2" class="text-white">
								<i class="fas fa-sign-out-alt mr-2"></i>Register </a>
						</li>
					</ul>
					
				</div>
			</div> -->
		</div>
	</div>

	<!-- Button trigger modal(select-location) -->
	<div id="small-dialog1" class="mfp-hide">
		<div class="select-city">
			<h3>
				<i class="fas fa-map-marker"></i> Please Select Your Location</h3>
			<select class="list_of_cities">
				<optgroup label="Popular Cities">
					<option selected style="display:none;color:#eee;">Select City</option>
					<option>Birmingham</option>
					<option>Anchorage</option>
					<option>Phoenix</option>
					<option>Little Rock</option>
					<option>Los Angeles</option>
					<option>Denver</option>
					<option>Bridgeport</option>
					<option>Wilmington</option>
					<option>Jacksonville</option>
					<option>Atlanta</option>
					<option>Honolulu</option>
					<option>Boise</option>
					<option>Chicago</option>
					<option>Indianapolis</option>
				</optgroup>
				<optgroup label="Alabama">
					<option>Birmingham</option>
					<option>Montgomery</option>
					<option>Mobile</option>
					<option>Huntsville</option>
					<option>Tuscaloosa</option>
				</optgroup>
				<optgroup label="Alaska">
					<option>Anchorage</option>
					<option>Fairbanks</option>
					<option>Juneau</option>
					<option>Sitka</option>
					<option>Ketchikan</option>
				</optgroup>
				<optgroup label="Arizona">
					<option>Phoenix</option>
					<option>Tucson</option>
					<option>Mesa</option>
					<option>Chandler</option>
					<option>Glendale</option>
				</optgroup>
				<optgroup label="Arkansas">
					<option>Little Rock</option>
					<option>Fort Smith</option>
					<option>Fayetteville</option>
					<option>Springdale</option>
					<option>Jonesboro</option>
				</optgroup>
				<optgroup label="California">
					<option>Los Angeles</option>
					<option>San Diego</option>
					<option>San Jose</option>
					<option>San Francisco</option>
					<option>Fresno</option>
				</optgroup>
				<optgroup label="Colorado">
					<option>Denver</option>
					<option>Colorado</option>
					<option>Aurora</option>
					<option>Fort Collins</option>
					<option>Lakewood</option>
				</optgroup>
				<optgroup label="Connecticut">
					<option>Bridgeport</option>
					<option>New Haven</option>
					<option>Hartford</option>
					<option>Stamford</option>
					<option>Waterbury</option>
				</optgroup>
				<optgroup label="Delaware">
					<option>Wilmington</option>
					<option>Dover</option>
					<option>Newark</option>
					<option>Bear</option>
					<option>Middletown</option>
				</optgroup>
				<optgroup label="Florida">
					<option>Jacksonville</option>
					<option>Miami</option>
					<option>Tampa</option>
					<option>St. Petersburg</option>
					<option>Orlando</option>
				</optgroup>
				<optgroup label="Georgia">
					<option>Atlanta</option>
					<option>Augusta</option>
					<option>Columbus</option>
					<option>Savannah</option>
					<option>Athens</option>
				</optgroup>
				<optgroup label="Hawaii">
					<option>Honolulu</option>
					<option>Pearl City</option>
					<option>Hilo</option>
					<option>Kailua</option>
					<option>Waipahu</option>
				</optgroup>
				<optgroup label="Idaho">
					<option>Boise</option>
					<option>Nampa</option>
					<option>Meridian</option>
					<option>Idaho Falls</option>
					<option>Pocatello</option>
				</optgroup>
				<optgroup label="Illinois">
					<option>Chicago</option>
					<option>Aurora</option>
					<option>Rockford</option>
					<option>Joliet</option>
					<option>Naperville</option>
				</optgroup>
				<optgroup label="Indiana">
					<option>Indianapolis</option>
					<option>Fort Wayne</option>
					<option>Evansville</option>
					<option>South Bend</option>
					<option>Hammond</option>
				</optgroup>
				<optgroup label="Iowa">
					<option>Des Moines</option>
					<option>Cedar Rapids</option>
					<option>Davenport</option>
					<option>Sioux City</option>
					<option>Waterloo</option>
				</optgroup>
				<optgroup label="Kansas">
					<option>Wichita</option>
					<option>Overland Park</option>
					<option>Kansas City</option>
					<option>Topeka</option>
					<option>Olathe </option>
				</optgroup>
				<optgroup label="Kentucky">
					<option>Louisville</option>
					<option>Lexington</option>
					<option>Bowling Green</option>
					<option>Owensboro</option>
					<option>Covington</option>
				</optgroup>
				<optgroup label="Louisiana">
					<option>New Orleans</option>
					<option>Baton Rouge</option>
					<option>Shreveport</option>
					<option>Metairie</option>
					<option>Lafayette</option>
				</optgroup>
				<optgroup label="Maine">
					<option>Portland</option>
					<option>Lewiston</option>
					<option>Bangor</option>
					<option>South Portland</option>
					<option>Auburn</option>
				</optgroup>
				<optgroup label="Maryland">
					<option>Baltimore</option>
					<option>Frederick</option>
					<option>Rockville</option>
					<option>Gaithersburg</option>
					<option>Bowie</option>
				</optgroup>
				<optgroup label="Massachusetts">
					<option>Boston</option>
					<option>Worcester</option>
					<option>Springfield</option>
					<option>Lowell</option>
					<option>Cambridge</option>
				</optgroup>
				<optgroup label="Michigan">
					<option>Detroit</option>
					<option>Grand Rapids</option>
					<option>Warren</option>
					<option>Sterling Heights</option>
					<option>Lansing</option>
				</optgroup>
				<optgroup label="Minnesota">
					<option>Minneapolis</option>
					<option>St. Paul</option>
					<option>Rochester</option>
					<option>Duluth</option>
					<option>Bloomington</option>
				</optgroup>
				<optgroup label="Mississippi">
					<option>Jackson</option>
					<option>Gulfport</option>
					<option>Southaven</option>
					<option>Hattiesburg</option>
					<option>Biloxi</option>
				</optgroup>
				<optgroup label="Missouri">
					<option>Kansas City</option>
					<option>St. Louis</option>
					<option>Springfield</option>
					<option>Independence</option>
					<option>Columbia</option>
				</optgroup>
				<optgroup label="Montana">
					<option>Billings</option>
					<option>Missoula</option>
					<option>Great Falls</option>
					<option>Bozeman</option>
					<option>Butte-Silver Bow</option>
				</optgroup>
				<optgroup label="Nebraska">
					<option>Omaha</option>
					<option>Lincoln</option>
					<option>Bellevue</option>
					<option>Grand Island</option>
					<option>Kearney</option>
				</optgroup>
				<optgroup label="Nevada">
					<option>Las Vegas</option>
					<option>Henderson</option>
					<option>North Las Vegas</option>
					<option>Reno</option>
					<option>Sunrise Manor</option>
				</optgroup>
				<optgroup label="New Hampshire">
					<option>Manchesters</option>
					<option>Nashua</option>
					<option>Concord</option>
					<option>Dover</option>
					<option>Rochester</option>
				</optgroup>
				<optgroup label="New Jersey">
					<option>Newark</option>
					<option>Jersey City</option>
					<option>Paterson</option>
					<option>Elizabeth</option>
					<option>Edison</option>
				</optgroup>
				<optgroup label="New Mexico">
					<option>Albuquerque</option>
					<option>Las Cruces</option>
					<option>Rio Rancho</option>
					<option>Santa Fe</option>
					<option>Roswell</option>
				</optgroup>
				<optgroup label="New York">
					<option>New York</option>
					<option>Buffalo</option>
					<option>Rochester</option>
					<option>Yonkers</option>
					<option>Syracuse</option>
				</optgroup>
				<optgroup label="North Carolina">
					<option>Charlotte</option>
					<option>Raleigh</option>
					<option>Greensboro</option>
					<option>Winston-Salem</option>
					<option>Durham</option>
				</optgroup>
				<optgroup label="North Dakota">
					<option>Fargo</option>
					<option>Bismarck</option>
					<option>Grand Forks</option>
					<option>Minot</option>
					<option>West Fargo</option>
				</optgroup>
				<optgroup label="Ohio">
					<option>Columbus</option>
					<option>Cleveland</option>
					<option>Cincinnati</option>
					<option>Toledo</option>
					<option>Akron</option>
				</optgroup>
				<optgroup label="Oklahoma">
					<option>Oklahoma City</option>
					<option>Tulsa</option>
					<option>Norman</option>
					<option>Broken Arrow</option>
					<option>Lawton</option>
				</optgroup>
				<optgroup label="Oregon">
					<option>Portland</option>
					<option>Eugene</option>
					<option>Salem</option>
					<option>Gresham</option>
					<option>Hillsboro</option>
				</optgroup>
				<optgroup label="Pennsylvania">
					<option>Philadelphia</option>
					<option>Pittsburgh</option>
					<option>Allentown</option>
					<option>Erie</option>
					<option>Reading</option>
				</optgroup>
				<optgroup label="Rhode Island">
					<option>Providence</option>
					<option>Warwick</option>
					<option>Cranston</option>
					<option>Pawtucket</option>
					<option>East Providence</option>
				</optgroup>
				<optgroup label="South Carolina">
					<option>Columbia</option>
					<option>Charleston</option>
					<option>North Charleston</option>
					<option>Mount Pleasant</option>
					<option>Rock Hill</option>
				</optgroup>
				<optgroup label="South Dakota">
					<option>Sioux Falls</option>
					<option>Rapid City</option>
					<option>Aberdeen</option>
					<option>Brookings</option>
					<option>Watertown</option>
				</optgroup>
				<optgroup label="Tennessee">
					<option>Memphis</option>
					<option>Nashville</option>
					<option>Knoxville</option>
					<option>Chattanooga</option>
					<option>Clarksville</option>
				</optgroup>
				<optgroup label="Texas">
					<option>Houston</option>
					<option>San Antonio</option>
					<option>Dallas</option>
					<option>Austin</option>
					<option>Fort Worth</option>
				</optgroup>
				<optgroup label="Utah">
					<option>Salt Lake City</option>
					<option>West Valley City</option>
					<option>Provo</option>
					<option>West Jordan</option>
					<option>Orem</option>
				</optgroup>
				<optgroup label="Vermont">
					<option>Burlington</option>
					<option>Essex</option>
					<option>South Burlington</option>
					<option>Colchester</option>
					<option>Rutland</option>
				</optgroup>
				<optgroup label="Virginia">
					<option>Virginia Beach</option>
					<option>Norfolk</option>
					<option>Chesapeake</option>
					<option>Arlington</option>
					<option>Richmond</option>
				</optgroup>
				<optgroup label="Washington">
					<option>Seattle</option>
					<option>Spokane</option>
					<option>Tacoma</option>
					<option>Vancouver</option>
					<option>Bellevue</option>
				</optgroup>
				<optgroup label="West Virginia">
					<option>Charleston</option>
					<option>Huntington</option>
					<option>Parkersburg</option>
					<option>Morgantown</option>
					<option>Wheeling</option>
				</optgroup>
				<optgroup label="Wisconsin">
					<option>Milwaukee</option>
					<option>Madison</option>
					<option>Green Bay</option>
					<option>Kenosha</option>
					<option>Racine</option>
				</optgroup>
				<optgroup label="Wyoming">
					<option>Cheyenne</option>
					<option>Casper</option>
					<option>Laramie</option>
					<option>Gillette</option>
					<option>Rock Springs</option>
				</optgroup>
			</select>
			<div class="clearfix"></div>
		</div>
	</div>
	<!-- //shop locator (popup) -->

	<!-- modals -->
	<!-- log in -->
	<div class="modal fade" id="exampleModal" tabindex="-1" role="dialog" aria-hidden="true">
		<div class="modal-dialog" role="document">
			<div class="modal-content">
				<div class="modal-header">
					<h5 class="modal-title text-center">Log In</h5>
					<button type="button" class="close" data-dismiss="modal" aria-label="Close">
						<span aria-hidden="true">&times;</span>
					</button>
				</div>
				<div class="modal-body">
					<form action="#" method="post">
						<div class="form-group">
							<label class="col-form-label">Username</label>
							<input type="text" class="form-control" placeholder=" " name="Name" required>
						</div>
						<div class="form-group">
							<label class="col-form-label">Password</label>
							<input type="password" class="form-control" placeholder=" " name="Password" required>
						</div>
						<div class="right-w3l">
							<input type="submit" class="form-control" value="Log in">
						</div>
						<div class="sub-w3l">
							<div class="custom-control custom-checkbox mr-sm-2">
								<input type="checkbox" class="custom-control-input" id="customControlAutosizing">
								<label class="custom-control-label" for="customControlAutosizing">Remember me?</label>
							</div>
						</div>
						<p class="text-center dont-do mt-3">Don't have an account?
							<a href="#" data-toggle="modal" data-target="#exampleModal2">
								Register Now</a>
						</p>
					</form>
				</div>
			</div>
		</div>
	</div>


    
    
    <div class="clearfix"></div>
    
    
    <div class="header-bot header-bot-2">
		<div class="container">
			<div class="row header-bot_inner_wthreeinfo_header_mid">
				<!-- logo -->
				<div class="col-md-3 logo_agile">
				      <a href="index.aspx">	<h1 class="text-center">
						<!--<a href="index.html" class="font-weight-bold font-italic">
							<img src="images/logo4.png" alt=" " class="img-fluid">Electro Store
						</a>-->
                  

                     <img src="images/logo4.png">
                  

					</h1>      </a>
				</div>
				<!-- //logo -->
				<!-- header-bot -->
				<div class="col-md-9 header mt-5 mb-md-0 mb-4">
					<div class="row">
						<!-- search -->
						<div class="col-9 agileits_search">
				<div class="form-inline">
									<asp:TextBox class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search" ID="txtSearch" runat="server" />
                       <asp:autocompleteextender ID="AutoCompleteExtender32" runat="server"   TargetControlID="txtSearch"  MinimumPrefixLength="1"   EnableCaching="false"  FirstRowSelected="true"   ServiceMethod="GetCompletionList10"/>
                    
                    <button id="Button1" class="btn my-2 my-sm-0" type="submit" runat="server" onclick="check()"  >Search</button>
							</div>
						</div>
						<!-- //search -->
						<!-- cart details -->
						<!-- <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								<form action="#" method="post" class="last">
									<input type="hidden" name="cmd" value="_cart">
									<input type="hidden" name="display" value="1">
									<button class="btn w3view-cart" type="submit" name="submit" value="">
										<i class="fa fa-heart-o" aria-hidden="true"></i>
                                        <p>WISH LIST</p>
									</button>
                                    
								</form>
							</div>
						</div> -->
                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2" id="div1" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
									<a href="login.aspx"><button class="btn w3view-cart" type="submit" name="submit" value="">
									<i class="fa fa-user-o" aria-hidden="true"></i>
                                        <p>Log In</p>
									</button></a>
                                    
								
							</div>
						</div>

                              <div class="col-1 top_nav_right text-center mt-sm-0 mt-2" id="div2" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
									<a href="signup.aspx"><button class="btn w3view-cart" type="submit" name="submit" value="">
									<i class="fa fa-user-o" aria-hidden="true"></i>
                                        <p>Sign Up</p>
									</button></a>
                                    
								
							</div>
						</div>




                                 <div class="col-1 top_nav_right text-center mt-sm-0 mt-2" id="div3" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
									<a href="Account.aspx"><button class="btn w3view-cart" type="submit" name="submit" value="">
									<i class="fa fa-user-o" aria-hidden="true"></i>
                                        <p>Account</p>
									</button></a>
                                    
								
							</div>
						</div>

                              <div class="col-1 top_nav_right text-center mt-sm-0 mt-2" id="div4" runat="server">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
									<a href="signout.aspx"><button class="btn w3view-cart" type="submit" name="submit" value="">
									<i class="fa fa-user-o" aria-hidden="true"></i>
                                        <p>Sign Out</p>
									</button></a>
                                    
								
							</div>
						</div>








                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								<div class="last">
									<input type="hidden" name="cmd" value="_cart">
									<input type="hidden" name="display" value="1">
										<a href="cart.aspx"><button class="btn w3view-cart" type="submit" name="submit" value="">
										<i class="fas fa-cart-arrow-down"></i>
                                        <p>CART</p>
									</button></a>
                                    
								</div>
							</div>
						</div>
                        
                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							
						</div>
						<!-- //cart details -->
					</div>
				</div>
			</div>
		</div>
	</div>
    





	<div class="header-bot header-bot-1">
		<div class="container">
			<div class="row header-bot_inner_wthreeinfo_header_mid">
				
				<div class="col-md-12 header mb-md-0 mt-2 mb-2">
					<div class="row">
						
						<div class="col-12 agileits_search">
								<div class="form-inline" >

								
                                
                                									<asp:TextBox class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search" ID="txtSearch2" runat="server" />
                       <asp:autocompleteextender ID="AutoCompleteExtender1" runat="server"   TargetControlID="txtSearch2"  MinimumPrefixLength="1"   EnableCaching="false"  FirstRowSelected="true"   ServiceMethod="GetCompletionList10"/>
                                
                                
                                
                                <button id="Button2" class="btn my-2 my-sm-0" type="submit" runat="server" onclick="check2();">Search</button>
							</div>
						</div>
						
					</div>
				</div>
			</div>
		</div>
	</div>
	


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

<div class="on-top" style="margin-top:15px;">
	<div class="container">

        <a href="search2.aspx?id=9">
    <button type="button" class="btn btn-primary" style="background:#222122; border:#222122; border-radius:20px; font-size:13px;"><img src="images/girl.png" class="img-fluid">Fashion</button>

        </a>
         <a href="search2.aspx?id=10">
    <button type="button" class="btn btn-outline-primary" style="border:#000000 1px solid; border-radius:20px; color:#000000; font-size:13px;"><img src="images/b.png" class="img-fluid">&nbsp;Beauty</button>
      </a>
             <a href="index.aspx">
    <button type="button" class="btn btn-outline-primary" style="border:#000000 1px solid; border-radius:20px; color:#000000; font-size:13px;"><img src="images/light.png" class="img-fluid">&nbsp;Home</button>
  </a>
                 
                  <a href="category.aspx"> <button type="button" class="btn btn-outline-primary" style="border:#000000 1px solid; border-radius:20px; color:#000000;"><i class="fa fa-th-large" aria-hidden="true"></i></button></a>
    
    </div>

</div>






<section class="blog_section animated wow fadeInUp first" style="margin-top:10px;">
            <div class="container">
           
                <div class="blog_content">
                    <div id="owl-twenty" class="owl-carousel owl-theme">
                   
                                               
        <%--                <a href="single1.html"  style="color:#000000;"><div class="blog_item">
                           
                            
                            
                          <div class="men-thumb-item text-center">
											<img src="images/mn2.jpg" alt="" style="border-radius:10px;">
                                            <h3>Kurti</h3>
											<!--<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>-->
										</div>
										

                        </div></a>
                        --%>



                        <asp:Repeater ID="rp1" runat="server">

                            <ItemTemplate>
                       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>">


                         <div class="blog_item">
                          
                            
                            
                            <div class="men-thumb-item text-center">
											<img src='<%#"ProductImg/"+ Eval("filename") %>' style="border-radius:10px;" alt="">
                                            <h3 style="color:#000000;" ><%#Eval("submenu_name2") %></h3>
									
										</div>
										
                        </div>

                           </a>
                            </ItemTemplate>
                        </asp:Repeater>


                   <%--      <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/mn4.jpg" alt="" style="border-radius:10px;">
                                            <h3>Ladies Jeans </h3>
								
										</div>
										

                        </div>--%>
 <%--                        <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/mn5.jpg" alt="" style="border-radius:10px;">
                                            <h3>Beauty</h3>
							
										</div>
										

                        </div>
                        
                        
                        
                        
                        <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/mn6.jpg" alt="" style="border-radius:10px;">
                                            <h3>Jewllery</h3>
									
										</div>
										

                        </div>
                        --%>
                        
                        
                    <%--    <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/mn7.jpg" alt="" style="border-radius:10px;">
                                            <h3>Shirt</h3>
								
										</div>
										

                        </div>
                        
                        
                         <div class="blog_item">
                           
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/mn8.jpg" alt="" style="border-radius:10px;">
                                            <h3>T-Shirt</h3>
									
										</div>
										

                        </div>--%>
                        
        <%--                <div class="blog_item">
                        <div class="men-thumb-item text-center">
											<img src="images/mn9.jpg" alt="" style="border-radius:10px;">
                                            <h3>Pants</h3>
							
										</div>
										

                        </div>
                        
                         <div class="blog_item">
                        <div class="men-thumb-item text-center">
											<img src="images/mn10.jpg" alt="" style="border-radius:10px;">
                                            <h3>Trousers</h3>
								
										</div>
										

                        </div>
                        
                        --%>
                         
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
        
        
        <div class="clearfix"></div>
        
        <section class="blog_section animated wow fadeInUp first" style="margin-top:-26px;">
            <div class="container">
           
                <div class="blog_content">
                    <div id="owl-thirty" class="owl-carousel owl-theme">
                    
                        <!--<div class="blog_item">
                                                       <div class="men-thumb-item text-center">
											
                                            
                                            <div class="flip-container">
    <div class="flipper">
        <div clas="front">
            <img src="images/51jo5YD5s4L.jpg">

        </div>
        <div class="back">
            <img src="images/A13hvhQ4aXL.jpg">
        </div>
       

    </div>
</div>

<style>.flip-container {
        -webkit-perspective: 1000;
        background: transparent;
       
    }
   
    
    .flip-container:hover .flipper,
    .flip-container.hover .flipper {
        -webkit-transform: rotateY(180deg);
    }
    
   
 
    
    .flipper {
        -webkit-transition: 1.5s;
        -webkit-transform-style: preserve-3d;
        position: relative;
    }
    
    
    .front,
    .back {
        -webkit-backface-visibility: hidden;
        position: absolute;
        top: 0;
        left: 0;
    }
    
    
    .front {
        z-index: 2;
    }
   
    
    .back {
        -webkit-transform: rotateY(180deg);
        background: rgb(218, 138, 138);
    }</style>
											
										</div>
										

                        </div>      -->                  
                        <!--<div class="blog_item">
                           
                            
                           <a href="details-page.html" style="color:#000000;"> <div class="men-thumb-item text-center">
											<img src="images/mn11.jpg" alt="" style="border-radius:10px;">
                                            
                                            <style>.flip {
    animation-timing-function: ease-in-out;
    animation-duration: 2s;
    animation-direction: alternate;
    animation-iteration-count: infinite;
    max-width: 10em !important;
}

.flip-s {
    animation-name: flip-s;
}

@keyframes flip-with-scale {
    0% {
        transform: perspective(400px) scaleX(1);
    }

    100% {
        transform: perspective(400px) scaleX(-1);
    }
}

@keyframes flip-with-rotate {
    0% {
        transform: perspective(400px) rotateY(0);
    }

    100% {
        transform: perspective(400px) rotateY(180deg);
    }
}

</style>
                                            <h3>Shoes</h3>
											
										</div></a>
										
                        </div>     -->                   
              



                                                <asp:Repeater ID="rp2" runat="server">

                            <ItemTemplate>
                       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>">


                         <div class="blog_item">
                          
                            
                            
                            <div class="men-thumb-item text-center">
											<img src='<%#"../ProductImg/"+ Eval("filename") %>' style="border-radius:10px;" alt="">
                                            <h3 style="color:#000000;" ><%#Eval("submenu_name2") %></h3>
									
										</div>
										
                        </div>

                           </a>
                            </ItemTemplate>
                        </asp:Repeater>






                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
        
        
       
        <div class="sign-up" style="background:#000000;">
        <p style="color:#ffffff; text-align:center;">Sign Up for exciting Deals!</p>
       
        
        
        
        </div>
      
         <img src="images/flat.png" class="img-fluid" style="width:100%;">
        
        
        <div class="clearfix"></div>
	
	<div id="demo" class="carousel slide animated wow fadeInUp" data-ride="carousel">

  <!-- Indicators -->
 <%-- <ul class="carousel-indicators">--%>
<%--    <li data-target="#demo" data-slide-to="0" class="active"></li>
    <li data-target="#demo" data-slide-to="1"></li>
    <li data-target="#demo" data-slide-to="2"></li>--%>

               <asp:Literal ID="ltrStart" runat="server" />
<%--  </ul>--%>

  <!-- The slideshow -->
  <div class="carousel-inner">
<%--    <div class="carousel-item active">
      <img src="images/11a.png" alt="Los Angeles" class="img-fluid" style="width:100%;">
    </div>
    <div class="carousel-item">
       <img src="images/11b.png" alt="Los Angeles" class="img-fluid" style="width:100%;">
    </div>
    <div class="carousel-item">
      <img src="images/11c.png" alt="Los Angeles" class="img-fluid" style="width:100%;">
    </div>--%>

         <asp:Literal ID="ltrBanner" runat="server" />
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

<img src="images/banner3.png" class="img-fluid" style="width:100%;">
<img src="images/banner6.png" class="img-fluid" style="width:100%;">



        
        
        
        
        
        
        
        
        



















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
    
    
    
    <div class="him-her">
    	<div class="container">
    	<div class="row">
        	<div class="col-6">
                <asp:Repeater ID="rptHim" runat="server">
                    <ItemTemplate>

                        <a href='<%#Eval("url") %>' target="_blank">


                <img src="images/him.png" class="img-fluid">
                        </a>
                
                    </ItemTemplate>
                </asp:Repeater>
        	</div>

            <div class="col-6">
                           <asp:Repeater ID="rptHer" runat="server">
                    <ItemTemplate>
                               <a href='<%#Eval("url") %>' target="_blank">


                <img src="images/her.png" class="img-fluid">
    </a>



          </ItemTemplate>
                </asp:Repeater>
            </div>




        </div>
       </div>
    </div>
    
    
    
    
    
<section class="blog_section first animated wow fadeInUp">
            <div class="container-fluid">
            <h3 style="text-align:center; margin-top:10px; font-family: Great Vibes, cursive; font-weight:bold; margin-bottom:10px; font-size: 35px; color:#880D30;">Recomended for you</h3>
                <div class="blog_content">
                    <div id="owl-two" class="owl-carousel owl-theme">
                        <div class="blog_item">
                            <!--<div class="blog_image">
                                <img class="img-fluid" src="images/200.png" alt="images not found">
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
                            </div>-->
                            <div class="men-thumb-item text-center">
											<img src="images/fd1.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<%--<a href="product.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>
										<!--<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html"> Saree</a>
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
										</div>-->

                        </div>                        
                        <div class="blog_item">
                            <!--<div class="blog_image">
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
                            </div>-->
                            
                            <div class="men-thumb-item text-center">
											<img src="images/fd2.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
			<%--										<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>
										<!--<div class="item-info-product text-center border-top">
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
										</div>-->

                        </div>                        
                        <div class="blog_item">
                            <!--<div class="blog_image">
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
                            </div>-->
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/fd3.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
								<%--					<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>
										<!--<div class="item-info-product text-center border-top">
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
-->
                        </div>
                        
                         <div class="blog_item">
                            <!--<div class="blog_image">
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
                            </div>-->
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/fd4.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
							<%--						<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>
										<!--<div class="item-info-product text-center border-top">
											<h4 class="pt-1">
												<a href="single.html"> Kid's combo Sets</a>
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
										</div>-->

                        </div>
                         <div class="blog_item">
                            <!--<div class="blog_image">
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
                            </div>-->
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/fd5.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
<%--													<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>
										<!--<div class="item-info-product text-center border-top">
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
										</div>-->

                        </div>


                        <div class="blog_item">
                            <!--<div class="blog_image">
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
                            </div>-->
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/fd7.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<%--<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>
										<!--<div class="item-info-product text-center border-top">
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
										</div>-->

                        </div>



                        <div class="blog_item">
                            <!--<div class="blog_image">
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
                            </div>-->
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/fd8.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<%--<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>
										<!--<div class="item-info-product text-center border-top">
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
										</div>-->

                        </div>


                         <div class="blog_item">
                            <!--<div class="blog_image">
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
                            </div>-->
                            
                            
                            <div class="men-thumb-item text-center">
											<img src="images/fd6.png" alt="">
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<%--<a href="single.html" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>--%>
												</div>
											</div>
										</div>


										<!--<div class="item-info-product text-center border-top">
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
											</div>-->
										</div>

                        </div>
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>
        
        
        
                                    <asp:Repeater ID="rptban2" runat="server">
                    <ItemTemplate>
      
                <a href='<%#Eval("link") %>' target="_blank">
                
     

     <img src='<%#"ProductImg/"+ Eval("files") %>' class="img-fluid" style="width:100%;height:185px;">

                    </a>
                
</ItemTemplate>

</asp:Repeater>
        
   <style type="text/css">

       h3 {
    text-transform: lowercase;
}

h3:first-letter {
    text-transform: uppercase;
}
   </style>

                        
                        
                             <asp:Repeater ID="rptsec" runat="server">
        <ItemTemplate>

                        
                        <section class="blog_section first animated wow fadeInUp" id="sec1"  runat="server" style=" padding-top:40px; padding-bottom:40px;">
            <div class="container-fluid">
            <h3 style="text-align:center; margin-top:10px; font-family: Great Vibes, cursive; font-weight:bold; margin-bottom:10px; font-size: 35px; color:#880D30;">   <asp:Label ID="lblCat" runat="server" Text=' <%#Eval("catname") %>' /></h3>
                <div class="blog_content">
                    <div id="owl-<%#Eval("id") %>" class="owl-carousel owl-theme">

                               <asp:Repeater ID="rptdet" runat="server">

                                    <ItemTemplate>


                        <div class="blog_item">
              
                            <div class="men-thumb-item text-center">
																	<a href="single.aspx?id=<%#Eval("id") %>"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt=""  style="height:275px;" ></a>
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>                        
          
                        
                              </ItemTemplate>
                                </asp:Repeater>
                        
                        
                        
                        
                        
                        
                        
                        
                    </div>
                </div>
            </div>
        </section>



                    </ItemTemplate>
                                </asp:Repeater>
                        






                 
                                    <asp:Repeater ID="Repeater1" runat="server">
                    <ItemTemplate>
      
                <a href='<%#Eval("link") %>' target="_blank">
                
     

     <img src='<%#"ProductImg/"+ Eval("files") %>' class="img-fluid" style="width:100%;height:185px;margin-top:10px;">

                    </a>
                
</ItemTemplate>

</asp:Repeater>








						<div class="essential animated wow fadeInUp" style="overflow:hidden; margin-top:10px; margin-bottom:10px;">

	<div class="container">

		<h3 style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    margin-bottom: 10px;
    font-size: 35px;
    color: #880D30;">Shop By Colour</h3>

		<div class="row">
			<div class="col-md-2"></div>
			<div class="col-md-4 col-6">  
                
                            <asp:Repeater ID="rptimg1" runat="server">
                    <ItemTemplate>
      
                <a href="search2.aspx?id=<%#Eval("menu_id") %>">
                
                <img  src='<%#"ProductImg/"+ Eval("filename1") %>'  class="img-fluid">


                    </a>
                
</ItemTemplate>

</asp:Repeater>
        </div>
			<div class="col-md-4 col-6">                 
              <asp:Repeater ID="rptimg2" runat="server">
                    <ItemTemplate>
      
           <a href="search2.aspx?id=<%#Eval("menu_id") %>">
                
      <img  src='<%#"ProductImg/"+ Eval("filename2") %>'  class="img-fluid">


                    </a>
                
</ItemTemplate>

</asp:Repeater></div>
			<div class="col-md-2"></div>
            <div class="clearfix"></div>
            
			<div class="col-md-2"></div>
			<div class="col-md-4 col-6">                
              <asp:Repeater ID="rptimg3" runat="server">
                    <ItemTemplate>
      
                  <a href="search2.aspx?id=<%#Eval("menu_id") %>">
                
     <img  src='<%#"ProductImg/"+ Eval("filename3") %>'  class="img-fluid">


                    </a>
                
</ItemTemplate>

</asp:Repeater></div>
			<div class="col-md-4 col-6">                
                  
              <asp:Repeater ID="rptimg4" runat="server">
                    <ItemTemplate>
      
                 <a href="search2.aspx?id=<%#Eval("menu_id") %>">
                
               <img  src='<%#"ProductImg/"+ Eval("filename4") %>'  class="img-fluid">


                    </a>
                
</ItemTemplate>

</asp:Repeater>
</div>
			<div class="col-md-2"></div>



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
    
    

					</div>
				</div>





		</div>
	</div>
    
    
      
  
    
    
    
    <div class="clearfix"></div>
    
    
    
    
              <asp:Repeater ID="rptsec2" runat="server">
        <ItemTemplate>

                        
                        <section class="blog_section first animated wow fadeInUp" id="sec2"  runat="server"  style=" padding-top:40px; padding-bottom:40px;">
            <div class="container-fluid">
            <h3 style="text-align:center; margin-top:10px; font-family: Great Vibes, cursive; font-weight:bold; margin-bottom:10px; font-size: 35px; color:#880D30;">   <asp:Label ID="lblCat2" runat="server" Text=' <%#Eval("catname") %>' /></h3>
                <div class="blog_content">
                    <div id='owl-<%#Eval("id") %>' class="owl-carousel owl-theme">

                               <asp:Repeater ID="rptdet2" runat="server">

                                    <ItemTemplate>


                        <div class="blog_item">
              
                            <div class="men-thumb-item text-center">
																	<a href="single.aspx?id=<%#Eval("id") %>"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' alt=""  style="height:275px;" ></a>
											<div class="men-cart-pro">
												<div class="inner-men-cart-pro">
													<a href="single.aspx?id=<%#Eval("id") %>" class="link-product-add-cart"><i class="fa fa-eye" aria-hidden="true"></i></a>
												</div>
											</div>
										</div>
										

                        </div>                        
          
                        
                              </ItemTemplate>
                                </asp:Repeater>
                        
                        
                        
                        
                        
         
                        
                        
                        
                    </div>






                            
                   



                </div>
            </div>
        </section>
                             <asp:Repeater ID="Repeater2" runat="server">
                    <ItemTemplate>
      
                <a href='<%#Eval("link") %>' target="_blank">
                
     

     <img src='<%#"ProductImg/"+ Eval("files") %>' class="img-fluid" style="width:100%;height:185px;margin-top:10px;">

                    </a>
                
</ItemTemplate>

</asp:Repeater>


                    </ItemTemplate>
                                </asp:Repeater>
    
    

    
   
    
	<!-- //top products -->
    
    
<%--    <div class="clearfix"></div>--%>
    
    

   
<%--   
   <div class="clearfix"></div>--%>


   
   

    
    <style>
    .bottom{
		margin-top:-20px;
		padding:10px;
	}
	.bottom img{
		box-shadow: rgba(0, 0, 0, 0.35) 0px 5px 15px;
	}
    
    </style>
    
    
    
    
        <%--<div class="clearfix"></div>--%>
        
        
        <link href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.2.1/assets/owl.carousel.min.css" rel="stylesheet"/>
<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script><script src="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.2.1/owl.carousel.min.js"></script>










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
    loop: true,
    margin: 10,
    items: 1,

})</script>


        
        
        
     

        
        
        
    


    <style>
    
    .gold h3{
		font-size: 25px;
	}
	
	.gold p{
		
		font-size:12px;
	}
    
    </style>
    
    
<%--    
    <div class="clearfix"></div>--%>
    
    
  <!--  <div class="banner2 animated wow fadeInUp">
    
    <img src="images/slider3.jpg" class="img-fluid" style="width:100%;">
    
    </div>-->
    
    <style>
	.banner2{
		margin-top:10px;
		margin-bottom:30px;
		
		
	}
	
	</style>
    
    
    

    
<%--    
     <div class="clearfix"></div>
     
     


   
        
        <div class="clearfix"></div>
        
        --%>
        

    <style>
    .gift-of-gold img{
		
		border-radius:5px;
		margin-top:10px;
	}
    
    
    </style>
    

    
    
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.3.4/assets/owl.carousel.min.css">
        <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/OwlCarousel2/2.3.4/assets/owl.theme.default.css">


        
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
                    items: 4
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






<%--    <br><br>
    

    <br><br>--%>
    
<br />
 
<%-- <div class="clearfix"></div>--%>
 
<div class="fashion" >
   
   
   
   
   	<div class="container-fluid">
    <h3 style="text-align: center;
    /*margin-top: 10px;*/
    font-family: Great Vibes, cursive;
    font-weight: bold;
    /*margin-bottom: 10px;*/
    font-size: 35px;
    color: #C56112;">Discover Our Latest Product</h3>
   <p style="text-align: center;
    /*margin-top: 10px;*/
    font-family: Great Vibes, cursive;
    font-weight: bold;
    /*margin-bottom: 10px;*/
    font-size: 20px; 
    color: #880D30;">Where fashion meets savings!</p>

    
    <div class="row">

        <asp:Repeater ID="rptDis2" runat="server">

            <ItemTemplate>


          


    <div class="col-6 col-md-2" Style="padding:3px;">
        
<%--        <img src="images/j1.png" class="img-fluid">--%>
				<a href="single.aspx?id=<%#Eval("id") %>"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' id="im1" runat="server"  class="img-fluid"></a>

    </div>
  <%--  <div class="col-6 col-md-2">
        


        <img src="images/j2.png" class="img-fluid" style="margin-top:30px;">



    </div>--%>



          </ItemTemplate>
        </asp:Repeater>
    










    
    
    
    </div>
   
   
   </div>

</div>
   
<%--   <style>
   .pocket img{
	   margin-bottom:20px;
	   
	
   }
   </style>--%>




   <div class="clearfix"></div>






<style type="text/css">.photo_1{
    	margin-top: -25px;

    }


</style>


 
<%-- <div class="clearfix"></div>--%>
 

<div class="discover">
   
   
   	<div class="container-fluid">
    <h3 style="text-align: center;
    margin-top: 10px;
    font-family: Great Vibes, cursive;
    font-weight: bold;
    /*margin-bottom: 10px;*/
    font-size: 35px;
    color: #C56112;">Discover Our Latest Product</h3>
   <p style="text-align: center;
    /*margin-top: 10px;*/
    font-family: Great Vibes, cursive;
    font-weight: bold;
    /*margin-bottom: 10px;*/
    font-size: 20px; 
    color: #880D30;">Where fashion meets savings!</p>
    <br /><br />
 
        <asp:Repeater ID="rptDis" runat="server">

            <ItemTemplate>

                

<div class="photo_1">
    <div class="row">


         
         <asp:Repeater ID="rptDis6" runat="server">

            <ItemTemplate>
                     <div class="col-6" Style="padding:3px;">
    <asp:Label ID="lblId2"  runat="server" Text='<%#Eval("id") %>' Visible="false" />
    
				<a href="single.aspx?id=<%#Eval("id") %>"><img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' id="im1" runat="server"  class="img-fluid"></a>
                             </div>
          </ItemTemplate>
        </asp:Repeater>
    


        </div>
</div>




          </ItemTemplate>
        </asp:Repeater>
    






                   




    
    
    
    </div>
   
   
   </div>
   
           <asp:Repeater ID="Repeater20" runat="server">
                    <ItemTemplate>
      
                <a href='<%#Eval("link") %>' target="_blank">
                
     

     <img src='<%#"ProductImg/"+ Eval("files") %>' class="img-fluid" style="width:100%;height:185px;">

                    </a>
                
</ItemTemplate>

</asp:Repeater>

 <br /> <br />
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
						<h3 class="text-black font-weight-bold mb-3">Categories</h3>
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
							<li class="mb-3">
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
						<h3 class="text-black font-weight-bold mb-3">Quick Links</h3>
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
	<div class="copy-right py-3">
		<div class="container">
			<p class="text-center" style="color:#ffffff;"> Design by:
				<a href="" style="color:#ffffff;">Zeon Technology Services </a>
			</p>
		</div>
	</div>
 
 
 
 <div class="clearfix"></div>
                <br /><br />

 <div class="footer-new text-center">
<div class="container">
<div class="row">


    
    
  <div class="col-3">
  
  <a href="index.aspx"><i class="fa fa-home active" aria-hidden="true" style="font-size:20px;  padding-top: 5px;
     padding-bottom: 5px;"></i><p>Home</p></a>
    
    </div>

 
   

    <div class="col-3">
    
    <a href="cart.aspx" style="color:#9E9E9E;"><i class="fa fa-cart-arrow-down" aria-hidden="true" style="color: #5F259E;
    font-size: 20px;

    padding-top: 5px;
     padding-bottom: 5px;
    border-radius: 19px;"></i><p>Cart</p></a></div>
    
    
   <div class="col-3" id="div5" runat="server">
   <a href="login.aspx">
   <i class="fa fa-user-o"
    style="color:#5F259E;
    font-size: 20px;
    padding-top: 5px;
     padding-bottom: 5px;
    border-radius: 19px;" aria-hidden="true"></i>
    <p>Log In</p></a>
    </div>
    

        
   <div class="col-3" id="div6" runat="server">
   <a href="Account.aspx">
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





     <button class="dropdown-btn">Mobile
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres1" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>





    
     <button class="dropdown-btn">TV
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres2" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>

    
     <button class="dropdown-btn">Electronics
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres3" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>

    
     <button class="dropdown-btn">Latest Collection
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres4" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>

    
     <button class="dropdown-btn">Fashion
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres5" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>

    
     <button class="dropdown-btn">Beauty
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres6" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>


     <button class="dropdown-btn" >Kitchen
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres7" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>

    
     <button class="dropdown-btn">Furniture
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres8" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>

    
     <button class="dropdown-btn">Travel
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres9" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>

    
     <button class="dropdown-btn">Grocery
    <i class="fa fa-caret-down"></i>
  </button>
  <div class="dropdown-container">
           <asp:Repeater ID="rptres10" runat="server">
                <ItemTemplate>
       <a  href="product.aspx?menu=<%#Eval("menu_id") %>&submenu=<%#Eval("submenu_id") %>"><%#Eval("submenu_name") %></a>


                </ItemTemplate>
            </asp:Repeater>
  </div>















     <%--<a href="search2.aspx?id=5"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Mobile</a>--%>








   <a href="privacy.html"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Privacy Policy</a>
         <a href="terms.html"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Terms & Conditions</a>
    <a href="return.html"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Return & Refund Policy</a>


      <a href="signout.aspx"><i class="fa fa-file-image-o" aria-hidden="true"></i>&nbsp;Sign Out</a>
</div>


  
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

	<script src="js/scroll.js"></script>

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

	<script src="js/bootstrap.js"></script>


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

</form>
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


<style type="text/css">


	@media only screen and (max-width: 600px) {
  .carousel-inner img{
		height: 300px;
	}

	

	.banner12 img{
		height: 250px;

	}

}

	
</style>

<style>@media only screen and (min-width: 600px) {
  .on-top{
   display:none;
  }
}

.btn-outline-primary:hover{
	background:#ffffff!important;
}



</style>

    <style type="text/css">
	
@media only screen and (max-width: 600px) {
 .fashion{
    display: none;
  }
}



@media only screen and (min-width: 600px) {
 .discover{
    display: none;
  }
}






</style>


</html>
