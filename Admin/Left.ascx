<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Left.ascx.cs" Inherits="purushottamecommerce.Admin.Left" %>

<ul class="sidebar-menu">
    <li class="">
        <a href="index.aspx">
            <i class="fa fa-dashboard"></i><span>Dashboard</span>
        </a>
    </li>





    
      <li><a href="RefLevel.aspx"><i class="fa fa-circle"></i><span>Referral 10 Level Percentage Entry</span></a></li>
                                <li><a href="Bannerentry.aspx"><i class="fa fa-circle"></i><span>Home Page Sliding Banner Images Entry</span></a></li>

  <%--     <li><a href="Url.aspx"><i class="fa fa-circle"></i><span>Him/Her Url</span></a></li>
    --%>
                             <%--   <li><a href="Banner2.aspx"><i class="fa fa-circle"></i><span>Home Page 2nd Banner Image Entry</span></a></li>--%>

                              <%--      <li><a href="Four.aspx"><i class="fa fa-circle"></i><span>Home Page Shop By Color 8 Images Entry</span></a></li>
              --%>








     <%--     <li><a href="Four2.aspx"><i class="fa fa-circle"></i><span>Home Page Highlighted Products 4 Images Entry</span></a></li>
              
    --%>
    
<%--      <li><a href="Cat.aspx"><i class="fa fa-circle"></i><span>Home Page Categories</span></a></li>--%>


    <%--     <li><a href="Banner2.aspx"><i class="fa fa-circle"></i><span>Home Page Repeating Banners Entry</span></a></li>

    --%>
    
     <li><a href="submenu.aspx"><i class="fa fa-circle"></i><span>Create Sub-Menu</span></a></li>



    
     <li><a href="Pin.aspx"><i class="fa fa-circle"></i><span>Pin Code Entry</span></a></li>

     <li><a href="PinList.aspx"><i class="fa fa-circle"></i><span>Pin Code List</span></a></li>


    
     <li><a href="AddBalance.aspx"><i class="fa fa-circle"></i><span>Add Net Banking Balance</span></a></li>



    
          <%--    <li><a href="GalleryEntry.aspx"><i class="fa fa-circle"></i><span>Gallery Images Entry</span></a></li>
             
    
             <li><a href="Youtube.aspx"><i class="fa fa-circle"></i><span>Youtube Videos Entry</span></a></li>
    
    --%>
    




    <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span>Referral</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

            <li><a href="cofview.aspx"><i class="fa fa-angle-double-right"></i> View/Edit  Referrals</a></li>

                        <li><a href="TreeView.aspx"><i class="fa fa-angle-double-right"></i>Tree View  </a></li>


               
              </ul>
    </li>




    
        <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span>Customer</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

            <li><a href="custview.aspx"><i class="fa fa-angle-double-right"></i>View  Customers</a></li>

    

            
               
              </ul>
    </li>



          <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span>Operator</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

            <li><a href="OpEntry.aspx"><i class="fa fa-angle-double-right"></i>Operator Entry/List</a></li>

         <%--   <li><a href="OpList.aspx"><i class="fa fa-angle-double-right"></i>Operator List</a></li>

    --%>

            
               
              </ul>
    </li>
    
            <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span>Seller</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

            <li><a href="stockview.aspx"><i class="fa fa-angle-double-right"></i>View/Edit  Sellers</a></li>

    

            
               
              </ul>
    </li>
     

                        <li class="treeview">
                            <a href="#">
                                <i class="fa fa-circle"></i><span>Products</span>
                                <span class="pull-right-container">
                                    <i class="fa fa-angle-left pull-right"></i>
                                </span>
                            </a>
                            <ul class="treeview-menu">
                                <li><a href="product_entry.aspx"><i class="fa fa-circle"></i><span>Products Entry of Admin</span></a></li>


                                <li><a href="product_details.aspx"><i class="fa fa-circle"></i>Products List of Admin</a></li>


                                      <li><a href="colorentry.aspx"><i class="fa fa-circle"></i><span>Colorwise Product Image Entry of Admin</span></a></li>


                                <li><a href="colorlist.aspx"><i class="fa fa-circle"></i>Colorwise Product Image List of Admin</a></li>





     
                                <li><a href="SellPendList.aspx"><i class="fa fa-circle"></i>Pending Products List of Sellers</a></li>


                                <li><a href="SellApList.aspx"><i class="fa fa-circle"></i>Approved Products List of Sellers</a></li>

                                
    <li><a href="colorlist2.aspx"><i class="fa fa-circle"></i>Colorwise Product Image List of Sellers</a></li>

                            </ul>







             <li class="treeview">
                            <a href="#">
                                <i class="fa fa-circle"></i><span> Orders to Admin</span>
                                <span class="pull-right-container">
                                    <i class="fa fa-angle-left pull-right"></i>
                                </span>
                            </a>
                        <ul class="treeview-menu">
                            <li><a href="booking_hist.aspx"><i class="fa fa-arrow-right"></i>Pending List</a></li>

                               <li><a href="dellist.aspx"><i class="fa fa-arrow-right"></i>Delivered List</a></li>
                          
                                       <li><a href="rejlist.aspx"><i class="fa fa-arrow-right"></i>Cancelled List</a></li>
                        </ul>
                    </li>



    
             <li class="treeview">
                            <a href="#">
                                <i class="fa fa-circle"></i><span> Orders to Sellers</span>
                                <span class="pull-right-container">
                                    <i class="fa fa-angle-left pull-right"></i>
                                </span>
                            </a>
                        <ul class="treeview-menu">
                            <li><a href="booking_hist2.aspx"><i class="fa fa-arrow-right"></i>Pending List</a></li>

                               <li><a href="dellist2.aspx"><i class="fa fa-arrow-right"></i>Delivered List</a></li>
                          
                                       <li><a href="rejlist2.aspx"><i class="fa fa-arrow-right"></i>Cancelled List</a></li>
                        </ul>
                    </li>


                 <li class="treeview">
                            <a href="#">
                                <i class="fa fa-circle"></i><span> Benificiary</span>
                                <span class="pull-right-container">
                                    <i class="fa fa-angle-left pull-right"></i>
                                </span>
                            </a>
                        <ul class="treeview-menu">
                            <li><a href="AddBen.aspx"><i class="fa fa-arrow-right"></i>Benificiary Entry</a></li>

                               <li><a href="BenList.aspx"><i class="fa fa-arrow-right"></i>Benificiary List</a></li>
                    
                            
                            
                             </ul>
                    </li>






    
    
             <li class="treeview">
                            <a href="#">
                                <i class="fa fa-circle"></i><span> Net Banking</span>
                                <span class="pull-right-container">
                                    <i class="fa fa-angle-left pull-right"></i>
                                </span>
                            </a>
                        <ul class="treeview-menu">
                            <li><a href="ReceiveReport.aspx"><i class="fa fa-arrow-right"></i>Received Payment Report</a></li>

                               <li><a href="ImpsTransfer.aspx"><i class="fa fa-arrow-right"></i>IMPS/NEFT/RTGS Entry for Admin</a></li>
                          
                                       <li><a href="IniList2.aspx"><i class="fa fa-arrow-right"></i>Initiated List for Admin Net Banking</a></li>
                       
                            
                                  <li><a href="PaidList2.aspx"><i class="fa fa-arrow-right"></i>Completed List for Admin Net Banking</a></li>
                       
                            
                            
                            
                             </ul>
                    </li>












      <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span> Commission </span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">



        <li><a href="ComList.aspx"><i class="fa fa-angle-double-right"></i>Referral    Commission List </a></li>





        </ul>
    </li>

       <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span> Commission Payment</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">



        <li><a href="WithdrawList.aspx"><i class="fa fa-angle-double-right"></i>Referral    Pending Withdrawal Request List </a></li>



        <li><a href="PaidList.aspx"><i class="fa fa-angle-double-right"></i>Referral Paid List </a></li>

        </ul>
    </li>


    

 


    <li class="treeview">
        <a href="#">
            <i class="fa fa-cogs"></i>
            <span>Settings</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">
            <li><a href="ChangePass.aspx"><i class="fa fa-angle-double-right"></i>Change Password</a></li>
  <%--                  <li><a href="NetBankingCharges.aspx"><i class="fa fa-angle-double-right"></i>Net Banking Charges </a></li>--%>

        </ul>
    </li>
</ul>
