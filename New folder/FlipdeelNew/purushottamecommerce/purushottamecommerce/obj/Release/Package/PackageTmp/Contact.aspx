<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="purushottamecommerce.Contact" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

        <link rel="stylesheet" href="https://flipdeel.com/Flip/css/fontawesome-all.css" />
<link rel="stylesheet" href="https://flipdeel.com/Flip/css/bootstrap.css" />
<link rel="stylesheet" href="assets/css/owl.carousel.min.css" />
<link rel="stylesheet" href="assets/css/owl.theme.default.min.css" />
<link rel="stylesheet" href="assets/css/font.css" />
<link rel="stylesheet" href="assets/css/style.css" />
<link rel="stylesheet" href="assets/css/login.css" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>


        

<div class="clearfix"></div>
	<div class="contact py-sm-5 py-4">
		<div class="container py-xl-4 py-lg-2">
			<!-- tittle heading -->
			<h3 class="tittle-w3l text-center mb-lg-5 mb-sm-4 mb-3">
				<span>C</span>ontact
				<span>U</span>s
			</h3>
			<!-- //tittle heading -->
			<div class="row contact-grids agile-1 mb-5">
				<div class="col-sm-4 contact-grid agileinfo-6 mt-sm-0 mt-2">
					<div class="contact-grid1 text-center">
						<div class="con-ic">
						<img src="assets/images/location.png" alt="" />
						</div>
						<h4 class="font-weight-bold mt-sm-4 mt-3 mb-3">Address</h4>
						<p>BAIJU HOUSE<br />261/6 PRINCE ANWAR SHAH ROAD<br />LP-50/1/3<br />KOLKATA-700033
						</p>
					</div>
				</div>
				<div class="col-sm-4 contact-grid agileinfo-6 my-sm-0 my-4">
					<div class="contact-grid1 text-center">
						<div class="con-ic">
						<img src="assets/images/phone.png" alt="" />
						</div>
						<h4 class="font-weight-bold mt-sm-4 mt-3 mb-3">Call Us</h4>
						<p>8274079176
					
						</p>
					</div>
				</div>
				<div class="col-sm-4 contact-grid agileinfo-6">
					<div class="contact-grid1 text-center">
						<div class="con-ic">
				<img src="assets/images/mail.png" alt="" />
						</div>
						<h4 class="font-weight-bold mt-sm-4 mt-3 mb-3">Email</h4>
						<p>
						info@flipdeel.com
					
						</p>
					</div>
				</div>
			</div>
			<!-- form -->
			<div>
				<div class="contact-grids1 w3agile-6">
					<div class="row">
						<div class="col-md-6 col-sm-6 contact-form1 form-group">
							<label class="col-form-label">Name</label>
					<asp:TextBox type="text" class="form-control" name="Name" ID="txtName" runat="server" />
						</div>
						<div class="col-md-6 col-sm-6 contact-form1 form-group">
							<label class="col-form-label">E-mail</label>
					<asp:TextBox type="text" class="form-control" name="Name" ID="txtEmail" runat="server" />
						</div>
					</div>


                    		<div class="row">
						<div class="col-md-6 col-sm-6 contact-form1 form-group">
							<label class="col-form-label">Mobile No.</label>
				 <asp:TextBox type="text" class="form-control" id="txtMob" runat="server" MaxLength="10"/>
          <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtMob" FilterType="Numbers" />
              
						</div>
						<div class="col-md-6 col-sm-6 contact-form1 form-group">
							<label class="col-form-label">Subject</label>
					<asp:TextBox type="text" class="form-control" name="Name" ID="txtSub" runat="server" />
						</div>
					</div>



					<div class="contact-me animated wow slideInUp form-group">
						<label class="col-form-label">Message</label>
				<asp:TextBox type="text" class="form-control" name="Name" ID="txtMessage" runat="server" TextMode="MultiLine" />
					</div>
		<%--			<div class="contact-form">
					<asp:Button type="submit" value="Submit" ID="btnSubmit" runat="server" Text="Submit"  OnClick="bt_click" />
					
                    <br />        <br />        <br />        <br />
                    
                    </div>
--%>

                     
                       <div class="submit-btn">
       <button id="Button2" type="submit" runat="server" onserverclick="bt_click" >Submit</button>
                     
                                </div>
                   


				</div>
			</div>
			<!-- //form -->
		</div>
	</div>
    </main>
</asp:Content>
