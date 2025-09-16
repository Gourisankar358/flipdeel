using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.Script.Services;
namespace purushottamecommerce
{
    public partial class Web : System.Web.UI.MasterPage
    {
        private static decimal total;

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);


        //[ScriptMethod]
        //[WebMethod]
        //public static List<string> GetCompletionList(string prefixText, int count)
        //{
        //    List<string> strs;
        //    using (SqlConnection sqlConnection = new SqlConnection())
        //    {
        //        sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
        //        using (SqlCommand sqlCommand = new SqlCommand())
        //        {
        //            sqlCommand.CommandText = "select distinct product_name from product_details where   product_name like @Search + '%'";
        //            sqlCommand.Parameters.AddWithValue("@Search", prefixText);
        //            sqlCommand.Connection = sqlConnection;
        //            sqlConnection.Open();
        //            List<string> strs1 = new List<string>();
        //            using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
        //            {
        //                while (sqlDataReader.Read())
        //                {
        //                    strs1.Add(sqlDataReader["product_name"].ToString());
        //                }
        //            }
        //            sqlConnection.Close();
        //            strs = strs1;
        //        }
        //    }
        //    return strs;
        //}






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


        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {




                SqlCommand cmdr1 = new SqlCommand("select * from submenu where menu_id=5 order by submenu_id desc");

                DataSet dsr1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr1);

                if (dsr1.Tables[0].Rows.Count > 0)
                {


                    rptres1.DataSource = dsr1.Tables[0];
                    rptres1.DataBind();

                    Repeater1.DataSource = dsr1.Tables[0];
                    Repeater1.DataBind();


                }
                else
                {


                    rptres1.DataSource = null;
                    rptres1.DataBind();

                    Repeater1.DataSource = null;
                    Repeater1.DataBind();

                }


                SqlCommand cmdr2 = new SqlCommand("select * from submenu where menu_id=7 order by submenu_id desc");

                DataSet dsr2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr2);

                if (dsr2.Tables[0].Rows.Count > 0)
                {

                    rptres2.DataSource = dsr2.Tables[0];
                    rptres2.DataBind();

                    Repeater2.DataSource = dsr2.Tables[0];
                    Repeater2.DataBind();
                }
                else
                {




                    rptres2.DataSource = null;
                    rptres2.DataBind();

                    Repeater2.DataSource = null;
                    Repeater2.DataBind();

                }


                SqlCommand cmdr3 = new SqlCommand("select * from submenu where menu_id=9 order by submenu_id desc");

                DataSet dsr3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr3);

                if (dsr3.Tables[0].Rows.Count > 0)
                {

                    rptres3.DataSource = dsr3.Tables[0];
                    rptres3.DataBind();

                    Repeater3.DataSource = dsr3.Tables[0];
                    Repeater3.DataBind();

                }
                else
                {


                    rptres3.DataSource = null;
                    rptres3.DataBind();


                    Repeater3.DataSource = null;
                    Repeater3.DataBind();

                }




                SqlCommand cmdr4 = new SqlCommand("select * from submenu where menu_id=10 order by submenu_id desc");

                DataSet dsr4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr4);

                if (dsr4.Tables[0].Rows.Count > 0)
                {

                    rptres4.DataSource = dsr4.Tables[0];
                    rptres4.DataBind();


                    Repeater4.DataSource = dsr4.Tables[0];
                    Repeater4.DataBind();


                }
                else
                {


                    rptres4.DataSource = null;
                    rptres4.DataBind();

                    Repeater4.DataSource = null;
                    Repeater4.DataBind();


                }




                SqlCommand cmdr5 = new SqlCommand("select * from submenu where menu_id=11 order by submenu_id desc");

                DataSet dsr5 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr5);

                if (dsr5.Tables[0].Rows.Count > 0)
                {

                    rptres5.DataSource = dsr5.Tables[0];
                    rptres5.DataBind();


                    Repeater5.DataSource = dsr5.Tables[0];
                    Repeater5.DataBind();


                }
                else
                {


                    rptres5.DataSource = null;
                    rptres5.DataBind();

                    Repeater5.DataSource = null;
                    Repeater5.DataBind();


                }



                SqlCommand cmdr6 = new SqlCommand("select * from submenu where menu_id=12 order by submenu_id desc");

                DataSet dsr6 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr6);

                if (dsr6.Tables[0].Rows.Count > 0)
                {

                    rptres6.DataSource = dsr6.Tables[0];
                    rptres6.DataBind();

                    Repeater6.DataSource = dsr6.Tables[0];
                    Repeater6.DataBind();


                }
                else
                {


                    rptres6.DataSource = null;
                    rptres6.DataBind();



                    Repeater6.DataSource = null;
                    Repeater6.DataBind();

                }






                SqlCommand cmdr7 = new SqlCommand("select * from submenu where menu_id=13 order by submenu_id desc");

                DataSet dsr7 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr7);

                if (dsr7.Tables[0].Rows.Count > 0)
                {

                    rptres7.DataSource = dsr7.Tables[0];
                    rptres7.DataBind();

                    Repeater7.DataSource = dsr7.Tables[0];
                    Repeater7.DataBind();



                }
                else
                {


                    rptres7.DataSource = null;
                    rptres7.DataBind();


                    Repeater7.DataSource = null;
                    Repeater7.DataBind();



                }











            }


        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
        protected void lnk_click(object sender, EventArgs e)
        {


            //if (txtSearch.Text.Trim() == "")
            //{

            //    showmessage("Please write product name");
            //    txtSearch.Focus();
            //    return;


            //}










        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {



            //SqlCommand cmdcheck = new SqlCommand("select product_name from product_details where upper(product_name)='" + txtSearch.Text.Trim().ToString().ToUpper() + "'");

            //DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);

            //if (dscheck.Tables[0].Rows.Count == 0)
            //{
            //    showmessage("Please write valid product name");
            //    txtSearch.Focus();
            //    return;


            //}



            //Response.Redirect("Search.aspx?pname=" + Server.UrlEncode(txtSearch.Text.Trim().ToString().ToUpper()) + "");




        }


        protected void bt_click(object sender, EventArgs e)
        {

            showmessage("test");


        }





    }
}