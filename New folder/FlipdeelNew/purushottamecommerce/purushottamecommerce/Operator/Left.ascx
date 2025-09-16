<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Left.ascx.cs" Inherits="purushottamecommerce.Op.Left" %>

<ul class="sidebar-menu">
    <li class="">
        <a href="index.aspx">
            <i class="fa fa-dashboard"></i><span>Dashboard</span>
        </a>
    </li>







            <li class="treeview" id="li1" runat="server">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span>Seller</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

            <li><a href="stockview.aspx"><i class="fa fa-angle-double-right"></i>View/Edit  Sellers</a></li>

    

            
               
              </ul>
    </li>
     

                        <li class="treeview" id="li2" runat="server">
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
                                </li>






             <li class="treeview" id="li3" runat="server">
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



    
             <li class="treeview" id="li4" runat="server">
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



</ul>
