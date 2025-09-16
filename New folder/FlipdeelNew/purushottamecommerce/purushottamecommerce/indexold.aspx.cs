using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.UI.HtmlControls;
namespace purushottamecommerce
{
    public partial class indexold : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {


                if (Request.Cookies["cus"] == null)
                {


                    div1.Visible = true;
                    div2.Visible = true;





                    div3.Visible = false;
                    div4.Visible = false;







                }

                else
                {
                    div1.Visible = false;
                    div2.Visible = false;





                    div3.Visible = true;
                    div4.Visible = true;







                }

                if (Request.Cookies["cus"] == null)
                {


                    div5.Visible = true;





                    div6.Visible = false;






                }

                else
                {

                    div5.Visible = false;





                    div6.Visible = true;






                }


                SqlCommand cmdrp = new SqlCommand("select *,substring(submenu_name,0,7)+'....' as submenu_name2 from submenu where menu_id<=9");

                DataSet dsrp = clsDataElements.SelectStatement_passing_sqlcmd(cmdrp);

                if (dsrp.Tables[0].Rows.Count > 0)
                {
                    rp1.DataSource = dsrp.Tables[0];

                    rp1.DataBind();

                }


                else
                {
                    rp1.DataSource =null;

                    rp1.DataBind();
                }






                SqlCommand cmdrp2 = new SqlCommand("select *,substring(submenu_name,0,7)+'....' as submenu_name2 from submenu where menu_id>9");

                DataSet dsrp2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdrp2);

                if (dsrp2.Tables[0].Rows.Count > 0)
                {
                    rp2.DataSource = dsrp2.Tables[0];

                    rp2.DataBind();

                }


                else
                {
                    rp2.DataSource = null;

                    rp2.DataBind();
                }



                this.ltrBanner.Text = "";
                this.ltrStart.Text = "<ul class='carousel-indicators'>";
                DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select id,  'ProductImg/'+files as filename, entry_date, link from banner order by id desc"));
                if (dataSet2.Tables[0].Rows.Count > 0)
                {
                    for (int j = 0; j < dataSet2.Tables[0].Rows.Count; j++)
                    {
                        if (j == 0)
                        {
                            Literal literal1 = this.ltrStart;
                            object obj = literal1.Text;
                            object[] objArray = new object[] { obj, "<li data-target='#demo' data-slide-to=", j, " class='active'></li>" };
                            literal1.Text = string.Concat(objArray);
                            if (dataSet2.Tables[0].Rows[j]["link"].ToString() != "")
                            {
                                Literal literal2 = this.ltrBanner;
                                object text1 = literal2.Text;
                                object[] item1 = new object[] { text1, "<div class='carousel-item active'><a href=", dataSet2.Tables[0].Rows[j]["link"], " target='_blank'><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                                literal2.Text = string.Concat(item1);
                            }
                            else
                            {
                                Literal literal3 = this.ltrBanner;
                                object obj1 = literal3.Text;
                                object[] objArray1 = new object[] { obj1, "<div class='carousel-item active'><a href=", dataSet2.Tables[0].Rows[j]["link"], " ><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                                literal3.Text = string.Concat(objArray1);
                            }
                        }
                        else
                        {
                            Literal literal4 = this.ltrStart;
                            object text2 = literal4.Text;
                            object[] objArray2 = new object[] { text2, "<li data-target='#demo' data-slide-to=", j, "></li>" };
                            literal4.Text = string.Concat(objArray2);
                            if (dataSet2.Tables[0].Rows[j]["link"].ToString() != "")
                            {
                                Literal literal5 = this.ltrBanner;
                                object obj2 = literal5.Text;
                                object[] item2 = new object[] { obj2, "<div class='carousel-item'><a href=", dataSet2.Tables[0].Rows[j]["link"], " target='_blank'><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                                literal5.Text = string.Concat(item2);
                            }
                            else
                            {
                                Literal literal6 = this.ltrBanner;
                                object text3 = literal6.Text;
                                object[] item3 = new object[] { text3, "<div class='carousel-item'><a href=", dataSet2.Tables[0].Rows[j]["link"], " ><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                                literal6.Text = string.Concat(item3);
                            }
                        }
                    }
                }
                Literal literal7 = this.ltrStart;
                literal7.Text = string.Concat(literal7.Text, "</ul>");




                SqlCommand cmdhim = new SqlCommand("select * from himurl");

                DataSet dshim = clsDataElements.SelectStatement_passing_sqlcmd(cmdhim);

                if (dshim.Tables[0].Rows.Count > 0)
                {

                    rptHim.DataSource = dshim.Tables[0];

                    rptHim.DataBind();

                }

                else
                {

                    rptHim.DataSource = null;

                    rptHim.DataBind();

                }


                SqlCommand cmdher = new SqlCommand("select * from herurl");

                DataSet dsher = clsDataElements.SelectStatement_passing_sqlcmd(cmdher);

                if (dsher.Tables[0].Rows.Count > 0)
                {

                    rptHer.DataSource = dsher.Tables[0];

                    rptHer.DataBind();

                }

                else
                {

                    rptHer.DataSource = null;

                    rptHer.DataBind();

                }

                SqlCommand cmdr1 = new SqlCommand("select * from submenu where menu_id=5 order by submenu_id desc");

                DataSet dsr1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr1);

                if (dsr1.Tables[0].Rows.Count > 0)
                {


                    rptres1.DataSource = dsr1.Tables[0];
                    rptres1.DataBind();

                }
                else
                {


                    rptres1.DataSource = null;
                    rptres1.DataBind();



                }


                SqlCommand cmdr2 = new SqlCommand("select * from submenu where menu_id=6 order by submenu_id desc");

                DataSet dsr2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr2);

                if (dsr2.Tables[0].Rows.Count > 0)
                {

                    rptres2.DataSource = dsr2.Tables[0];
                    rptres2.DataBind();


                }
                else
                {




                    rptres2.DataSource = null;
                    rptres2.DataBind();



                }


                SqlCommand cmdr3 = new SqlCommand("select * from submenu where menu_id=7 order by submenu_id desc");

                DataSet dsr3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr3);

                if (dsr3.Tables[0].Rows.Count > 0)
                {

                    rptres3.DataSource = dsr3.Tables[0];
                    rptres3.DataBind();
                }
                else
                {


                    rptres3.DataSource = null;
                    rptres3.DataBind();
                }




                SqlCommand cmdr4 = new SqlCommand("select * from submenu where menu_id=8 order by submenu_id desc");

                DataSet dsr4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr4);

                if (dsr4.Tables[0].Rows.Count > 0)
                {

                    rptres4.DataSource = dsr4.Tables[0];
                    rptres4.DataBind();
                }
                else
                {


                    rptres4.DataSource = null;
                    rptres4.DataBind();
                }




                SqlCommand cmdr5 = new SqlCommand("select * from submenu where menu_id=9 order by submenu_id desc");

                DataSet dsr5 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr5);

                if (dsr5.Tables[0].Rows.Count > 0)
                {

                    rptres5.DataSource = dsr5.Tables[0];
                    rptres5.DataBind();
                }
                else
                {


                    rptres5.DataSource = null;
                    rptres5.DataBind();
                }



                SqlCommand cmdr6 = new SqlCommand("select * from submenu where menu_id=10 order by submenu_id desc");

                DataSet dsr6 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr6);

                if (dsr6.Tables[0].Rows.Count > 0)
                {

                    rptres6.DataSource = dsr6.Tables[0];
                    rptres6.DataBind();
                }
                else
                {


                    rptres6.DataSource = null;
                    rptres6.DataBind();
                }






                SqlCommand cmdr7 = new SqlCommand("select * from submenu where menu_id=11 order by submenu_id desc");

                DataSet dsr7 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr7);

                if (dsr7.Tables[0].Rows.Count > 0)
                {

                    rptres7.DataSource = dsr7.Tables[0];
                    rptres7.DataBind();
                }
                else
                {


                    rptres7.DataSource = null;
                    rptres7.DataBind();
                }



                SqlCommand cmdr8 = new SqlCommand("select * from submenu where menu_id=12 order by submenu_id desc");

                DataSet dsr8 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr8);

                if (dsr8.Tables[0].Rows.Count > 0)
                {

                    rptres8.DataSource = dsr8.Tables[0];
                    rptres8.DataBind();
                }
                else
                {


                    rptres8.DataSource = null;
                    rptres8.DataBind();
                }





                SqlCommand cmdr9 = new SqlCommand("select * from submenu where menu_id=13 order by submenu_id desc");

                DataSet dsr9 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr9);

                if (dsr9.Tables[0].Rows.Count > 0)
                {

                    rptres9.DataSource = dsr9.Tables[0];
                    rptres9.DataBind();
                }
                else
                {


                    rptres9.DataSource = null;
                    rptres9.DataBind();
                }



                SqlCommand cmdr10 = new SqlCommand("select * from submenu where menu_id=14 order by submenu_id desc");

                DataSet dsr10 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr10);

                if (dsr10.Tables[0].Rows.Count > 0)
                {

                    rptres10.DataSource = dsr10.Tables[0];
                    rptres10.DataBind();
                }
                else
                {


                    rptres10.DataSource = null;
                    rptres10.DataBind();
                }









                //this.ltrBanner.Text = "";
                //this.ltrStart.Text = "<ul class='carousel-indicators'>";
                //DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select id,  'ProductImg/'+files as filename, entry_date, link from banner order by id desc"));
                //if (dataSet2.Tables[0].Rows.Count > 0)
                //{
                //    for (int j = 0; j < dataSet2.Tables[0].Rows.Count; j++)
                //    {
                //        if (j == 0)
                //        {
                //            Literal literal1 = this.ltrStart;
                //            object obj = literal1.Text;
                //            object[] objArray = new object[] { obj, "<li data-target='#demo' data-slide-to=", j, " class='active'></li>" };
                //            literal1.Text = string.Concat(objArray);
                //            if (dataSet2.Tables[0].Rows[j]["link"].ToString() != "")
                //            {
                //                Literal literal2 = this.ltrBanner;
                //                object text1 = literal2.Text;
                //                object[] item1 = new object[] { text1, "<div class='carousel-item active'><a href=", dataSet2.Tables[0].Rows[j]["link"], " target='_blank'><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                //                literal2.Text = string.Concat(item1);
                //            }
                //            else
                //            {
                //                Literal literal3 = this.ltrBanner;
                //                object obj1 = literal3.Text;
                //                object[] objArray1 = new object[] { obj1, "<div class='carousel-item active'><a href=", dataSet2.Tables[0].Rows[j]["link"], " ><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                //                literal3.Text = string.Concat(objArray1);
                //            }
                //        }
                //        else
                //        {
                //            Literal literal4 = this.ltrStart;
                //            object text2 = literal4.Text;
                //            object[] objArray2 = new object[] { text2, "<li data-target='#demo' data-slide-to=", j, "></li>" };
                //            literal4.Text = string.Concat(objArray2);
                //            if (dataSet2.Tables[0].Rows[j]["link"].ToString() != "")
                //            {
                //                Literal literal5 = this.ltrBanner;
                //                object obj2 = literal5.Text;
                //                object[] item2 = new object[] { obj2, "<div class='carousel-item'><a href=", dataSet2.Tables[0].Rows[j]["link"], " target='_blank'><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                //                literal5.Text = string.Concat(item2);
                //            }
                //            else
                //            {
                //                Literal literal6 = this.ltrBanner;
                //                object text3 = literal6.Text;
                //                object[] item3 = new object[] { text3, "<div class='carousel-item'><a href=", dataSet2.Tables[0].Rows[j]["link"], " ><img src=", dataSet2.Tables[0].Rows[j]["filename"], " class='img-fluid' style='width:100%;'></a></div>" };
                //                literal6.Text = string.Concat(item3);
                //            }
                //        }
                //    }
                //}
                //Literal literal7 = this.ltrStart;
                //literal7.Text = string.Concat(literal7.Text, "</ul>");




                SqlCommand cmdcat = new SqlCommand("select top 2 id,catname from cat where catname<>'Discover Our Latest Product' order by id");

                DataSet dscat = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat);

                if (dscat.Tables[0].Rows.Count > 0)
                {
                    rptsec.DataSource = dscat.Tables[0];
                    rptsec.DataBind();

                    int i = 0;
                    foreach (RepeaterItem rt in rptsec.Items)
                    {

                        HtmlGenericControl sec1 = (HtmlGenericControl)rt.FindControl("sec1");


                        Label lblCat = (Label)rt.FindControl("lblCat");

                        Repeater rptdet = (Repeater)rt.FindControl("rptdet");



                        SqlCommand cmd20 = new SqlCommand("select left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + lblCat.Text.Trim().ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'");

                        DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);


                        if (ds20.Tables[0].Rows.Count > 0)
                        {
                            rptdet.DataSource = ds20.Tables[0];
                            rptdet.DataBind();


                        }

                        else
                        {
                            rptdet.DataSource = null;
                            rptdet.DataBind();


                        }


                        i = i + 1;
                        if (i % 2 != 0)
                        {

                            sec1.Attributes.Add("style", "background:#FDF8D5");
                        }
                        else
                        {
                            sec1.Attributes.Add("style", "background:#D5FDF6");

                        }




                    }




                }



                else
                {
                    rptsec.DataSource = null;
                    rptsec.DataBind();


                }



                SqlCommand cmd1 = new SqlCommand("select f.filename1,s.menu_id from four f left outer join menu s on f.cat1=s.menu_name");

                DataSet ds1 = clsDataElements.SelectStatement_passing_sqlcmd(cmd1);

                if (ds1.Tables[0].Rows.Count > 0)
                {

                    rptimg1.DataSource = ds1.Tables[0];
                    rptimg1.DataBind();



                }

                else
                {

                    rptimg1.DataSource = null;
                    rptimg1.DataBind();


                }






                SqlCommand cmd2 = new SqlCommand("select f.filename2,s.menu_id from four f left outer join menu s on f.cat2=s.menu_name");

                DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

                if (ds2.Tables[0].Rows.Count > 0)
                {

                    rptimg2.DataSource = ds2.Tables[0];
                    rptimg2.DataBind();



                }

                else
                {

                    rptimg2.DataSource = null;
                    rptimg2.DataBind();


                }



                SqlCommand cmd3 = new SqlCommand("select f.filename3,s.menu_id from four f left outer join menu s on f.cat3=s.menu_name");

                DataSet ds3 = clsDataElements.SelectStatement_passing_sqlcmd(cmd3);

                if (ds3.Tables[0].Rows.Count > 0)
                {

                    rptimg3.DataSource = ds3.Tables[0];
                    rptimg3.DataBind();



                }

                else
                {

                    rptimg3.DataSource = null;
                    rptimg3.DataBind();


                }





                SqlCommand cmd4 = new SqlCommand("select f.filename4,s.menu_id from four f left outer join menu s on f.cat4=s.menu_name");

                DataSet ds4 = clsDataElements.SelectStatement_passing_sqlcmd(cmd4);

                if (ds4.Tables[0].Rows.Count > 0)
                {

                    rptimg4.DataSource = ds4.Tables[0];
                    rptimg4.DataBind();



                }

                else
                {

                    rptimg4.DataSource = null;
                    rptimg4.DataBind();


                }



                SqlCommand cmdban = new SqlCommand("select top 1 files,link from banner2 order by id desc");

                DataSet dsban = clsDataElements.SelectStatement_passing_sqlcmd(cmdban);



                if (dsban.Tables[0].Rows.Count > 0)
                {

                    rptban2.DataSource = dsban.Tables[0];
                    rptban2.DataBind();

                }


                else
                {

                    rptban2.DataSource = null;
                    rptban2.DataBind();

                }





                SqlCommand cmdrpt1 = new SqlCommand("select top 1 files,link from banner2 where id<(select top 1 id from banner2 order by id desc) order by id desc");

                DataSet dsrpt1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdrpt1);



                if (dsrpt1.Tables[0].Rows.Count > 0)
                {

                    Repeater1.DataSource = dsrpt1.Tables[0];
                    Repeater1.DataBind();

                }


                else
                {

                    Repeater1.DataSource = null;
                    Repeater1.DataBind();

                }





                ViewState["id"] = "";





                SqlCommand cmdid2 = new SqlCommand("select top 1 id from banner2 where id+1<(select top 1 id from banner2 order by id desc) order by id desc");

                DataSet dsid2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdid2);

                if (dsid2.Tables[0].Rows.Count > 0)
                {


                    ViewState["id"] = dsid2.Tables[0].Rows[0]["id"];
                }






                SqlCommand cmdcat2 = new SqlCommand("select * from cat where  catname<>'Discover Our Latest Product' and id not in(select top 2 id from cat where catname<>'Discover Our Latest Product' order by id) order by id");

                DataSet dscat2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat2);

                if (dscat2.Tables[0].Rows.Count > 0)
                {
                    rptsec2.DataSource = dscat2.Tables[0];
                    rptsec2.DataBind();



                    int j = 0;
                    foreach (RepeaterItem rt in rptsec2.Items)
                    {
                        HtmlGenericControl sec2 = (HtmlGenericControl)rt.FindControl("sec2");

                        Label lblCat2 = (Label)rt.FindControl("lblCat2");

                        Repeater rptdet2 = (Repeater)rt.FindControl("rptdet2");

                        Repeater Repeater2 = (Repeater)rt.FindControl("Repeater2");

                        SqlCommand cmd20 = new SqlCommand("select left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + lblCat2.Text.Trim().ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'");

                        DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);


                        if (ds20.Tables[0].Rows.Count > 0)
                        {
                            rptdet2.DataSource = ds20.Tables[0];
                            rptdet2.DataBind();


                        }

                        else
                        {
                            rptdet2.DataSource = null;
                            rptdet2.DataBind();


                        }

                        
                        j = j + 1;
                        if (j % 2 != 0)
                        {
                            Repeater2.Visible = false;

                            sec2.Attributes.Add("style", "background:#FDF8D5");
                        }
                        else
                        {
                            Repeater2.Visible = true;

                            if (ViewState["id"] != "")
                            {

                                string query = "select  top 1 id,files,link from banner2 where id<=" + Convert.ToInt32(ViewState["id"])+" order by id desc";

                                //string query = "select  top 1 files,link from banner2 where id<=14 order by id desc";
                                SqlCommand cmdrpt2 = new SqlCommand(query);

                                DataSet dsrpt2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdrpt2);



                                if (dsrpt2.Tables[0].Rows.Count > 0)
                                {

                                    ViewState["id"] =Convert.ToInt32( dsrpt2.Tables[0].Rows[0]["id"])-1;

                                    Repeater2.DataSource = dsrpt2.Tables[0];
                                    Repeater2.DataBind();

                                }


                                else
                                {

                                    Repeater2.DataSource = null;
                                    Repeater2.DataBind();

                                }



                            }





                            sec2.Attributes.Add("style", "background:#D5FDF6");


                        }


                    }




                }



                else
                {
                    rptsec2.DataSource = null;
                    rptsec2.DataBind();


                }

                int count = 0,count2=0;


                SqlCommand cmdcount = new SqlCommand("select count(p.id) as count from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Discover Our Latest Product' and upper(isnull(p.status,''))<>'PENDING'");

                DataSet dscount = clsDataElements.SelectStatement_passing_sqlcmd(cmdcount);


                if (dscount.Tables[0].Rows.Count > 0)
                {

                    count =Convert.ToInt32( dscount.Tables[0].Rows[0]["count"]);

                }

                if (count % 2 == 0)
                {

                    count2 = count/2;
                }
                else
                {

                    count2 = (count / 2) + 1;

                }
                ViewState["id2"] = "";



                SqlCommand cmddisnew = new SqlCommand("select top "+count2+" id from product_details");

                DataSet dsdisnew = clsDataElements.SelectStatement_passing_sqlcmd(cmddisnew);


                if (dsdisnew.Tables[0].Rows.Count > 0)
                {
                    rptDis.DataSource = dsdisnew.Tables[0];
                    rptDis.DataBind();

               
                    foreach (RepeaterItem rt in rptDis.Items)
                    {
                        Repeater rptDis6 = (Repeater)rt.FindControl("rptDis6");
                        DataSet dsdisnew2 = new DataSet();
                        if (ViewState["id2"] == "")
                        {

                            SqlCommand cmddisnew2 = new SqlCommand("select top 2 left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Discover Our Latest Product' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

                            dsdisnew2 = clsDataElements.SelectStatement_passing_sqlcmd(cmddisnew2);

                        }
                        else
                        {



                            string query4 = "select top 2 left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Discover Our Latest Product' and upper(isnull(p.status,''))<>'PENDING' and p.id<" +Convert.ToInt32( ViewState["id2"]) + " order by p.id desc";



                            SqlCommand cmddisnew2 = new SqlCommand(query4);

                            dsdisnew2 = clsDataElements.SelectStatement_passing_sqlcmd(cmddisnew2);


                        }
                        
                        if (dsdisnew2.Tables[0].Rows.Count > 0)
                        {

        
                            rptDis6.DataSource = dsdisnew2.Tables[0];
                            rptDis6.DataBind();
                            int i = 0;
                            foreach (RepeaterItem rt2 in rptDis6.Items)
                            {


                                Label lblId2 = (Label)rt2.FindControl("lblId2");
                                HtmlImage im1 = (HtmlImage)rt2.FindControl("im1");
                                i = i + 1;
                                if (i % 2 == 0)
                                {
                                    ViewState["id2"] = lblId2.Text.Trim();
                                    im1.Attributes.Add("style", "margin-top:30px;height:245px;");
                                }
                                else
                                {


                                    im1.Attributes.Add("style", "");
                                }

                            }

                        }

                        else
                        {
                            rptDis6.DataSource = null;
                            rptDis6.DataBind();

                        }





                    }

                 







                }

                else
                {
                    rptDis.DataSource = null;
                    rptDis.DataBind();

                }




























                SqlCommand cmddis = new SqlCommand("select left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Discover Our Latest Product' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

                DataSet dsdis = clsDataElements.SelectStatement_passing_sqlcmd(cmddis);


                if (dsdis.Tables[0].Rows.Count > 0)
                {


                    rptDis2.DataSource = dsdis.Tables[0];
                    rptDis2.DataBind();

                    int i2 = 0;
                    foreach (RepeaterItem rt in rptDis2.Items)
                    {

                        HtmlImage im1 = (HtmlImage)rt.FindControl("im1");
                        i2 = i2 + 1;
                        if (i2 % 2 == 0)
                        {

                            im1.Attributes.Add("style", "margin-top:30px;height:245px;");
                        }
                        else
                        {


                            im1.Attributes.Add("style", "");
                        }
                    }







                }

                else
                {
         

                    rptDis2.DataSource = null;
                    rptDis2.DataBind();
                }


















                if (ViewState["id"] != "")
                {



                    string query20 = "select  files,link from banner2 where id<=" + Convert.ToInt32(ViewState["id"]) + " order by id desc";

                    //string query = "select  top 1 files,link from banner2 where id<=14 order by id desc";
                    SqlCommand cmdrpt20 = new SqlCommand(query20);

                    DataSet dsrpt20 = clsDataElements.SelectStatement_passing_sqlcmd(cmdrpt20);



                    if (dsrpt20.Tables[0].Rows.Count > 0)
                    {

           

                        Repeater20.DataSource = dsrpt20.Tables[0];
                        Repeater20.DataBind();

                    }


                    else
                    {

                        Repeater20.DataSource = null;
                        Repeater20.DataBind();

                    }





                }

                //SqlCommand cmd11 = new SqlCommand("select f.filename1,s.menu_id from four2 f left outer join menu s on f.cat1=s.menu_name");

                //DataSet ds11 = clsDataElements.SelectStatement_passing_sqlcmd(cmd11);

                //if (ds11.Tables[0].Rows.Count > 0)
                //{

                //    Repeater1.DataSource = ds11.Tables[0];
                //    Repeater1.DataBind();



                //}

                //else
                //{

                //    Repeater1.DataSource = null;
                //    Repeater1.DataBind();


                //}






                //SqlCommand cmd22 = new SqlCommand("select f.filename2,s.menu_id from four2 f left outer join menu s on f.cat2=s.menu_name");

                //DataSet ds22 = clsDataElements.SelectStatement_passing_sqlcmd(cmd22);

                //if (ds22.Tables[0].Rows.Count > 0)
                //{

                //    Repeater2.DataSource = ds22.Tables[0];
                //    Repeater2.DataBind();



                //}

                //else
                //{

                //    Repeater2.DataSource = null;
                //    Repeater2.DataBind();


                //}



                //SqlCommand cmd23 = new SqlCommand("select f.filename3,s.menu_id from four2 f left outer join menu s on f.cat3=s.menu_name");

                //DataSet ds23 = clsDataElements.SelectStatement_passing_sqlcmd(cmd23);

                //if (ds23.Tables[0].Rows.Count > 0)
                //{

                //    Repeater3.DataSource = ds23.Tables[0];
                //    Repeater3.DataBind();



                //}

                //else
                //{

                //    Repeater3.DataSource = null;
                //    Repeater3.DataBind();


                //}





                //SqlCommand cmd24 = new SqlCommand("select f.filename4,s.menu_id from four2 f left outer join menu s on f.cat4=s.menu_name");

                //DataSet ds24 = clsDataElements.SelectStatement_passing_sqlcmd(cmd24);

                //if (ds24.Tables[0].Rows.Count > 0)
                //{

                //    Repeater4.DataSource = ds24.Tables[0];
                //    Repeater4.DataBind();



                //}

                //else
                //{

                //    Repeater4.DataSource = null;
                //    Repeater4.DataBind();


                //}




                //SqlCommand cmdcat4= new SqlCommand("select  id,catname from cat where id not in(select top 4 id from cat order by id) order by id");

                //DataSet dscat4= clsDataElements.SelectStatement_passing_sqlcmd(cmdcat4);

                //if (dscat4.Tables[0].Rows.Count > 0)
                //{
                //    rptsec4.DataSource = dscat4.Tables[0];
                //    rptsec4.DataBind();

                //    foreach (RepeaterItem rt in rptsec4.Items)
                //    {

                //        Label lblCat4 = (Label)rt.FindControl("lblCat4");

                //        Repeater rptdet4 = (Repeater)rt.FindControl("rptdet4");


                //        Repeater rptimg = (Repeater)rt.FindControl("rptimg");



                //        SqlCommand cmd = new SqlCommand("select * from banner2 where upper(cat)='" + lblCat4.Text.Trim().ToString().ToUpper() + "'");

                //        DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                //        if (ds.Tables[0].Rows.Count > 0)
                //        {

                //            rptimg.DataSource = ds.Tables[0];
                //            rptimg.DataBind();



                //        }

                //        else
                //        {

                //            rptimg.DataSource = null;
                //            rptimg.DataBind();


                //        }

                //        string query = "select left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + lblCat4.Text.Trim().ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'";
                //        SqlCommand cmd20 = new SqlCommand(query);

                //        DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);


                //        if (ds20.Tables[0].Rows.Count > 0)
                //        {
                //            rptdet4.DataSource = ds20.Tables[0];
                //            rptdet4.DataBind();


                //        }

                //        else
                //        {
                //            rptdet4.DataSource = null;
                //            rptdet4.DataBind();


                //        }






                //    }




                //}



                //else
                //{
                //    rptsec4.DataSource = null;
                //    rptsec4.DataBind();


                //}

























            }
        }



        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList10(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "(select distinct product_name from product_details where   product_name like @Search + '%') union (select sub_menu  from product_details where   sub_menu like @Search + '%') union (select menu_name  from product_details where   menu_name like @Search + '%') ";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_name"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }





    }
}