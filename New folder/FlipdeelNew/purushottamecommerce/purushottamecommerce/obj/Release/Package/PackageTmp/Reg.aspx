<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="Reg.aspx.cs" Inherits="purushottamecommerce.Reg" %>






<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="banner-top">
        <div class="container">
            <h1>Member Joining</h1>
            <em></em>
      		<h2><a href="index.aspx">Home</a><label>/</label>Member Joining</h2>
        </div>
    </div>
    <!--login-->

    	<div class="container">
		<div class="registrtioninfo">

	
			
				<center><img src="images/logo.png" alt=""></center>
				

			
	
			<div class="row">
                	<div class="col-md-6">


<div class="form-group">
  <label for="usr" Style="font-size:18px;">  Member Id:</label>
   <asp:TextBox ID="txtId" runat="server" type="text" class="form-control"  ReadOnly="true"/>
              <asp:Label ID="lblBatch" runat="server" Visible="false" />
</div>







<div class="form-group">
  <label for="usr" Style="font-size:18px;">   Name:</label>
   <asp:TextBox ID="txtName" runat="server" type="text" class="form-control"  placeholder="Enter Full Name"/>
</div>
<div class="form-group">
  <label for="usr" Style="font-size:18px;">Mobile No:</label>
<asp:TextBox ID="txtContact" runat="server" type="text" MaxLength="10" class="form-control" placeholder="Enter Mobile No"/>
                     <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender28" runat="server" TargetControlID="txtContact" FilterType="Numbers" />
                    


</div>








<div class="form-group">
  <label for="usr" Style="font-size:18px;"> Email Id:</label>
     <asp:TextBox ID="txtEmail" runat="server"  type="text" class="form-control"  placeholder="Enter  Email Id"/>

</div>

<div class="form-group">
  <label for="usr" Style="font-size:18px;">Address:</label>
  <asp:TextBox ID="txtAddress" runat="server" type="text" class="form-control"  placeholder="Enter Address"/>
</div>



<div class="form-group">
  <label for="usr" Style="font-size:18px;">  Sponsor Id:</label>
   <asp:TextBox ID="txtSpId" runat="server" type="text" class="form-control" ReadOnly="true"  />
</div>

<div class="form-group">
  <label for="usr" Style="font-size:18px;"> Sponsor Name:</label>
   <asp:TextBox ID="txtSpName" runat="server" type="text" class="form-control"  ReadOnly="true" />
</div>





                        
<div class="form-group">
  <label for="usr" Style="font-size:18px;">  Pan No.:</label>
<asp:TextBox ID="txtPan" runat="server" type="text" class="form-control"  placeholder="Enter Pan No." MaxLength="10"/>
</div>
                    
         <div class="form-group">
  <label for="usr">Joining Price:</label>
<asp:TextBox type="text" class="form-control" id="TextBox1" runat="server" Text="1000"  ReadOnly="true" />
               
</div>               
<%--    <div class="form-group">
  <label for="usr">Final Price After Discount:</label>
<asp:TextBox type="text" class="form-control" id="TextBox2" runat="server"  Text="800" ReadOnly="true"/>
      
</div>--%>

<div class="form-group">
  <label for="usr">Rank:</label>
<asp:DropDownList type="text" class="form-control" id="ddlRank" runat="server"  />
      
</div>

</div>



<div class="col-md-6">



    <div class="form-group">
  <label for="usr" Style="font-size:18px;">     Aadhaar No.:</label>
<asp:TextBox ID="txtAadhaar" runat="server" type="text" class="form-control"  placeholder="Enter Aadhaar No." MaxLength="12"/>
   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtAadhaar" FilterType="Numbers" />


</div>



<div class="form-group">
  <label for="usr" Style="font-size:18px;">   Bank    Account No.:</label>
<asp:TextBox ID="txtAccountNo" runat="server" type="text" class="form-control"  placeholder="Enter Account No."/>

                   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender32" runat="server" TargetControlID="txtAccountNo" FilterType="Numbers" />
                    
</div>
<div class="form-group">
  <label for="usr" Style="font-size:18px;">  Account Type:</label>
    <asp:TextBox ID="txtAccountType" runat="server" type="text" class="form-control"  placeholder="Enter  Account Type"/>
    
</div>
<div class="form-group">
  <label for="usr" Style="font-size:18px;">    A/C Holder Name:</label>
         <asp:TextBox ID="txtAcHolderName" runat="server" type="text" class="form-control"  placeholder="Enter A/C Holder Name"/>
</div>

    <div class="form-group">
  <label for="usr" Style="font-size:18px;">       Bank Name:</label>
         <asp:TextBox ID="txtBankName" runat="server" type="text" class="form-control"  placeholder="Enter Bank Name"/>
</div>


        <div class="form-group">
  <label for="usr" Style="font-size:18px;">          Bank Branch:</label>
         <asp:TextBox ID="txtBranch" runat="server" type="text" class="form-control"  placeholder="Enter Bank Branch"/>
</div>


            <div class="form-group">
  <label for="usr" Style="font-size:18px;">           IFSC Code:</label>
         <asp:TextBox ID="txtIFSCCode" runat="server" type="text" class="form-control"  placeholder="Enter   IFSC Code"/>
</div>
                <div class="form-group">
  <label for="usr" Style="font-size:18px;">Password:</label>
    <span id="toggle_pwd" class="fa fa-fw fa-eye field_icon"></span>
<%--       <asp:ImageButton ID="ImageButton1" ImageUrl="~/eye.png" Width="20px" Height="20px" runat="server" ToolTip="Show Password" OnClick="im_Click" />--%>


    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <link href="https://stackpath.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css"
        rel="stylesheet" type="text/css" />
    <asp:TextBox ID = "txtPassword" runat="server" TextMode = "Password" class="form-control" autocomplete="new-password"/>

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
          <label for="usr" Style="font-size:18px;">Bank Name:&nbsp;&nbsp;HDFC</label><br />
                  <label for="usr" Style="font-size:18px;">A/C No.:&nbsp;&nbsp;50200053032156</label><br />
               <label for="usr" Style="font-size:18px;">IFSC:&nbsp;&nbsp;HDFC0002506</label>
        </div>                                     
<div class="form-group">
  <label for="usr" Style="font-size:18px;">Payment  Transaction Id:</label>
<asp:TextBox ID="txtTransac" runat="server" type="text" class="form-control"  placeholder="Enter  Transaction Id" MaxLength="10"/>
</div>



    <div class="form-group">
  <label for="usr" Style="font-size:18px;">Upload Payment Document:</label>
<asp:FileUpload ID="Upload" runat="server" type="text" class="form-control" />
</div>
    
<%--    <asp:UpdatePanel ID="up1" runat="server" >

        <Triggers>
       <asp:AsyncPostBackTrigger      ControlID="ImageButton1"   />
</Triggers>
        <ContentTemplate>--%>



<%--        </ContentTemplate>

    </asp:UpdatePanel>--%>






               <asp:Button ID="Button1" runat="server" Text="Submit" class="btn btn-primary" OnClick="btnCreateAc_Click" />


</div>
</div>





	</div>



</div>








    <style type="text/css">
	
	.registrtioninfo{
		margin-top: 60px;
		background: #0C6C00;
		color: #ffffff;
		padding: 20px;
		border-radius: 5px;
		
		
	}
	.form-control{
		border: #313232 1px solid;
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





    <!--//login-->

    <!--brand-->


</asp:Content>
