<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ImpsTransfer.aspx.cs" Inherits="Credimond.Retailer.ImpsTransfer" %>

<%@ Register Src="~/SeniorCommander/Left.ascx" TagName="left" TagPrefix="uc" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="UTF-8" />
    <title>Flipdeel</title>
    <meta content="width=device-width, initial-scale=1, maximum-scale=1, user-scalable=no" name="viewport" />
    <meta http-equiv="Content-Security-Policy" content="upgrade-insecure-requests" />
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

    <link href="css/jQueryUI/jquery-ui-1.10.3.custom.css" rel="stylesheet" type="text/css" />

    <!-- jQuery 2.0.2 -->

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.0.2/jquery.min.js"></script>
    <!-- jQuery UI 1.10.3 -->
    <script src="js/jquery-ui-1.10.3.min.js" type="text/javascript"></script>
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
    <link rel="stylesheet" href="//code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" />
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.js"></script>
    <script type="text/javascript">
        function ShowPopup() {
            console.log("1");
            $("#dialog").dialog({
                title: "Acknowledgement Receipt",
                buttons: {
                    Print: function () {
                        var printWindow = window.open('', '', 'height=400,width=800');
                        printWindow.document.write('<html><body>');
                        printWindow.document.write('<style type="text/css"> body {  font-family: Arial, sans-serif!important;  font-size: 10px!important;  line-height: 12px!important;  color: #333333;}');
                        printWindow.document.write(' table, th, td {  border: solid 1px #000; padding: 6px;} table {    border-collapse:collapse;    caption-side:bottom;}');
                        printWindow.document.write(' caption {  font-size: 10px;  font-weight: bold;  padding-top: 5px;  text-align: left;}');
                        printWindow.document.write(' .receipt{  background: #F5F5F5;  padding-top: 2px;} .container{  width:700px;  margin: 0 auto;} </style>');
                        printWindow.document.write($("#printack").html());
                        printWindow.document.write('</body></html>');
                        printWindow.document.close();
                        printWindow.print();
                    },
                    Close: function () {
                        $(this).dialog('close');
                    }
                },
                modal: true,
                width: 'auto'
            });
        }


        function NumberOnly() {
            var AsciiValue = event.keyCode
            if ((AsciiValue >= 48 && AsciiValue <= 57) || (AsciiValue == 8 || AsciiValue == 127))
                event.returnValue = true;
            else
                event.returnValue = false;
        }

        function DecimalOnly(evt, obj) {
            var charCode = (evt.which) ? evt.which : evt.keyCode
            if (charCode > 31 && (charCode < 48 || charCode > 57) && !(charCode == 46 || charCode == 8))
                return false;
            else {
                var len = obj.value.length;
                var index = obj.value.indexOf('.');
                if (index > 0 && charCode == 46) {
                    return false;
                }
                if (index > 0) {
                    var CharAfterdot = (len + 1) - index;
                    if (CharAfterdot > 3) {
                        return false;
                    }
                }

            }
            return true;
        }

        function RoundtoDecimal(ctrl) {
            if (ctrl.value.length > 0) {
                var num = parseFloat(ctrl.value);
                ctrl.value = num.toFixed(2);
            }
        }
    </script>
</head>
<body class="skin-blue" onload="change_layout();">
    <!-- header logo: style can be found in header.less -->
   <header class="header">
            <a href="index.aspx" class="logo">
                <!-- Add the class icon to your logo image or logo icon to add the margining -->
                Member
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
                       <span>  Member <i class="caret"></i></span>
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
            <%--        <center>
                    <div class="user-panel">
                       
                            <img id="ImgMember1" class="img-circle img-responsive" alt="User Image" src="images/logo-a.png" style="width: 50px; width: 50px;" />
                      
                   
                        

                            <p>Emirates</p>
                                 
                        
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
                    <h1>IMPS Transfer
                    </h1>

                </section>
                <section class="content">
                    <form id="form1" runat="server">
                        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                        <div class="row">
                            <div class=" col-md-4">
                                <div class="form-group">
                                    <label for="txtBankAccNo">Bank Account Number * :</label>

                                    <asp:Label ID="lblBatch" runat="server" Visible="false" />
                 <asp:TextBox ID="txtBankAccNo" runat="server" type="text" class="form-control" AutoPostBack="true" OnTextChanged="txtBankAccNo_TextChanged" />
                               
                                             <asp:autocompleteextender ID="AutoCompleteExtender32" runat="server"   TargetControlID="txtBankAccNo"  MinimumPrefixLength="1"   EnableCaching="false"  FirstRowSelected="true"   ServiceMethod="GetCompletionList5"/>
                     
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtBankIfscCode">Bank IFSC Code * :</label>
                                    <asp:TextBox ID="txtBankIfscCode" runat="server" type="text" ReadOnly="true" class="form-control" />
                                </div>
                            </div>
                                        <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtBankIfscCode">Beneficiary Name * :</label>
                                    <asp:TextBox ID="txtBen" runat="server" type="text" ReadOnly="true" class="form-control" />
                                </div>
                            </div>

                   

                        </div>
                        <div class="row">
                    

                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtRefNo">Reference Number * :</label>
                                    <asp:TextBox ID="txtRefNo" runat="server" type="text" ReadOnly="true" CssClass="form-control" />
                                </div>
                            </div>


                                    <div class="col-md-9">
                                <div class="form-group">
                                    <label for="txtNote">Wallet Balance :</label>

                                             <asp:HiddenField ID="hd" runat="server" />
                                    <asp:TextBox ID="txtWalletBalance" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                                    <asp:HiddenField ID="hfMainBalance" runat="server" />
                                    <asp:HiddenField ID="hfWalletBalance" runat="server" />
                                    <asp:HiddenField ID="hfCharges" runat="server" />
                                    <asp:HiddenField ID="hfTransferDate" runat="server" />
                                    <asp:HiddenField ID="hfRetailerName" runat="server" />
                                    <asp:HiddenField ID="hfRetailerAddress" runat="server" />
                                </div>
                            </div>


                               </div>
                        <div class="row">






                                     <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtAmount">Amount * :</label>
                                    <asp:TextBox ID="txtAmount" runat="server" type="text" class="form-control" onkeypress="return DecimalOnly(event,this);" onBlur="if(this.value=='') this.value='0';RoundtoDecimal(this);" OnTextChanged="txtAmount_TextChanged" AutoPostBack="true" />
                                </div>
                            </div>
                                             <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtAmount">TDS * :</label>
                                    <asp:TextBox ID="txtTds" runat="server" type="text" class="form-control" ReadOnly="true" />
                                </div>
                            </div>
                                                    <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtAmount">Final Payable Amount * :</label>
                                    <asp:TextBox ID="txtFinal" runat="server" type="text" class="form-control" ReadOnly="true" />
                                </div>
                            </div>

                            <div class="col-md-3">
                                <div class="form-group">
<%--                                    <label for="txtCharges">Charges * :</label>
                                    <asp:TextBox ID="txtCharges" runat="server" type="text" class="form-control" ReadOnly="true" />--%>
                                </div>
                            </div>
                       
                        </div>
                        <div class="row">



                            <div class="col-md-12">
                                <div class="form-group">
                                    <label for="txtNote">Note * :</label>
                                    <asp:TextBox ID="txtNote" runat="server" class="form-control" Rows="3" TextMode="MultiLine" />
                                </div>
                            </div>
                        </div>
                        <div class="row">
                    
                            <div class="col-md-3">
                                <asp:Button ID="btnTransfer" runat="server" Text="Submit" CssClass="btn btn-info btn-lg active" OnClick="btnTransfer_Click" />
                            </div>
                        </div>
                        <div id="dialog" style="display: none">
                            <asp:Literal ID="litPrint" runat="server"></asp:Literal>
                        </div>
                    </form>
                </section>

            </div>


            <div class="col-md-4"></div>
        </aside>
    </div>
</body>
</html>
