<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Edit2.aspx.cs" Inherits="purushottamecommerce.Edit2" %>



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
				

				<h3>Update Other Profile Details:<%--<button type="button" class="btn btn-link">Edit</button>--%></h3>



				<div class="form-group">
                    First Name:*
				<asp:TextBox ID="txt_firstname_p" runat="server" class="form-control" placeholder="First Name"></asp:TextBox>
</div>
                <br/><br/>
<div class="form-group">
  Last Name:*
<asp:TextBox ID="txt_lasttname_p" runat="server" class="form-control" placeholder="Last Name"></asp:TextBox>
</div><br/>



<div class="form-group">
    Email Id:*
<asp:TextBox ID="txt_email" runat="server" class="form-control" ReadOnly="true" placeholder="Email Id"></asp:TextBox>
</div><br/>

<div class="form-group">
     Password:*   <span id="toggle_pwd" class="fa fa-fw fa-eye field_icon"></span>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link href="https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css"
        rel="stylesheet" type="text/css" />



        <asp:TextBox ID = "txtPassword" runat="server"  class="form-control" TextMode = "Password" autocomplete="new-password"/>




  
    <script type="text/javascript">
        $(function () {
            $("#toggle_pwd").click(function () {
                $(this).toggleClass("fa-eye fa-eye-slash");
                var type = $(this).hasClass("fa-eye-slash") ? "text" : "password";
                $("[id*=txtPassword]").attr("type", type);
            });
        });
    </script>



</div><br/>




<div class="form-group">
 State:*
<asp:TextBox ID="txtState" runat="server" class="form-control" placeholder="State"></asp:TextBox>
</div><br/>

                    <div class="form-group">
  District:*
<asp:TextBox ID="txt_dist_p" runat="server" class="form-control" placeholder="District"></asp:TextBox>
</div><br/>

                    <div class="form-group">
	  Town/City:*
<asp:TextBox ID="txt_TownCity_p" runat="server" class="form-control" placeholder="Town/City"></asp:TextBox>
</div><br/>

                    <div class="form-group">
  Address:*
<asp:TextBox ID="txt_Street1_p" runat="server" class="form-control" placeholder="House number and street name"></asp:TextBox>
</div><br/>

                    <div class="form-group">
Pin Code:*
<asp:TextBox ID="txt_Pin_p" runat="server" class="form-control" placeholder="Pin Code" MaxLength="6"></asp:TextBox>

              <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txt_Pin_p" FilterType="Numbers" />
                    
</div><br/>

                    <div class="form-group">
Landmark:*
<asp:TextBox ID="txt_Land_p" runat="server" class="form-control" placeholder="Landmark"></asp:TextBox>
</div><br/>





<asp:Button ID="Button3" type="button" class="btn btn-primary" runat="server" Text="Update" OnClick="Button3_Click1" ></asp:Button>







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
