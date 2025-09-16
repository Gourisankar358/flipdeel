<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Single.aspx.cs" Inherits="purushottamecommerce.Single" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
        	<div class="banner-bootom-w3-agileits py-5">
		<div class="container py-xl-4 py-lg-2">
			
	<%--		<h3 class="tittle-w3l text-center mb-lg-5 mb-sm-4 mb-3">
				<span>S</span>ingle
				<span>P</span>age</h3>--%>
			<!-- //tittle heading -->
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

               <asp:Label ID="lblBatch" runat="server" Visible="false" />


                    <div class="show"  style="position:relative;height:340px !important; ">

 <asp:Image  id="showimg"  runat="server" />

</div>

                                 <asp:Repeater ID="rptim" runat="server" >

                                    <ItemTemplate> 
                  <div class="small-img">

  <img src="images/online_icon_right@2x.png" class="icon-left img-fluid" alt="" id="prev-img">

  <div class="small-container">

    <div id="small-img-roll">


      <img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto2") %>' class="show-small-img img-fluid" alt="">

      <img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto3") %>' class="show-small-img img-fluid" alt="">

      <img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto4") %>' class="show-small-img img-fluid" alt="">
      
       <img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto5") %>' class="show-small-img img-fluid" alt="">
      <img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto6") %>' class="show-small-img img-fluid" alt="">

      <img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto7") %>' class="show-small-img img-fluid" alt="">

      <img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto8") %>' class="show-small-img img-fluid" alt="">
      

      
   
      

     



    </div>

  </div>

  <img src="images/online_icon_right@2x.png" class="icon-right img-fluid" alt="" id="next-img">

</div>
         
                                    </ItemTemplate>
                                </asp:Repeater>
				</div>

				<div class="col-lg-6 single-right-left simpleCart_shelfItem">


                                 <asp:Label ID="lblOpId" runat="server" Visible="false" />

                            <asp:TextBox ID="txtPin" runat="server" Visible="false" />
          
					<h3><asp:Label ID="lblName" runat="server" /> </h3>(<asp:Label ID="lblAvail" runat="server" />)
                  
                            <asp:Panel ID="pnwe" runat="server">
						
					<%--	<li class="mb-3">--%>
                                <p>
							Weight(in gms):<asp:Label ID="lblWeight" runat="server" /></p>
					<%--		</li>--%>
						</asp:Panel>
                	<p class="mb-3">
							<span class="item_price"><asp:Label ID="lblPrice" runat="server" /></span>
						<del class="mx-2 font-weight-light"><asp:Label ID="lblMrp" runat="server" /></del>
						<span class="item_price">Seller:<asp:Label ID="Label1" runat="server" /></span>


             
          

					</p>
                    <asp:Panel ID="pnlcolor" runat="server">
                    
                    <h3 style="font-weight:bold; font-size:20px; margin-top:15px; margin-bottom:15px;">Color:<asp:Label ID="lblColor" runat="server" /></h3>
                    
                     <div class="small-container" >
<%--  <img src="images/online_icon_right@2x.png" class="icon-left img-fluid" alt="" id="prev-img">--%>
  
    <div id="small-img-roll">

  
        <asp:Repeater ID="rptim2" runat="server">
            <ItemTemplate>



    <asp:ImageButton id="im4" runat="server" ImageUrl='<%#"ProductImg/"+ Eval("filename") %>' class="show-small-img img-fluid" alt="" CommandArgument='<%#Eval("color") %>' OnClick="im_click" />


                  </ItemTemplate>
        </asp:Repeater>




    </div>

<%--  <img src="images/online_icon_right@2x.png" class="icon-right img-fluid" alt="" id="next-img">--%>


  </div>
                    
                    </asp:Panel>
                    
   <style>
   
               
                    
             
                    
  
  
  <style>
  
  show {

  width:400px;

  /*height:250px;*/
 
 

}

 

.small-img {

/* width:350px;*/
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
  z-index:99999999999999999999999;

  margin:auto 0;

}

 

.small-img .icon-left { transform: rotate(180deg) }

 

.small-img .icon-right {right:0; }

 

.small-img .icon-left:hover, .small-img .icon-right:hover { opacity: .5; }

 

.small-container {

/* width:310px;*/

  height:70px;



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

    //$('.show-small-img:first-of-type').css({ 'border': 'solid 1px #951b25', 'padding': '2px' })

    $('.show-small-img:first-of-type').attr('alt', 'now').siblings().removeAttr('alt')

    $('.show-small-img').click(function () {

        $('#showimg').attr('src', $(this).attr('src'))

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

        $('#showimg').attr('src', $(".show-small-img[alt='now']").next().attr('src'))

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

        $('#showimg').attr('src', $(".show-small-img[alt='now']").prev().attr('src'))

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
                    

                
                                        
                                        
                           <asp:Panel ID="pnlSize"  runat="server">        
                    
                     <h4 style="font-size:15px; font-weight:bold; margin-top:10px; margin-bottom:10px;">Size:&nbsp;&nbsp;<asp:Label ID="lblSize" runat="server" /></h4>
                   
                               <asp:Repeater ID="rptSize" runat="server">
                                   <ItemTemplate>

                              
                               <asp:Button ID="Button1" type="button" class="btn btn-outline-primary" runat="server" OnClick="bt_click8" Text='<%#Eval("size") %>' CommandArgument='<%#Eval("size") %>' />
                                     
                  



                          
               
                                            </ItemTemplate>
             </asp:Repeater>
                               </asp:Panel> 




                          <asp:Panel ID="pnlAge"  runat="server">        
                    
                     <h4 style="font-size:15px; font-weight:bold; margin-top:10px; margin-bottom:10px;">Age:&nbsp;&nbsp;<asp:Label ID="lblAge" runat="server" /></h4>
                   
                               <asp:Repeater ID="rptAge" runat="server">
                                   <ItemTemplate>

                              
                               <asp:Button ID="Button3" type="button" class="btn btn-outline-primary" runat="server" OnClick="bt_click9" Text='<%#Eval("age") %>' CommandArgument='<%#Eval("age") %>' />
                                     
                  



                          
               
                                            </ItemTemplate>
             </asp:Repeater>
                               </asp:Panel> 



		<div class="single-infoagile" style="margin-top:10px;">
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
<asp:TextBox class="form-control" id="txtQty"  runat="server" Width="120px"  />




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
		</div>
	</div>
    </div>



    </main>
</asp:Content>
