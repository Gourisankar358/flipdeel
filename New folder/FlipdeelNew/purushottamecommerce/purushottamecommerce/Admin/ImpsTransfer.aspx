<%@ Page Language="C#" AutoEventWireup="true" Async="true" CodeBehind="ImpsTransfer.aspx.cs" Inherits="purushottamecommerce.Admin.ImpsTransfer" %>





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
IMPS/NEFT/RTGS  Transfer
        </h1>

    </section>



   
    <section class="content">
        <form id="form1" runat="server">
        <asp:ScriptManager ID="sc" runat="server" />
        <div class="row">
         
          <div class=" col-md-12">



                                <asp:Label ID="lblBatch" runat="server" Visible="false" />

                       <div class="row">



                       <div class=" col-md-4">
                                <div class="form-group">
                                    <label for="txtBankAccNo" >Mode * :</label>
                  
                                    <asp:DropDownList ID="ddlMode" runat="server" type="text" class="form-control">

                                        <asp:ListItem Text="IMPS" Value="IMPS" />
                                                   <asp:ListItem Text="NEFT" Value="NEFT" />
                                                <asp:ListItem Text="RTGS" Value="RTGS" />



                                    </asp:DropDownList> 
                               
          
    
                                    
                                     </div>
                            </div>

                                <asp:HiddenField ID="hd" runat="server" />


                            <div class=" col-md-4">
                                <div class="form-group">
                                    <label for="txtBankAccNo" >Bank Account Number * :</label>
                  

                                    <asp:Label ID="Label1" runat="server" Visible="false" />

                                    <asp:TextBox ID="txtBankAccNo" runat="server" type="text" class="form-control" AutoPostBack="true" OnTextChanged="txtBankAccNo_TextChanged" />
                               
                                             <asp:autocompleteextender ID="AutoCompleteExtender32" runat="server"   TargetControlID="txtBankAccNo"  MinimumPrefixLength="1"   EnableCaching="false"  FirstRowSelected="true"   ServiceMethod="GetCompletionList5"/>
                              
    
                                    
                                     </div>
                            </div>
                           
                             
                        <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtBankIfscCode" >Bank Name * :    
                                        

                                        
                                                              <asp:TextBox ID="txtBname" runat="server" type="text" class="form-control" ReadOnly="true" Style="width:100%;" />
                                </div>
                            </div>
                                  
                       </div>




                            <div class="row">











                          <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtBankIfscCode" >Bank Branch * :    
                                        

                                        
                                                              <asp:TextBox ID="txtBBranch" runat="server" type="text" class="form-control" ReadOnly="true" />
                                </div>
                            </div>
                                  








                       
                        <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtBankIfscCode" >Bank IFSC Code * :    
                                        

                                        
                                                              <asp:TextBox ID="txtBankIfscCode" runat="server" type="text" class="form-control" ReadOnly="true" />
                                </div>
                            </div>
                                  
                       
                       
                       
                       
                       
                       
                       
                       
                       <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtBankIfscCode" >A/C Holder Name  * :</label>
                                    <asp:TextBox ID="txtBen" runat="server" type="text" ReadOnly="true" class="form-control" />
                                </div>
                            </div>

                                </div>
                            <div class="row">
                            <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtAmount" >Amount * :</label>


                                    <asp:TextBox ID="txtAmount" runat="server" type="text" class="form-control" onkeypress="return DecimalOnly(event,this);" onBlur="if(this.value=='') this.value='0';RoundtoDecimal(this);" AutoPostBack="true" OnTextChanged="txtAmount_TextChanged"  />
                               
                                              <br />

                         <asp:Button ID="sub_menu" type="submit" runat="server" Text="Submit" style="background: red;" class="btn btn-primary btn-lg active" OnClick="btnTransfer_Click" />

                         
                                     </div>
                            </div>
                                 <div class="col-md-4">
                                <div class="form-group">
                                    <label for="txtCharges" >Charges * :</label>
                                    <asp:TextBox ID="txtCharges" runat="server" type="text" class="form-control" ReadOnly="true" />
                               
                                    
                                    
                                     </div>
                            </div>
                        </div>
                        <div class="row">
                          
                   
                  
                            <div class="col-md-4">
                                <div class="form-group">
                                    &nbsp;
                                </div>
                            </div>
                        </div>

                                    <asp:TextBox ID="txtNote" runat="server" class="form-control" Rows="3" TextMode="MultiLine" Text="Withdrawal" Visible="false" />
                    
                        <div class="row">
                            <div class="col-md-9">
                                <div class="form-group">
                               <%--     <label for="txtNote">Wallet Balance :</label>--%>
<%--                                    <asp:TextBox ID="txtWalletBalance" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>--%>
                                    <asp:HiddenField ID="hfMainBalance" runat="server" />
                                    <asp:HiddenField ID="hfWalletBalance" runat="server" />
                                    <asp:HiddenField ID="hfCharges" runat="server" />
                                    <asp:HiddenField ID="hfTransferDate" runat="server" />
                                    <asp:HiddenField ID="hfRetailerName" runat="server" />
                                    <asp:HiddenField ID="hfRetailerAddress" runat="server" />
                                </div>
                            </div>
          
                    </div>
                </div>
            </div>
               </div>
                            
                

           


                                <!-- /.box-body -->
                      
                         

                  
</div>


<div class="row">
 
    <div class="col-md-4">

<center> 


</center> 
</div>
<div class="col-md-4"></div>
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

                     
                                       
          <br />
          <br />
      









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

