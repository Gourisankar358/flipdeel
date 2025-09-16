<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="purushottamecommerce.SeniorCommander.index" %>






<%@ Register Src="~/SeniorCommander/Left.ascx" TagName="left" TagPrefix="uc" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1">
 <%--   <meta http-equiv="refresh" content="15">--%>
    <meta charset="UTF-8" />
      <%--   <link rel="icon" href="images/logo-a.png">--%>
 
    <meta content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" name="viewport" />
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

           <script type="text/javascript" src="https://platform-api.sharethis.com/js/sharethis.js#property=611f2258f4d23f00121c6e0a&product=inline-share-buttons" async="async"></script>


</head>

<body class="skin-blue" onload="change_layout();">
    <!-- header logo: style can be found in header.less -->
    <header class="header">
        <a href="index.aspx" class="logo">
            <!-- Add the class icon to your logo image or logo icon to add the margining -->
Referral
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
                            <span>        Referral<i class="caret"></i></span>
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
      <%--          <center>
                    <div class="user-panel">
                       
                            <img id="ImgMember1" class="img-circle img-responsive" alt="User Image" src="images/logo-a.png" style="width: 100px; width: 100px;" />
                      
                   
                        

                  
                                 
                        
                    </div>
                </center>--%>
                <uc:left ID="left1" runat="server" />

            </section>
            <!-- /.sidebar -->
        </aside>

        <!-- Right side column. Contains the navbar and content of the page -->
        <aside class="right-side">


            <form id="form1" runat="server">
                <div class="aspNetHidden">
                    <input type="hidden" name="__VIEWSTATE" id="__VIEWSTATE" value="QUvAoOqwzorA06JQUG46E0S0DsShk4kjW9sjhQMa9o6jGH63WmEa5zPfccVOjiUHA9XSz9+LOOLKLryyhUXJPo6FC250bKHulYxLNZB/gVCf5ZCBhd7XK6gU3TZRR17m96OlZX4dLoqGqxpTX0dVayaYvVrCBXlOzACoh13iIhwpJek7N8uwSzn9I2j0Xw/+AdJe+NwRdyIdMXhtAyd4u5Ttih2bVK2W8b6WoSQEM4/20B2jIvyyzqVnbGYVIt+juTpG9WmIRBccgSjL1sen7T6iXthLayKkKO0RNU8Hq1OGcJLCTadGGNXxVGluzomaH8YyYnkuRvNLxf7jS1qe0FdoZqx3g4T1NZKr2f4Edpbjby3Yh3LNUXCDUbCjzutN0Nw5Y2symzxrlxI3cM2GA2Jkqg0SKrc6qf1XwzO0FA+2OUxaHDoG7QiSZITEHtXirCy+fJjYZasi9L9s0Vk6QCjiIpkKAX7epetWcc3/ruJwxmUb" />
                </div>

                <div class="aspNetHidden">

                    <input type="hidden" name="__VIEWSTATEGENERATOR" id="__VIEWSTATEGENERATOR" value="A321EBCE" />
                </div>
                <section class="content-header" style="text-align: center;">
                    <h1>Dashboard

                    </h1>
                    <ol class="breadcrumb">
                        <li><a href="index.aspx"><i class="fa fa-dashboard"></i>Home</a></li>
                        <li class="active">Dashboard</li>
                    </ol>
                </section>



















                <!-- Main content -->
                <section class="content">
                    <!-- Small boxes (Stat box) -->
       
<%--                                                             <div  class="col-md-12">          
                            <div class="text">Credimond Common Service Centre Limited <br />
YES BANK<br />
A/C: 708090731187<br />

IFSC ; YESB0CMSNOC </div>

</div>
               --%>


     <%--                      <div class="row">

                                       <div class="col-md-12" style="font-weight:bold;font-size:20px;">
   
                                                 <div >
                             
                                                    Super Admin Bank Details: <br />       
                                                     
                                                     Credimond Common Service Centre Limited <br />

A/C: 708090731187<br />

IFSC : YESB0CMSNOC </div>

                        </div>--%>




                                               <div  class="col-md-12" >
 
     <p style="color: pink!important;">Referral Link:</p>
                <asp:TextBox ID="Label23" CssClass="form-control"  runat="server" ReadOnly="true" Style="width: 40%;color:black;"  />

                <br />
                <br />

                <div id="div1" runat="server" class="sharethis-inline-share-buttons" style="float: left;"></div>
            </div>
      <br />
                <br />





                                   <div class="clearfix"></div>
                               
                        <div class="clearfix"></div>
            
                                  
                                       <div class="col-md-12" id="div2" runat="server">

                         <span style="font-weight:bold;font-size:22px;color:green;">


                       My Comm. Wallet Amount:<asp:Label ID="lblCom" runat="server" />
                         </span>

            </div>


                                                <%--<button onclick="myFunction()" data-toggle="tooltip" title="Copy Link" style="background: #fa7d50;"><i class="fa fa-files-o" aria-hidden="true" style="color: #ffffff;"></i></button>--%>

                                                    
   <%--                                    <div class="col-md-12" id="div1" runat="server">
                                                   <p>Referral Link</p>
                                                             <asp:TextBox ID="lblLink" runat="server" ReadOnly="true" Style="width: 100%" />

                       <br />     <br />
                                                
                                                   <div id="div3" runat="server" class="sharethis-inline-share-buttons" style="float:left;"></div>

            </div>--%>







                  

                                             <%--     <div class="col-md-12" id="div3" runat="server">

                         <span style="font-weight:bold;font-size:22px;color:green;">


                       My Bon. Wallet Amount:<asp:Label ID="lblBon" runat="server" />
                         </span>

            </div>


                                            
          
                                                  <div class="col-md-12" id="div4" runat="server">

                         <span style="font-weight:bold;font-size:22px;color:green;">


                   Total Amount:<asp:Label ID="lblTotal" runat="server" />
                         </span>--%>

<%--            </div>--%>









                    
 <%--                                 
                     <div class="col-md-12" id="div1" runat="server">
                                   <br />
                               <br />
                         <span style="font-weight:bold;font-size:22px;color:green;">


                       My monthly target for <asp:Label ID="lblMonth"  runat="server" /> <asp:Label ID="lblYear"  runat="server" /> is Rs. <asp:Label ID="lblPrice"  runat="server" />
                         </span>

            </div>--%>
                  



                               
    
<%--                              <div class="col-md-12">

                         <span style="font-weight:bold;font-size:22px;color:red;">

<asp:Literal ID="ltr" runat="server" />
                         </span>

            </div>--%>
                  
                  <br />
                               <br />
                               <br />
                               <br />

          
<%--      

                                            <div class="col-md-3">
                            <img src="images/gg.png" class="img-responsive" />
                            <div class="text">No. of Distributors:<asp:Label ID="lbl7" runat="server" /></div>
                        </div>
      

                                                  <div class="col-md-3">
                            <img src="images/gg.png" class="img-responsive" />
                            <div class="text">No. of Retailers:<asp:Label ID="Label1" runat="server" /></div>
                        </div>
      --%>

                                            <div class="col-md-3">

                                                </div>


                        <div class="clearfix"></div>

   
          
                    <!-- /.row -->
                </section>
                <!-- /.content -->
            </form>


        </aside>
        <!-- /.right-side -->
    </div>
    <!-- ./wrapper -->

    <!-- add new calendar event modal -->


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

