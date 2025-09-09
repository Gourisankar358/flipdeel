<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" Async="true" CodeBehind="cartold.aspx.cs" Inherits="purushottamecommerce.cartold" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

     <%--<script type="text/javascript">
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

        

        <asp:Label ID="Label2" runat="server" Visible="false" />
      
                            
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
    
    <%--	<div class="header-bot new">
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
	</div>--%>



<div class="clearfix"></div>

        <asp:Label ID="lblBatch" runat="server" Visible="false" />
        <div class="content_1">
	<div class="container">

        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>



   



    <div class="row">
    	<div class="col-md-8">
        
        <div class="address" style="background:#ffffff; padding:10px; border-radius:10px; margin-top:10px; margin-bottom:10px;">
            
            	<div class="row">
                <div class="col-8"  style="width:100%;word-wrap:break-word;">
               <div style="margin-top: 10px;">Deliver to: 
                   
                       <asp:Label ID="lblAddress" runat="server" style="width:100%;" Height="60px" />

                   <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" style="width:100%;" TextMode="MultiLine" Visible="false"/>

                   <br />  
                         
<asp:Label ID="lblName2" runat="server" Visible="false" />
<asp:Label ID="lblEmail" runat="server" Visible="false" />
Pin Code: 
                   
                   
          <asp:Label ID="lblPin" runat="server"  Width="80px" Height="40px"/>         
                   
                   <asp:TextBox ID="txtPin" runat="server" MaxLength="6"  Width="80px" Visible="false" />
                   <asp:FilteredTextBoxExtender ID="fltPin" runat="server" TargetControlID="txtPin" FilterType="Numbers" />



                   <br />  
                         
Landmark: 
                   
                   
          <asp:Label ID="lblLand" runat="server"  Height="40px"/>         
                   
                   <asp:TextBox ID="txtLand" runat="server" CssClass="form-control" style="width:100%;"  Visible="false" />
                 


                                    <br />  

City: 
                   
                   
          <asp:Label ID="lblCity" runat="server"  Height="40px"        
                   />
                 

                         
                   <asp:TextBox ID="txtCity" runat="server" Visible="false" CssClass="form-control" style="width:100%;" />
                 

                                    <br />  
                         


State: 
                   
                   
          <asp:Label ID="lblState" runat="server" Height="40px"/>         
                   
                   <asp:TextBox ID="txtState" runat="server" Visible="false" CssClass="form-control" style="width:100%;" />
                 





               </div>
               </div>
               
               <div class="col-4 text-right">
               <button type="button" class="btn btn-primary" runat="server" onserverclick="change_click"  style="border-radius:10px;">Change </button>
               
               </div>
               </div>
              
            
            
            
            
            
            
             </div>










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
 <div class="form-group">
  <label for="usr" style="font-size:15px;">Quantity:</label>
<asp:TextBox type="text" class="form-control" id="txtQty" runat="server" Text='<%#Eval("quantity") %>' AutoPostBack="true" OnTextChanged="txt_change" />

                        <asp:FilteredTextBoxExtender ID="fltQty" runat="server" TargetControlID="txtQty" FilterType="Numbers,Custom" ValidChars="." />



</div>
 
 </div>
 </div>
 
 
 
 
 <div class="clearfix"></div>
 
 
 
 
 
        
        
        
        
        </div>
        
        
        
        
        
		<div class="col-9">
			
			<h5 style="font-size: 15px; font-weight:bold; margin-bottom:10px;width:100%;word-wrap:break-word;"><asp:Label ID="lblName" runat="server" Text='<%#Eval("product_name") %>' /></h5>
            
       
            <asp:Label ID="lblId" runat="server" Text='<%#Eval("id2") %>' Visible="false"/>
            		<p>Color:<asp:Label ID="lblColor" runat="server" Text='<%#Eval("color2") %>'/></p>
			<p>Size:<asp:Label ID="lblSize" runat="server" Text='<%#Eval("size2") %>'/></p>

            		<p>Age:<asp:Label ID="Label32" runat="server" Text='<%#Eval("Age2") %>'/></p>

<p>Seller:<asp:Label ID="lblSeller" runat="server" Text='<%#Eval("opname") %>'/>

    
    <asp:Label ID="lblPr" runat="server" Text='<%#Eval("productid") %>' Visible="false"/>

    <asp:Label ID="lblOpId" runat="server" Text='<%#Eval("operatorid") %>' Visible="false"/>

    <asp:Label ID="lblGst" runat="server" Text='<%#Eval("Gst") %>' Visible="false"/>

</p>
<p>Per Qty Price:<asp:Label ID="lblPrice" runat="server" Text='<%#Eval("price") %>'/>&nbsp; 
    
    
    <asp:Label ID="lblMrp" runat="server" Font-Strikeout="true"  Text='<%#Eval("mrp") %>'/>
    
    

    
    
    
    <br>
<%-- Or Pay ₹1,845 +  150</p>
 --%>
 
 
    <p>Total Price:<asp:Label ID="Label1" runat="server" Text='<%#Eval("price2") %>'/></p>
 
 

<div class="clearfix"></div>



<%--<a href="" style="color:#000000;">SAVE FOR LATER</a> &nbsp;&nbsp;&nbsp;&nbsp;--%>

    <asp:LinkButton ID="lnk" runat="server" OnClick="lnk_click" CommandArgument='<%#Eval("id2") %>'>
    REMOVE

    </asp:LinkButton>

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
        
       <div class="price-details" style="box-shadow: rgba(99, 99, 99, 0.2) 0px 2px 8px 0px;margin-top:10px;">

<h3 style="color:#919191; font-size:18px;">PRICE DETAILS</h3>
<hr>

<div class="row no-gutters">
	<div class="col-8">
    <p>Total Items</p>

 <hr />
    <p>Total Amount</p>
 <hr />
    
    </div>
    
    <div class="col-4 text-right">
    <p><asp:Label ID="lblT1" runat="server" /></p>
         <hr />
    <p>   <p>Rs.<asp:Label ID="lblT2" runat="server" /></p>
        <p>
        </p>
        <hr />
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
</p>
    
    
    </div>

</div>



</div>












<p style="font-size:12px; margin-top:20px; color:#878787;;"><span><img src="images/shield.png">&nbsp;Safe and Secure Payments.Easy returns.100% Authentic products.</span></p>

               <br />
<div class="place-order">
    Payment Mode:
    
    <asp:DropDownList ID="ddlMode" runat="server" >
        <asp:ListItem Text="Cash on Delivery" Value="1"></asp:ListItem>

               <asp:ListItem Text="Online" Value="2"></asp:ListItem>


        </asp:DropDownList>

    </div>

            <br />
<div class="place-order">
    <button type="button" class="btn btn-primary btn-block" runat="server" onserverclick="bt_click" style="background: #fb641b;
    box-shadow: 0 1px 2px 0 rgb(0 0 0 / 20%);
    border: none;
    color: #fff;">PLACE ORDER</button>
    
    </div>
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














</asp:Content>
