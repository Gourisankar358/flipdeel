<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Left.ascx.cs" Inherits="purushottamecommerce.Stockist.Left" %>




<ul class="sidebar-menu">



    <span style="font-weight:bold;color:white;font-size:20px;">
    Hello,<asp:Label ID="lblName" runat="server" />

    </span>


    <li class="">
        <a href="index.aspx">
            <i class="fa fa-dashboard"></i><span>Dashboard</span>
        </a>
    </li>
 <%--       <li class="">
        <a href="Refer.aspx">
            <i class="fa fa-dashboard"></i><span>Referral Link</span>
        </a>
    </li>--%>
        <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span>Profile</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">
            <li><a href="ScEdit.aspx"><i class="fa fa-angle-double-right"></i>View/Edit Profile</a></li>

        </ul>
    </li>





      <li class="treeview">
        <a href="#">
            <i class="fa fa-circle"></i>
            <span>Products</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">
         
                 <li><a href="product_entry.aspx"><i class="fa fa-angle-double-right"></i>Products Entry</a></li>




     
                                <li><a href="SellPendList.aspx"><i class="fa fa-angle-double-right"></i>Pending Products List</a></li>


                                <li><a href="SellApList.aspx"><i class="fa fa-angle-double-right"></i>Approved Products List</a></li>




                          <li><a href="colorentry.aspx"><i class="fa fa-circle"></i><span>Colorwise Product Image Entry </span></a></li>


                                <li><a href="colorlist.aspx"><i class="fa fa-circle"></i>Colorwise Product Image List </a></li>





        </ul>
    </li>


          <li class="treeview">
        <a href="#">
            <i class="fa fa-circle"></i>
            <span>Orders</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">
         
                 <li><a href="booking_hist.aspx"><i class="fa fa-angle-double-right"></i>Pending List</a></li>




     
                                <li><a href="dellist.aspx"><i class="fa fa-angle-double-right"></i>Delivered List</a></li>


                                <li><a href="rejlist.aspx"><i class="fa fa-angle-double-right"></i>Cancelled List</a></li>


        </ul>
    </li>











 


</ul>





