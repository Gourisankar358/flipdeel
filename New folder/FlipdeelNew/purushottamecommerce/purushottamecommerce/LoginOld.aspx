<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="LoginOld.aspx.cs" Inherits="purushottamecommerce2.LoginOld" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
 <%--  <script type="text/javascript">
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
    </script>--%>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

         
    <form id="form1" runat="server" >
              <asp:ScriptManager ID="MainSM" runat="server"  EnablePageMethods="true"  ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>


        <asp:Label ID="Label1" runat="server" Visible="false" />
      
                            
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
    
<%--    	<div class="header-bot new">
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
	</div>--%>



<div class="clearfix"></div>

        <div class="login" style="padding-top:100px; padding-bottom:100px; background: #291230;
background: linear-gradient(90deg,rgba(41, 18, 48, 1) 19%, rgba(40, 29, 69, 1) 49%, rgba(79, 54, 116, 1) 100%);"">
	<div class="container">
    	
        <div class="row">
        <div class="col-md-3"></div>
        <div class="col-md-6">
        <div class="login-new" style="box-shadow: rgba(0, 0, 0, 0.24) 0px 3px 8px; padding:15px; background: #50254F;
background: linear-gradient(90deg,rgba(80, 37, 79, 1) 19%, rgba(125, 55, 83, 1) 49%, rgba(119, 128, 202, 1) 100%); border-radius:5px;">
        <div class="text-center"><img src="images/logo3.png" class="img-fluid" style="width:200px; margin-bottom:30px; margin-top:30px;"></div>
        <div>
    <div class="input-group">
        <asp:Label ID="lblBatch" runat="server" Visible="false" />
      <span class="input-group-addon"><!--<i class="glyphicon glyphicon-user"></i>--><i class="fa fa-user-circle" aria-hidden="true" style="margin-top:10px;"></i></span>
  <asp:TextBox type="text" class="form-control" id="txtMob" runat="server" MaxLength="10" placeholder="Mobile No."/>
    <asp:FilteredTextBoxExtender ID="fltMob" runat="server" TargetControlID="txtMob" FilterType="Numbers" />
    </div>
    <br>
    <div class="input-group">
      <span class="input-group-addon"><!--<i class="glyphicon glyphicon-lock"></i>--><i class="fa fa-lock" aria-hidden="true" style="margin-top:10px;"></i></span>
  <asp:TextBox type="text" class="form-control" id="txtPass" runat="server" placeholder="Password"/>
    </div>
    <br>
    
    <div class="row">
    	<div class="col-md-6"><p><a href="signup.aspx" style="font-weight:400; color:#ffffff;""><i class="fa fa-user-circle" aria-hidden="true" style="margin-top:10px;"></i>&nbsp;Create a new account</a></p></div>
        <div class="col-md-6"><p><a href="Login/index.html" target="_blank" style="color:#ffffff; font-weight:400;"><i class="fa fa-user-circle" aria-hidden="true" style="margin-top:10px;"></i>&nbsp;Referral/Seller Log In</a></p></div>
    </div>
    <button type="button" class="btn btn-primary btn-lg btn-block" runat="server" onserverclick="bt4_click" style="background: #45093C; margin-top:20px;
background: linear-gradient(90deg,rgba(69, 9, 60, 1) 50%, rgba(66, 50, 132, 1) 71%, rgba(65, 65, 158, 1) 78%, rgba(110, 133, 229, 1) 100%); border:0!important;">Login</button>
<!--<p style="color:#f2f2f2; margin-top:10px;">Do you have any account?<a href="" style="color:#EA613D; text-decoration:none;">&nbsp; Sign Up</a></p>-->
   
  </div>

        </div>
        </div>
        <div class="col-md-3"></div>
        </div>
    </div>

</div>


<style>

.form-control{
	box-shadow: rgba(0, 0, 0, 0.1) 0px 4px 6px -1px, rgba(0, 0, 0, 0.06) 0px 2px 4px -1px;
	background:none!important;
	border:0;
	border-bottom:#ffffff 1px solid;
	border-radius:0;
	color:#ffffff!important;
	outline:none!important;
}

.input-group-addon{
	background:none!important;
	border:0!important;
	color:#ffffff!important;
	border-bottom:#ffffff 1px solid!important;
	border-radius:0;
	height:38px;
	
}

::placeholder {
  color: #ffffff!important;
  opacity: 1; /* Firefox */
}

::-ms-input-placeholder { /* Edge 12 -18 */
  color: #ffffff!important;
}
</style>







        </form>
</asp:Content>
