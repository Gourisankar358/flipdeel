<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="NetBankingTransferList.aspx.cs" Inherits="Credimond.Admin.NetBankingTransferList" %>

<%@ Register Src="~/Admin/Left.ascx" TagName="left" TagPrefix="uc" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <meta http-equiv="refresh" content="15">
    <meta charset="UTF-8" />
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
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" />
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
                        window.location = 'NetBankingTransferList.aspx';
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
                    <h1>IMPS Transfer List
                    </h1>
                </section>
                <section class="content">
                    <form id="form1" runat="server">
                        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                  <div class="row">
                            <div class=" col-md-4">
                                <div class="form-group">
                                    <label for="txtBankAccNo">Reference Number :</label>
                                         <asp:TextBox ID="txtSearch" runat="server" type="text" CssClass="form-control" />
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                               
                                </div>
                            </div>
                    
                        </div>
                             <div class="row">
                                   <div class=" col-md-4">
                                <div class="form-group">
                                    <label for="txtBankAccNo">Status :</label>
                                         <asp:DropDownList ID="ddlStatus" runat="server" type="text" CssClass="form-control" >
                                                  <asp:ListItem Text="Select Status" Value="Select Status" />
                                                                <asp:ListItem Text="SUCCESS" Value="SUCCESS" />
                                             <asp:ListItem Text="PENDING" Value="PENDING" />
                                                 
                                            

                                                 <asp:ListItem Text="FAILED" Value="FAILED" />
                                             </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                               
                                </div>
                            </div>
                    
                        </div>

                                <div class="row">
                            <div class=" col-md-4">
                                <div class="form-group">
                                    <label for="txtBankAccNo">From Date:</label>
                                         <asp:TextBox ID="txtFrom" runat="server" type="text" CssClass="form-control" />
                                                                           <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtFrom" PopupButtonID="txtFrom" Format="dd-MMM-yyyy"/>  
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                               
                                </div>
                            </div>
                    
                        </div>

                                <div class="row">
                            <div class=" col-md-4">
                                <div class="form-group">
                                    <label for="txtBankAccNo">To Date :</label>
                                         <asp:TextBox ID="txtTo" runat="server" type="text" CssClass="form-control" />
 <asp:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTo" PopupButtonID="txtTo" Format="dd-MMM-yyyy"/>  
                                </div>
                            </div>
                            <div class="col-md-12">
                                <div class="form-group">
                               
                                </div>
                            </div>
                    
                        </div>



                             <div class="row">
                
                               <div class="col-md-12">
                                <div class="form-group">
                                    <asp:Button ID="btnSearch" runat="server" Text="Search" class="btn btn-success pull-left" OnClick="btnSearch_Click" />
                                </div>
                            </div>


                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="form-group">
                                    <asp:HiddenField ID="hfCharges" runat="server" />
                         
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-12">
                                <div class="box-body table-responsive">
                                    <table class="table table-bordered">
                                        <tr>
                                            <td>
                                                <asp:GridView ID="grvTransfer" runat="server" AutoGenerateColumns="False" OnRowDataBound="grvTransfer_RowDataBound" OnPageIndexChanging="grvTransfer_PageIndexChanging" CssClass="table table-bordered w-auto"
                                                    HeaderStyle-CssClass="gd-thback" AlternatingRowStyle-CssClass="gd-altrow" RowStyle-CssClass="gd-row" AllowPaging="True" ShowFooter="true" PageSize="25">
                                                    <AlternatingRowStyle CssClass="gd-altrow"></AlternatingRowStyle>
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="SRL No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSrlNo" runat="server" Text="<%# Container.DataItemIndex + 1 %>"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:BoundField HeaderText="Entry By Id" DataField="userid" />
                                                        <asp:BoundField HeaderText="To Account Number" DataField="req_number" />
                                                        <asp:BoundField HeaderText="IFSC Code" DataField="req_ifsc" />
                                                            <asp:BoundField HeaderText="Benificiary  Name" DataField="req_beneficiary_name" />

                           
                                                        <asp:BoundField HeaderText="Reference Number" DataField="req_reference_number" />
                                                      
                                                     
                                                        <asp:BoundField HeaderText="Amount" DataField="res_settled_amount" />
                                                     <%--   <asp:TemplateField HeaderText="Charges">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblCharges" runat="server" Text=""></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                        <asp:TemplateField HeaderText="Transfer Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblDate" runat="server" Text=""></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Status">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lbStatus" runat="server" CommandArgument='<%# Eval("orderid") %>' ToolTip="Refresh Status" OnClick="lbStatus_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                            <%--            <asp:TemplateField HeaderText="Print">
                                                            <ItemTemplate>
                                                                <asp:LinkButton ID="lbPrint" runat="server" CommandArgument='<%# Eval("res_reference_number") %>' Text='<%# Eval("res_reference_number") %>' ToolTip="Print Details" OnClick="lbPrint_Click"></asp:LinkButton>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>--%>
                                                    </Columns>

                                                    <HeaderStyle CssClass="gd-thback"></HeaderStyle>

                                                    <RowStyle CssClass="gd-row"></RowStyle>
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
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
