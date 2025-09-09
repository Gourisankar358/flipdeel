<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ProductEdit.aspx.cs" Inherits="purushottamecommerce.Admin.ProductEdit" ValidateRequest="false" %>




<%@ Register Assembly="FreeTextBox" Namespace="FreeTextBoxControls" TagPrefix="FTB" %>
<%@ Register Src="~/Admin/Left.ascx" TagName="left" TagPrefix="uc" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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
Product Entry
        </h1>

    </section>





















   
    <section class="content">
        <form id="form1" runat="server">
           <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

            
<%--                      <div class="form-group col-md-3">
                                        <label for="sel1"> Trending Items ?</label>
                                        <asp:DropDownList ID="ddlTrend" runat="server" class="form-control" >
                                        
                                                        <asp:ListItem Value="Active">Active</asp:ListItem>
                                                            <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>--%>
               <div class="form-group col-md-3">
                                        <label for="sel1"> Menu</label>
                                        <asp:DropDownList ID="ddl_Menu" runat="server" class="form-control" Enabled="false" AutoPostBack="true" OnSelectedIndexChanged="ddl_Menu_Changed" style="width:200px;">
                                        </asp:DropDownList>
                                        <asp:Label ID="lblBatch" runat="server" Visible="false" />
                                    </div>

                                    <div class="form-group col-md-3">
                                        <label for="sel1"> Sub-Menu</label>
                                        <asp:DropDownList ID="ddl_Submenu" runat="server" class="form-control" Enabled="false" AutoPostBack="true" style="width:200px;">
                                        </asp:DropDownList>
                                    </div>

                    <%--                <div class="form-group col-md-3">
                                        <label for="sel1">Product Availability</label>
                                        <asp:DropDownList ID="ddl_Availability" runat="server" class="form-control" AutoPostBack="true">
                                            <asp:ListItem Value="Available">Available</asp:ListItem>
                                            <asp:ListItem Value="Currently Not Available">Currently Not Available</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>--%>
                  <div class="form-group col-md-12">
                                    <label for="">Product Code</label>
                              <span style="color: red;">*</span>
                                    <asp:TextBox ID="txtCode" runat="server" ReadOnly="true" class="form-control"></asp:TextBox>
                                </div>

                        <div class="form-group col-md-12">
                                    <label for="">Product Name</label>
                                    <span style="color: red;">*</span>
                                    <asp:TextBox ID="txt_Product_Name" runat="server" ReadOnly="true" class="form-control"></asp:TextBox>
                                </div>

            

                                <div class="form-group col-md-12">
                                    <label for="">About Product</label>
                                    <asp:TextBox ID="txt_About" runat="server" TextMode="MultiLine" Rows="3" class="form-control"></asp:TextBox>
                                </div>
                             <div class="form-group col-md-6" style="height:200px;overflow-y:auto;">
                      <asp:GridView ID="grid1" runat="server" AutoGenerateColumns="false"  HeaderStyle-BackColor="Red" OnRowDeleting="grdview_menutype_RowDeleting"  HeaderStyle-ForeColor="#ffffff" AllowPaging="False"  style="margin-top:10px;">

              <Columns>





            
                                            
                          <asp:TemplateField HeaderText="Size" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <div style="width:100px; word-wrap: break-word; text-align: center">
                                                    
                                                       <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Visible="false"></asp:Label>
                                              
                                                    <asp:Label ID="lblSize" runat="server" Text='<%# Bind("Size") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                
                                            <asp:TemplateField HeaderStyle-Width="100px" HeaderText="Delete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LKB4" runat="server" class="btn btn-danger" CommandName="Delete" OnClientClick="return confirm('Are you sure want to delete this row ?');">Delete</asp:LinkButton>
                                                </ItemTemplate>

                                                <HeaderStyle Width="100px"></HeaderStyle>

                                            </asp:TemplateField>

                        

              </Columns>

          </asp:GridView>
                            </div>




               <div class="form-group col-md-6" style="height:200px;overflow-y:auto;">
                      <asp:GridView ID="grid2" runat="server" AutoGenerateColumns="false"  HeaderStyle-BackColor="Red" OnRowDeleting="grdview_menutype_RowDeleting2"  HeaderStyle-ForeColor="#ffffff" AllowPaging="False"   style="margin-top:10px;">

              <Columns>





            
                                            
                          <asp:TemplateField HeaderText="Age" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <div style="width:100px; word-wrap: break-word; text-align: center">
                                                    
                                                       <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Visible="false"></asp:Label>
                                              
                                                    <asp:Label ID="lblAge" runat="server" Text='<%# Bind("Age") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                
                                            <asp:TemplateField HeaderStyle-Width="100px" HeaderText="Delete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LKB4" runat="server" class="btn btn-danger" CommandName="Delete" OnClientClick="return confirm('Are you sure want to delete this row ?');">Delete</asp:LinkButton>
                                                </ItemTemplate>

                                                <HeaderStyle Width="100px"></HeaderStyle>

                                            </asp:TemplateField>

                        

              </Columns>

          </asp:GridView>
                            </div>

                           <div class="form-group col-md-6" style="height:200px;overflow-y:auto;">
                      <asp:GridView ID="grid3" runat="server" AutoGenerateColumns="false"  HeaderStyle-BackColor="Red" OnRowDeleting="grdview_menutype_RowDeleting3"  HeaderStyle-ForeColor="#ffffff" AllowPaging="False"   style="margin-top:10px;">

              <Columns>





            
                                            
                          <asp:TemplateField HeaderText="Color" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <div style="width:100px; word-wrap: break-word; text-align: center">
                                                    
                                                       <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Visible="false"></asp:Label>
                                              
                                                    <asp:Label ID="lblColor" runat="server" Text='<%# Bind("Color") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                
                                            <asp:TemplateField HeaderStyle-Width="100px" HeaderText="Delete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="LKB4" runat="server" class="btn btn-danger" CommandName="Delete" OnClientClick="return confirm('Are you sure want to delete this row ?');">Delete</asp:LinkButton>
                                                </ItemTemplate>

                                                <HeaderStyle Width="100px"></HeaderStyle>

                                            </asp:TemplateField>

                        

              </Columns>

          </asp:GridView>
                            </div>


                    <div class="form-group col-md-6" style="height:200px;overflow-y:auto;margin-top:10px;">
               <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="Red" HeaderStyle-ForeColor="#ffffff" AllowPaging="false"  >

                                            <Columns>


                                                                            <asp:BoundField DataField="RowNumber" HeaderText="Row Number" Visible="false"  />
                                             <asp:TemplateField HeaderText="ADD NEW ROW" HeaderStyle-Width="120px">
                                            <ItemTemplate>
                                                <div style="width:120px; word-wrap: break-word; text-align: center">

                                      <asp:Button ID="btnnew" runat="server" Text="Add New Row" CssClass="btn btn-info" OnClick="btn_Click" Style="width:120px;word-wrap:break-word;" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>      
              

                                         

                                                
                                                
                                                <asp:TemplateField HeaderText="Size">
                                                    <ItemTemplate>
                                                        <div style="width: 150px; word-wrap: break-word; text-align: center">
                                                 
                                                            <asp:TextBox ID="txtNo" runat="server" Width="150px" ></asp:TextBox>
                                                             

                                                            
                                                             </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>






                                            </Columns>

                                        </asp:GridView>
                            </div>




                               <div class="form-group col-md-6" style="height:200px;overflow-y:auto;margin-top:10px;">
               <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="Red" HeaderStyle-ForeColor="#ffffff" AllowPaging="false"  >

                                            <Columns>


                                                                            <asp:BoundField DataField="RowNumber" HeaderText="Row Number" Visible="false"  />
                                             <asp:TemplateField HeaderText="ADD NEW ROW" HeaderStyle-Width="120px">
                                            <ItemTemplate>
                                                <div style="width:120px; word-wrap: break-word; text-align: center">

                                      <asp:Button ID="btnnew" runat="server" Text="Add New Row" CssClass="btn btn-info" OnClick="btn_Click2" Style="width:120px;word-wrap:break-word;" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>      
              

                                         

                                                
                                                
                                                <asp:TemplateField HeaderText="Age">
                                                    <ItemTemplate>
                                                        <div style="width: 150px; word-wrap: break-word; text-align: center">
                                                 
                                                            <asp:TextBox ID="txtAge" runat="server" Width="150px"></asp:TextBox>
                                           <asp:FilteredTextBoxExtender ID="fltAge" runat="server" TargetControlID="txtAge" FilterType="Numbers" />

                                                           

                                                            
                                                             </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>






                                            </Columns>

                                        </asp:GridView>
                            </div>


                                                  <div class="form-group col-md-6" style="height:200px;overflow-y:auto;margin-top:10px;">
               <asp:GridView ID="GridView3" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="Red" HeaderStyle-ForeColor="#ffffff" AllowPaging="false"  >

                                            <Columns>


                                                                            <asp:BoundField DataField="RowNumber" HeaderText="Row Number" Visible="false"  />
                                             <asp:TemplateField HeaderText="ADD NEW ROW" HeaderStyle-Width="120px">
                                            <ItemTemplate>
                                                <div style="width:120px; word-wrap: break-word; text-align: center">

                                      <asp:Button ID="btnnew" runat="server" Text="Add New Row" CssClass="btn btn-info" OnClick="btn_Click3" Style="width:120px;word-wrap:break-word;" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>      
              

                                         

                                                
                                                
                                                <asp:TemplateField HeaderText="Color">
                                                    <ItemTemplate>
                                                        <div style="width: 150px; word-wrap: break-word; text-align: center">
                                                 
                                                            <asp:TextBox ID="txtColor" runat="server" Width="150px"></asp:TextBox>
                                                             

                                                            
                                                             </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                        
                                      







                                            </Columns>

                                        </asp:GridView>
                            </div>



                         <div class="form-group col-md-6">
                                    <label for="">Product Weight(in gms)</label>
                             <%--       <span style="color: red;">*</span>--%>
                                    <asp:TextBox ID="txtWeight" runat="server" class="form-control"></asp:TextBox>

                                                      <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtWeight" FilterType="Numbers,Custom" ValidChars="." />

                                </div>





         <%--          <div class="form-group col-md-12">
                                    <label for="">Product Size & Price Entry</label>
                                    <div class="box-body table-responsive" style="overflow-x: auto;">

                                        <asp:GridView ID="GridView2" runat="server" AutoGenerateColumns="False" AllowPaging="True"
                                            OnPageIndexChanging="GridView2_PageIndexChanging" HeaderStyle-HorizontalAlign="Center" CssClass="table table-bordered table-striped">
                                            <Columns>

                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" Visible="false" />
                                                <asp:TemplateField HeaderText="ADD NEW ROW">
                                                    <ItemTemplate>
                                                        <div style="width: 100px; word-wrap: break-word; text-align: center">
                                                            <asp:Button ID="btnnew1" runat="server" Text="Add New Row" CssClass="btn btn-info" OnClick="btn1_Click" />
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Size / Weight">
                                                    <ItemTemplate>
                                                        <div style="width: 150px; word-wrap: break-word;">
                                                            <asp:TextBox ID="txtUnit1" runat="server" Style="width: 150px; height: 30px;" />
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Price (In Rs. Only)">
                                                    <ItemTemplate>
                                                        <div style="width: 150px; word-wrap: break-word;">
                                                            <asp:TextBox ID="txt_Product_Price" runat="server" class="form-control" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Price Without Offer (In Rs. Only)">
                                                    <ItemTemplate>
                                                        <div style="width: 150px; word-wrap: break-word;">
                                                            <asp:TextBox ID="txt_Product_Without_Offer" runat="server" class="form-control" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataTemplate>
                                                <asp:Label ID="Label5" runat="server" BackColor="#FFCC66" BorderColor="#CC6600" BorderStyle="Solid" Font-Bold="True" Font-Size="Large" ForeColor="Red" Text="Sorry No Record Found"></asp:Label>
                                            </EmptyDataTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <PagerSettings FirstPageText="First" LastPageText="Last" NextPageText="Next" PreviousPageText="Previous" Position="TopAndBottom" />
                                            <PagerStyle HorizontalAlign="Right" />
                                        </asp:GridView>

                                    </div>

                                </div>--%>

                <div class="form-group col-md-6">
                                    <label for="">MRP</label>
                            <span style="color: red;">*</span>
                                    <asp:TextBox ID="txtMrp" runat="server" class="form-control" ></asp:TextBox>
                                         <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtMrp" FilterType="Numbers,Custom" ValidChars="." />

                                </div>


                <div class="form-group col-md-6">
                                    <label for="">Selling Price</label>
                            <span style="color: red;">*</span>
                                    <asp:TextBox ID="txtPrice" runat="server" class="form-control" ></asp:TextBox>
                         <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtPrice" FilterType="Numbers,Custom" ValidChars="." />
                                </div>

               <div class="form-group col-md-6">
                                    <label for="">GST(%)</label>
                           <span style="color: red;">*</span>
                                    <asp:TextBox ID="txt_GST" runat="server" class="form-control" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                </div>

<%--                                <div class="form-group col-md-6">
                                    <label for="">SGST</label>
                                    <asp:TextBox ID="txt_SGST" runat="server" class="form-control" onkeypress="return isNumberKey(event)"></asp:TextBox>
                                </div>--%>


<%--                                <div class="form-group col-md-6">
                                    <label for="">CGST</label>
                                    <asp:TextBox ID="txt_CGST" runat="server" class="form-control" ></asp:TextBox>
                                                             <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender72" runat="server" TargetControlID="txt_CGST" FilterType="Numbers,Custom" ValidChars="." />
                                </div>

                                <div class="form-group col-md-6">
                                    <label for="">SGST</label>
                                    <asp:TextBox ID="txt_SGST" runat="server" class="form-control" ></asp:TextBox>
                                                             <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txt_SGST" FilterType="Numbers,Custom" ValidChars="." />

                                </div>--%>

                                <%--<div class="form-group col-md-12">
                                    <label for=""><b>Images should be below mentioned size</b><br /> Height: 540 px, Width: 414 px, Resolution: 72 dpi</label>                                  
                                </div>--%>

              
                                <%--<div class="form-group col-md-3">
                                    <label for="">Image 2</label>
                                    <span style="color: red;">*</span>
                                    <asp:FileUpload ID="Upload2" runat="server" class="form-control" /><br />
                                    <b>Dimention: 540 x 414 px, Resolution: 72 dpi</b>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="">Image 3</label>
                                    <span style="color: red;">*</span>
                                    <asp:FileUpload ID="Upload3" runat="server" class="form-control" /><br />
                                    <b>Dimention: 540 x 414 px, Resolution: 72 dpi</b>
                                </div>
                                <div class="form-group col-md-3">
                                    <label for="">Image 4</label>
                                    <span style="color: red;">*</span>
                                    <asp:FileUpload ID="Upload4" runat="server" class="form-control" /><br />
                                    <b>Dimention: 540 x 414 px, Resolution: 72 dpi</b>
                                </div>--%>
                               <%-- 
                                  <div class="form-group col-md-6">
                                    <label for="">Opening Stock</label>
                                                                    <span style="color: red;">*</span>
                                    <asp:TextBox ID="txtStock" runat="server" class="form-control" ></asp:TextBox>
                                                                       <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtStock" FilterType="Numbers,Custom" ValidChars="."/>
                                      
                                       </div>--%>

 

            



              <div class="form-group col-md-6">
                                    <label for="">Upload 1st Image(Image size should be 295px X 246px) </label>
                                    <span style="color: red;">*</span>
                                    <asp:FileUpload ID="Upload" runat="server" class="form-control" /> 
                                  


                                </div>


                              <div class="form-group col-md-6">
                                    <label for="">Upload 2nd Image(Image size should be 295px X 246px) </label>
                            
                                    <asp:FileUpload ID="Upload2" runat="server" class="form-control" /> 


                                  </div>



                        <div class="form-group col-md-6">
                                    <label for="">Upload 3rd Image(Image size should be 295px X 246px) </label>
                      
                                    <asp:FileUpload ID="Upload3" runat="server" class="form-control" /> 

          
                                  </div>
            


                   <div class="form-group col-md-6">
                                    <label for="">Upload 4th Image(Image size should be 295px X 246px) </label>
                      
                                    <asp:FileUpload ID="Upload4" runat="server" class="form-control" /> 

          
                                  </div>
            




            
              <div class="form-group col-md-6">
                                    <label for="">Upload 5th Image(Image size should be 295px X 246px) </label>
                      
                                    <asp:FileUpload ID="Upload5" runat="server" class="form-control" /> 

          
                                  </div>
            


            


              <div class="form-group col-md-6">
                                    <label for="">Upload 6th Image(Image size should be 295px X 246px) </label>
                      
                                    <asp:FileUpload ID="Upload6" runat="server" class="form-control" /> 

          
                                  </div>
            




            
              <div class="form-group col-md-6">
                                    <label for="">Upload 7th Image(Image size should be 295px X 246px) </label>
                      
                                    <asp:FileUpload ID="Upload7" runat="server" class="form-control" /> 

          
                                  </div>
            

                    
              <div class="form-group col-md-6">
                                    <label for="">Upload 8th Image(Image size should be 295px X 246px) </label>
                      
                                    <asp:FileUpload ID="Upload8" runat="server" class="form-control" /> 

          
                                  </div>
            










                    <div class="form-group col-md-6">
                                    <label for="">Home Page Categories</label>
                                                              
                          <br />
                                   <asp:CheckBox ID="chk1" runat="server" />Best Seller
                                                           
                        <br />
                        
                                   <asp:CheckBox ID="chk2" runat="server" />Most Discount % Deals
                                                           
                        <br />
                                         <asp:CheckBox ID="chk3" runat="server" />Top Deals
                                                           
                        <br />
                                         <asp:CheckBox ID="chk4" runat="server" />Recently Viewed
                                                           
                        <br />

                        <%--<asp:Repeater ID="rptsec" runat="server">
                            <ItemTemplate>
                                    <br />
                                <asp:CheckBox ID="chk" runat="server" />
                                <asp:Label ID="lblCat" runat="server" Text='<%#Eval("catname") %>' />
                            

                            </ItemTemplate>
                        </asp:Repeater>--%>

             </div>


                                   <div class="form-group col-md-6">
                                    <label for="">Availability </label>
                      
                                    <asp:DropDownList ID="ddlAvail" runat="server" class="form-control" > 
                                        <asp:ListItem Text="AVAILABLE" Value="AVAILABLE" />
                                          <asp:ListItem Text="UNAVAILABLE" Value="UNAVAILABLE" />


          
                                 </asp:DropDownList>
                                 

                                                                                                 <br />






              <asp:Button ID="btnSubmit" runat="server" class="btn btn-primary btn-lg active" role="button" aria-pressed="true" Text="Update" style="background: red;" OnClick="Submit_Click"/>

  
                        
                        
                              </div>


</div>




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

