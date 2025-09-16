<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="Cart2.aspx.cs" Inherits="purushottamecommerce.Cart2" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<%--    <form id="form1" runat="server">--%>
    <div class="banner-top">
	<div class="container">
		<h1>Cart</h1>
		<em></em>
		<h2><a href="index.html">Home</a><label>/</label>Cart</h2>
	</div>
</div>
<!--login-->
	<script>$(document).ready(function (c) {
    $('.close1').on('click', function (c) {
        $('.cart-header').fadeOut('slow', function (c) {
            $('.cart-header').remove();
        });
    });
});
			   </script>
<script>$(document).ready(function (c) {
    $('.close2').on('click', function (c) {
        $('.cart-header1').fadeOut('slow', function (c) {
            $('.cart-header1').remove();
        });
    });
});
			   </script>
			   <script>$(document).ready(function (c) {
    $('.close3').on('click', function (c) {
        $('.cart-header2').fadeOut('slow', function (c) {
            $('.cart-header2').remove();
        });
    });
});
			   </script>
<div class="cartinfo"  >
<div class="container" style="overflow-x:auto;">
	
<table class="table table-bordered table-responsive"  >


              <thead>          
		  <tr>
			<th >Image</th>
					<th >Item</th>	
			<th>Qty</th>
			<th >Price </th>
			<th >Total Price</th>

              <th>Remove</th>
		  </tr>
                    </thead>
                <asp:Repeater ID="rpt" runat="server" >

                    <ItemTemplate>

                           <tbody>
		  <tr >

			<td >

                <div style="display: flex;


justify-content: center;">
      
                <img src='<%# "../Admin/ProductPhoto/"+ Eval("ProPhoto1") %>' class="img-responsive" alt="" style="width:140px;height:100px;">
                
                </div>
            
            </td>
              <td >
		<%--	<div class="sed">--%>
				<h5 style="color:black;font-weight:bold;"><%#Eval("proname") %>   </h5>
				<p style="color:black;font-weight:bold;">(<%#Eval("size") %>     ) </p>
		<%--	
			</div>--%>
                   </td>


		<%--	<div class="clearfix"> </div>
			<div class="close1"> </div>--%></td>

			<td >
                
                <span style="color:black;font-weight:bold;">
                 <asp:Label ID="Label1"   runat="server" Text='<%#Eval("quantity") %>' />
                </span>

			</td>
              <td>
		  <span style="color:black;font-weight:bold;">
              			Rs. <asp:Label ID="Label2"   runat="server" Text='<%#Eval("price") %>' />   
               </span>
              </td>
              
               	<td >
                      
                                      <span style="color:black;font-weight:bold;">
                      Rs.  <asp:Label ID="Label4"   runat="server" />

        </span>

              	</td>
			<td >

              <asp:LinkButton ID="lnk" runat="server" class="item_add hvr-skew-backward"  Text="Remove" CommandArgument='<%#Eval("id") %>' OnClick="lnk_click"/>


			</td>
		  </tr>
		</tbody>

                    </ItemTemplate>

                </asp:Repeater>


		


		  
	</table>
	</div>
    <div class="container">
        <span style="font-weight:bold;font-size:20px;">

    Grand Total Price:<asp:Label ID="lblTotal" runat="server" />
 

    <asp:Panel ID="panel1" runat="server">
         
      <br />
        Discount Amount:<asp:Label ID="lblDis" runat="server" />

            <br />
      <br />
                Final Payment Amount:<asp:Label ID="lblFinal" runat="server" />


    </asp:Panel>




    </span>


        </div>

      <br />
      <br />

    
	<style type="text/css">
		
		th{
			background: #0C6C00;
			color: #ffffff;
			text-align: center;
		}
		td{
			background: white;
			color: #313232;
			text-align: center;
		}
		.cartinfo{
			margin-top: 60px;
		}
	</style>




      </div>





	<div class="produced">
	<a href="checkout.aspx" class="hvr-skew-backward">Produced To Buy</a>
	 </div>



<!--//login-->
<!--brand-->
	    <script src="https://cdnjs.cloudflare.com/ajax/libs/slick-carousel/1.6.0/slick.js"></script>
<div class="logo-slider" style="margin-top: 40px; margin-bottom: 40px;">
<div class="container">
 <div class="content-mid"><h3 style="margin-top: 60px; text-align: center;">Our Brands</h3></div>
 <label class="line"></label>
   <section class="customer-logos slider">
    <asp:Literal ID="ltrBrand" runat="server" />
   </section>

</div>
</div>
<script type="text/javascript">$(document).ready(function () {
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
});</script>
   <%--     </form>--%>
</asp:Content>
