<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CofEdit.aspx.cs" Inherits="purushottamecommerce.Admin.CofEdit" %>




<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/Admin/Left.ascx" TagName="left" TagPrefix="uc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1"><meta charset="UTF-8" />  <%--   <link rel="icon" href="images/logo-a.png">--%><title>
Flipdeel
</title><meta content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" name="viewport" />
        <!-- bootstrap 3.0.2 -->
        <link href="css/bootstrap.min.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- font Awesome -->
        <link href="css/font-awesome.min.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- Ionicons -->
        <link href="css/ionicons.min.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- DATA TABLES -->
        <link href="css/datatables/dataTables.bootstrap.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- Morris chart -->
        <link href="css/morris/morris.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- jvectormap -->
        <link href="css/jvectormap/jquery-jvectormap-1.2.2.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- fullCalendar -->
        <link href="css/fullcalendar/fullcalendar.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- Daterange picker -->
        <link href="css/daterangepicker/daterangepicker-bs3.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- bootstrap wysihtml5 - text editor -->
        <link href="css/bootstrap-wysihtml5/bootstrap3-wysihtml5.min.css?v=2.1" rel="stylesheet" type="text/css" />
        <!-- Theme style -->
        <link href="css/AdminLTE.css?v=2.1" rel="stylesheet" type="text/css" />
</head>

<body class="skin-blue" onload="change_layout();">

	<!-- header logo: style can be found in header.less -->
	<header class="header">
            <a href="index.aspx" class="logo">
                <!-- Add the class icon to your logo image or logo icon to add the margining -->
                Admin
            </a>
            <!-- Header Navbar: style can be found in header.less -->
            <nav class="navbar navbar-static-top" role="navigation">
                <!-- Sidebar toggle button-->
                <a href="#" class="navbar-btn sidebar-toggle" data-toggle="offcanvas" role="button">
                    <span class="sr-only">Toggle navigation</span>
                    <span class="icon-bar"></span>
                    <span class="icon-bar"></span>
                    <span class="icon-bar"></span>
                </a>
                <div class="navbar-right">
                    <ul class="nav navbar-nav">
                        <!-- Messages: style can be found in dropdown.less-->
                        <!-- Notifications: style can be found in dropdown.less -->
                        <!-- Tasks: style can be found in dropdown.less -->
                        <!-- User Account: style can be found in dropdown.less -->
                        <li class="dropdown user user-menu">
                            <a href="#" class="dropdown-toggle" data-toggle="dropdown">
                                <i class="glyphicon glyphicon-user"></i>
                                <span> Admin <i class="caret"></i></span>
                            </a>
                            <ul class="dropdown-menu">
                                <!-- User image -->
                                <li class="user-header bg-light-blue">
                                    <img id="ImgMember2" class="img-circle" alt="User Image" src="img/avatar3.png" />
                                    
                                    <p>
                                    
                                    </p>
                                </li>
                                <!-- Menu Body -->
                       
                                <!-- Menu Footer-->
                                <li class="user-footer">
                                    <div class="pull-left">
 <a href="index.aspx" class="btn btn-default btn-flat">DashBoard</a>
                                    </div>
                                    <div class="pull-right">
                                        <a href="../Login/SignOut.aspx" class="btn btn-default btn-flat">Sign out</a>
                                    </div>
                                </li>
                            </ul>
                        </li>
                    </ul>
                </div>
            </nav>
        </header>
		<div class="wrapper row-offcanvas row-offcanvas-left">
            <!-- Left side column. contains the logo and sidebar -->
            <aside class="left-side sidebar-offcanvas">
                <!-- sidebar: style can be found in sidebar.less -->
                <section class="sidebar">
                    <!-- Sidebar user panel -->
                    <center>
                    <div class="user-panel">
                       
                         <%--<img id="ImgMember1" class="img-circle img-responsive" alt="User Image" src="images/logo-a.png" style="width: 100px; width: 100px;" />--%>
                      
                   
                        

               
                                 
                        
                    </div>
                </center>
                    <!-- search form -->
                    
                    <!-- /.search form -->
                            <uc:left ID="left1" runat="server" />
            </section>
                <!-- /.sidebar -->
            </aside>

            <!-- Right side column. Contains the navbar and content of the page -->
			<aside class="right-side">
                  
						
    <div>
<div class="aspNetHidden">
<input type="hidden" name="__VIEWSTATE" id="__VIEWSTATE" value="QUvAoOqwzorA06JQUG46E0S0DsShk4kjW9sjhQMa9o6jGH63WmEa5zPfccVOjiUHA9XSz9+LOOLKLryyhUXJPo6FC250bKHulYxLNZB/gVCf5ZCBhd7XK6gU3TZRR17m96OlZX4dLoqGqxpTX0dVayaYvVrCBXlOzACoh13iIhwpJek7N8uwSzn9I2j0Xw/+AdJe+NwRdyIdMXhtAyd4u5Ttih2bVK2W8b6WoSQEM4/20B2jIvyyzqVnbGYVIt+juTpG9WmIRBccgSjL1sen7T6iXthLayKkKO0RNU8Hq1OGcJLCTadGGNXxVGluzomaH8YyYnkuRvNLxf7jS1qe0FdoZqx3g4T1NZKr2f4Edpbjby3Yh3LNUXCDUbCjzutN0Nw5Y2symzxrlxI3cM2GA2Jkqg0SKrc6qf1XwzO0FA+2OUxaHDoG7QiSZITEHtXirCy+fJjYZasi9L9s0Vk6QCjiIpkKAX7epetWcc3/ruJwxmUb" />
</div>

<div class="aspNetHidden">

	<input type="hidden" name="__VIEWSTATEGENERATOR" id="__VIEWSTATEGENERATOR" value="A321EBCE" />
</div>
      <section class="content-header" style="text-align: center;">
        <h1>
          Referral Edit
        </h1>
 
    </section>





















   
    <section class="content">
        <form id="form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
         <div class="row">
         
          <div class=" col-md-6">

           

            <div class="form-group">
  <label for="usr">   Referral Mobile No.:</label>
<asp:TextBox type="text" class="form-control" id="txtId" runat="server" ReadOnly="true"/>
                <asp:Label ID="lblBatch" runat="server" Visible="false" />
</div>

</div>
<div class="col-md-6">

<div class="form-group">
  <label for="usr"> Password:</label>
<asp:TextBox type="text" class="form-control" id="txtPass" runat="server"/>
</div>
</div>

</div>
<div class="row">
    <div class="col-md-6">
<div class="form-group">
  <label for="usr">Referral Name:</label>
<asp:TextBox type="text" class="form-control" id="txtName" runat="server"/>
</div>
</div>



    <div class="col-md-6">
<div class="form-group">
  <label for="usr">Joining Date:</label>
<asp:TextBox type="text" class="form-control" id="txtDate" runat="server" ReadOnly="true"/>
</div>
</div>

    </div>
    <div class="row">


         <div class="col-md-6">
<div class="form-group">
  <label for="usr">Email Id:</label>
<asp:TextBox type="text" class="form-control" id="txtEmail" runat="server" />
</div>
</div>
 </div>
                   <div class="row">
    <div class="col-md-12">
    
    <div class="form-group">
  <label for="comment">Address:</label>
 <asp:TextBox ID="txtAddress" class="form-control" rows="5" runat="server" TextMode="MultiLine" ></asp:TextBox>
     

        
         </div>
        </div>



                 </div>




                 <div class="row">
       <div class="col-md-6">
<div class="form-group">
  <label for="usr">Landmark:</label>
<asp:TextBox type="text" class="form-control" id="txtLand" runat="server" />

</div>
</div>

         <div class="col-md-6">
<div class="form-group">
  <label for="usr">City:</label>
<asp:TextBox type="text" class="form-control" id="txtCity" runat="server" />

</div>
</div>
</div>


                             <div class="row">
       <div class="col-md-6">
<div class="form-group">
  <label for="usr">State:</label>
<asp:TextBox type="text" class="form-control" id="txtState" runat="server" />

</div>
</div>

         <div class="col-md-6">
<div class="form-group">
  <label for="usr">Pin Code:</label>
<asp:TextBox type="text" class="form-control" id="txtPin" runat="server" MaxLength="6" />

    <asp:FilteredTextBoxExtender ID="fltPin" runat="server" TargetControlID="txtPin" FilterType="Numbers" />




</div>
</div>
</div>











                      <div class="row">
    <div class="col-md-6">
             <div class="form-group">
  <label for="usr">Introducer Mobile No.:</label>
<asp:TextBox type="text" class="form-control" id="txtSpId" runat="server" ReadOnly="true" />



</div>
            </div>
    <div class="col-md-6">
             <div class="form-group">
  <label for="usr">Introducer Name:</label>
<asp:TextBox type="text" class="form-control" id="txtSpName" runat="server"  ReadOnly="true" />
</div>
            </div>
                 </div>


     <div class="row">
       <div class="col-md-6">
<div class="form-group">
  <label for="usr">Pan No:</label>
<asp:TextBox type="text" class="form-control" id="txtPan" runat="server" MaxLength="10" />
</div>
</div>

         <div class="col-md-6">
<div class="form-group">
  <label for="usr">Aadhaar No:</label>
<asp:TextBox type="text" class="form-control" id="txtAadhaar" runat="server" MaxLength="12" />
    <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtAadhaar" FilterType="Numbers" />
</div>
</div>
</div>


     <div class="row">
       <div class="col-md-6">
<div class="form-group">
  <label for="usr">Bank Account No:</label>
<asp:TextBox type="text" class="form-control" id="txtAccountNo" runat="server" />

</div>
</div>

         <div class="col-md-6">
<div class="form-group">
  <label for="usr">Account Type:</label>
<asp:TextBox type="text" class="form-control" id="txtAccountType" runat="server" />

</div>
</div>
</div>

            
     <div class="row">
       <div class="col-md-6">
<div class="form-group">
  <label for="usr">A/C Holder Name:</label>
<asp:TextBox type="text" class="form-control" id="txtAcHolderName" runat="server" />
</div>
</div>



                  <div class="col-md-6">
<div class="form-group">
  <label for="usr">IFSC Code:</label>
<asp:TextBox type="text" class="form-control" id="txtIFSCCode" runat="server" />

         <br />

      <asp:LinkButton CausesValidation="False" ID="LinkButton1" runat="server" class="btn btn-success" Style="border-radius: 15px; width: 150px; text-align: center" OnClick="BtnUpdates_Click">Check</asp:LinkButton>
    <asp:Label ID="lblMessage" runat="server" />
</div>
</div>





         <div class="col-md-6">
<div class="form-group">
  <label for="usr">Bank Name:</label>
<asp:TextBox type="text" class="form-control" id="txtBankName" runat="server" ReadOnly="true" />
</div>
</div>
</div>


     <div class="row">
       <div class="col-md-6">
<div class="form-group">
  <label for="usr">Bank Branch:</label>
<asp:TextBox type="text" class="form-control" id="txtBranch" runat="server" ReadOnly="true"/>
                              <br />
        <br />
<asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btn-lg active" role="button" aria-pressed="true" Text="Update" style="background: red;" OnClick="btnSubmit_Click"/>

</div>
</div>


</div>




<div class="col-md-4"></div>
</div>

           </form>  


         
           </div>


           <div class="col-md-4"></div> 
          </div>    


 </div>
</section>
       

        


        <!-- jQuery 2.0.2 -->

        <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.0.2/jquery.min.js"></script>
        <!-- jQuery UI 1.10.3 -->
        <script src="js/jquery-ui-1.10.3.min.js?v=2.1" type="text/javascript"></script>
        <!-- Bootstrap -->
        <script src="js/bootstrap.min.js?v=2.1" type="text/javascript"></script>
        <!-- Morris.js charts -->
        <script src="https://cdnjs.cloudflare.com/ajax/libs/raphael/2.1.0/raphael-min.js?v=2.1"></script>
        <script src="js/plugins/morris/morris.min.js?v=2.1" type="text/javascript"></script>
        <!-- Sparkline -->
        <script src="js/plugins/sparkline/jquery.sparkline.min.js?v=2.1" type="text/javascript"></script>
        <!-- jvectormap -->
        <script src="js/plugins/jvectormap/jquery-jvectormap-1.2.2.min.js?v=2.1" type="text/javascript"></script>
        <script src="js/plugins/jvectormap/jquery-jvectormap-world-mill-en.js?v=2.1" type="text/javascript"></script>
        <!-- fullCalendar -->
        <script src="js/plugins/fullcalendar/fullcalendar.min.js?v=2.1" type="text/javascript"></script>
        <!-- jQuery Knob Chart -->
        <script src="js/plugins/jqueryKnob/jquery.knob.js?v=2.1" type="text/javascript"></script>
        <!-- daterangepicker -->
        <script src="js/plugins/daterangepicker/daterangepicker.js?v=2.1" type="text/javascript"></script>
        <!-- Bootstrap WYSIHTML5 -->
        <script src="js/plugins/bootstrap-wysihtml5/bootstrap3-wysihtml5.all.min.js?v=2.1" type="text/javascript"></script>
        <!-- iCheck -->
        <script src="js/plugins/iCheck/icheck.min.js?v=2.1" type="text/javascript"></script>

        <!-- AdminLTE App -->
        <script src="js/AdminLTE/app.js?v=2.1" type="text/javascript"></script>
        
        <!-- AdminLTE dashboard demo (This is only for demo purposes) -->
        <script src="js/AdminLTE/dashboard.js?v=2.1" type="text/javascript"></script>   

</body>
</html>

