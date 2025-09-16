<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="Gallery.aspx.cs" Inherits="purushottamecommerce.Gallery" %>








<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

     <link rel="stylesheet" href="css/lightbox.min.css">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<div class="banner-about">
	<img src="images/about-banner.jpg" class="img-responsive">
</div> 
<div class="container">

    <div class="gallery text-center">


 <%--       <asp:Literal ID="ltr" runat="server" />--%>

        <asp:Repeater ID="rpt" runat="server">

            <ItemTemplate>
                
      <a class="example-image-link" href='<%#Eval("files") %>' data-lightbox="example-set" data-title="Click the right half of the image to move forward."><img class="example-image" src='<%#Eval("files") %>' alt="" style="margin-bottom: 20px; border: #0B7E11 2px solid;width:250px;height:250px;" /></a>



            </ItemTemplate>
        </asp:Repeater>




    </div>

</div>
 <script src="js/lightbox-plus-jquery.min.js"></script>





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
