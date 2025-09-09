<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="Login2.aspx.cs" Inherits="purushottamecommerce.Login20" %>








<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="banner-top">
	<div class="container">
		<h1>Login</h1>
		<em></em>
		<h2><a href="index.html">Home</a><label>/</label>Login</h2>
	</div>
</div>
<!--login-->
<div class="container">

 
				
		
		<div class="login text-center">

            <asp:Panel ID="panel1" runat="server">

               <span style="font-size:20px;color:green;">You are Successfully Registered Now. Please log in to order.</span>

            
            </asp:Panel>
            <br />
			<img src="images/logo.png" alt="">
		
			<div>
			<div class="col-md-12 login-do">
				<div class="login-mail">
					                                    <asp:TextBox ID="txt_login_email" runat="server" class="mb-0" Enabled="true" CausesValidation="False" placeholder="User Id/Email Id"></asp:TextBox>
					<i  class="glyphicon glyphicon-envelope"></i>
				</div>
				<div class="login-mail">
                                    <asp:TextBox ID="txt_login_pass" runat="server" class="mb-0" TextMode="Password" Enabled="true" CausesValidation="False" placeholder="Password"></asp:TextBox>
					<i class="glyphicon glyphicon-lock"></i>
				</div>
                			   <a class="news-letter " href="forget.aspx">
						 <label class="checkbox1"><%--<input type="checkbox" name="checkbox" ><i> --%></i>Forget Password</label>
					   </a>
  <%--              <asp:UpdatePanel ID="up1" runat="server">

                    <ContentTemplate>



              


                	   <a class="news-letter " href="#" style="text-decoration:none;color:black;">
					<asp:CheckBox ID="chk1" runat="server" type="checkbox" name="checkbox" AutoPostBack="true"   OnCheckedChanged="chk1_CheckedChanged"/>
                           
                           Login as General Customer
				</a>
			
                	   <a class="news-letter " href="#" style="text-decoration:none;color:black;">
					<asp:CheckBox ID="chk2" runat="server" type="checkbox" name="checkbox" AutoPostBack="true"  OnCheckedChanged="chk2_CheckedChanged"/>Login as Home Distributor 
					   </a>

                      </ContentTemplate>
                </asp:UpdatePanel>--%>







				<label class="hvr-skew-backward">
					                       <asp:Button ID="btnSignIn1" runat="server"  Text="Log In"   OnClick="btnSignIn_Click"/>
					
				</label>
	<%--			<a href="register.aspx" class=" hvr-skew-backward">Sign Up</a>--%>
			</div>
			<!-- <div class="col-md-6 login-right">
				 <h3>Completely Free Account</h3>
				 
				 <p>Pellentesque neque leo, dictum sit amet accumsan non, dignissim ac mauris. Mauris rhoncus, lectus tincidunt tempus aliquam, odio 
				 libero tincidunt metus, sed euismod elit enim ut mi. Nulla porttitor et dolor sed condimentum. Praesent porttitor lorem dui, in pulvinar enim rhoncus vitae. Curabitur tincidunt, turpis ac lobortis hendrerit, ex elit vestibulum est, at faucibus erat ligula non neque.</p>
				<a href="register.html" class=" hvr-skew-backward">Register</a>

			</div> -->
			
			<div class="clearfix"> </div>
			</div>
		</div>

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
 
</asp:Content>
