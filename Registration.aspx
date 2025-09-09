<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="purushottamecommerce.Registration" %>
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
        <section class="sign-up-section">
            <div class="page-wrpr">
                <div class="sign-up-frm">
                    <h3>Customer Sign Up</h3>
                <%--    <div class="sign-up-with-google">
                        <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 18 18" style="width: 16px; height: 16px;"><path fill="#4285f4" fill-opacity="1" fill-rule="evenodd" stroke="none" d="M17.64 9.2c0-.637-.057-1.251-.164-1.84H9v3.481h4.844c-.209 1.125-.843 2.078-1.796 2.717v2.258h2.908c1.702-1.567 2.684-3.874 2.684-6.615z"></path><path fill="#34a853" fill-opacity="1" fill-rule="evenodd" stroke="none" d="M9.003 18c2.43 0 4.467-.806 5.956-2.18l-2.909-2.26c-.806.54-1.836.86-3.047.86-2.344 0-4.328-1.584-5.036-3.711H.96v2.332C2.44 15.983 5.485 18 9.003 18z"></path><path fill="#fbbc05" fill-opacity="1" fill-rule="evenodd" stroke="none" d="M3.964 10.712c-.18-.54-.282-1.117-.282-1.71 0-.593.102-1.17.282-1.71V4.96H.957C.347 6.175 0 7.55 0 9.002c0 1.452.348 2.827.957 4.042l3.007-2.332z"></path><path fill="#ea4335" fill-opacity="1" fill-rule="evenodd" stroke="none" d="M9.003 3.58c1.321 0 2.508.454 3.44 1.345l2.582-2.58C13.464.891 11.428 0 9.002 0 5.485 0 2.44 2.017.96 4.958L3.967 7.29c.708-2.127 2.692-3.71 5.036-3.71z"></path></svg> <span>Sign up with Google</span>
                    </div>
                    <div class="or-divider">
                        <span>OR</span>
                    </div>--%>
                    <div class="form-wrpr">
                            <div id="sign-up">
                            <%--    <div class="name-fld">
                                    <div class="input-wrpr">
                                        <label for="f-name">First Name</label>
                                        <input type="text" name="f-name" id="f-name">
                                    </div>
                                    <div class="input-wrpr">
                                        <label for="l-name">Last Name</label>
                                        <input type="text" name="l-name" id="l-name">
                                    </div>
                                </div>
                                <div class="input-wrpr">
                                    <label for="email">Email</label>
                                    <input type="email" name="email" id="email">
                                </div>--%>
                               <%-- <span class="or-d"><b>OR</b></span>--%>

                                       <asp:Label ID="lblBatch" runat="server" Visible="false" />
                           
                                
                                  <div class="input-wrpr">
                                    <label for="phone">Name</label>
                             <asp:TextBox type="text" class="form-control" id="txtName" runat="server"/>
                                    
                                </div>
                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">Mobile No.</label>
                         <asp:TextBox type="text" class="form-control" id="txtMob" runat="server" MaxLength="10"/>
    <asp:FilteredTextBoxExtender ID="fltMob" runat="server" TargetControlID="txtMob" FilterType="Numbers" />

      
                                </div>
                                

                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">Email Id</label>
                   <asp:TextBox type="text" class="form-control" id="txtEmail" runat="server"/>   
                                </div>
                                

                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">Password</label>
                         <asp:TextBox type="text" class="form-control" id="txtPass" runat="server"/>   
                                </div>
                                

                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">Address</label>
                           <asp:TextBox type="text" class="form-control" id="txtAddress" runat="server" TextMode="MultiLine" Style="height:60px;"/>      
                                </div>
                                


                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">Landmark</label>
  <asp:TextBox type="text" class="form-control" id="txtLand" runat="server"/>
                                    
                                </div>
                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">City</label>
                      <asp:TextBox type="text" class="form-control" id="txtCity" runat="server"/>    </div>
                                
                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">State</label>
                        <asp:TextBox type="text" class="form-control" id="txtState" runat="server"/>     
                                </div>
                                

                                                                  <div class="input-wrpr">
                                    <label for="phone">Pin Code</label>
                             <asp:TextBox type="text" class="form-control" id="txtPin" runat="server" MaxLength="6"/>

        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtPin" FilterType="Numbers" />
   </div>
                                







                                <div class="tc">
                                    <p>By resgistering you with our <a href="Terms.html">Terms and Conditions</a> </p>
                                    <p>Already have an Account? <a href="Login.aspx">Login here</a></p>
                                </div>
                                <div class="submit-btn">
                                    <button type="submit" runat="server" onserverclick="bt_click">Sign Up</button>
                                </div>
                            </div>
                    </div>
                </div>
            </div>
        </section>
    </main>
</asp:Content>
