<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="singleold.aspx.cs" Inherits="purushottamecommerce.singleold" %>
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

    
     <link href="css/animate.min.css" rel="stylesheet"> 
    
    <script src="js/wow.min.js"></script>
<script>
    new WOW().init();
</script>



	<!-- web fonts -->
	<link href="https://fonts.googleapis.com/css?family=Lato:100,100i,300,300i,400,400i,700,700i,900,900i&amp;subset=latin-ext" rel="stylesheet">
	<link href="https://fonts.googleapis.com/css?family=Open+Sans:300,300i,400,400i,600,600i,700,700i,800,800i&amp;subset=cyrillic,cyrillic-ext,greek,greek-ext,latin-ext,vietnamese"
	    rel="stylesheet">


</head>

<body>
        <form id="form1" runat="server">

      <asp:ScriptManager ID="MainSM" runat="server"  EnablePageMethods="true"  ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>

	<!-- top-header -->

	<div class="agile-main-top" style="background:#324089; padding:5px;">
		<div class="container-fluid">

			<div class="top">

			</div>

		</div>
	</div>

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
	

<%--	<div class="top-header">
		<div class="container">

			<div class="row text-center">
				<div class="col-6">
<button type="button" class="btn btn-primary btn-block grocery" style="margin-top: 10px;"><img src="images/slogo.png" class="img-fluid">&nbsp;Flipdeel</button>
</div>
<div class="col-6">
<button type="button" class="btn btn-primary btn-block grocery" style="background: #ffffff; border: #616060 1px solid; margin-top: 10px; color: #403D3E; font-weight: bold;"><img src="images/slogo.png" class="img-fluid">&nbsp;Grocery</button>
</div>
</div>
		</div>


	</div>--%>
    
    
    <div class="clearfix"></div>
    
    
    <div class="header-bot header-bot-2">
		<div class="container">
			<div class="row header-bot_inner_wthreeinfo_header_mid">
				
				<div class="col-md-3 logo_agile">
					<a href="index.aspx"><h1 class="text-center">
			
                     <img src="images/logo4.png">
					</h1></a>
				</div>
		
				<div class="col-md-9 header mt-5 mb-md-0 mb-4">
					<div class="row">
				
						<div class="col-9 agileits_search">
							<form class="form-inline" action="#" method="post">
								<input class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search" required>
								<button class="btn my-2 my-sm-0" type="submit">Search</button>
							</form>
						</div>
				
                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								
									<a href="login.html"><button class="btn w3view-cart" type="submit" name="submit" value="">
									<i class="fa fa-user-o" aria-hidden="true"></i>
                                        <p>ACCOUNTS</p>
									</button></a>
                                    
								
							</div>
						</div>
                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							<div class="wthreecartaits wthreecartaits2 cart cart box_1">
								<form action="#" method="post" class="last">
									<input type="hidden" name="cmd" value="_cart">
									<input type="hidden" name="display" value="1">
									<button class="btn w3view-cart" type="submit" name="submit" value="">
										<i class="fas fa-cart-arrow-down"></i>
                                        <p>CART</p>
									</button>
                                    
								</form>
							</div>
						</div>
                        
                        <div class="col-1 top_nav_right text-center mt-sm-0 mt-2">
							
						</div>
				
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
							<form class="form-inline" action="#" method="post">
								<input class="form-control mr-sm-2" type="search" placeholder="Search" aria-label="Search" required>&nbsp;&nbsp;
								<button class="btn my-2 my-sm-0" type="submit">Search</button>
							</form>
						</div>
						
					</div>
				</div>
			</div>
		</div>
	</div>

	<nav class="navbar navbar-expand-lg navbar-light bg-light">
  <a class="navbar-brand" href="#"><!--<img src="images/logo4.png">--></a>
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
	<!-- //navigation -->

	<!-- banner-2 -->
	<div class="page-head_agile_info_w3l">

	</div>
	<!-- //banner-2 -->
	<!-- page -->
	<div class="services-breadcrumb">
		<div class="agile_inner_breadcrumb">
			<div class="container">
				<ul class="w3_short">
					<li>
						<a href="index.aspx">Home</a>
						<i>|</i>
					</li>
					<li>Single Product </li>
				</ul>
			</div>
		</div>
	</div>
	<!-- //page -->

	<!-- Single Page -->
	<div class="banner-bootom-w3-agileits py-5">
		<div class="container py-xl-4 py-lg-2">
			<!-- tittle heading -->
		<%--	<h3 class="tittle-w3l text-center mb-lg-5 mb-sm-4 mb-3">
				<span>S</span>ingle
				<span>P</span>age</h3>--%>
			<!-- //tittle heading -->
			<div class="row">
				<div class="col-lg-5 col-md-8 single-right-left ">
					<div class="grid images_3_of_2">
						<div class="flexslider">
							<ul class="slides">

                                <asp:Repeater ID="rptim" runat="server">

                                    <ItemTemplate>




								<li data-thumb='<%#"../Admin/ProductPhoto/"+ Eval("prophoto1") %>'>
									<div class="thumb-image">
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto1") %>' data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
								<li data-thumb='<%#"../Admin/ProductPhoto/"+ Eval("prophoto2") %>'>
									<div class="thumb-image">
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto2") %>' data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
								<li data-thumb='<%#"../Admin/ProductPhoto/"+ Eval("prophoto4") %>'>
									<div class="thumb-image">
										<img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto4") %>' data-imagezoom="true" class="img-fluid" alt=""> </div>
								</li>
                                
                                    </ItemTemplate>
                                </asp:Repeater>

							</ul>
							<div class="clearfix"></div>
						</div>
					</div>
				</div>

				<div class="col-lg-7 single-right-left simpleCart_shelfItem">

                    			



					<h3 class="mb-3"><asp:Label ID="lblName" runat="server" /></h3>
					<p class="mb-3">
						<span class="item_price"><asp:Label ID="lblPrice" runat="server" /></span>
						<del class="mx-2 font-weight-light"><asp:Label ID="lblMrp" runat="server" /></del>
						<span class="item_price">Seller:<asp:Label ID="Label1" runat="server" /></span>
					</p>
					<div class="single-infoagile">
						<ul>
							<li class="mb-3">
								Cash on Delivery Eligible.
							</li>
						
					
						</ul>
					</div>


                    <div class="occasion-cart">


                        <br />
						<div class="snipcart-details top_brand_home_details item_add single-item hvr-outline-out">
							
                            
                            
                            
                            <div>

                                Qty:<asp:TextBox ID="txtQty" runat="server" CssClass="form-control" />
                                
                    <br />
                    <br />
								<fieldset>
						
									<input type="submit" name="submit" value="Add to cart" class="button" />
                                    <input type="submit" name="submit" value="Buy Now" class="button" />


								</fieldset>
							</div>
						</div>
					</div>

                    <br />
                    <br />

					<div class="product-single-w3l">



						<p class="my-3" style="width:100%;word-wrap:break-word;height:200px;overflow-y:auto;">
			<asp:Label ID="lblAbout" runat="server" />

                      

</p>

      <br />      <br />      <br />      <br />

						<div class="my-3" style="width:100%;word-wrap:break-word;height:200px;overflow-y:auto;">
					<asp:Label ID="lblDes" runat="server" />


</div>



					</div>









		
				</div>
			</div>
		</div>
	</div>
	<!-- //Single Page -->

	<!-- middle section -->
<%--	<div class="join-w3l1 py-sm-5 py-4">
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
	</div>--%>
	<!-- middle section -->

	<!-- footer -->










	<!-- js-files -->
	<!-- jquery -->






             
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
					<!-- //footer categories -->
					<!-- quick links -->
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-sm-0 mt-4">
						<h3 class="text-white font-weight-bold mb-3">Quick Links</h3>
						<ul>
							<li class="mb-3">
								<a href="About.aspx">About Us</a>
							</li>
							<li class="mb-3">
								<a href="contact.aspx">Contact Us</a>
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
					<div class="col-md-3 col-sm-6 col-6 footer-grids mt-md-0 mt-4">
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
					<div class="col-md-3 col-sm-6 col-6 footer-grids w3l-agileits mt-md-0 mt-4">
						<!-- newsletter -->
						<h3 class="text-white font-weight-bold mb-3">Newsletter</h3>
						<p class="mb-3">Free Delivery on your first order!</p>
						<form action="#" method="post">
							<div class="form-group">
								<input type="email" class="form-control" placeholder="Email" name="email" required>
								<input type="submit" value="Go">
							</div>
						</form>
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
    
    
   <div class="col-3">
   <a href="account.aspx">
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

	<script src="js/minicart.js"></script>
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
	</script>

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
</form>

</body>
</html>

