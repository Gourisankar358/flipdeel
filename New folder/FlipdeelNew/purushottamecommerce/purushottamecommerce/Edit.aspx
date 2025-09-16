<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Edit.aspx.cs" Inherits="purushottamecommerce.Edit" %>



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
				

				<h3>Update Mobile No.:<%--<button type="button" class="btn btn-link">Edit</button>--%></h3>

                
<br/>

<div class="form-group">
     Mobile No:*
<asp:TextBox ID="txt_Phone_p" runat="server" MaxLength="10" class="form-control" placeholder="Mobile No"></asp:TextBox>

                  <asp:FilteredTextBoxExtender ID="flt1" runat="server" TargetControlID="txt_Phone_p" FilterType="Numbers" />
                    
</div>

<br />
<div class="form-group">
    Otp:*(Valid for 2 Minutes)
<asp:TextBox ID="txtOtp" runat="server" MaxLength="10" class="form-control" placeholder="Otp"></asp:TextBox>

                  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txt_Phone_p" FilterType="Numbers" />
                    
</div>

			<br/>
                <asp:Button ID="Button2" type="button" class="btn btn-primary" runat="server" Text="Generate OTP" OnClick="Button2_Click" ></asp:Button>
			<br/><br/>
<asp:Button ID="Button1" type="button" class="btn btn-primary" runat="server" Text="Update Mobile No." OnClick="Button1_Click" ></asp:Button>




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
