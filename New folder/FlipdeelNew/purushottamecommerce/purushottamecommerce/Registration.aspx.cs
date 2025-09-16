using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

using System.Web.Script.Services;
using System.Web.Services;
namespace purushottamecommerce
{
    public partial class Registration : System.Web.UI.Page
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

               

            }

        }
        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }


        protected void bt_click(object sender, EventArgs e)
        {





            SqlCommand cmdnewcheck = new SqlCommand("select batchid from CustomerDetails where  batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

            if (dsnewcheck.Tables[0].Rows.Count == 0)
            {



                if (txtName.Text.Trim() == "")
                {

                    showmessage("Please write name");
                    txtName.Focus();
                    return;

                }


                if (txtMob.Text.Trim() == "")
                {

                    showmessage("Please write mobile no.");
                    txtMob.Focus();
                    return;

                }



                if (txtMob.Text.Trim().Length != 10)
                {

                    showmessage("Please write 10 digit mobile no.");
                    txtMob.Focus();
                    return;

                }




                SqlCommand cmdnewcheck2 = new SqlCommand("select userid from tbl_login where  userid='" + txtMob.Text.Trim() + "'");

                DataSet dsnewcheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck2);

                if (dsnewcheck2.Tables[0].Rows.Count > 0)
                {

                    showmessage("Mobile no. already exists");
                    txtMob.Focus();
                    return;


                }


                if (txtEmail.Text.Trim() != "" && !(new Regex("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$")).Match(this.txtEmail.Text.Trim()).Success)
                {



                    this.showmessage("Please write valid email id");
                    this.txtEmail.Focus();
                    return;
                }


                if (txtPass.Text.Trim() == "")
                {

                    showmessage("Please write password");
                    txtPass.Focus();
                    return;

                }


                if (txtAddress.Text.Trim() == "")
                {

                    showmessage("Please write address");
                    txtAddress.Focus();
                    return;

                }

                if (txtCity.Text.Trim() == "")
                {

                    showmessage("Please write city");
                    txtCity.Focus();
                    return;

                }


                if (txtState.Text.Trim() == "")
                {

                    showmessage("Please write state");
                    txtState.Focus();
                    return;

                }







                if (txtPin.Text.Trim() == "")
                {

                    showmessage("Please write pin code");
                    txtPin.Focus();
                    return;

                }



                if (txtPin.Text.Trim().Length != 6)
                {

                    showmessage("Please write 6 digit pin code");
                    txtPin.Focus();
                    return;

                }










                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);






                SqlCommand cmdin = new SqlCommand("insert into customerdetails(mobileno,name,joindate,address,emailid,batchid,landmark,city,state,pincode,password) values('" + txtMob.Text.Trim() + "','" + txtName.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + txtAddress.Text.Trim() + "','" + txtEmail.Text.Trim() + "','" + lblBatch.Text.Trim() + "','" + txtLand.Text.Trim() + "','" + txtCity.Text.Trim() + "','" + txtState.Text.Trim() + "','" + txtPin.Text.Trim() + "','" + txtPass.Text.Trim() + "')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



                SqlCommand cmdin2 = new SqlCommand("insert into tbl_login(userid,password,loginperson,status) values('" + txtMob.Text.Trim() + "','" + txtPass.Text.Trim() + "','CUSTOMER','1')");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);



            }





            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Entered successfully.');window.location='Registration.aspx';", true);






        }















    }
}