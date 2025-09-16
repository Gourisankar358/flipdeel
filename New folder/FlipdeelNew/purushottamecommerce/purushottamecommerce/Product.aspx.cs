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
    public partial class Product : System.Web.UI.Page
    {



        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {



                SqlCommand cmdnew2 = new SqlCommand("select p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Most Discount % Deals' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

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



                SqlCommand cmdnew4 = new SqlCommand("select top 8 p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Recently Viewed' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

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












                if (Page.Request["menu"] != null && Page.Request["submenu"] != null)
                {


                    SqlCommand cmdmenu = new SqlCommand("select * from submenu where menu_id='" + Page.Request["menu"] + "' and submenu_id='" + Page.Request["submenu"] + "'");


                    DataSet dsmenu = clsDataElements.SelectStatement_passing_sqlcmd(cmdmenu);

                    if (dsmenu.Tables[0].Rows.Count > 0)
                    {


                        string query = "select *,substring(product_name,0,10)+'....' as product_name2,left(mrp,3)+'....' as mrp2,left(price,3)+'....' as price2 from product_details where upper(menu_name)='" + dsmenu.Tables[0].Rows[0]["menu_name"].ToString().ToUpper() + "' and upper(sub_menu)='" + dsmenu.Tables[0].Rows[0]["submenu_name"].ToString().ToUpper() + "' and upper(isnull(status,''))<>'PENDING' order by id desc";

                        SqlCommand cmd20 = new SqlCommand(query);

                        DataSet ds20 = clsDataElements.SelectStatement_passing_sqlcmd(cmd20);


                        if (ds20.Tables[0].Rows.Count > 0)
                        {
                            rpt.DataSource = ds20.Tables[0];
                            rpt.DataBind();


                        }

                        else
                        {
                            rpt.DataSource = null;
                            rpt.DataBind();


                        }

                    }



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