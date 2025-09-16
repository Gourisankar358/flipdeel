using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;

using System.Net;
using System.Net.Mail;

using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class ForgetOld : System.Web.UI.Page
    {

        private CLSBAL balobj = new CLSBAL();


        [ScriptMethod]
        [WebMethod]
        public static List<string> GetPrCompletionList(string prefixText, int count)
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
        protected void btnSignIn_Click(object sender, EventArgs e)
        {
        
            try
            {


                if (txt_login_email.Text.Trim() == "")
                {

                    showmessage("Please write email id");
                    txt_login_email.Focus();
                    return;

                }

                SqlCommand cmdcehck = new SqlCommand("select * from customerdetails where upper(emailid)='" + txt_login_email.Text.Trim().ToString().ToUpper() + "'");

                DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcehck);

                if (dscheck.Tables[0].Rows.Count == 0)
                {

                    showmessage("Please write valid email id");
                    txt_login_email.Focus();
                    return;


                }

                System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
                MailAddress SendTo = new MailAddress(txt_login_email.Text.Trim());
                MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
                MyMessage.IsBodyHtml = true;
                MyMessage.Subject = "Registration password for Pururshottam Ayurveda";
                string strBody = "<table>";

                strBody += "<tr><td><b>Your Password:" + dscheck.Tables[0].Rows[0]["password"].ToString() + ".</b></td></tr></table>";





                MyMessage.Body = strBody.ToString();
                SmtpClient emailClient = new SmtpClient();
                emailClient.Host = ("purushottamayurved.in");
                emailClient.Port = 25;
                emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                emailClient.UseDefaultCredentials = false;
                //emailClient.EnableSsl = true;
                emailClient.Credentials = new System.Net.NetworkCredential("info@purushottamayurved.in", "Welcome@12345678#");
                emailClient.Send(MyMessage);

                panel1.Visible = true;


                //ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Password has been sent to your email. Please check it.');window.location='Forget.aspx';", true);
                  
      
            }
            catch (Exception exception)
            {
            }
        }
        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!base.IsPostBack)
            {
                panel1.Visible = false;

                this.ltrBrand.Text = "";
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from brandlogo_image order by id desc"));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        Literal literal = this.ltrBrand;
                        object text = literal.Text;
                        object[] item = new object[] { text, "<div class='slide' >\t<img src='ProductImg/", dataSet.Tables[0].Rows[i]["files"], "' class='img-responsive' alt='' width='336px' height='174px' >\t</div>" };
                        literal.Text = string.Concat(item);
                    }
                }
                else
                {
                    this.ltrBrand.Text = "";
                }
        
            }
        }


    }
}