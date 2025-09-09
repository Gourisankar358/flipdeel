<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="purushottamecommerce.Profile" %>



<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="profile" style="margin-top: 30px;">
	<div class="container">
		<div class="row info1">
			<div class="col-md-4">
		<%--		
				<h4>Hello</h4>--%>
			</div>

			<div class="col-md-8">
				

				<h3>Profile Details:<%--<button type="button" class="btn btn-link">Edit</button>--%></h3>

                

                <br />     <br />



				<div class="form-group">
                    First Name:*
				<asp:Label ID="txt_firstname_p" runat="server" placeholder="First Name"></asp:Label>
</div>
           
<div class="form-group">
  Last Name:*
<asp:Label ID="txt_lasttname_p" runat="server"  placeholder="Last Name"></asp:Label>
</div>

<div class="form-group">
     Mobile No:*
<asp:Label ID="txt_Phone_p" runat="server" MaxLength="10"  placeholder="Mobile No"></asp:Label>

     
                    
</div>

<div class="form-group">
    Email Id:*
<asp:Label ID="txt_email" runat="server"  placeholder="Email Id"></asp:Label>
</div>

<div class="form-group">
     Password:*     <span id="toggle_pwd" class="fa fa-fw fa-eye field_icon"></span>
   
<%--       <asp:ImageButton ID="ImageButton1" ImageUrl="~/eye.png" Width="20px" Height="20px" runat="server" ToolTip="Show Password" OnClick="im_Click" />--%>


    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link href="https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css"
        rel="stylesheet" type="text/css" />



        <asp:Textbox ID = "txtPassword" runat="server" TextMode = "Password" autocomplete="new-password" style="border:0px solid #7AC8C6 !important;"/>





    <script type="text/javascript">
        $(function () {
            $("#toggle_pwd").click(function () {
                $(this).toggleClass("fa-eye fa-eye-slash");
                var type = $(this).hasClass("fa-eye-slash") ? "text" : "password";
                $("[id*=txtPassword]").attr("type", type);
            });
        });
    </script>



</div>



<div class="form-group">
 State:*
<asp:Label ID="txtState" runat="server"  placeholder="State"></asp:Label>
</div>

                    <div class="form-group">
  District:*
<asp:Label ID="txt_dist_p" runat="server" placeholder="District"></asp:Label>
</div>

                    <div class="form-group">
	  Town/City:*
<asp:Label ID="txt_TownCity_p" runat="server"  placeholder="Town/City"></asp:Label>
</div>

                    <div class="form-group">
  Address:*
<asp:Label ID="txt_Street1_p" runat="server"  placeholder="House number and street name"></asp:Label>
</div>

                    <div class="form-group">
Pin Code:*
<asp:Label ID="txt_Pin_p" runat="server"  placeholder="Pin Code" MaxLength="6"></asp:Label>

  
</div>

                    <div class="form-group">
Landmark:*
<asp:Label ID="txt_Land_p" runat="server"  placeholder="Landmark"></asp:Label>
</div>







<asp:Button ID="Button3" type="button" class="btn btn-primary" runat="server" Text="Edit Mobile No." OnClick="Button3_Click" ></asp:Button>



<asp:Button ID="btnSubmit" type="button" class="btn btn-primary" runat="server" Text="Edit Other Details" OnClick="btnSubmit_Click1" ></asp:Button>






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


</asp:Content>
