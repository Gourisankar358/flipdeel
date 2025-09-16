<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Left.ascx.cs" Inherits="purushottamecommerce.SeniorCommander.Left" %>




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





            <li><a href="Treeview.aspx"><i class="fa fa-angle-double-right"></i> My Tree View</a></li>









        <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span> Commission </span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

      
        <li><a href="ComList.aspx"><i class="fa fa-angle-double-right"></i>My  Commission List </a></li>


  

        </ul>
    </li>


    
        <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span> Commission Payment</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

            <li><a href="Withdraw.aspx"><i class="fa fa-angle-double-right"></i>  Commission Wihdrawal Entry</a></li>

        <li><a href="WithdrawList.aspx"><i class="fa fa-angle-double-right"></i>My    Pending Withdrawal Request List </a></li>


 


    <li><a href="PaidList.aspx"><i class="fa fa-angle-double-right"></i>Paid Commission List </a></li>

        </ul>
    </li>




<%--            <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span> Bonus </span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">


        <li><a href="BonusList.aspx"><i class="fa fa-angle-double-right"></i> Bonus List </a></li>
<li><a href="WithdrawBonus.aspx"><i class="fa fa-angle-double-right"></i> Wihdraw Bonus </a></li>
    <li><a href="WithdrawBonusList.aspx"><i class="fa fa-angle-double-right"></i>Pending Bonus Withdrawal Request List </a></li>
    <li><a href="PaidBonusList.aspx"><i class="fa fa-angle-double-right"></i>Paid Bonus List </a></li>

        </ul>
    </li>--%>

    


</ul>


<%--    
             <li class="treeview">
        <a href="#">
            <i class="fa fa-shopping-cart"></i>
            <span> Commission</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">
            <li><a href="Catentry.aspx"><i class="fa fa-angle-double-right"></i>Category Entry</a></li>

            <li><a href="ComEntry.aspx"><i class="fa fa-angle-double-right"></i>Commission Entry </a></li>
        </ul>
    </li>--%>




  <%--  <li class="treeview">
        <a href="#">
            <i class="fa fa-bar-chart-o"></i>
            <span>Report</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">

                  <li><a href="Comreport.aspx"><i class="fa fa-angle-double-right"></i>Commission Report</a></li>
        </ul>
    </li>--%>
<%--    <li class="treeview">
        <a href="#">
            <i class="fa fa-cogs"></i>
            <span>Settings</span>
            <i class="fa fa-angle-left pull-right"></i>
        </a>
        <ul class="treeview-menu">
            <li><a href="ChangePass.aspx"><i class="fa fa-angle-double-right"></i>Change Password</a></li>
        </ul>
    </li>--%>
</ul>