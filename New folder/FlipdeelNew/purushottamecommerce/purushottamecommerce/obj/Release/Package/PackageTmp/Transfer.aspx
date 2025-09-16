<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="Transfer.aspx.cs" Inherits="FeatureFinix.Admin.Transfer" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<head>

        <style type="text/css">
        #gap {
            height: 48px;
        }
        @media (max-width:480px) {
            #gap {
                height: 0px;
            }
        }
        @media (max-width:640px) {
            #gap {
                height: 0px;
            }
        }
        @media (max-width:768px) {
            #gap {
                height: 0px;
            }
        }
    </style>
    <link href="../AjaxCalenderThemesCss/black.css" rel="stylesheet" type="text/css" />
    <link href="../AjaxCalenderThemesCss/orange.css" rel="stylesheet" type="text/css" />
    <link href="../AjaxCalenderThemesCss/red.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
          <asp:ScriptManager ID="ScriptManager1" runat="server"/>
        <section class="content">

            <asp:HiddenField ID="hfMainBalance" runat="server" />


            <span style="font-weight:bold;font-size:20px;">

                       Your balance in  Account:<asp:Label ID="lblBalance" runat="server" />

            </span>


              <div class="row">
            <div class="col-md-6">
                <div class="box box-primary">
                    <div class="box-header">
                        <h3 class="box-title">Transfer Amount to Emirates Admin</h3>
                        <asp:HiddenField ID="hdid" runat="server" />
                    </div>
                    <div class="box-body">

             

                        
                        <div class="form-group">
                            <label for="txtProductPrice">Password</label>
                                <asp:Label ID="Label3" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
           
                                           <asp:TextBox ID="TextBox1" runat="server"  CssClass="form-control" ></asp:TextBox>

                        </div>
                   

                        <br />  <br />
                            

                        <div class="form-group">
                            <label for="txtProductPrice">Amount</label>
                                <asp:Label ID="Label2" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
             <asp:Label ID="lblBatch" runat="server" Visible="false" />
                                           <asp:TextBox ID="txt1" runat="server"  CssClass="form-control" ></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="flt" runat="server"  TargetControlID="txt1" FilterType="Numbers,Custom" ValidChars="." />
                   
                        </div>

                                          <br />  <br />
                             
                        <div class="form-group">
                            <label for="txtProductPrice">Bank Name</label>
              
                            <i class="fa fa-time"></i>
           
                                           <asp:TextBox ID="txtBName" runat="server"  CssClass="form-control" ></asp:TextBox>

                        </div>
                                <br />  <br />
                            
                        
                        <div class="form-group">
                            <label for="txtProductPrice">Account Holder Name</label>
                           
                            <i class="fa fa-time"></i>
           
                                           <asp:TextBox ID="txtAcname" runat="server"  CssClass="form-control" ></asp:TextBox>

                        </div>
                                <br />  <br />
                            


                               
                        
                        <div class="form-group">
                            <label for="txtProductPrice">Account No</label>
                        
                            <i class="fa fa-time"></i>
           
                                           <asp:TextBox ID="txtAcNo" runat="server"  CssClass="form-control" ></asp:TextBox>

                        </div>


                                <br />  <br />
                            
                                             
                        <div class="form-group">
                            <label for="txtProductPrice">Transaction No</label>
              
                            <i class="fa fa-time"></i>
           
                                           <asp:TextBox ID="txtTran" runat="server"  CssClass="form-control" ></asp:TextBox>

                        </div>
                                      
             











<%--                         <div class="form-group">
                            <label for="txtProductPrice">B.V Value</label>
                            <asp:Label ID="Label6" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <ContentTemplate>
                                    <asp:TextBox ID="txt_bvvalue" runat="server" CssClass="form-control"></asp:TextBox>

                                </ContentTemplate>
                            </asp:UpdatePanel>
                   
                        </div>--%>

                    </div>
                </div>
            </div>
               </div>
            
        <div class="box-footer">
           <asp:Button ID="btnProductCreate" runat="server" Text="Save"  style="margin:20px;" CssClass="btn btn-primary" ValidationGroup="1" OnClick="btnProductCreate_Click" />
<%--          <asp:Button ID="btnUpdate" runat="server" Text="Update" Visible="false" style="margin:20px;" CssClass="btn btn-primary" ValidationGroup="1" OnClick="btnUpdate_Click"  />--%>
<%--           <asp:Button ID="btnexit" runat="server" Text="Reset" style="margin:20px;" CssClass="btn btn-primary"  OnClick="btnexit_Click" />--%>
        </div>
     
        <div class="row">
            <div class="col-md-12">
                <div class="box box-danger">
                    <div class="box-header" style="text-align: center">
                        <h3 class="box-title text_p"></h3>
                    </div>
                    <div class="box-body table-responsive" style="overflow-x:auto;">
<%--                        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                            <ContentTemplate>--%>
                                <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" AllowPaging="True"
                                    OnPageIndexChanging="GridView1_PageIndexChanging" HeaderStyle-HorizontalAlign="Center" CssClass="table table-bordered table-striped"
                                    OnRowCancelingEdit="GridView1_RowCancelingEdit" OnRowDeleting="GridView1_RowDeleting" OnRowEditing="GridView1_RowEditing"
                                    OnRowUpdating="GridView1_RowUpdating">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Serial No">
                                            <ItemTemplate>
                                                <div style="width: 50px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Amount">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("Amount") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                                          <asp:TemplateField HeaderText="Date">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblDate" runat="server" Text='<%# Bind("Date","{0:dd-MMM-yyyy}") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                         



                                                          <asp:TemplateField HeaderText="Bank Name">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblBName" runat="server" Text='<%# Bind("bankname") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                                             <asp:TemplateField HeaderText="Account Holder Name">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblAccount" runat="server" Text='<%# Bind("acname") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        
                                                             <asp:TemplateField HeaderText="Account No">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblAcNo" runat="server" Text='<%# Bind("acno") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        
                                        
                                                             <asp:TemplateField HeaderText="Transaction No">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblTranNo" runat="server" Text='<%# Bind("tranno") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                           

<%--                                   <asp:TemplateField HeaderText="Edit">
                                            <ItemTemplate>
                                                <div style="width: 150px; word-wrap: break-word; text-align: center">
       <asp:ImageButton ID="ImageButton3" runat="server" CommandName="Update" ImageUrl="~/Admin/images/edit.png" Width="60px" Height="55px" OnClientClick="return confirm('Are you sure you want to edit?')" ToolTip="Edit Movie"></asp:ImageButton>

                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                                      

                        


                                    </Columns>
                                    <EmptyDataTemplate>
                                        <asp:Label ID="Label5" runat="server" BackColor="#FFCC66" BorderColor="#CC6600" BorderStyle="Solid" Font-Bold="True" Font-Size="Large" ForeColor="Red" Text="Sorry No Record Found"></asp:Label>
                                    </EmptyDataTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <PagerSettings FirstPageText="First" LastPageText="Last" NextPageText="Next" PreviousPageText="Previous" />
                                </asp:GridView>
<%--                            </ContentTemplate>
                        </asp:UpdatePanel>--%>
                    </div>
                </div>
            </div>
        </div>



            </section>
        </form>
</body>
