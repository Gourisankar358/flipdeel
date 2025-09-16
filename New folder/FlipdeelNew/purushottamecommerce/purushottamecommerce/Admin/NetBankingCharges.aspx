<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NetBankingCharges.aspx.cs" Inherits="Credimond.SuperAdmin.NetBankingCharges" %>

<%@ Register Src="~/Admin/Left.ascx" TagName="left" TagPrefix="uc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Flipdeel </title>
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
                <!-- sidebar menu: : style can be found in sidebar.less -->
                <uc:left ID="left1" runat="server" />
                      
            </section>
            <!-- /.sidebar -->
        </aside>

        <!-- Right side column. Contains the navbar and content of the page -->
        <aside class="right-side">
            <form id="form1" runat="server">
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <section class="content-header" style="text-align: center;">
                    <h1>Net Banking Charges
                    </h1>
                    <ol class="breadcrumb">
                        <li><a href="index.aspx"><i class="fa fa-dashboard"></i>Home</a></li>
                        <li class="active">Net Banking Charges</li>
                    </ol>
                </section>
                <section class="content">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label for="ddlType">Transfer Type *:</label>
                                <asp:DropDownList ID="ddlType" runat="server" class="form-control select2" Style="width: 100%; height: 34px;">
                    
                                    <asp:ListItem Text="IMPS" Value="IMPS" />
                              
                                </asp:DropDownList>
                                <asp:HiddenField ID="hfid" runat="server" />
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="txtAmountFrom">Amount From*</label>
                                <asp:TextBox ID="txtAmountFrom" runat="server" class="form-control" type="text" />
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtAmountFrom" FilterType="Numbers,Custom" ValidChars="." />
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="txtAmountTo">Amount To*</label>
                                <asp:TextBox ID="txtAmountTo" runat="server" class="form-control" type="text" />
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtAmountTo" FilterType="Numbers,Custom" ValidChars="." />
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="form-group">
                                <label for="txtCharges">Charges *</label>
                                <asp:TextBox ID="txtCharges" runat="server" class="form-control" type="text" />
                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtCharges" FilterType="Numbers,Custom" ValidChars="." />
                            </div>
                        </div>
                        <div class="col-md-3">
                            <div class="form-group">
                                <br />
                                <asp:Button ID="btnSubmit" type="submit" class="btn btn-info pull-left" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                            </div>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <br />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box-body table-responsive">
                                <table class="table table-bordered">
                                    <tr>
                                        <th>#</th>
                                        <th>Transfer Type</th>
                                        <th>Amount From</th>
                                        <th>Amount To</th>
                                        <th>Charges</th>

                                        <th>Edit</th>
                                        <th>Delete</th>
                                    </tr>


                                    <asp:Repeater ID="rpt1" runat="server">
                                        <ItemTemplate>
                                            <tr>

                                                <td>
                                                    <asp:Label ID="Label4" runat="server" Text='<%# Container.ItemIndex + 1 %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lbl1" runat="server" Text='<%#Eval("TransType") %>' /></td>
                                                <td>
                                                    <asp:Label ID="Label1" runat="server" Text='<%#Eval("AmountFrom") %>' /></td>
                                                <td>
                                                    <asp:Label ID="Label3" runat="server" Text='<%#Eval("AmountTo") %>' /></td>
                                                <td>
                                                    <asp:Label ID="Label2" runat="server" Text='<%#Eval("Charges") %>' /></td>

                                                <td>
                                                    <asp:Button ID="btnEdit" runat="server" CommandArgument='<%#Eval("Id") %>' Text="Edit" type="button" class="btn btn-primary" OnClick="btnedit_click" /></td>
                                                <td>
                                                    <asp:Button ID="btnDel" runat="server" CommandArgument='<%#Eval("Id") %>' Text="Delete" class="btn btn-danger" OnClick="btndelete_click" OnClientClick="return confirm('Are you sure you want to delete?')" /></td>
                                            </tr>
                                        </ItemTemplate>

                                    </asp:Repeater>





                                </table>
                            </div>
                        </div>
                    </div>
                </section>
            </form>
        </aside>
    </div>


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
