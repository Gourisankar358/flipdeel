<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/Web.Master" CodeBehind="index.aspx.cs"  Inherits="purushottamecommerce.index" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

  



        <main>
           <section class="home-hero-section no-padding">
                <div class="owl-carousel owl-theme banner-carousel">
                   
                    <asp:Repeater ID="rpt" runat="server"  >
                        <ItemTemplate>
                    
                     <div class="item">
                        <a class="hero-img">
                            <picture>
                              
                                  <source media="(min-width:650px)" srcset='<%#Eval("filename") %>' />
                              
                                  <img src='<%#Eval("filename") %>'  />
                            </picture>
                        </a>
                    </div>
            
                        </ItemTemplate>
                  </asp:Repeater>
                </div>
            </section>

            <section class="home-category-section banner-bottom">
                <div class="page-container">
                    <div class="page-wrpr">
                        <div class="card-wrpr">

                            <asp:Repeater ID="rptpr" runat="server">
                                <ItemTemplate>


                            <div class="cards category-card">
                                <div class="card-img">
                                    <picture>
                                        <source media="(min-width:650px)" srcset='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' />
                                        <img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>'  />
                                    </picture>
                                </div>
                                <div class="card-body">
                                    <h3><%#Eval("product_name") %></h3>
                                    <a href="Single.aspx?id=<%#Eval("id") %>">See More</a>
                                </div>
                            </div>
                          
                            
                  
                            

                                </ItemTemplate>
                            </asp:Repeater>




                        </div>

              <%--          <div class="button-conatiner">
                            <a href="#" class="primary-btn">See All Products</a>
                        </div>--%>
                    </div>
                </div>
            </section>

            <section class="home-hero-section no-padding">
                <div class="owl-carousel owl-theme banner-carousel">
                    <div class="item">
                        <a class="hero-img" >
                            <picture>

                                <source media="(min-width:650px)" srcset="assets/images/img3.png" />
                                <img src="assets/images/banner.png" alt="Hero" />

                            </picture>
                        </a>
                    </div>
                    <div class="item">
                        <a class="hero-img" >
                            <picture>

                                <source media="(min-width:650px)" srcset="assets/images/img3.png" />
                                <img src="assets/images/banner.png" alt="Hero" />

                            </picture>
                        </a>
                    </div>
                </div>
            </section>
            <section class="best-seller-section light-gray-bg">
                <div class="page-container">
                    <div class="page-wrpr no-right-padding">
                        <div class="page-inner-wrpr light-gray-bg-d">
                            <div class="section-heading">
                                <h3>Best Seller</h3>
                            </div>
                            <div class="owl-carousel owl-theme best-seller-carousel">
                             

                                <asp:Repeater ID="rptnew1" runat="server">
                                    <ItemTemplate>


                                
                                   <div class="item">
                                    <a href="Single.aspx?id=<%#Eval("id") %>" class="cards best-seller">
                                        <div class="card-img">
                                            <picture>
                                                <source media="(min-width:650px)" srcset='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' />
                                                <img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>'  />
                                            </picture>
                                        </div>
                                        <div class="card-body">
                                            <h3><%#Eval("product_name") %></h3>
                                        <%--    <h4>34000 <i>MRP</i> <span class="original-price">38000</span></h4>--%>
                                        
                                        </div>
                                    </a>
                                </div>
                         

                                    </ItemTemplate>
                                </asp:Repeater>


                            </div>
                        </div>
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

            <section class="home-hero-section no-padding">
                <div class="owl-carousel owl-theme banner-carousel">
                    <div class="item">
                        <a class="hero-img">
                            <picture>
                                <source media="(min-width:650px)" srcset="assets/images/img3.png" />
                                <img src="assets/images/add2.png" alt="Hero" />
                            </picture>
                        </a>
                    </div>
                    <div class="item">
                        <a class="hero-img">
                            <picture>
                                <source media="(min-width:650px)" srcset="assets/images/img3.png" />
                                <img src="assets/images/add2.png" alt="Hero" />
                            </picture>
                        </a>
                    </div>
                </div>
            </section>

            <section class="discount-section light-gray-bg">
                <div class="page-container">
                    <div class="page-wrpr no-right-padding">
                        <div class="page-inner-wrpr light-gray-bg-d">
                            <div class="section-heading">
                                <h3>Top Deals</h3>
                            </div>
                            <div class="owl-carousel owl-theme top-discount-carousel">
                             
                                
                                
                                
                                           <asp:Repeater ID="rptnew3" runat="server">
                                    <ItemTemplate>


                                
                                   <div class="item">
                                    <a href="Single.aspx?id=<%#Eval("id") %>" class="cards discount top-deal">
                                        <div class="card-img">
                                            <picture>
                                                <source media="(min-width:650px)" srcset='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>' />
                                                <img src='<%#"../Admin/ProductPhoto/"+Eval("prophoto1") %>'  />
                                            </picture>
                                        </div>
                                        <div class="card-body">
                                            <h3><%#Eval("product_name") %></h3>
                                        <%--    <h4>34000 <i>MRP</i> <span class="original-price">38000</span></h4>--%>
                                        
                                        </div>
                                    </a>
                                </div>
                         

                                    </ItemTemplate>
                                </asp:Repeater>

                      





                            </div>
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

                <%--        <div class="button-conatiner">
                            <a href="#" class="primary-btn">See All Products</a>
                        </div>--%>
                    </div>
                </div>
            </section>
        </main>

  
  
</asp:Content>