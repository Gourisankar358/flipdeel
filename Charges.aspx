<%@ Page Title="" Language="C#"  AutoEventWireup="true" CodeBehind="Charges.aspx.cs" Inherits="PHINIX.Admin.Charges" %>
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
                        <h3 class="box-title">Net Banking Charges</h3>
                        <asp:HiddenField ID="hdid" runat="server" />
                    </div>
                    <div class="box-body">

             


                   
                                    <div class="form-group">
                            <label for="txtProductPrice">Password</label>
                                <asp:Label ID="Label5" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
           
                                           <asp:TextBox ID="TextBox1" runat="server"  CssClass="form-control" ></asp:TextBox>

                        </div>
                   

                        <br />  <br />

                                                    <div class="form-group">
                            <label for="txtProductPrice">Type</label>
                                <asp:Label ID="Label7" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
           
                               <asp:DropDownList ID="ddlType" runat="server"  CssClass="form-control" >
                                   <asp:ListItem Text="IMPS" Value="IMPS" />
                                   <asp:ListItem Text="NEFT" Value="NEFT" />
                                                    <asp:ListItem Text="RTGS" Value="RTGS" />
                                   </asp:DropDownList>

                        </div>
                   

                        <br />  <br />

                        <div class="form-group">
                            <label for="txtProductPrice">Amount From(Rs.)</label>
                                <asp:Label ID="Label2" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
             
                                           <asp:TextBox ID="txtAmountFrom" runat="server"  CssClass="form-control" ></asp:TextBox>
                               <asp:HiddenField ID="hfid" runat="server" />
                        <asp:FilteredTextBoxExtender ID="flt" runat="server"  TargetControlID="txtAmountFrom" FilterType="Numbers,Custom" ValidChars="." />
                   
                        </div>
                                 <br />  <br />
                          <div class="form-group">
                            <label for="txtProductPrice">Amount To(Rs.)</label>
                                <asp:Label ID="Label3" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
             
                                           <asp:TextBox ID="txtAmountTo" runat="server"  CssClass="form-control" ></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"  TargetControlID="txtAmountTo" FilterType="Numbers,Custom" ValidChars="." />
                   
                        </div>

                                 <br />  <br />
                                             <div class="form-group">
                            <label for="txtProductPrice">Charges(Rs.)</label>
                                <asp:Label ID="Label4" runat="server" Text="<sup>*</sup>" ForeColor="Red"></asp:Label>
                            <i class="fa fa-time"></i>
             
                                           <asp:TextBox ID="txtCharges" runat="server"  CssClass="form-control" ></asp:TextBox>

                        <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"  TargetControlID="txtCharges" FilterType="Numbers,Custom" ValidChars="." />
                   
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
           <asp:Button ID="btnProductCreate" runat="server" Text="Save"  style="margin:20px;" CssClass="btn btn-primary" ValidationGroup="1" OnClick="btnSubmit_Click" />
<%--          <asp:Button ID="btnUpdate" runat="server" Text="Update" Visible="false" style="margin:20px;" CssClass="btn btn-primary" ValidationGroup="1" OnClick="btnUpdate_Click"  />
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




                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="Id" AllowPaging="True"
                                    OnPageIndexChanging="GridView1_PageIndexChanging" HeaderStyle-HorizontalAlign="Center" CssClass="table table-bordered table-striped"
>
                                    <Columns>
                                                         <asp:TemplateField HeaderText="Edit">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                      <asp:Button ID="btnEdit" runat="server" OnClick="btnedit_click" Text="Edit" CommandArgument='<%#Eval("Id") %>'></asp:Button>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Delete">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                      <asp:Button ID="btnDel" runat="server" OnClick="btndelete_click" Text="Delete" CommandArgument='<%#Eval("Id") %>'></asp:Button>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Serial No">
                                            <ItemTemplate>
                                                <div style="width: 50px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="Label1" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Transfer Type">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("transtype") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                


                                                          <asp:TemplateField HeaderText="Amount From">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblBName" runat="server" Text='<%# Bind("amountfrom") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>



                                                             <asp:TemplateField HeaderText="Amount To">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblAccount" runat="server" Text='<%# Bind("amountto") %>'></asp:Label>
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>


                                        
                                                             <asp:TemplateField HeaderText="Charges">
                                            <ItemTemplate>
                                                <div style="width: 80px; word-wrap: break-word; text-align: center">
                                                    <asp:Label ID="lblAcNo" runat="server" Text='<%# Bind("charges") %>'></asp:Label>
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
