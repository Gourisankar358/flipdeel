<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="List.aspx.cs" Inherits="PHINIX.Admin.List" %>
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
 
        <%--<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>--%>
        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ShowSummary="False" ValidationGroup="1" />
        <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="True" ShowSummary="False" ValidationGroup="2" />
        <%--<asp:Button ID="Button1" runat="server" Text="Button" Visible="False" OnClick="Button1_Click" />--%>
        <div class="row">
            <div class="col-md-6">
                <div class="box box-primary">
                    <div class="box-header">
                        <h3 class="box-title">Payment</h3>
                        <asp:HiddenField ID="hdid" runat="server" />
                    </div>
                    <div class="box-body">

             

                        <asp:Label ID="lblBatch" runat="server" Visible="false" />
                   
                                    <div class="form-group">
                            <label for="txtProductPrice">Password</label>
                                <asp:Label ID="Label5" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
           
                                           <asp:TextBox ID="TextBox1" runat="server"  CssClass="form-control" ></asp:TextBox>

                        </div>
                   

                        <br />  <br />

                                                   


                    </div>
                </div>
            </div>
               </div>
            
        <div class="box-footer">


            <table>
                <tr>

          <td>
            
           <asp:Button ID="Button4" runat="server" Text="Export to Excel"  style="margin:20px;" CssClass="btn btn-primary" OnClick="btn_Export_Click" />




          <td>
            



           <asp:Button ID="btnProductCreate" runat="server" Text="Pay"  style="margin:20px;" CssClass="btn btn-primary" ValidationGroup="1" OnClick="btnSubmit_Click" />
     
              
          <td>
            
              
           <asp:Button ID="Button3" runat="server" Text="Reject"  style="margin:20px;" CssClass="btn btn-primary" OnClick="Button3_Click"  />
     
              
               </td>  
</tr>
        
                
                
                <tr>


<td>
        
    
    
              <asp:Button ID="Button1" runat="server" Text="Check All"  style="margin:20px;" CssClass="btn btn-primary" OnClick="Button1_Click" />


<td>
        
    
    
      <asp:Button ID="Button2" runat="server" Text="Uncheck All"  style="margin:20px;" CssClass="btn btn-primary" OnClick="Button1_Click2" />



          </tr>
            </table>
       <span Style="font-weight:bold;font-size:20px;">Total Paid Charges:<asp:Label ID="Label2" runat="server" /></span>
         <br />

    <span Style="font-weight:bold;font-size:20px;">Total Charges:<asp:Label ID="lblTotal" runat="server" /></span>
    
    <%--  <asp:Button ID="btnUpdate" runat="server" Text="Update" Visible="false" style="margin:20px;" CssClass="btn btn-primary" ValidationGroup="1" OnClick="btnUpdate_Click"  />
           <asp:Button ID="btnexit" runat="server" Text="Reset" style="margin:20px;" CssClass="btn btn-primary"  OnClick="btnexit_Click" />--%>
        </div>
          <div class="row">
                        <div class="col-md-12">
                            <br />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="box-body table-responsive">
                                <table class="table table-bordered" >




                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" AllowPaging="false"
                                    OnPageIndexChanging="GridView1_PageIndexChanging" HeaderStyle-HorizontalAlign="Center" CssClass="table table-bordered table-striped" 
>
                                    <Columns>
                                                         <asp:TemplateField HeaderText="Select">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                     <asp:CheckBox ID="chk" runat="server" AutoPostBack="true" OnCheckedChanged="chk_change" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <%--       <asp:TemplateField HeaderText="Pay">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                      <asp:Button ID="btnDel" runat="server" OnClick="btndelete_click" Text="Delete" CommandArgument='<%#Eval("Id") %>'></asp:Button>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>

                                        <asp:TemplateField HeaderText="Serial No">
                                            <ItemTemplate>
                                                <div style="width: 50px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                                                                <asp:TemplateField HeaderText="Mode">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblMode" runat="server" Text='<%# Bind("Mode") %>'></asp:Label>
                                               
                                                    
                                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("id") %>' Visible="false"></asp:Label>
                                                                                                       <asp:Label ID="Label2" runat="server" Text='<%# Bind("batchid") %>' Visible="false"></asp:Label>
                                                    
                                                      </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                                     <asp:TemplateField HeaderText="Withdraw Amount(Rs.)">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">


                                                    <asp:Label ID="lblRs" runat="server" Text='<%# Bind("amount") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                                                                          <asp:TemplateField HeaderText="Charges(Rs)" >
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblCharges" runat="server" Text='<%# Bind("Charges") %>'></asp:Label>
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
                                    <EmptyDataTemplate>
                                        <asp:Label ID="Label5" runat="server" BackColor="#FFCC66" BorderColor="#CC6600" BorderStyle="Solid" Font-Bold="True" Font-Size="Large" ForeColor="Red" Text="Sorry No Record Found"></asp:Label>
                                    </EmptyDataTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <PagerSettings FirstPageText="First" LastPageText="Last" NextPageText="Next" PreviousPageText="Previous" />
                                </asp:GridView>






















                                </table>
                            </div>
                        </div>
                    </div>
    </form>
    </section>
  
</body>
