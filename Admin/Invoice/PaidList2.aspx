<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaidList2.aspx.cs" Inherits="purushottamecommerce.Admin.Invoice.PaidList2" %>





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

    <h2>Paid Commission List</h2>

  </div>


  <div class="info">
    <div class="container">
      <div class="row">
        <div class="col-4">
          <img src="../../images/logo.png" class="img-fluid" style="width:170px;">
        </div>
     
           <div class="col-8">
           <h4>FLIPDEEL</h4>
                         <p >Address:Thakur Anukul Chandra<br /> Satsang Mission Sadhanpith<br />Naba-Himaitpur,Krishnapur,<br />Nalhati,Birbhum,Pin-731237</p>


               </div>
      </div>

           <div class="row">

           <div class="col-12" >
         

          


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
          <th>Id</th>
          <th>Name</th>
          <th>Date</th>
          <th>Withdraw Amount</th>
               <th>Tds</th>
                <th>Final Paid Amount</th>
            
        </tr>
      </thead>
      <tbody>

          <asp:Repeater ID="rpt" runat="server">

              <ItemTemplate>

                       <tr>
          <td><%#Container.ItemIndex+1 %></td>
          <td>   <asp:Label ID="lblAssid" runat="server" Text='<%# Bind("assid") %>'></asp:Label></td>
          <td>      <asp:Label ID="lblName" runat="server"></asp:Label></td>
          <td>     <asp:Label ID="lblDate" runat="server" Text='<%# Bind("rdate","{0:dd-MMM-yyyy}") %>'></asp:Label></td>
          <td>
                <asp:Label ID="lblEmail" runat="server" Text='<%# Bind("amount") %>'></asp:Label>


          </td>
    <td>
                    <asp:Label ID="lblTds" runat="server" Text='<%# Bind("Tds") %>'></asp:Label>
      


          </td>
   <td>
         <asp:Label ID="lblPayable" runat="server" Text='<%# Bind("Payable") %>'></asp:Label>
      


          </td>

  
        </tr>
      
              </ItemTemplate>

          </asp:Repeater>

   



      </tbody>

    </table>

  </div>

 

 
</div>
 <h5> Total Final Paid Amount:<asp:Label ID="lblTotal" runat="server" /></h5>
</div>


<div class="print text-center">
  <div class="container">
<button type="button" id="printpagebutton" class="btn btn-success" style="background: #227719;" onclick="printpage()">Print</button>

  </div>

</div>




</body>
</html>
