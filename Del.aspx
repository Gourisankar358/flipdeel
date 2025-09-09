<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Del.aspx.cs" Inherits="purushottamecommerce.Del" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <main>

    
<div class="content_1">
	<div class="container">


        <asp:Label ID="lblBatch" runat="server" Visible="false" />


        <asp:UpdatePanel ID="up1" runat="server">
            <ContentTemplate>



   


    <div class="row">
    	<div class="col-md-8">
        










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

 
 </div>
 </div>
 
 
 
 
 <div class="clearfix"></div>
 
 
 
 
 
        
        
        
        
        </div>
        
        
        
        
        
		<div class="col-9">
			
			<h5 style="font-size: 15px; font-weight:bold; margin-bottom:10px;width:100%;word-wrap:break-word;"><asp:Label ID="lblName" runat="server" Text='<%#Eval("proname") %>' /></h5>
            
       
            
       
<p>Seller:<asp:Label ID="lblSeller" runat="server" Text='<%#Eval("opname") %>'/>

    
    <asp:Label ID="lblPr" runat="server" Text='<%#Eval("productid") %>' Visible="false"/>

    <asp:Label ID="lblOpId" runat="server" Text='<%#Eval("operatorid") %>' Visible="false"/>

    <asp:Label ID="lblGst" runat="server" Text='<%#Eval("Gst") %>' Visible="false"/>

</p>

<p>Color:<asp:Label ID="lblColor" runat="server" Text='<%#Eval("color") %>'/></p>
<p>Size:<asp:Label ID="lblSize2" runat="server" Text='<%#Eval("size") %>'/></p>
            <p>Age:<asp:Label ID="lblAge" runat="server" Text='<%#Eval("age") %>'/></p>
<p>   
    Delivery Date:
   <asp:Label ID="lblDate" runat="server" Text='<%#Eval("deldate","{0:dd-MMM-yyyy}") %>'/> 
    </p>
      
			<p>Quantity:<asp:Label ID="lblSize" runat="server" Text='<%#Eval("Quantity") %>'/></p> 
    
    
        <p>
    Per Qty Price:<asp:Label ID="lblPrice" runat="server" Text='<%#Eval("price") %>'/></p>
    
    
<%--    <asp:Label ID="lblMrp" runat="server" Font-Strikeout="true"  Text='<%#Eval("mrp") %>'/>--%>
    
    

    
    
    
 

 
    <p>Total Price:<asp:Label ID="Label1" runat="server" Text='<%#Eval("tprice") %>'/></p>
 
 

<div class="clearfix"></div>




<a href="invoice/index.aspx?orderid=<%#Eval("orderid") %>" target="_blank">

    PRINT INVOICE

</a>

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
        










</div>


	</div>





                 </ContentTemplate>
        </asp:UpdatePanel>






       </div>


        
        
        </div>
    

















    </div>



</div>





    <br />





        <br />

        </main>

</asp:Content>
