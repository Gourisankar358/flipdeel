<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="OrderList.aspx.cs" Inherits="purushottamecommerce.OrderList" %>



<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <link href="AjaxCalenderThemesCss/orange.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="profile" style="margin-top: 30px;">
	<div class="container">
		<div class="row info1">
				<h3 style="text-align: center; font-size:25px; font-weight: bold; color:
			#ffffff;padding-top: 20px; padding-bottom: 20px;">Order List</h3>
		<div class="col-md-2">

            </div>
			<div class="col-md-9">
                <center>



                            From Date:<asp:TextBox ID="txtFrom" runat="server" autocomplete="off" />   
                                       <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtFrom" PopupButtonID="txtFrom" Format="dd-MMM-yyyy" CssClass="orange"/>       <br /><br />

                     To Date:<asp:TextBox ID="txtTo" runat="server" autocomplete="off"  />
                                       <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTo" PopupButtonID="txtTo" Format="dd-MMM-yyyy" CssClass="orange"/>   

                    <asp:LinkButton ID="LinkButton2" runat="server" type="submit" OnClick="lnk4_click"><i class="fa fa-search"></i></asp:LinkButton>
                    <br /><br />

           Order Id:<asp:TextBox ID="txtOrder" runat="server" />
<asp:LinkButton ID="lnk" runat="server" type="submit" OnClick="lnk_click"><i class="fa fa-search"></i></asp:LinkButton>

<br /><br />
           Status:<asp:DropDownList ID="ddlStatus" runat="server">

               <asp:ListItem Text="Pending" Value="Pending" />

                    <asp:ListItem Text="Delivered" Value="Delivered" />

                <asp:ListItem Text="Rejected" Value="Rejected" />


                  </asp:DropDownList>
<asp:LinkButton ID="LinkButton1" runat="server" type="submit" OnClick="lnk_click2"><i class="fa fa-search"></i></asp:LinkButton>

                    </center>

<%--				<form class="example" >
  <input type="text" placeholder="Search.." name="search">
  <button type="submit"><i class="fa fa-search"></i></button>
</form>--%>
        <div class="row" style="border: #CACDD0 1px solid; padding: 10px; margin-top: 10px;">

<div class="col-md-1">Order Id</div>

            <div class="col-md-1">View Order Details</div>
<div class="col-md-2">Order Date</div>
                       <div class="col-md-2">Print Invoice</div>
            <div class="col-md-2">Status</div>
 


       

            <div class="col-md-1">Cancel</div>



        </div>
<asp:Repeater ID="rpt" runat="server">
    <ItemTemplate>

        <div class="row" style="border: #CACDD0 1px solid; padding: 10px; margin-top: 10px;">

<div class="col-md-1"> <asp:Label ID="lblOrderId" runat="server" Text='<%#Eval("orderid") %>' />

    <asp:TextBox ID="textBox" runat="server" Text='' Visible="false" />

</div>
            
<div class="col-md-1">
   <a  href="viewdetails.aspx?id=<%#Eval("orderid") %>" class="btn btn-success" target="_blank" >View</a>
 
</div>
<div class="col-md-2">  <asp:Label ID="lblJoinDate" runat="server" ></asp:Label></div>
                           <div class="col-md-2">        
                <asp:Button ID="Button1" runat="server" Text="Print" CommandArgument='<%#Eval("orderid") %>' class="btn btn-success" OnClick="btnp_click" />


            </div>
<div class="col-md-2"> <asp:Label ID="Label1" runat="server" /></div>


       


                    
<div class="col-md-1">

    <asp:Button ID="btnCancel" runat="server" Text="Cancel" CommandArgument='<%#Eval("orderid") %>' class="btn btn-success" OnClick="btnc_click" />



</div>
          
            	</div>
    

    </ItemTemplate>

</asp:Repeater>








	

</div>
			
            	<div class="col-md-1">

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
