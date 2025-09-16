<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="IniList2.aspx.cs" Inherits="purushottamecommerce.Admin.IniList2" %>




<%@ Register Src="~/Admin/Left.ascx" TagName="left" TagPrefix="uc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    
    <meta charset="UTF-8" /><title>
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
                <link href="../AjaxCalenderThemesCss/black.css" rel="stylesheet" type="text/css" />
    <link href="../AjaxCalenderThemesCss/orange.css" rel="stylesheet" type="text/css" />
    <link href="../AjaxCalenderThemesCss/red.css" rel="stylesheet" type="text/css" />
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
                                <span>     Admin <i class="caret"></i></span>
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
           <%--         <center>
                    <div class="user-panel">
                       
                            <img id="ImgMember1" class="img-circle img-responsive" alt="User Image" src="images/logo-a.png" style="width: 100px; width: 100px;" />
                      
                   
                        

                            <p></p>
                                 
                        
                    </div>
                </center>--%>
                    <!-- search form -->
                    
                    <!-- /.search form -->
                    <!-- sidebar menu: : style can be found in sidebar.less -->
                       <uc:left ID="left1" runat="server" />
                                
              </section>
                <!-- /.sidebar -->
            </aside>

            <!-- Right side column. Contains the navbar and content of the page -->
			<aside class="right-side">
                  
						
    <div>

      <section class="content-header" style="text-align: center;">
        <h1>
 Payment Initiated List
        </h1>

   
    <section class="content">
        <form id="form1" runat="server">
            <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div class="row">
         
          <div class="col-md-6 ">

           
            <div class="form-group">
  <label for="usr">From Date:</label>
                                    <asp:TextBox ID="txtFrom" runat="server" class="orange" CssClass="form-control"  ></asp:TextBox>



                                       <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtFrom" PopupButtonID="txtFrom" Format="dd-MMM-yyyy"/>   
</div>
</div>

<div class="col-md-6">
    
<div class="form-group">
  <label for="usr">To Date:</label>
                                    <asp:TextBox ID="txtTo" runat="server" class="orange" CssClass="form-control" ></asp:TextBox>
                                <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTo"  PopupButtonID="txtTo" Format="dd-MMM-yyyy"/>  
</div>


</div>


</div>

<center>
    
    
  <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn btn-primary btn-lg active" style="background: red;" role="button" aria-pressed="true" OnClick="btn_serch_Click"/>

    <%--  <asp:Button ID="Button1" runat="server" Text="Reset" class="btn btn-primary btn-lg active" style="background: red;" role="button" aria-pressed="true" OnClick="Button1_Click" />
--%>



</center>


<div class="row">
<div class="col-xs-12">
    <div class="line">

    </div>


</div>
</div>


<div class="row">

 <div class="col-xs-12">
      <div class="table-responsive" style="width:100%;overflow-x:auto;">
<%--        <table summary="This table shows how to create responsive tables using Bootstrap's default functionality" class="table table-bordered table-hover">
          <!-- <caption class="text-center">An example of a responsive table based on <a href="https://getbootstrap.com/css/#tables-responsive" target="_blank">Bootstrap</a>:</caption> -->
          <thead style="background: red; color: #ffffff;">
            <tr>
              <th>Sl No</th>
              <th>Admin Nam</th>
              <th>Admin ID</th>
              <th>Admin Password</th>
              <th>Branch</th>
              <th>Create Date</th>
              <th>Edit</th>
              <th>Delete</th>
            </tr>
          </thead>
          <tbody>
            <tr>
              <td></td>
              <td></td>
              <td></td>
              <td></td>
              <td></td>
              <td></td>
              <td><a class="btn btn-primary" href="#" style="background: red;" role="button">Edit</a></td>
              <td><a class="btn btn-primary" href="#" style="background: red;" role="button">Delete</a></td>

            </tr>
                      </tbody>
          <tfoot>
           
          </tfoot>
        </table>--%>
          

   
    
          <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false"  HeaderStyle-BackColor="Red"  HeaderStyle-ForeColor="#ffffff" AllowPaging="true" PageSize="50" OnPageIndexChanging="GridView1_PageIndexChanging">

              <Columns>




                       
                  
                                     
                                     

                                        <asp:TemplateField HeaderText="Serial No" >
                                            <ItemTemplate>
                                                <div style="width: 60px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>



      
                                              <asp:TemplateField HeaderText="Date">
                                            <ItemTemplate>
                                                <div style="width: 100px; word-wrap: break-word; ">
                                                    <asp:Label ID="lbl_Password" runat="server" Text='<%# Bind("date","{0:dd-MMM-yyyy}") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Mode">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblMode" runat="server" Text='<%# Bind("Mode") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                             
                                          


                    
                                        
                                                <asp:TemplateField HeaderText="Amount(Rs.)">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblRs" runat="server" Text='<%# Bind("amount") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        
                                        
                                                         <asp:TemplateField HeaderText="A/C Holder Name" >
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lbln1" runat="server" Text='<%# Bind("ac_holder_name") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>


                         
                                        </asp:TemplateField>



                                          <asp:TemplateField HeaderText="Bank Name" >
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lbln2" runat="server" Text='<%# Bind("bank_name") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>


                         
                                        </asp:TemplateField>
                                                                        
                                                
                                               <asp:TemplateField HeaderText="Bank Account No" >
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lbln5" runat="server" Text='<%# Bind("account_no") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>


                         
                                        </asp:TemplateField>

                                        
                                               <asp:TemplateField HeaderText="Bank Branch" >
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lbln3" runat="server" Text='<%# Bind("ac_branch_name") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>


                         
                                        </asp:TemplateField>


                                                
                                               <asp:TemplateField HeaderText="IFSC Code" >
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lbln4" runat="server" Text='<%# Bind("ifcs_code") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>


                         
                                        </asp:TemplateField>

        
                                    
                  



              </Columns>

          </asp:GridView>
        
          </form>



      </div><!--end of .table-responsive-->
    </div>
 





    </div>
           


           
 </div>    





 


   

</section>

       
<style type="text/css">
    
    table caption {
    padding: .5em 0;
}

@media screen and (max-width: 767px) {
  table caption {
    border-bottom: 1px solid #ddd;
  }
}

</style>
        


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

