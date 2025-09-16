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
    public partial class Login : System.Web.UI.Page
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
            if (!IsPostBack)
            {

                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();


                ViewState["id"] = "";
                ViewState["qty"] = "";

                if (Request.QueryString["id"] != null && Request.QueryString["qty"] != null)
                {

                    ViewState["id"] = Request.QueryString["id"];

                    ViewState["qty"] = Request.QueryString["qty"];

                }


            }

        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void bt4_click(object sender, EventArgs e)
        {

            if (txtMob.Text.Trim() == "")
            {

                showmessage("Please write mobile no.");
                txtMob.Focus();
                return;

            }


            if (txtPass.Text.Trim() == "")
            {

                showmessage("Please write password");
                txtPass.Focus();
                return;

            }



            SqlCommand cmdnewcheck2 = new SqlCommand("select userid,loginperson from tbl_login where  userid='" + txtMob.Text.Trim() + "' and password='" + txtPass.Text.Trim() + "' and (loginperson='CUSTOMER' or loginperson='COF')");

            DataSet dsnewcheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck2);

            if (dsnewcheck2.Tables[0].Rows.Count == 0)
            {

                showmessage("Please write valid mobile no. and password");
                txtMob.Focus();
                return;


            }



            HttpCookie cookie1 = new HttpCookie("cus", txtMob.Text.Trim());

            cookie1.Expires = Convert.ToDateTime("12-Aug-2029");
            Response.Cookies.Add(cookie1);



            HttpCookie cookie2 = new HttpCookie("person", dsnewcheck2.Tables[0].Rows[0]["loginperson"].ToString());

            cookie2.Expires = Convert.ToDateTime("12-Aug-2029");
            Response.Cookies.Add(cookie2);



            if (ViewState["id"] != "" && ViewState["qty"] != "")
            {




                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);


                SqlCommand cmdnewcheck = new SqlCommand("select batchid from batch where  batchid='" + lblBatch.Text.Trim() + "'");

                DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

                if (dsnewcheck.Tables[0].Rows.Count == 0)
                {




                    SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");


                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



                    SqlCommand cmdin2 = new SqlCommand("insert into CartDetails(userid,productid,quantity,entrydate) values('" + Request.Cookies["cus"].Value.ToString() + "','" + ViewState["id"].ToString() + "','" + ViewState["qty"].ToString() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "')");


                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);


                }

                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "window.location='cart.aspx';", true);

            }


            else
            {

                Response.Redirect("index.aspx");


            }






        }










    }
}