<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="purushottamecommerce.SignUp" %>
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
                    <h3>Sign Up</h3>
               



                                <div class="submit-btn">
                                    
        
                                    <button type="submit" runat="server" onserverclick="bt_click" >Customer Sign Up</button>
                     
                                </div>

            


               
                       <div class="submit-btn">
                                 <button id="Button1" type="submit" runat="server" onserverclick="bt_click2" >Referral Sign Up</button>
                     
                                </div>
                    
                         



          
                       <div class="submit-btn">
       <button id="Button2" type="submit" runat="server" onserverclick="bt_click4" >Seller Sign Up</button>
                     
                                </div>
                   



                    </div>
                </div>
            </div>
        </section>
    </main>
    <script type="text/javascript" src="assets/js/jquery-3.4.1.min.js"></script>
<script type="text/javascript" src="assets/js/mdb.min.js"></script>
<script type="text/javascript" src="assets/js/owl.carousel.min.js"></script>
<script>
    $(document).ready(function () {
        // Clear previous errors
        function clearErrors() {
            $('.error-msg').remove();
            $('input').css('border-color', '#ccc');
        }

        // Sign-up validation
        $('#sign-up').on('submit', function (e) {
            e.preventDefault();
            clearErrors();

            let valid = true;
          const fname = $('#f-name').val().trim();
          const lname = $('#l-name').val().trim();
          const email = $('#email').val().trim();
          const phone = $('#phone').val().trim();

            if (!fname) {
                $('#f-name').after('<div class="error-msg">First name is required</div>');
                valid = false;
            }

            if (!lname) {
                $('#l-name').after('<div class="error-msg">Last name is required</div>');
                valid = false;
            }

            if (!email && !phone) {
                $('#email').after('<div class="error-msg">Email or phone is required</div>');
                $('#phone').after('<div class="error-msg">Email or phone is required</div>');
                valid = false;
            }

            if (email && !/^\S+@\S+\.\S+$/.test(email)) {
                $('#email').after('<div class="error-msg">Invalid email</div>');
                valid = false;
            }

            if (phone && !/^\d{10}$/.test(phone)) {
                $('#phone').after('<div class="error-msg">Invalid phone number</div>');
                valid = false;
            }

            if (valid) {
                $('#otp-popup').addClass('active');
                $('.otp-digit').first().focus();
            }
        });

        // OTP input auto-tab and numeric validation
        $('.otp-digit').on('input', function () {
            this.value = this.value.replace(/[^0-9]/g, '');
            if (this.value.length === 1 && $(this).next('.otp-digit').length) {
                $(this).next('.otp-digit').focus();
            }
        });

        $('.otp-digit').on('keydown', function (e) {
            if (e.key === 'Backspace' && !$(this).val() && $(this).prev('.otp-digit').length) {
                $(this).prev('.otp-digit').focus();
            }
        });

        // OTP form submission
        $('#otp-form').on('submit', function (e) {
            e.preventDefault();
            let otp = '';
            let valid = true;

            $('.otp-digit').each(function () {
              const val = $(this).val();
                if (!val) {
                    $(this).css('border-color', 'red');
                    valid = false;
                } else {
                    otp += val;
                    $(this).css('border-color', '#ccc');
                }
            });

            if (valid) {
                closeOtpPopup();
                window.location.href = 'index.html';
            }
        });

        // Close popup with slide animation
        function closeOtpPopup() {
            $('#otp-form')[0].reset();
            $('.otp-popup').css('animation', 'slideUp 0.4s ease forwards');
            setTimeout(() => {
                $('#otp-popup').removeClass('active');
            $('.otp-popup').css('animation', 'slideDown 0.4s ease forwards'); // reset
        }, 400);
    }

      $('#close-otp').on('click', closeOtpPopup);
    });
</script>
</asp:Content>
