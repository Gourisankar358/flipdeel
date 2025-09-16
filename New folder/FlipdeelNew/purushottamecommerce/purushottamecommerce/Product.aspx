<%@ Page Title="" Language="C#" MasterPageFile="~/Web.Master" AutoEventWireup="true" CodeBehind="Product.aspx.cs" Inherits="purushottamecommerce.Product" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
           <link rel="stylesheet" href="https://flipdeel.com/Flip/css/fontawesome-all.css" />
        <link rel="stylesheet" href="https://flipdeel.com/Flip/css/bootstrap.css" />
        <link rel="stylesheet" href="assets/css/owl.carousel.min.css" />
        <link rel="stylesheet" href="assets/css/owl.theme.default.min.css" />
        <link rel="stylesheet" href="assets/css/font.css" />
        <link rel="stylesheet" href="assets/css/style.css" />
        <link rel="stylesheet" href="assets/css/card.css" />
        <link rel="stylesheet" href="assets/css/product.css" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <main>
    <section class="product-section">
        <div class="page-container">


            <div class="page-wrpr">
           
               <div class="product-listing-wrpr">
                   <h2 class="p-name">Product Name</h2>
                <div class="product-listing">

                    <asp:Repeater ID="rpt" runat="server">
                        <ItemTemplate>



                    <a href="Single.aspx?id=<%#Eval("id") %>" class="cards best-seller">
                        <div class="card-img">
                            <picture>
                                <source media="(min-width:650px)" srcset='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>'>
                                <img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' >
                            </picture>
                        </div>
                        <div class="card-body">
                            <h3><%#Eval("product_name") %></h3>
                           
                        </div>
                    </a>
                

                    
                        </ItemTemplate>
                    </asp:Repeater>



                  
                </div>
           <%--     <div class="pagination">
                    <a href="#">1</a>
                    <a href="#" class="active">2</a>
                    <a href="#">3</a>
                    <a href="#">4</a>
                  </div>
               </div>--%>
            </div>
        </div>
    </section>

    <section class="discount-section blue-bg">
        <div class="page-container">
            <div class="page-wrpr no-right-padding">
                <div class="section-heading">
                    <h3>Most Discount % Deals</h3>
                </div>
                <div class="owl-carousel owl-theme top-discount-carousel">
                      <asp:Repeater ID="rptnew2" runat="server">
                                    <ItemTemplate>
                             <div class="item">
                                   <a href="Single.aspx?id=<%#Eval("id") %>">
                                <div class="cards discount">
                                    <div class="card-img">
                                        <picture>
                                            <source media="(min-width:650px)" srcset='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' />
                                            <img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>'  />
                                        </picture>
                                    </div>
                                    <div class="card-body">
                                            <h3><%#Eval("product_name") %></h3>
                                  <%--      <h3><span>Table</span><b>51% Off</b></h3>
                                        <a href="#" class="shop-btn">Shop Now</a>--%>
                                    </div>
                                </div>
                                       </a>
                            </div>
                          



                                        
                                    </ItemTemplate>
                                </asp:Repeater>
                </div>
            </div>
        </div>
    </section>
    
    <section class="home-category-section light-gray-bg recent-view" style="margin-top: 10px;">
        <div class="page-container">
            <div class="page-wrpr">
                <div class="section-heading">
                    <h3>Recently Viewed</h3>
                </div>
                <div class="card-wrpr">
                   <asp:Repeater ID="rptnew4" runat="server">
                                <ItemTemplate>



                            <div class="cards category-card">
                                    <a href="Single.aspx?id=<%#Eval("id") %>">
                                <div class="card-img">
                                    <picture>
                                        <source media="(min-width:650px)" srcset='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' />
                                        <img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>'  />
                                    </picture>
                                </div>
                                <div class="card-body">
                             <%#Eval("product_name") %>
                                </div>
                                        </a>
                            </div>


                            
                                </ItemTemplate>
                            </asp:Repeater>
                </div>

               <%-- <div class="button-conatiner">
                    <a href="#" class="primary-btn">See All Products</a>
                </div>--%>
            </div>
        </div>
    </section>
</main>
</asp:Content>
