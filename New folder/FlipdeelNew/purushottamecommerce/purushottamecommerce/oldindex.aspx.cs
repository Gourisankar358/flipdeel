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
    public partial class oldindex : System.Web.UI.Page
    {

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
        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

    
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {

                //SqlCommand cmdr1 = new SqlCommand("select * from submenu where menu_id=5 order by submenu_id desc");

                //DataSet dsr1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr1);

                //if (dsr1.Tables[0].Rows.Count > 0)
                //{
                //    rpt1.DataSource = dsr1.Tables[0];
                //    rpt1.DataBind();

     

                //}
                //else
                //{
                //    rpt1.DataSource = null;
                //    rpt1.DataBind();

           



                //}


                //SqlCommand cmdr2 = new SqlCommand("select * from submenu where menu_id=6 order by submenu_id desc");

                //DataSet dsr2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr2);

                //if (dsr2.Tables[0].Rows.Count > 0)
                //{
                //    rpt2.DataSource = dsr2.Tables[0];
                //    rpt2.DataBind();
                   


                //}
                //else
                //{
                //    rpt2.DataSource = null;
                //    rpt2.DataBind();






                //}


                //SqlCommand cmdr3 = new SqlCommand("select * from submenu where menu_id=7 order by submenu_id desc");

                //DataSet dsr3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr3);

                //if (dsr3.Tables[0].Rows.Count > 0)
                //{
                //    rpt3.DataSource = dsr3.Tables[0];
                //    rpt3.DataBind();
         
                //}
                //else
                //{
                //    rpt3.DataSource = null;
                //    rpt3.DataBind();

                //}




                //SqlCommand cmdr4 = new SqlCommand("select * from submenu where menu_id=8 order by submenu_id desc");

                //DataSet dsr4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr4);

                //if (dsr4.Tables[0].Rows.Count > 0)
                //{
                //    rpt4.DataSource = dsr4.Tables[0];
                //    rpt4.DataBind();
                
                //}
                //else
                //{
                //    rpt4.DataSource = null;
                //    rpt4.DataBind();

              
                //}




                //SqlCommand cmdr5 = new SqlCommand("select * from submenu where menu_id=9 order by submenu_id desc");

                //DataSet dsr5 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr5);

                //if (dsr5.Tables[0].Rows.Count > 0)
                //{
                //    rpt5.DataSource = dsr5.Tables[0];
                //    rpt5.DataBind();
         
                //}
                //else
                //{
                //    rpt5.DataSource = null;
                //    rpt5.DataBind();

      
                //}



                //SqlCommand cmdr6 = new SqlCommand("select * from submenu where menu_id=10 order by submenu_id desc");

                //DataSet dsr6 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr6);

                //if (dsr6.Tables[0].Rows.Count > 0)
                //{
                //    rpt6.DataSource = dsr6.Tables[0];
                //    rpt6.DataBind();
           
                //}
                //else
                //{
                //    rpt6.DataSource = null;
                //    rpt6.DataBind();

                //}






                //SqlCommand cmdr7 = new SqlCommand("select * from submenu where menu_id=11 order by submenu_id desc");

                //DataSet dsr7 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr7);

                //if (dsr7.Tables[0].Rows.Count > 0)
                //{
                //    rpt7.DataSource = dsr7.Tables[0];
                //    rpt7.DataBind();
              
                //}
                //else
                //{
                //    rpt7.DataSource = null;
                //    rpt7.DataBind();

                //}



                //SqlCommand cmdr8 = new SqlCommand("select * from submenu where menu_id=12 order by submenu_id desc");

                //DataSet dsr8 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr8);

                //if (dsr8.Tables[0].Rows.Count > 0)
                //{
                //    rpt8.DataSource = dsr8.Tables[0];
                //    rpt8.DataBind();
              
                //}
                //else
                //{
                //    rpt8.DataSource = null;
                //    rpt8.DataBind();

           
                //}





                //SqlCommand cmdr9 = new SqlCommand("select * from submenu where menu_id=13 order by submenu_id desc");

                //DataSet dsr9 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr9);

                //if (dsr9.Tables[0].Rows.Count > 0)
                //{
                //    rpt9.DataSource = dsr9.Tables[0];
                //    rpt9.DataBind();

                //}
                //else
                //{
                //    rpt9.DataSource = null;
                //    rpt9.DataBind();

          
                //}



                //SqlCommand cmdr10 = new SqlCommand("select * from submenu where menu_id=14 order by submenu_id desc");

                //DataSet dsr10 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr10);

                //if (dsr10.Tables[0].Rows.Count > 0)
                //{
                //    rpt10.DataSource = dsr10.Tables[0];
                //    rpt10.DataBind();
     
                //}
                //else
                //{
                //    rpt10.DataSource = null;
                //    rpt10.DataBind();

          
                //}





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



                SqlCommand cmd = new SqlCommand("select * from banner2");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {

                    rptimg.DataSource = ds.Tables[0];
                    rptimg.DataBind();



                }

                else
                {

                    rptimg.DataSource =null;
                    rptimg.DataBind();


                }



                SqlCommand cmd1 = new SqlCommand("select f.filename1,s.menu_id,s.submenu_id from four f left outer join submenu s on f.cat1=s.menu_name and f.subcat1=s.submenu_name");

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






                SqlCommand cmd2 = new SqlCommand("select f.filename2,s.menu_id,s.submenu_id from four f left outer join submenu s on f.cat2=s.menu_name and f.subcat2=s.submenu_name");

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



                SqlCommand cmd3 = new SqlCommand("select f.filename3,s.menu_id,s.submenu_id from four f left outer join submenu s on f.cat3=s.menu_name and f.subcat3=s.submenu_name");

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





                SqlCommand cmd4 = new SqlCommand("select f.filename4,s.menu_id,s.submenu_id from four f left outer join submenu s on f.cat4=s.menu_name and f.subcat4=s.submenu_name");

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




                SqlCommand cmd20 = new SqlCommand("select p.mrp,p.price,p.id,p.prophoto1,substring(p.product_name,0,11)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='"+lblCat.Text.Trim().ToString().ToUpper()+"' and upper(isnull(p.status,''))<>'PENDING'");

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













                SqlCommand cmdcat2 = new SqlCommand("select  id,catname from cat where id not in(select top 2 id from cat order by id) order by id");

                DataSet dscat2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcat2);

                if (dscat2.Tables[0].Rows.Count > 0)
                {
                    rptsec2.DataSource = dscat2.Tables[0];
                    rptsec2.DataBind();

                    foreach (RepeaterItem rt in rptsec2.Items)
                    {

                        Label lblCat2 = (Label)rt.FindControl("lblCat2");

                        Repeater rptdet2 = (Repeater)rt.FindControl("rptdet2");




                        SqlCommand cmd20 = new SqlCommand("select p.mrp,p.price,p.id,p.prophoto1,substring(p.product_name,0,11)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + lblCat2.Text.Trim().ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'");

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























            }


        }






        //protected void OnItemDataBound(object sender, RepeaterItemEventArgs e)
        //{
        //    if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        //    {
        //        string cat = (e.Item.FindControl("lblCat") as Label).Text;
        //        Repeater rptdet = e.Item.FindControl("rptdet") as Repeater;


        //        SqlCommand cmd20 = new SqlCommand("select p.mrp,p.price,p.id,p.prophoto1,substring(p.product_name,0,11)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where upper(c.catname)='" + cat.ToString().ToUpper() + "' and upper(isnull(p.status,''))<>'PENDING'");

        //        DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);


        //        if (ds20.Tables[0].Rows.Count > 0)
        //        {
        //            rptdet.DataSource = ds20.Tables[0];
        //            rptdet.DataBind();


        //        }

        //        else
        //        {
        //            rptdet.DataSource = null;
        //            rptdet.DataBind();


        //        }
        //    }
        //}

















    }
}