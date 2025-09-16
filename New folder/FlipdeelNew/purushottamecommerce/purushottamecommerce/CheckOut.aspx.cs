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
    public partial class CheckOut : System.Web.UI.Page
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
        protected void btnCreateAc_Click(object sender, EventArgs e)
        {
            try
            {
                if (HttpContext.Current.Session["UserID"] == null)
                {
                    base.Response.Redirect("Login.aspx");
                }
                else if (this.txt_firstname_p.Text.Trim() == "")
                {
                    this.showmessage("Please write first name");
                    this.txt_firstname_p.Focus();
                    return;
                }
                else if (this.txt_Phone_p.Text.Trim() == "")
                {
                    this.showmessage("Please write contact no");
                    this.txt_Phone_p.Focus();
                    return;
                }
                else if (this.txt_Pin_p.Text.Trim() == "")
                {
                    this.showmessage("Please write pin code");
                    this.txt_Pin_p.Focus();
                    return;
                }
                else if (!this.rad.Checked)
                {
                    this.showmessage("Please select payment mode");
                    this.rad.Focus();
                    return;
                }
                else
                {
                    if (HttpContext.Current.Session["OrderId"] == null)
                    {
                        string str = Convert.ToString(CommonMethod.GenerateRandomNo());
                        HttpContext.Current.Session["OrderId"] = str;
                    }
                    SqlCommand sqlCommand = new SqlCommand("ProOrder_alternative_address")
                    {
                        CommandType = CommandType.StoredProcedure
                    };
                    sqlCommand.Parameters.AddWithValue("@Action", "BookingConfirm");
                    sqlCommand.Parameters.AddWithValue("@EmailId", this.Session["UserID"].ToString().Trim());
                    sqlCommand.Parameters.AddWithValue("@FullName", string.Concat(this.txt_firstname_p.Text.Trim(), " ", this.txt_lasttname_p.Text.Trim()));
                    SqlParameterCollection parameters = sqlCommand.Parameters;
                    string[] strArrays = new string[] { this.txt_Street1_p.Text.Trim(), " ", this.txt_TownCity_p.Text.Trim(), " ", this.txt_dist_p.Text.Trim(), " ", this.txtState.Text.Trim() };
                    parameters.AddWithValue("@Address", string.Concat(strArrays));
                    sqlCommand.Parameters.AddWithValue("@PinCode", this.txt_Pin_p.Text.Trim());
                    sqlCommand.Parameters.AddWithValue("@LandMark", this.txt_Land_p.Text.Trim());
                    sqlCommand.Parameters.AddWithValue("@MobileNo", this.txt_Phone_p.Text.Trim());
                    sqlCommand.Parameters.AddWithValue("@cheque", "");
                    sqlCommand.Parameters.AddWithValue("@Discount", 0);
                    string ipAddress = CommonMethod.GetIpAddress();
                    sqlCommand.Parameters.AddWithValue("@BookingIP", ipAddress.Trim());
                    if (HttpContext.Current.Session["promo_status"] == null || HttpContext.Current.Session["promo_status"] != null)
                    {
                        sqlCommand.Parameters.AddWithValue("@PromoCode", "tt");
                    }
                    else
                    {
                        sqlCommand.Parameters.AddWithValue("@PromoCode", HttpContext.Current.Session["promo_code"]);
                    }
                    sqlCommand.Parameters.AddWithValue("@OrderId", HttpContext.Current.Session["OrderId"].ToString());
                    SqlParameter sqlParameter = new SqlParameter("@msg", SqlDbType.NChar, 50)
                    {
                        Direction = ParameterDirection.Output
                    };
                    sqlCommand.Parameters.Add(sqlParameter);
                    clsDataElements.Authenticate(sqlCommand);
                    string[] str1 = new string[] { "insert into orderdetails2(orderid,mode) values('" + HttpContext.Current.Session["OrderId"].ToString() + "','Cash on Delivery')" };
                    SqlCommand sqlCommand1 = new SqlCommand(string.Concat(str1));
                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);




                    System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
                    MailAddress SendTo = new MailAddress(Session["UserID"].ToString().Trim());
                    MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
                    MyMessage.IsBodyHtml = true;
                    MyMessage.Subject = "Pururshottam Ayurveda";
                    string strBody = "<table>";

                    strBody += "<tr><td><b>Your order for Purushottam Ayurveda has been sent.Order id is " + HttpContext.Current.Session["OrderId"].ToString() + ".</b></td></tr></table>";





                    MyMessage.Body = strBody.ToString();
                    SmtpClient emailClient = new SmtpClient();
                    emailClient.Host = ("purushottamayurved.in");
                    emailClient.Port = 25;
                    emailClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    emailClient.UseDefaultCredentials = false;
                    //emailClient.EnableSsl = true;
                    emailClient.Credentials = new System.Net.NetworkCredential("info@purushottamayurved.in", "Welcome@12345678#");
                    emailClient.Send(MyMessage);




                    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", string.Concat("window.location='success.aspx?orderid=", HttpContext.Current.Session["OrderId"].ToString(), "';"), true);
                }
            }
            catch (Exception exception)
            {
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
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
                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from tbl_login where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "' and loginperson='COF'"))).Tables[0].Rows.Count > 0)
                {
                    base.Response.Redirect("checkout2.aspx");
                }
                if (HttpContext.Current.Session["UserID"] == null)
                {
                    base.Response.Redirect("Login.aspx");
                    return;
                }
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from customerdetails where upper(emailid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count > 0)
                {
                    this.txt_firstname_p.Text = dataSet1.Tables[0].Rows[0]["fullname_first"].ToString();
                    this.txt_lasttname_p.Text = dataSet1.Tables[0].Rows[0]["fullname_last"].ToString();
                    this.txt_Phone_p.Text = dataSet1.Tables[0].Rows[0]["mobileno"].ToString();
                    this.txtState.Text = dataSet1.Tables[0].Rows[0]["state"].ToString();
                    this.txt_dist_p.Text = dataSet1.Tables[0].Rows[0]["district"].ToString();
                    this.txt_TownCity_p.Text = dataSet1.Tables[0].Rows[0]["city"].ToString();
                    this.txt_Street1_p.Text = dataSet1.Tables[0].Rows[0]["address1"].ToString();
                    this.txt_Pin_p.Text = dataSet1.Tables[0].Rows[0]["pincode"].ToString();
                    this.txt_Land_p.Text = dataSet1.Tables[0].Rows[0]["landmark"].ToString();
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}