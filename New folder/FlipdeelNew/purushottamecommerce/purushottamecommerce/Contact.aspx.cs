using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Net.Mail;
using System.Web.Script.Services;
using System.Web.Services;
using System.Configuration;
using System.Text.RegularExpressions;
using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class Contact : System.Web.UI.Page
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


            }

        }







        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void bt_click(object sender, EventArgs e)
        {

            if (txtName.Text.Trim() == "")
            {


                showmessage("Please write name");
                txtName.Focus();
                return;

            }



            if (txtEmail.Text.Trim() != "")
            {

                if (!Regex.IsMatch(this.txtEmail.Text.Trim(), "\\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\\Z"))
                {

                    showmessage("Please write valid email id");
                    txtEmail.Focus();
                    return;
                }

            }



            if (txtMob.Text.Trim() == "")
            {


                showmessage("Please write mobile no.");
                txtMob.Focus();
                return;

            }


            if (txtSub.Text.Trim() == "")
            {


                showmessage("Please write subject");
                txtSub.Focus();
                return;

            }


            if (txtMessage.Text.Trim() == "")
            {


                showmessage("Please write message");
                txtMessage.Focus();
                return;

            }



            System.Net.Mail.MailAddress SendFrom = new MailAddress("info@flipdeel.com");
            MailAddress SendTo = new MailAddress("info@flipdeel.com");
            MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
            MyMessage.IsBodyHtml = true;
            MyMessage.Subject = "Message from Contact page";
            string strBody = "<table>";

            strBody += "<tr><td><b>Name:" + txtName.Text.Trim() + " </b></td></tr>";
            strBody += "<tr><td><b>Mobile No.:" + txtMob.Text.Trim() + " </b></td></tr>";
            strBody += "<tr><td><b>Email Id:" + txtEmail.Text.Trim() + " </b></td></tr>";
            strBody += "<tr><td><b>Subject:" + txtSub.Text.Trim() + " </b></td></tr>";
            strBody += "<tr><td><b>Message:" + txtMessage.Text.Trim() + " </b></td></tr>";

            strBody += "</table>";


            MyMessage.Body = strBody.ToString();
            SmtpClient emailClient = new SmtpClient();
            emailClient.Host = ("flipdeel.com");
            emailClient.Port = 25;
            emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            emailClient.UseDefaultCredentials = false;
            //emailClient.EnableSsl = true;
            emailClient.Credentials = new System.Net.NetworkCredential("info@flipdeel.com", "Welcome@12345678#");
            emailClient.Send(MyMessage);



            showmessage("Message sent successfully");

            txtName.Text = "";
            txtEmail.Text = "";
            txtSub.Text = "";
            txtMessage.Text = "";
            txtMob.Text = "";





        }










    }
}