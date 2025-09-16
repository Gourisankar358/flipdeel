<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="purushottamecommerce.Admin.Invoice.index" %>





<!DOCTYPE html>
<html lang="en">
<head>
  <title>FLIPDEEL</title>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <link rel="stylesheet" href="css/bootstrap.min.css">
  <script src="js/jquery.min.js"></script>
  <script src="js/popper.min.js"></script>
  <script src="js/bootstrap.min.js"></script>
  <link href="css/style.css" rel="stylesheet">
   <script type="text/javascript">
       function printpage() {
           //Get the print button and put it into a variable
           var printButton = document.getElementById("printpagebutton");
           //Set the print button visibility to 'hidden' 
           printButton.style.visibility = 'hidden';
           //Print the page content
           window.print()
           //Set the print button to 'visible' again 
           //[Delete this line if you want it to stay hidden after printing]
           printButton.style.visibility = 'visible';
       }
    </script>
</head>
<body>


  <div class="top-header">

    <h2>INVOICE</h2>

  </div>


  <div class="info">
    <div class="container">
      <div class="row">
        <div class="col-4">
               <img src="../../images/logo4.png" class="img-fluid" style="width:170px;">
        </div>
     
           <div class="col-8">
           <h4>FLIPDEEL</h4>

               </div>
      </div>
        <br />

           <div class="row">
                 <div class="col-4">

   <p>Order Id:<asp:Label ID="lblOrder" runat="server" /></p>
       <p>Invoice No:<asp:Label ID="lblInv" runat="server" /></p>
       <p>Date:<asp:Label ID="lblDate" runat="server" /></p>
       <p> Name:<asp:Label ID="lblName" runat="server" /></p>
       <p> Address:<asp:Label ID="lblAddress" runat="server" /></p>
   </div>

           <div class="col-8" >
         
          <p style="float:right;">Address:BAIJU HOUSE<br />261/6 PRINCE ANWAR SHAH ROAD<br />LP-50/1/3<br />KOLKATA-700033</p>


          


        </div>


   </div>




    </div>


  </div>

<div class="amount">
  <div class="container">
                                                                                        
  
  <div class="table-responsive" >
    <table class="table table-bordered">
      <thead>
        <tr>
          <th>Sr No.</th>
          <th>Product Name</th>
  <%--  <th>Color</th>--%>
      <th>Size</th>
    <th>Age</th>
       <th>Seller</th>

          <th>Quantity</th>
                    <th>Total MRP</th>
                <th>Disc. Amount</th>


                  <th>Product Price</th>

               <th>GST Amount</th>
                    <th>Total Price</th>

        </tr>
      </thead>
      <tbody>

          <asp:Repeater ID="rpt" runat="server">

              <ItemTemplate>

                       <tr>
          <td><%#Container.ItemIndex+1 %></td>
          <td >
              
              <div style="width:100px;word-wrap:break-word;">
              <%# Eval("proname") %>

                  <asp:Panel ID="pnlColor" runat="server">


              
                  (
            <asp:Label ID="lblColor" runat="server" Text=' <%# Eval("color") %>'  />
                  )

                      </asp:Panel>
                  
              </div>
          </td>
  <%--     <td>
                  <div style="width:80px;word-wrap:break-word;"> 
           <%# Eval("color") %>
                
                </div>
           </td>--%>
                           <td>
            <div style="width:80px;word-wrap:break-word;"> 
           <%# Eval("size") %>
                
                </div>
                </td>
     <td><%# Eval("age") %></td>

          <td><%# Eval("opname") %></td>
<asp:Label ID="Label8"    runat="server" Text='<%# Eval("gst") %>' Visible="false"/>

         </td>

          <td>
                 <div style="width:60px;word-wrap:break-word;"> 
              <asp:Label ID="Label1"    runat="server" Text='<%# Eval("Quantity") %>'/>
</div>

          </td>
                 <td>
                     
                        <div style="width:60px;word-wrap:break-word;"> 
                     <%# Eval("mrp") %>
                            
                            </div>
                            </td>


   <td>
          <div style="width:60px;word-wrap:break-word;"> 
       <%# Eval("disc2") %>


              </div>
   </td>



       <td>
              <div style="width:60px;word-wrap:break-word;"> 
    <asp:Label ID="Label7"    runat="server"  />
</div>
</td>


    <td>

           <div style="width:60px;word-wrap:break-word;"> 
           <asp:Label ID="Label3"    runat="server"  />   
      
               </div>

          </td>
   <td>
     <div style="width:60px;word-wrap:break-word;"> 
         <asp:Label ID="Label5"    runat="server" Text='<%# Eval("productid") %>' Visible="false"  />  

        <asp:Label ID="Label2"    runat="server" Text='<%# Eval("tPrice") %>'  /> 
      
         </div>

          </td>

          
        </tr>
      
              </ItemTemplate>

          </asp:Repeater>

   



      </tbody>

    </table>

  </div>

 

 
</div>

    <h5>
Grand Total Price:Rs.<asp:Label ID="lblTotal" runat="server" /></h5>
</div>


<div class="print text-center">
  <div class="container">
<button type="button" id="printpagebutton" class="btn btn-success" style="background: #227719;" onclick="printpage()">Print</button>

  </div>

</div>




</body>
</html>
