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

namespace purushottamecommerce.flip
{
    public partial class index : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                SqlCommand cmdr1 = new SqlCommand("select * from submenu where menu_id=5 order by submenu_id desc");

                DataSet dsr1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr1);

                if (dsr1.Tables[0].Rows.Count > 0)
                {
                    rpt1.DataSource = dsr1.Tables[0];
                    rpt1.DataBind();



                }
                else
                {
                    rpt1.DataSource = null;
                    rpt1.DataBind();





                }


                SqlCommand cmdr2 = new SqlCommand("select * from submenu where menu_id=6 order by submenu_id desc");

                DataSet dsr2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr2);

                if (dsr2.Tables[0].Rows.Count > 0)
                {
                    rpt2.DataSource = dsr2.Tables[0];
                    rpt2.DataBind();



                }
                else
                {
                    rpt2.DataSource = null;
                    rpt2.DataBind();






                }


                SqlCommand cmdr3 = new SqlCommand("select * from submenu where menu_id=7 order by submenu_id desc");

                DataSet dsr3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr3);

                if (dsr3.Tables[0].Rows.Count > 0)
                {
                    rpt3.DataSource = dsr3.Tables[0];
                    rpt3.DataBind();

                }
                else
                {
                    rpt3.DataSource = null;
                    rpt3.DataBind();

                }




                SqlCommand cmdr4 = new SqlCommand("select * from submenu where menu_id=8 order by submenu_id desc");

                DataSet dsr4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr4);

                if (dsr4.Tables[0].Rows.Count > 0)
                {
                    rpt4.DataSource = dsr4.Tables[0];
                    rpt4.DataBind();

                }
                else
                {
                    rpt4.DataSource = null;
                    rpt4.DataBind();


                }




                SqlCommand cmdr5 = new SqlCommand("select * from submenu where menu_id=9 order by submenu_id desc");

                DataSet dsr5 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr5);

                if (dsr5.Tables[0].Rows.Count > 0)
                {
                    rpt5.DataSource = dsr5.Tables[0];
                    rpt5.DataBind();

                }
                else
                {
                    rpt5.DataSource = null;
                    rpt5.DataBind();


                }



                SqlCommand cmdr6 = new SqlCommand("select * from submenu where menu_id=10 order by submenu_id desc");

                DataSet dsr6 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr6);

                if (dsr6.Tables[0].Rows.Count > 0)
                {
                    rpt6.DataSource = dsr6.Tables[0];
                    rpt6.DataBind();

                }
                else
                {
                    rpt6.DataSource = null;
                    rpt6.DataBind();

                }


                SqlCommand cmdfour = new SqlCommand("select * from four order by id desc");

                DataSet dsfour = clsDataElements.SelectStatement_passing_sqlcmd(cmdfour);

                if (dsfour.Tables[0].Rows.Count > 0)
                {


                    im1.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename1"].ToString();
                    im2.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename2"].ToString();


                    im3.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename3"].ToString();
                    im4.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename4"].ToString();



                    im5.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename5"].ToString();
                    im6.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename6"].ToString();


                    im7.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename7"].ToString();
                    im8.ImageUrl = "../ProductImg/" + dsfour.Tables[0].Rows[0]["filename8"].ToString();





                }






                SqlCommand cmdr7 = new SqlCommand("select * from submenu where menu_id=11 order by submenu_id desc");

                DataSet dsr7 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr7);

                if (dsr7.Tables[0].Rows.Count > 0)
                {
                    rpt7.DataSource = dsr7.Tables[0];
                    rpt7.DataBind();

                }
                else
                {
                    rpt7.DataSource = null;
                    rpt7.DataBind();

                }



                SqlCommand cmdr8 = new SqlCommand("select * from submenu where menu_id=12 order by submenu_id desc");

                DataSet dsr8 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr8);

                if (dsr8.Tables[0].Rows.Count > 0)
                {
                    rpt8.DataSource = dsr8.Tables[0];
                    rpt8.DataBind();

                }
                else
                {
                    rpt8.DataSource = null;
                    rpt8.DataBind();


                }





                SqlCommand cmdr9 = new SqlCommand("select * from submenu where menu_id=13 order by submenu_id desc");

                DataSet dsr9 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr9);

                if (dsr9.Tables[0].Rows.Count > 0)
                {
                    rpt9.DataSource = dsr9.Tables[0];
                    rpt9.DataBind();

                }
                else
                {
                    rpt9.DataSource = null;
                    rpt9.DataBind();


                }



                SqlCommand cmdr10 = new SqlCommand("select * from submenu where menu_id=14 order by submenu_id desc");

                DataSet dsr10 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr10);

                if (dsr10.Tables[0].Rows.Count > 0)
                {
                    rpt10.DataSource = dsr10.Tables[0];
                    rpt10.DataBind();

                }
                else
                {
                    rpt10.DataSource = null;
                    rpt10.DataBind();


                }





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









                SqlCommand cmdcat = new SqlCommand("select top 1 id,catname from cat  order by id desc");

                DataSet dscat = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat);

                if (dscat.Tables[0].Rows.Count > 0)
                {
                    rptsec.DataSource = dscat.Tables[0];
                    rptsec.DataBind();

                    int i = 0;
                    foreach (RepeaterItem rt in rptsec.Items)
                    {

               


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




                    }




                }



                else
                {
                    rptsec.DataSource = null;
                    rptsec.DataBind();


                }







                SqlCommand cmdcat2 = new SqlCommand("select top 2 id,catname from cat where id<(select top 1 id from cat  order by id desc)  order by id desc");

                DataSet dscat2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat2);

                if (dscat2.Tables[0].Rows.Count > 0)
                {
                    rptsec2.DataSource = dscat2.Tables[0];
                    rptsec2.DataBind();

                    int i = 0;
                    foreach (RepeaterItem rt in rptsec2.Items)
                    {




                        Label lblCat = (Label)rt.FindControl("lblCat");

                        Repeater rptdet2 = (Repeater)rt.FindControl("rptdet2");



                        SqlCommand cmd20 = new SqlCommand("select left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + lblCat.Text.Trim().ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'");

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




                    }




                }



                else
                {
                    rptsec2.DataSource = null;
                    rptsec2.DataBind();


                }







                SqlCommand cmdcat3 = new SqlCommand("select  id,catname from cat where id not in(select top 3 id from cat  order by id desc)  order by id desc");

                DataSet dscat3= clsDataElements.SelectStatement_passing_sqlcmd(cmdcat3);

                if (dscat3.Tables[0].Rows.Count > 0)
                {
                    rptsec3.DataSource = dscat3.Tables[0];
                    rptsec3.DataBind();

                    int i = 0;
                    foreach (RepeaterItem rt in rptsec3.Items)
                    {




                        Label lblCat = (Label)rt.FindControl("lblCat");

                        Repeater rptdet3 = (Repeater)rt.FindControl("rptdet3");



                        SqlCommand cmd20 = new SqlCommand("select left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + lblCat.Text.Trim().ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'");

                        DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);


                        if (ds20.Tables[0].Rows.Count > 0)
                        {
                            rptdet3.DataSource = ds20.Tables[0];
                            rptdet3.DataBind();


                        }

                        else
                        {
                            rptdet3.DataSource = null;
                            rptdet3.DataBind();


                        }




                    }




                }



                else
                {
                    rptsec3.DataSource = null;
                    rptsec3.DataBind();


                }






                SqlCommand cmdnew1 = new SqlCommand("select top 4 left(p.mrp,3)+'....' as mrp, p.price,p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Hot Deal in Fashion' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

                DataSet dsnew1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnew1);

                if (dsnew1.Tables[0].Rows.Count > 0)
                {

                    rptnew1.DataSource = dsnew1.Tables[0];
                    rptnew1.DataBind();

                }
                else
                {
                    rptnew1.DataSource = null;
                    rptnew1.DataBind();


                }


                SqlCommand cmdnew3 = new SqlCommand("select top 4 left(p.mrp,3)+'....' as mrp, p.price,p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Hot Deal in Fashion' and upper(isnull(p.status,''))<>'PENDING' and p.id not in(select top 4 p2.id from product_details p2 inner join procat c2 on p2.product_name=c2.proname and p2.operatorid=c2.operatorid where c2.catname='Hot Deal in Fashion' and upper(isnull(p2.status,''))<>'PENDING')  order by p.id desc");

                DataSet dsnew3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnew3);

                if (dsnew3.Tables[0].Rows.Count > 0)
                {

                    rptnew3.DataSource = dsnew3.Tables[0];
                    rptnew3.DataBind();

                }
                else
                {
                    rptnew3.DataSource = null;
                    rptnew3.DataBind();


                }






                SqlCommand cmdnew2 = new SqlCommand("select top 4 left(p.mrp,3)+'....' as mrp, p.price,p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Trending Products' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

                DataSet dsnew2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnew2);

                if (dsnew2.Tables[0].Rows.Count > 0)
                {

                    rptnew2.DataSource = dsnew2.Tables[0];
                    rptnew2.DataBind();

                }
                else
                {
                    rptnew2.DataSource = null;
                    rptnew2.DataBind();


                }


                SqlCommand cmdnew4 = new SqlCommand("select top 4 left(p.mrp,3)+'....' as mrp, p.price,p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Trending Products' and upper(isnull(p.status,''))<>'PENDING' and p.id not in(select top 4 p2.id from product_details p2 inner join procat c2 on p2.product_name=c2.proname and p2.operatorid=c2.operatorid where c2.catname='Trending Products' and upper(isnull(p2.status,''))<>'PENDING')  order by p.id desc");

                DataSet dsnew4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnew4);

                if (dsnew4.Tables[0].Rows.Count > 0)
                {

                    rptnew4.DataSource = dsnew4.Tables[0];
                    rptnew4.DataBind();

                }
                else
                {
                    rptnew4.DataSource = null;
                    rptnew4.DataBind();


                }




                SqlCommand cmdnew5 = new SqlCommand("select top 6 left(p.mrp,3)+'....' as mrp, p.price,p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='New Arrivals' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

                DataSet dsnew5= clsDataElements.SelectStatement_passing_sqlcmd(cmdnew5);

                if (dsnew5.Tables[0].Rows.Count > 0)
                {

                    rptnew5.DataSource = dsnew5.Tables[0];
                    rptnew5.DataBind();

                }
                else
                {
                    rptnew5.DataSource = null;
                    rptnew5.DataBind();


                }




                this.ltrBanner.Text = "";
                this.ltrStart.Text = "<ul class='carousel-indicators'>";
                DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select id,  '../ProductImg/'+files as filename, entry_date, link from banner order by id desc"));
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