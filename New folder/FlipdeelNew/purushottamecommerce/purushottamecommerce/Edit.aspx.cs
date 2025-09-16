using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class Edit : System.Web.UI.Page
    {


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



     

        protected void Page_Load(object sender, EventArgs e)
        {

        





            if (HttpContext.Current.Session["UserID"] == null)
            {
                base.Response.Redirect("Login.aspx");
                return;
            }
            if (!base.IsPostBack)
            {
        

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
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from customerdetails where upper(emailid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count > 0)


                {
  
                    this.txt_Phone_p.Text = dataSet1.Tables[0].Rows[0]["mobileno"].ToString();
    
                    //txt_password.Attributes.Add(txt_password.Text,dataSet1.Tables[0].Rows[0]["password"].ToString());

                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void Button1_Click(object sender, EventArgs e)
        {


            if (txtOtp.Text.Trim() == "")
            {

                showmessage("Please write OTP");
                txtOtp.Focus();
                return;


            }

            SqlCommand cmdcehck = new SqlCommand("select otp from otp where upper(userid)='" + Session["UserID"].ToString().ToUpper() + "' and otp='"+txtOtp.Text.Trim()+"'");

            DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcehck);

            if (dscheck.Tables[0].Rows.Count == 0)
            {

                showmessage("Please write valid OTP");
         
                return;


            }
                       DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);
            
            SqlCommand cmdcehck2 = new SqlCommand("select time from otp where upper(userid)='" + Session["UserID"].ToString().ToUpper() + "' and otp='"+txtOtp.Text.Trim()+"'");

            DataSet dscheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcehck2);

            if (dscheck2.Tables[0].Rows.Count > 0)
            {

                if ( (Convert.ToDateTime(localTime) - Convert.ToDateTime(dscheck2.Tables[0].Rows[0]["time"])).TotalSeconds>120 )
                {

                    showmessage("2 minutes validity for otp is over. Please generate it again.");

                    SqlCommand cmd21 = new SqlCommand("delete from otp where userid='" + Session["UserID"].ToString() + "'");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd21);

                    return;
                }


            }

 




            SqlCommand cmdup = new SqlCommand("update customerdetails set mobileno='" + txt_Phone_p.Text.Trim() + "' where upper(emailid)='" + Session["UserID"].ToString().ToUpper() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);

            SqlCommand cmd2 = new SqlCommand("delete from otp where userid='" + Session["UserID"].ToString() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd2);


            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Mobile No. has been changed successfully');window.location='Profile.aspx';", true);

        }

        protected void Button2_Click(object sender, EventArgs e)
        {



            int d11 = 0;
            int d12 = 0;
            int d13 = 0;
            int d14 = 0;
            int d15 = 0;
            int d16 = 0;
            int d17 = 0;
            int d18 = 0;



            d11 = Int32.Parse(DateTime.Now.Millisecond.ToString());


            d12 = Int32.Parse(DateTime.Now.Second.ToString()) + 25;
            d13 = Int32.Parse(DateTime.Now.Second.ToString()) + 112;
            d14 = Int32.Parse(DateTime.Now.Second.ToString()) + 199;
            d15 = Int32.Parse(DateTime.Now.Second.ToString()) + 161;
            d16 = Int32.Parse(DateTime.Now.Second.ToString()) + 12;
            d17 = Int32.Parse(DateTime.Now.Second.ToString()) + 15;
            d18 = Int32.Parse(DateTime.Now.Millisecond.ToString());
            Random newno1 = new Random();
            string ranno1 = newno1.Next(1111, 9999).ToString();
            string newpinno1 = ranno1 + d18 + d11 + d12 + d13 + d14 + d15 + d16 + d17;
            string pinnofinal1 = newpinno1.Substring(0, 6).ToUpper();



            SqlCommand cmd2 = new SqlCommand("delete from otp where userid='" + Session["UserID"].ToString() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd2);


            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);



            SqlCommand cmd4 = new SqlCommand("insert into otp(otp,userid,time) values('" + pinnofinal1 + "','" + Session["UserID"].ToString() + "','"+Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss")+"')");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd4);


            System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
            MailAddress SendTo = new MailAddress(Session["UserID"].ToString());
            MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
            MyMessage.IsBodyHtml = true;
            MyMessage.Subject = "OTP for Pururshottam Ayurveda";
            string strBody = "<table>";

            strBody += "<tr><td><b>Your OTP:" + pinnofinal1 + ".</b></td></tr></table>";





            MyMessage.Body = strBody.ToString();
            SmtpClient emailClient = new SmtpClient();
            emailClient.Host = ("purushottamayurved.in");
            emailClient.Port = 25;
            emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
            emailClient.UseDefaultCredentials = false;
            //emailClient.EnableSsl = true;
            emailClient.Credentials = new System.Net.NetworkCredential("info@purushottamayurved.in", "Welcome@12345678#");
            emailClient.Send(MyMessage);

            showmessage("OTP has been sent to your mail successfully");



        }

        protected void Button3_Click(object sender, EventArgs e)
        {

            Response.Redirect("Edit.aspx");

        }

        protected void btnSubmit_Click1(object sender, EventArgs e)
        {

        }









    }
}