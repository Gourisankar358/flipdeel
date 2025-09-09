<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Faq.aspx.cs" Inherits="purushottamecommerce.Faq" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="banner-terms">
	<!-- <div class="container">
		<h1>About</h1>
		<em></em>
		<h2><a href="index.html">Home</a><label>/</label>About</h2>
	</div> -->
	<img src="images/Terms-and-conditions-banner.jpg" class="img-responsive">
</div> 

<div class="faq">
	<div class="container">
		<h1 style="text-align: center; margin-bottom: 20px;">FAQ</h1>
<h3>Help with your issues</h3><br>
<h5>What issue are you facing?</h5>

<p>I want to track my order<br>
Check order status & call the delivery agent</p>
<br><br>
<p>I want to manage my order<br>
Cancel,change delivery date & address</p>
<br><br>
<p>I want help with returns & refunds<br>
Manage and track returns</p>
<br><br>
<p>I want help with other issues<br>
Offers, payment, Purushottam Ayurved Plus & all other issues</p>
<br>
<h3>Help with your order</h3>
<br>
<p>
I want to track my order<br>
Check order status & call the delivery agent</p><br>
<p>
I want to manage my order<br>
Cancel, change delivery date & address</p><br>
<p>
I want help with returns & refunds<br>
Manage and track returns
</p><br>
<p>
I want help with other issues<br>
Offers, payment, Purushottam Ayurved & all other issues</p><br>



<h3>Help with other issues</h3><br>
<p>How do I track my Purushottam Ayurved order?<br>
Go to My Orders in your Purushottam Ayurved account to track your package.</p>
<br><br>

<p>How do I track my Purushottam Ayurved delivery?<br>
You can track the location of your package by entering your tracking ID here.</p>
<br><br>
<p>How do I find my order details?<br>
Go to My Orders in your Purushottam Ayurved account to find details for all your orders.</p>
<br><br>
<p>What if I miss my Purushottam Ayurved order delivery?<br>
Do not worry, the delivery agent will try to deliver again on the next working day. You can also call the delivery agent to get the latest delivery update.</p>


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


    <style>
	
	table td{
		color: #000000;
	}
</style>




</asp:Content>
