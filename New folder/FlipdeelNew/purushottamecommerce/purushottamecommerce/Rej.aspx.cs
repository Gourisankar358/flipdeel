using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;
using System.Configuration;

using System.Collections.Generic;

namespace purushottamecommerce
{
    public partial class Rej : System.Web.UI.Page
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




        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["cus"] == null || Request.Cookies["person"] == null)
            {


                Response.Redirect("login.aspx");



            }

            if (!IsPostBack)
            {


                ViewState["change"] = "";



                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();



                SqlCommand cmd = new SqlCommand("select o.*,p.prophoto1 from orderdetails o inner join product_details p on o.productid=p.id where o.userid='" + Request.Cookies["cus"].Value.ToString() + "' and upper(isnull(o.status,''))='CANCELLED' order by cast(o.candate as datetime) desc");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {

                    rpt.DataSource = ds.Tables[0];
                    rpt.DataBind();


                }

                else
                {


                    rpt.DataSource = null;
                    rpt.DataBind();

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

            LinkButton btn = (LinkButton)sender;

            string a = btn.CommandArgument;

            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);



            SqlCommand cmdup = new SqlCommand("update orderdetails set status='CANCELLED',candate='" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "',canby='" + Request.Cookies["cus"].Value.ToString() + "' where slno='" + a.ToString() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);



            SqlCommand cmd = new SqlCommand("select o.*,p.prophoto1 from orderdetails o inner join product_details p on o.productid=p.id where o.userid='" + Request.Cookies["cus"].Value.ToString() + "' and upper(isnull(o.status,''))='PENDING' order by o.slno desc");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {

                rpt.DataSource = ds.Tables[0];
                rpt.DataBind();


            }

            else
            {


                rpt.DataSource = null;
                rpt.DataBind();

            }

            showmessage("Cancelled Successfully.");


        }













    }
}