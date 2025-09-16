<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" Async="true" CodeBehind="Cart.aspx.cs" Inherits="purushottamecommerce.Cart" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">



</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>

                <asp:Label ID="lblBatch" runat="server" Visible="false" />
        <div class="content_1">
	<div class="container">

<%--        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>--%>



   



    <div class="row">
    	<div class="col-md-8">
        
        <div class="address" style="background:#ffffff; padding:10px; border-radius:10px; margin-top:10px; margin-bottom:10px;">
            
            	<div class="row">
                <div class="col-8"  style="width:100%;word-wrap:break-word;">
               <div style="margin-top: 10px;">Deliver to: 
                   
                       <asp:Label ID="lblAddress" runat="server" style="width:100%;" Height="60px" />

                   <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" style="width:100%;" TextMode="MultiLine" Visible="false"/>

                   <br />  
                         
<asp:Label ID="lblName2" runat="server" Visible="false" />
<asp:Label ID="lblEmail" runat="server" Visible="false" />
Pin Code: 
                   
                   
          <asp:Label ID="lblPin" runat="server"  Width="80px" Height="40px"/>         
                   
                   <asp:TextBox ID="txtPin" runat="server" MaxLength="6"  Width="80px" Visible="false" />
                   <asp:FilteredTextBoxExtender ID="fltPin" runat="server" TargetControlID="txtPin" FilterType="Numbers" />



                   <br />  
                         
Landmark: 
                   
                   
          <asp:Label ID="lblLand" runat="server"  Height="40px"/>         
                   
                   <asp:TextBox ID="txtLand" runat="server" CssClass="form-control" style="width:100%;"  Visible="false" />
                 


                                    <br />  

City: 
                   
                   
          <asp:Label ID="lblCity" runat="server"  Height="40px"        
                   />
                 

                         
                   <asp:TextBox ID="txtCity" runat="server" Visible="false" CssClass="form-control" style="width:100%;" />
                 

                                    <br />  
                         


State: 
                   
                   
          <asp:Label ID="lblState" runat="server" Height="40px"/>         
                   
                   <asp:TextBox ID="txtState" runat="server" Visible="false" CssClass="form-control" style="width:100%;" />
                 





               </div>
               </div>
               
               <div class="col-4 text-right">
               <button id="Button1" type="button" class="btn btn-primary" runat="server" onserverclick="change_click"  style="border-radius:10px;">Change </button>
               
               </div>
               </div>
              
            
            
            
            
            
            
             </div>










            <asp:Repeater ID="rpt" runat="server">

                <ItemTemplate>






        
         <div class="credit" style="box-shadow: rgba(0, 0, 0, 0.1) 0px 10px 15px -3px, rgba(0, 0, 0, 0.05) 0px 4px 6px -2px; box-shadow: rgba(0, 0, 0, 0.1) 0px 10px 15px -3px, rgba(0, 0, 0, 0.05) 0px 4px 6px -2px; padding-bottom: 15px;">
	
<h4 style="font-size: 16px; font-weight: bold; margin-top: 20px; margin-bottom: 20px;"></h4>


<div class="option">
	<div class="row">
		<div class="col-3"><img src='<%#"../Admin/ProductPhoto/"+ Eval("prophoto1") %>' class="img-fluid">
        <div class="clearfix"></div>
        <div class="qtn">
 
 <div>
 <div class="form-group">
  <label for="usr" style="font-size:15px;">Quantity:</label>
<asp:TextBox type="text" class="form-control" id="txtQty" runat="server" Text='<%#Eval("quantity") %>' AutoPostBack="true" OnTextChanged="txt_change" />

                        <asp:FilteredTextBoxExtender ID="fltQty" runat="server" TargetControlID="txtQty" FilterType="Numbers,Custom" ValidChars="." />



</div>
 
 </div>
 </div>
 
 
 
 
 <div class="clearfix"></div>
 
 
 
 
 
        
        
        
        
        </div>
        
        
        
        
        
		<div class="col-9">
			
			<h5 style="font-size: 15px; font-weight:bold; margin-bottom:10px;width:100%;word-wrap:break-word;"><asp:Label ID="lblName" runat="server" Text='<%#Eval("product_name") %>' /></h5>
            
       
            <asp:Label ID="lblId" runat="server" Text='<%#Eval("id2") %>' Visible="false"/>
            		<p>Color:<asp:Label ID="lblColor" runat="server" Text='<%#Eval("color2") %>'/></p>
			<p>Size:<asp:Label ID="lblSize" runat="server" Text='<%#Eval("size2") %>'/></p>

            		<p>Age:<asp:Label ID="Label32" runat="server" Text='<%#Eval("Age2") %>'/></p>

<p>Seller:<asp:Label ID="lblSeller" runat="server" Text='<%#Eval("opname") %>'/>

    
    <asp:Label ID="lblPr" runat="server" Text='<%#Eval("productid") %>' Visible="false"/>

    <asp:Label ID="lblOpId" runat="server" Text='<%#Eval("operatorid") %>' Visible="false"/>

    <asp:Label ID="lblGst" runat="server" Text='<%#Eval("Gst") %>' Visible="false"/>

</p>
<p>Per Qty Price:<asp:Label ID="lblPrice" runat="server" Text='<%#Eval("price") %>'/>&nbsp; 
    
    
    <asp:Label ID="lblMrp" runat="server" Font-Strikeout="true"  Text='<%#Eval("mrp") %>'/>
    
    

    
    
    
    <br>
<%-- Or Pay ₹1,845 +  150</p>
 --%>
 
 
    <p>Total Price:<asp:Label ID="Label1" runat="server" Text='<%#Eval("price2") %>'/></p>
 
 

<div class="clearfix"></div>



<%--<a href="" style="color:#000000;">SAVE FOR LATER</a> &nbsp;&nbsp;&nbsp;&nbsp;--%>

    <asp:LinkButton ID="lnk" runat="server" OnClick="lnk_click" CommandArgument='<%#Eval("id2") %>'>
    REMOVE

    </asp:LinkButton>

<br>


		</div>

























	</div>
	</div>
    </div>
    





            
                </ItemTemplate>
            </asp:Repeater>




    <div class="clearfix"></div>
    
  

    </div>
        
        
        
        
        <div class="col-md-4">
        
       <div class="price-details" style="box-shadow: rgba(99, 99, 99, 0.2) 0px 2px 8px 0px;margin-top:10px;">

<h3 style="color:#919191; font-size:18px;">PRICE DETAILS</h3>
<hr>

<div class="row no-gutters">
	<div class="col-8">
    <p>Total Items</p>

 <hr />
    <p>Total Amount</p>
 <hr />
    
    </div>
    
    <div class="col-4 text-right">
    <p><asp:Label ID="lblT1" runat="server" /></p>
         <hr />
    <p>   <p>Rs.<asp:Label ID="lblT2" runat="server" /></p>
        <p>
        </p>
        <hr />
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
        <p>
        </p>
</p>
    
    
    </div>

</div>



</div>












<p style="font-size:12px; margin-top:20px; color:#878787;;"><span><img src="images/shield.png">&nbsp;Safe and Secure Payments.Easy returns.100% Authentic products.</span></p>

               <br />
<div class="place-order">
    Payment Mode:
    
    <asp:DropDownList ID="ddlMode" runat="server" >
        <asp:ListItem Text="Cash on Delivery" Value="1"></asp:ListItem>

               <asp:ListItem Text="Online" Value="2"></asp:ListItem>


        </asp:DropDownList>

    </div>

            <br />
<div class="place-order">
    <button id="Button2" type="button" class="btn btn-primary btn-block" runat="server" onserverclick="bt_click" style="background: #fb641b;
    box-shadow: 0 1px 2px 0 rgb(0 0 0 / 20%);
    border: none;
    color: #fff;">PLACE ORDER</button>
    
    </div>
</div>


	</div>




<%--
                 </ContentTemplate>
        </asp:UpdatePanel>--%>






       </div>


        
        
        </div>

    </main>


</asp:Content>
