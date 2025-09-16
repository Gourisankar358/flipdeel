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
namespace purushottamecommerce
{
    public partial class index2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {


                if (Request.QueryString["menu_id"] != null)
                {


                    SqlCommand cmdcat8 = new SqlCommand("select * from submenu where menu_id='" + Request.QueryString["menu_id"].ToString() + "'");

                    DataSet dscat8 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat8);

                    if (dscat8.Tables[0].Rows.Count > 0)
                    {
                        rptsub.DataSource = dscat8.Tables[0];
                        rptsub.DataBind();





                        }





                    else
                    {
                        rptsub.DataSource = null;
                        rptsub.DataBind();


                    }



                }
                else
                {

                    Response.Redirect("index.aspx");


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





                SqlCommand cmdcat = new SqlCommand("select top 2 id,catname from cat order by id");

                DataSet dscat = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat);

                if (dscat.Tables[0].Rows.Count > 0)
                {
                    rptsec.DataSource = dscat.Tables[0];
                    rptsec.DataBind();

                    foreach (RepeaterItem rt in rptsec.Items)
                    {

                        Label lblCat = (Label)rt.FindControl("lblCat");

                        Repeater rptdet = (Repeater)rt.FindControl("rptdet");


                        Repeater rptimg = (Repeater)rt.FindControl("rptimg");



                        SqlCommand cmd = new SqlCommand("select * from banner2 where upper(cat)='" + lblCat.Text.Trim().ToString().ToUpper() + "'");

                        DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            rptimg.DataSource = ds.Tables[0];
                            rptimg.DataBind();



                        }

                        else
                        {

                            rptimg.DataSource = null;
                            rptimg.DataBind();


                        }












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









                SqlCommand cmdcat2 = new SqlCommand("select top 2 id,catname from cat where id not in(select top 2 id from cat order by id) order by id");

                DataSet dscat2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat2);

                if (dscat2.Tables[0].Rows.Count > 0)
                {
                    rptsec2.DataSource = dscat2.Tables[0];
                    rptsec2.DataBind();

                    foreach (RepeaterItem rt in rptsec2.Items)
                    {

                        Label lblCat2 = (Label)rt.FindControl("lblCat2");

                        Repeater rptdet2 = (Repeater)rt.FindControl("rptdet2");


                        Repeater rptimg = (Repeater)rt.FindControl("rptimg");



                        SqlCommand cmd = new SqlCommand("select * from banner2 where upper(cat)='" + lblCat2.Text.Trim().ToString().ToUpper() + "'");

                        DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            rptimg.DataSource = ds.Tables[0];
                            rptimg.DataBind();



                        }

                        else
                        {

                            rptimg.DataSource = null;
                            rptimg.DataBind();


                        }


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






                    }




                }



                else
                {
                    rptsec2.DataSource = null;
                    rptsec2.DataBind();


                }





                SqlCommand cmd11 = new SqlCommand("select f.filename1,s.menu_id from four2 f left outer join menu s on f.cat1=s.menu_name");

                DataSet ds11 = clsDataElements.SelectStatement_passing_sqlcmd(cmd11);

                if (ds11.Tables[0].Rows.Count > 0)
                {

                    Repeater1.DataSource = ds11.Tables[0];
                    Repeater1.DataBind();



                }

                else
                {

                    Repeater1.DataSource = null;
                    Repeater1.DataBind();


                }






                SqlCommand cmd22 = new SqlCommand("select f.filename2,s.menu_id from four2 f left outer join menu s on f.cat2=s.menu_name");

                DataSet ds22 = clsDataElements.SelectStatement_passing_sqlcmd(cmd22);

                if (ds22.Tables[0].Rows.Count > 0)
                {

                    Repeater2.DataSource = ds22.Tables[0];
                    Repeater2.DataBind();



                }

                else
                {

                    Repeater2.DataSource = null;
                    Repeater2.DataBind();


                }



                SqlCommand cmd23 = new SqlCommand("select f.filename3,s.menu_id from four2 f left outer join menu s on f.cat3=s.menu_name");

                DataSet ds23 = clsDataElements.SelectStatement_passing_sqlcmd(cmd23);

                if (ds23.Tables[0].Rows.Count > 0)
                {

                    Repeater3.DataSource = ds23.Tables[0];
                    Repeater3.DataBind();



                }

                else
                {

                    Repeater3.DataSource = null;
                    Repeater3.DataBind();


                }





                SqlCommand cmd24 = new SqlCommand("select f.filename4,s.menu_id from four2 f left outer join menu s on f.cat4=s.menu_name");

                DataSet ds24 = clsDataElements.SelectStatement_passing_sqlcmd(cmd24);

                if (ds24.Tables[0].Rows.Count > 0)
                {

                    Repeater4.DataSource = ds24.Tables[0];
                    Repeater4.DataBind();



                }

                else
                {

                    Repeater4.DataSource = null;
                    Repeater4.DataBind();


                }




                SqlCommand cmdcat4 = new SqlCommand("select id,catname from cat where id not in(select top 4 id from cat order by id) order by id");

                DataSet dscat4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat4);

                if (dscat4.Tables[0].Rows.Count > 0)
                {
                    rptsec4.DataSource = dscat4.Tables[0];
                    rptsec4.DataBind();

                    foreach (RepeaterItem rt in rptsec4.Items)
                    {

                        Label lblCat4 = (Label)rt.FindControl("lblCat4");

                        Repeater rptdet4 = (Repeater)rt.FindControl("rptdet4");


                        Repeater rptimg = (Repeater)rt.FindControl("rptimg");



                        SqlCommand cmd = new SqlCommand("select * from banner2 where upper(cat)='" + lblCat4.Text.Trim().ToString().ToUpper() + "'");

                        DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                        if (ds.Tables[0].Rows.Count > 0)
                        {

                            rptimg.DataSource = ds.Tables[0];
                            rptimg.DataBind();



                        }

                        else
                        {

                            rptimg.DataSource = null;
                            rptimg.DataBind();


                        }


                        SqlCommand cmd20 = new SqlCommand("select left(p.mrp,3)+'....' as mrp,left(p.price,3)+'....' as price,p.id,p.prophoto1,substring(p.product_name,0,5)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + lblCat4.Text.Trim().ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'");

                        DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);


                        if (ds20.Tables[0].Rows.Count > 0)
                        {
                            rptdet4.DataSource = ds20.Tables[0];
                            rptdet4.DataBind();


                        }

                        else
                        {
                            rptdet4.DataSource = null;
                            rptdet4.DataBind();


                        }






                    }




                }



                else
                {
                    rptsec4.DataSource = null;
                    rptsec4.DataBind();


                }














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