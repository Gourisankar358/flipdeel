using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Net.Mail;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Text.RegularExpressions;
using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class ContactOld : System.Web.UI.Page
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