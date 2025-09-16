<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RepInvoice.aspx.cs" Inherits="purushottamecommerce.SeniorCommander.Invoice.RepInvoice" %>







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
           //var Button1 = document.getElementById("Button1");
           //Set the print button visibility to 'hidden' 
           printButton.style.visibility = 'hidden';
           //Button1.style.visibility = 'hidden';
           //Print the page content
           window.print()
           //Set the print button to 'visible' again 
           //[Delete this line if you want it to stay hidden after printing]
           printButton.style.visibility = 'visible';
           //Button1.style.visibility = 'visible';


       }

       //function back() {

       //    window.location.href = '../index.aspx';

       //}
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
               <img src="../../images/logo.png" class="img-fluid" style="width:170px;">
        </div>
     
           <div class="col-8">
           <h4>FLIPDEEL</h4>

               </div>
      </div>
        <br />

           <div class="row">
                 <div class="col-4">


       <p>Invoice No:<asp:Label ID="lblInv" runat="server" /></p>
       <p>Date:<asp:Label ID="lblDate" runat="server" /></p>
       <p>Member Name:<asp:Label ID="lblName" runat="server" /></p>
       <p>Member Address:<asp:Label ID="lblAddress" runat="server" /></p>
   </div>

           <div class="col-8" >
         
          <p style="float:right;">Address:Thakur Anukul Chandra<br /> Satsang Mission Sadhanpith<br />Naba-Himaitpur,Krishnapur,<br />Nalhati,Birbhum,Pin-731237</p>


          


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
          <th>Size</th>

                 <th>Weight(in gms)</th>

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
          <td><%# Eval("productname") %></td>
          <td><%# Eval("size") %></td>
         <td><asp:Label ID="Label4"    runat="server" Text='<%# Eval("weight") %>'/></td>

          <td><asp:Label ID="Label1"    runat="server" Text='<%# Eval("quantity") %>'/></td>
                 <td><%# Eval("mrp") %></td>


   <td><%# Eval("disc2") %></td>



       <td>
    <asp:Label ID="Label7"    runat="server"  />

</td>


    <td>
           <asp:Label ID="Label3"    runat="server"  />   
      


          </td>
   <td>
              <asp:Label ID="Label8"    runat="server" Text='<%# Eval("gst") %>' Visible="false"  />  
         <asp:Label ID="Label5"    runat="server" Text='<%# Eval("productcode") %>' Visible="false"  />  

        <asp:Label ID="Label2"    runat="server" Text='<%# Eval("Price") %>'  /> 
      


          </td>

          
        </tr>
      
              </ItemTemplate>

          </asp:Repeater>

   



      </tbody>

    </table>

  </div>

 

 
</div>
     <h5>Grand Total Weight:<asp:Label ID="Label6" runat="server" /> gms
    <br />  <br />

Grand Total Price:Rs.<asp:Label ID="lblTotal" runat="server" /></h5>
</div>


<div class="print text-center">
  <div class="container">
<button type="button" id="printpagebutton" class="btn btn-success" style="background: #227719;" onclick="printpage()">Print</button>
<%--<button type="button" id="Button1" class="btn btn-success" style="background: #227719;" onclick="back()">Back</button>--%>

  </div>

</div>




</body>
</html>
