<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="CheckOut2.aspx.cs" Inherits="purushottamecommerce.CheckOut2" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    
<%--    <form id="form1" runat="server">--%>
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
			 		<td width="20%">   Full Name:</td>
			 		<td><asp:Label ID="txt_firstname_p" runat="server"  /></td>
			 		

			 	</tr>
	

	 	<tr>
			 		<td width="20%">Mobile No.:</td>
			 		<td><asp:Label ID="txt_Phone_p" runat="server" /></td>
			 		

			 	</tr>

	
		
			 	<tr>
			 		<td width="20%">Address:</td>
			 		<td><asp:Label ID="txt_Street1_p" runat="server" /></td>
			 		

			 	</tr>

			 	<tr>
			 		<td width="20%">  Email Id:</td>
			 		<td><asp:Label ID="txtEmail" runat="server" /></td>
			 		

			 	</tr>
			 </table>


		</div>

<%--		<div class="col-md-6">



            			<div class="form-group">
				<label for="usr">Coupon No.:(If Any)</label>
			
			<div class="radio">
  <label>  

      <asp:TextBox ID="txtCoupon" runat="server" AutoPostBack="true" OnTextChanged="txtCoupon_TextChanged" />



  </label>
                </div>
 

            			<div class="form-group">
				<label for="usr">Coupon Percentage:</label>
			
			<div class="radio">
  <label>  

      <asp:TextBox ID="txtPer" runat="server"  ReadOnly="true"/>



  </label>
                </div>--%>





			<div class="form-group">
				<label for="usr">Payment Mode:</label>
			
			<div class="radio">
  <label>   <asp:DropDownList ID="ddl" runat="server"  AutoPostBack="true" OnSelectedIndexChanged="ddl_SelectedIndexChanged">

    <asp:ListItem Text="Cash On Delivery" Value="Cash On Delivery" />
			  <asp:ListItem Text="Cheque" Value="Cheque" />

    </asp:DropDownList></label>
                  <br /> <br />


                <asp:Panel ID="p1" runat="server">
               


         	<div class="col-md-12">

                 Cheque No.:<br /><asp:TextBox ID="txtNo" runat="server" CssClass="form-control"   />

                 </div>

                    
         	<div class="col-md-12">

     Bank Name:<br /><asp:TextBox ID="txtBName" runat="server" CssClass="form-control"   />

                 </div>


         	<div class="col-md-12">

                 Other Cheque Details:<br /><asp:TextBox ID="txtCheque" runat="server" CssClass="form-control"  TextMode="MultiLine" Style="height:100px;" />

                 </div>
       
                </asp:Panel>

</div>


</div>
                        <asp:Button ID="Button1" runat="server" class="btn btn-primary btn-lg" style="background: #0C6C00; width: 200px;margin-top:10px;" Text="Pay" OnClick="btnCreateAc_Click" />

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
    <%--    </form>--%>
</asp:Content>
