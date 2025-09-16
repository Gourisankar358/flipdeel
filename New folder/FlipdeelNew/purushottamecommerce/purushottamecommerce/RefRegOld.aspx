<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="RefRegOld.aspx.cs" Inherits="purushottamecommerce.RefRegOld" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<%--    <script type="text/javascript">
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
    <div class="login text-left">
    	<div class="container">
    		 <h3 style="text-align:center;">Referral Sign Up</h3>
        <div class="row">
                   <asp:Label ID="lblBatch" runat="server" Visible="false" />










    
        <div class="col-md-6">

        
        <div class="form-group">
  <label for="usr"> Name:</label>
  <asp:TextBox type="text" class="form-control" id="txtName" runat="server"/>
</div>



<div class="form-group">
  <label for="usr">Mobile No:</label>
  <asp:TextBox type="text" class="form-control" id="txtMob" runat="server" MaxLength="10"/>
    <asp:FilteredTextBoxExtender ID="fltMob" runat="server" TargetControlID="txtMob" FilterType="Numbers" />


</div>

<div class="form-group">
  <label for="usr">Email Id:</label>
  <asp:TextBox type="text" class="form-control" id="txtEmail" runat="server"/>
</div>


            <asp:UpdatePanel ID="up1" runat="server">
                <ContentTemplate>


  

        
        <div class="form-group">
  <label for="usr">Introducer Mobile No.:</label>
  <asp:TextBox type="text" class="form-control" id="txtRefMob" Text="99999" AutoPostBack="true" runat="server" MaxLength="10" OnTextChanged="txtRefMob_TextChanged"/>
    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtRefMob" FilterType="Numbers" />
</div>




        <div class="form-group">
  <label for="usr">Introducer Name:</label>
  <asp:TextBox type="text" class="form-control" id="txtRefName" runat="server" ReadOnly="true" Text="ADMIN"/>
</div>



              </ContentTemplate>
            </asp:UpdatePanel>



<div class="form-group">
  <label for="usr">Password:</label>
  <asp:TextBox type="text" class="form-control" id="txtPass" runat="server"/>
</div>

</div>

 <div class="col-md-6">

<div class="form-group">
  <label for="usr">Address:</label>
  <asp:TextBox type="text" class="form-control" id="txtAddress" runat="server" TextMode="MultiLine" Style="height:60px;"/>
</div>

<div class="form-group">
  <label for="usr">Landmark:</label>
  <asp:TextBox type="text" class="form-control" id="txtLand" runat="server"/>
</div>
<div class="form-group">
  <label for="usr">City:</label>
  <asp:TextBox type="text" class="form-control" id="txtCity" runat="server"/>
</div>


     <div class="form-group">
  <label for="usr">State:</label>
  <asp:TextBox type="text" class="form-control" id="txtState" runat="server"/>
</div>



<div class="form-group">
  <label for="usr">Pin Code:</label>
  <asp:TextBox type="text" class="form-control" id="txtPin" runat="server" MaxLength="6"/>

        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtPin" FilterType="Numbers" />



</div>


<div class="text-center">
    <button type="button" runat="server" onserverclick="bt_click" class="btn" style="background:#FD76B7; width:200px; color:#ffffff; border:#FD76B7 1px solid; margin-bottom:20px;">Create Account


    </button>







<p>

<a href="login.aspx" style="color:#FD76B7; font-weight:400;">Already have an Account? Login here</a>
</p>

          <br />   <br />
</div>
        
   
      
        
        
       
        </div>
        </div>
        </div>
        </div>
        <br />   <br />
        </form>
</asp:Content>
