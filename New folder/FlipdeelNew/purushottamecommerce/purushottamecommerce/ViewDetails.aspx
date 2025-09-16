<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="ViewDetails.aspx.cs" Inherits="purushottamecommerce.ViewDetails" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<%--    <form id="form1" runat="server">--%>
    <div class="profile" style="margin-top: 30px;">
	<div class="container">
		<div class="row info1">
			<div class="col-md-4">
				<h3>View Order Details</h3>
				

			</div>
			<div class="col-md-8">

<%--				<form class="example" >
  <input type="text" placeholder="Search.." name="search">
  <button type="submit"><i class="fa fa-search"></i></button>
</form>--%>
        <div class="row" style="border: #CACDD0 1px solid; padding: 10px; margin-top: 10px;">

<div class="col-md-3">Image</div>
<div class="col-md-3">Product</div>

            <div class="col-md-3">Qty</div>
                 <div class="col-md-3">Total Price</div>

          
        </div>
<asp:Repeater ID="rpt" runat="server">
    <ItemTemplate>

        <div class="row" style="border: #CACDD0 1px solid; padding: 10px; margin-top: 10px;">

<div class="col-md-3"><img src='<%# "../Admin/ProductPhoto/"+ Eval("ProPhoto1") %>' class="img-responsive" alt="" width="120px" height="140px"></div>
<div class="col-md-3">
<asp:Label ID="lblName" runat="server" Text='<%#Eval("proname")%>' />(<asp:Label ID="Label1" runat="server" Text='<%#Eval("size")%>' />)
 
</div>
              <div class="col-md-3">
           <asp:Label ID="Label2" runat="server" Text='<%#Eval("quantity")%>' />
                </div>
                      
<div class="col-md-3">

<asp:Label ID="Label3" runat="server" Text='<%#Eval("price")%>' />

</div>
          
            	</div>
    

    </ItemTemplate>

</asp:Repeater>








	

</div>
			

		</div>



	</div>



	</div>

        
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
       <%-- </form>--%>
</asp:Content>
