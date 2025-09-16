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
    public partial class Profile : System.Web.UI.Page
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

        //protected void im_Click(object sender, ImageClickEventArgs e)
        //{

        //    ViewState["i"] = Convert.ToInt32(ViewState["i"]) + 1;

        //    if ( Convert.ToInt32(ViewState["i"])%2!=0)
        //    {
        //        txt_password.Attributes["type"] = "text";

        //        txt_password.Text = ViewState["password"].ToString();
        //     txt_password.TextMode = TextBoxMode.SingleLine;
        //        txt_password.BackColor = System.Drawing.Color.Transparent;

        //    }

   


        //    else
        //        {
        //            txt_password.Attributes["type"] = "password";

        //            txt_password.Text = ViewState["password"].ToString();
        //            txt_password.TextMode = TextBoxMode.Password;
        //            txt_password.BackColor = System.Drawing.Color.Transparent;

        //        }

  





        //}




        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (this.txt_firstname_p.Text.Trim() == "")
            {
                this.showmessage("Please write first name");
                this.txt_firstname_p.Focus();
                return;
            }
            if (this.txt_lasttname_p.Text.Trim() == "")
            {
                this.showmessage("Please write last name");
                this.txt_lasttname_p.Focus();
                return;
            }
            if (this.txt_email.Text.Trim() == "")
            {
                this.showmessage("Please write email id");
                this.txt_email.Focus();
                return;
            }
            if (!Regex.IsMatch(this.txt_email.Text.Trim(), "\\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\\Z"))
            {
                this.showmessage("Please write valid email id");
                this.txt_email.Focus();
                return;
            }
            if (this.txtPassword.Text.Trim() == "")
            {
                this.showmessage("Please write password");
                this.txtPassword.Focus();
                return;
            }
            if (this.txt_Phone_p.Text.Trim() == "")
            {
                this.showmessage("Please write mobile no");
                this.txt_Phone_p.Focus();
                return;
            }
            if (this.txt_Phone_p.Text.Trim().Length != 10)
            {
                this.showmessage("Please write 10 digit mobile no");
                this.txt_Phone_p.Focus();
                return;
            }
            if (this.txtState.Text.Trim() == "")
            {
                this.showmessage("Please write state");
                this.txtState.Focus();
                return;
            }
            if (this.txt_dist_p.Text.Trim() == "")
            {
                this.showmessage("Please write district");
                this.txt_dist_p.Focus();
                return;
            }
            if (this.txt_TownCity_p.Text.Trim() == "")
            {
                this.showmessage("Please write town/city");
                this.txt_TownCity_p.Focus();
                return;
            }
            if (this.txt_Street1_p.Text.Trim() == "")
            {
                this.showmessage("Please write house number and street name");
                this.txt_Street1_p.Focus();
                return;
            }
            if (this.txt_Pin_p.Text.Trim() == "")
            {
                this.showmessage("Please write pin code");
                this.txt_Pin_p.Focus();
                return;
            }
            string[] strArrays = new string[] { "update customerdetails set  FullName_first='", this.txt_firstname_p.Text.Trim(), "', FullName_last='", this.txt_lasttname_p.Text.Trim(), "',  State='", this.txtState.Text.Trim(), "', district='", this.txt_dist_p.Text.Trim(), "', City='", this.txt_TownCity_p.Text.Trim(), "', Address1='", this.txt_Street1_p.Text.Trim(), "',  PinCode='", this.txt_Pin_p.Text.Trim(), "', LandMark='", this.txt_Land_p.Text.Trim(), "',  Password='", this.txtPassword.Text.Trim(), "' where emailid='", this.txt_email.Text.Trim(), "'" };
            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Details updated successfully'); window.location='Profile.aspx';", true);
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


                txtPassword.BackColor = System.Drawing.Color.Transparent;

                //txtPassword.Attributes["type"] = "password";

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

                    txtPassword.Text = "";
                    this.txt_firstname_p.Text = dataSet1.Tables[0].Rows[0]["fullname_first"].ToString();
                    this.txt_lasttname_p.Text = dataSet1.Tables[0].Rows[0]["fullname_last"].ToString();
                    this.txt_Phone_p.Text = dataSet1.Tables[0].Rows[0]["mobileno"].ToString();
                    this.txtState.Text = dataSet1.Tables[0].Rows[0]["state"].ToString();
                    this.txt_dist_p.Text = dataSet1.Tables[0].Rows[0]["district"].ToString();
                    this.txt_TownCity_p.Text = dataSet1.Tables[0].Rows[0]["city"].ToString();
                    this.txt_Street1_p.Text = dataSet1.Tables[0].Rows[0]["address1"].ToString();
                    this.txt_Pin_p.Text = dataSet1.Tables[0].Rows[0]["pincode"].ToString();
                    this.txt_Land_p.Text = dataSet1.Tables[0].Rows[0]["landmark"].ToString();
                    this.txt_email.Text = dataSet1.Tables[0].Rows[0]["emailid"].ToString();
                    this.txtPassword.Text = dataSet1.Tables[0].Rows[0]["password"].ToString();

                    txtPassword.Attributes["value"] = txtPassword.Text;
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        //protected void Button1_Click(object sender, EventArgs e)
        //{


        //    if (txtOtp.Text.Trim() == "")
        //    {

        //        showmessage("Please write OTP");
        //        txtOtp.Focus();
        //        return;


        //    }

        //    SqlCommand cmdcehck = new SqlCommand("select otp from otp where upper(userid)='" + Session["UserID"].ToString().ToUpper() + "' and otp='"+txtOtp.Text.Trim()+"'");

        //    DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcehck);

        //    if (dscheck.Tables[0].Rows.Count == 0)
        //    {

        //        showmessage("Please write valid OTP");
         
        //        return;


        //    }


        //    SqlCommand cmdup = new SqlCommand("update customerdetails set mobileno='" + txt_Phone_p.Text.Trim() + "' where upper(emailid)='" + Session["UserID"].ToString().ToUpper() + "'");

        //    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);
        //    showmessage("Mobile no. has been updated successfully");

        //}

        //protected void Button2_Click(object sender, EventArgs e)
        //{



        //    int d11 = 0;
        //    int d12 = 0;
        //    int d13 = 0;
        //    int d14 = 0;
        //    int d15 = 0;
        //    int d16 = 0;
        //    int d17 = 0;
        //    int d18 = 0;



        //    d11 = Int32.Parse(DateTime.Now.Millisecond.ToString());


        //    d12 = Int32.Parse(DateTime.Now.Second.ToString()) + 25;
        //    d13 = Int32.Parse(DateTime.Now.Second.ToString()) + 112;
        //    d14 = Int32.Parse(DateTime.Now.Second.ToString()) + 199;
        //    d15 = Int32.Parse(DateTime.Now.Second.ToString()) + 161;
        //    d16 = Int32.Parse(DateTime.Now.Second.ToString()) + 12;
        //    d17 = Int32.Parse(DateTime.Now.Second.ToString()) + 15;
        //    d18 = Int32.Parse(DateTime.Now.Millisecond.ToString());
        //    Random newno1 = new Random();
        //    string ranno1 = newno1.Next(1111, 9999).ToString();
        //    string newpinno1 = ranno1 + d18 + d11 + d12 + d13 + d14 + d15 + d16 + d17;
        //    string pinnofinal1 = newpinno1.Substring(0, 6).ToUpper();



        //    SqlCommand cmd2 = new SqlCommand("delete from otp where userid='" + Session["UserID"].ToString() + "'");

        //    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd2);

        //    SqlCommand cmd4 = new SqlCommand("insert into otp(otp,userid) values('" + pinnofinal1 + "','" + Session["UserID"].ToString() + "')");

        //    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd4);


        //    System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
        //    MailAddress SendTo = new MailAddress(Session["UserID"].ToString());
        //    MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
        //    MyMessage.IsBodyHtml = true;
        //    MyMessage.Subject = "OTP for Pururshottam Ayurveda";
        //    string strBody = "<table>";

        //    strBody += "<tr><td><b>Your OTP:" + pinnofinal1 + ".</b></td></tr></table>";





        //    MyMessage.Body = strBody.ToString();
        //    SmtpClient emailClient = new SmtpClient();
        //    emailClient.Host = ("purushottamayurved.in");
        //    emailClient.Port = 25;
        //    emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
        //    emailClient.UseDefaultCredentials = false;
        //    //emailClient.EnableSsl = true;
        //    emailClient.Credentials = new System.Net.NetworkCredential("info@purushottamayurved.in", "Welcome@12345678#");
        //    emailClient.Send(MyMessage);

        //    showmessage("OTP has been sent to your mail successfully");



        //}


        protected void Button3_Click(object sender, EventArgs e)
        {

            Response.Redirect("Edit.aspx");

        }

        protected void btnSubmit_Click1(object sender, EventArgs e)
        {
            Response.Redirect("Edit2.aspx");
        }







    }
}