<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Delold.aspx.cs" Inherits="purushottamecommerce.Delold" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
   
    </script>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

        
    <form id="form1" runat="server" >
              <asp:ScriptManager ID="MainSM" runat="server"  EnablePageMethods="true"  ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>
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
    
   <%-- 	<div class="header-bot new">
		<div class="container">
			<div class="row header-bot_inner_wthreeinfo_header_mid">
				
				<div class="col-md-12 header mb-md-0 mt-2 mb-2">
					<div class="row">
						<!-- search -->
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
--%>


<div class="clearfix"></div>

<div class="content_1">
	<div class="container">


        <asp:Label ID="lblBatch" runat="server" Visible="false" />


        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>



   


    <div class="row">
    	<div class="col-md-8">
        










            <asp:Repeater ID="rpt" runat="server">

                <ItemTemplate>






        
         <div class="credit" style="box-shadow: rgba(0, 0, 0, 0.1) 0px 10px 15px -3px, rgba(0, 0, 0, 0.05) 0px 4px 6px -2px; box-shadow: rgba(0, 0, 0, 0.1) 0px 10px 15px -3px, rgba(0, 0, 0, 0.05) 0px 4px 6px -2px; padding-bottom: 15px;">
	
<h4 style="font-size: 16px; font-weight: bold; margin-top: 20px; margin-bottom: 20px;"></h4>


<div class="option">
	<div class="row">
		<div class="col-3"><img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto1") %>' class="img-fluid">
        <div class="clearfix"></div>
        <div class="qtn">
 
 <div>

 
 </div>
 </div>
 
 
 
 
 <div class="clearfix"></div>
 
 
 
 
 
        
        
        
        
        </div>
        
        
        
        
        
		<div class="col-9">
			
			<h5 style="font-size: 15px; font-weight:bold; margin-bottom:10px;width:100%;word-wrap:break-word;"><asp:Label ID="lblName" runat="server" Text='<%#Eval("proname") %>' /></h5>
            
       
            
       
<p>Seller:<asp:Label ID="lblSeller" runat="server" Text='<%#Eval("opname") %>'/>

    
    <asp:Label ID="lblPr" runat="server" Text='<%#Eval("productid") %>' Visible="false"/>

    <asp:Label ID="lblOpId" runat="server" Text='<%#Eval("operatorid") %>' Visible="false"/>

    <asp:Label ID="lblGst" runat="server" Text='<%#Eval("Gst") %>' Visible="false"/>

</p>

<p>Color:<asp:Label ID="lblColor" runat="server" Text='<%#Eval("color") %>'/></p>
<p>Size:<asp:Label ID="lblSize2" runat="server" Text='<%#Eval("size") %>'/></p>
            <p>Age:<asp:Label ID="lblAge" runat="server" Text='<%#Eval("age") %>'/></p>
<p>   
    Delivery Date:
   <asp:Label ID="lblDate" runat="server" Text='<%#Eval("deldate","{0:dd-MMM-yyyy}") %>'/> 
    </p>
      
			<p>Quantity:<asp:Label ID="lblSize" runat="server" Text='<%#Eval("Quantity") %>'/></p> 
    
    
        <p>
    Per Qty Price:<asp:Label ID="lblPrice" runat="server" Text='<%#Eval("price") %>'/></p>
    
    
<%--    <asp:Label ID="lblMrp" runat="server" Font-Strikeout="true"  Text='<%#Eval("mrp") %>'/>--%>
    
    

    
    
    
 

 
    <p>Total Price:<asp:Label ID="Label1" runat="server" Text='<%#Eval("tprice") %>'/></p>
 
 

<div class="clearfix"></div>




<a href="invoice/index.aspx?orderid=<%#Eval("orderid") %>" target="_blank">

    PRINT INVOICE

</a>

<br>


		</div>

























	</div>
	</div>
    </div>
    





            
                </ItemTemplate>
            </asp:Repeater>




    <div class="clearfix"></div>
    
  

    </div>
        
        
        
        
        <div class="col-md-4">
        










</div>


	</div>





                 </ContentTemplate>
        </asp:UpdatePanel>






       </div>


        
        
        </div>
    

















    </div>



</div>





    <br />





        <br />












</form>

</asp:Content>
