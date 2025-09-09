<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="CheckOut.aspx.cs" Inherits="purushottamecommerce.CheckOut" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
        
    <form id="form1" runat="server">
              <asp:ScriptManager ID="MainSM" runat="server"  EnablePageMethods="true"  ScriptMode="Release" LoadScriptsBeforeUI="true"></asp:ScriptManager>

 <%--   <form id="form1" runat="server">--%>
    <div class="banner-top">
        <div class="container">
            <h1>CheckOut</h1>
            <em></em>
            <h2><a href="index.html">Home</a><label>/</label>CheckOut</h2>
        </div>
    </div>
    <!--login-->



    
<div class="checkoutinfo">
	<div class="container">
		<div class="col-md-6">
			<!-- <div class="checkback">


			<p>First Name:</p>
			<p>Last Name:</p>
			<p>Mobile No:</p>
			<p>State:</p>
			<p>District:</p>
			<p>Town/City:</p>
			<p>Address:</p>
			<p>Pin Code:</p>
			<p>Land Mark:</p>
		</div>
			 -->
			 <table class="table table-bordered table-responsive">
			 	<tr>
			 		<td width="20%">First Name:</td>
			 		<td><asp:Label ID="txt_firstname_p" runat="server" /></td>
			 		

			 	</tr>
			 	<tr>
			 		<td width="20%">Last Name:</td>
			 		<td><asp:Label ID="txt_lasttname_p" runat="server" /></td>
			 		

			 	</tr>

	 	<tr>
			 		<td width="20%">Mobile No.:</td>
			 		<td><asp:Label ID="txt_Phone_p" runat="server" /></td>
			 		

			 	</tr>

			 	<tr>
			 		<td width="20%">State:</td>
			 		<td><asp:Label ID="txtState" runat="server" /></td>
			 		

			 	</tr>
			 	<tr>
			 		<td width="20%">District:</td>
			 		<td><asp:Label ID="txt_dist_p" runat="server" /></td>
			 		

			 	</tr>
			 	<tr>
			 		<td width="20%">Town/City:</td>
			 		<td><asp:Label ID="txt_TownCity_p" runat="server" /></td>
			 		

			 	</tr>
			 	<tr>
			 		<td width="20%">Address:</td>
			 		<td><asp:Label ID="txt_Street1_p" runat="server" /></td>
			 		

			 	</tr>
			 	<tr>
			 		<td width="20%">Pin Code:</td>
			 		<td><asp:Label ID="txt_Pin_p" runat="server" /></td>
			 		

			 	</tr>
			 	<tr>
			 		<td width="20%">Land Mark:</td>
			 		<td><asp:Label ID="txt_Land_p" runat="server" /></td>
			 		

			 	</tr>
			 </table>


		</div>

		<div class="col-md-6">
			<div class="form-group">
				<label for="usr">Payment Mode:</label>
			
			<div class="radio">
  <label>   <asp:RadioButton ID="rad" runat="server" Checked />Cash on Delivery</label>
</div>


</div>
                        <asp:Button ID="btnSignIn1" runat="server" class="btn btn-primary btn-lg" style="background: #0C6C00; width: 200px;" Text="Pay" OnClick="btnCreateAc_Click" />

		</div>



	</div>



	</div>




















    <!--//login-->

    <!--brand-->

    <style type="text/css">
        .checkback
        {
            background: #0C6C00;
            padding: 10px;
            color: #ffffff;
            box-shadow: -5px 6px 17px -5px rgba(0,0,0,0.75);
            -webkit-box-shadow: -5px 6px 17px -5px rgba(0,0,0,0.75);
            -moz-box-shadow: -5px 6px 17px -5px rgba(0,0,0,0.75);
        }

        .checkoutinfo
        {
            margin-top: 60px;
        }

            .checkoutinfo p
            {
                font-size: 25px;
            }

        table
        {
            background: #0C6C00;
        }

        td
        {
            color: #ffffff;
        }
    </style>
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
        </form>
</asp:Content>
