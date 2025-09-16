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
    public partial class index : System.Web.UI.Page
    {





        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {




            DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select id,  '../ProductImg/'+files as filename, entry_date, link from banner order by id desc"));
            if (dataSet2.Tables[0].Rows.Count > 0)
            {
                rpt.DataSource = dataSet2.Tables[0];
                rpt.DataBind();

                //Repeater1.DataSource = dataSet2.Tables[0];
                //Repeater1.DataBind();


            }

            else
            {
                rpt.DataSource = null;
                rpt.DataBind();
                //Repeater1.DataSource = null;
                //Repeater1.DataBind();

            }





            SqlCommand cmdpr = new SqlCommand("select top 8 id,substring(product_name,0,10)+'....' as product_name,prophoto1 from product_details where 1=1 and operatorid='FLIPDEEL' and upper(isnull(status,''))<>'PENDING' order by id desc");

            DataSet dspr = clsDataElements.SelectStatement_passing_sqlcmd(cmdpr);

            if (dspr.Tables[0].Rows.Count > 0)
            {

                rptpr.DataSource = dspr.Tables[0];
                rptpr.DataBind();





            }
            else
            {


                rptpr.DataSource = null;
                rptpr.DataBind();


            }





            SqlCommand cmdnew1 = new SqlCommand("select p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Best Seller' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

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





            SqlCommand cmdnew3 = new SqlCommand("select p.id,p.prophoto1,substring(p.product_name,0,10)+'....' as product_name from product_details p inner join procat c on p.product_name=c.proname and p.operatorid=c.operatorid where c.catname='Top Deals' and upper(isnull(p.status,''))<>'PENDING' order by p.id desc");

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