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
    public partial class CheckOut2 : System.Web.UI.Page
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
                 if (this.txt_firstname_p.Text.Trim() == "")
                {
                    this.showmessage("Please write first name");
                    this.txt_firstname_p.Focus();
                    return;
                }
                 if (this.txt_Phone_p.Text.Trim() == "")
                {
                    this.showmessage("Please write contact no");
                    this.txt_Phone_p.Focus();
                    return;
                }

                // if (txtCoupon.Text.Trim() != "")
                //{

                //    SqlCommand cmd2 = new SqlCommand("select no from coupon where  assignid='"+HttpContext.Current.Session["UserID"].ToString() +"' and type='UNUSED' and no='"+txtCoupon.Text.Trim()+"'");

                //    DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

                //    if (ds2.Tables[0].Rows.Count == 0)
                //    {

                //        showmessage("This coupon is not valid");
                //        txtCoupon.Focus();
                //        return;

                //    }


                //}


            //else if (this.txtEmail.Text.Trim() == "")
                //{
                //    this.showmessage("Please write email id");
                //    this.txtEmail.Focus();
                //    return;
                //}

                 if (!(this.ddl.SelectedItem.Text == "Cheque") || !(this.txtCheque.Text.Trim() == ""))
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
                    sqlCommand.Parameters.AddWithValue("@FullName", this.txt_firstname_p.Text.Trim());
                    sqlCommand.Parameters.AddWithValue("@Address", this.txt_Street1_p.Text.Trim());
                    sqlCommand.Parameters.AddWithValue("@PinCode", "");
                    sqlCommand.Parameters.AddWithValue("@LandMark", "");
                    sqlCommand.Parameters.AddWithValue("@MobileNo", this.txt_Phone_p.Text.Trim());
                    sqlCommand.Parameters.AddWithValue("@cheque", this.txtCheque.Text.Trim());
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
                    decimal num = new decimal(0);
                    string str1 = "";
                    string str2 = "";
                    string str3 = "";
                    SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select * from orderdetails where orderid='", HttpContext.Current.Session["OrderId"].ToString(), "'"));
                    DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                        {
                            num += Convert.ToDecimal(dataSet.Tables[0].Rows[i]["price"]);
                        }
                    }
                    str1 = num.ToString("F2");
                    //decimal num1 = (Convert.ToDecimal(str1) * new decimal(25)) / new decimal(100);
                    //str2 = num1.ToString("F2");
                    //decimal num2 = Math.Round(Convert.ToDecimal(str1) - Convert.ToDecimal(str2), 0, MidpointRounding.AwayFromZero);
                    //str3 = num2.ToString("F0");

                    //if (txtPer.Text.Trim() == "")
                    //{

                    //    txtPer.Text = "0";
                    //}


                    string[] strArrays = new string[] { "insert into orderdetails2(orderid,type,amount,mode,payable) values('", HttpContext.Current.Session["OrderId"].ToString(), "','Retailer','", str1, "','", this.ddl.SelectedItem.Text, "','",str1, "')" };
                    SqlCommand sqlCommand2 = new SqlCommand(string.Concat(strArrays));
                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);


                    DateTime universalTime = DateTime.Now.ToUniversalTime();
                    DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

                    SqlCommand cmdup2 = new SqlCommand("update orderdetails set chequeno='" + txtNo.Text.Trim() + "',bankname='" + txtBName.Text.Trim() + "' where orderid='" + HttpContext.Current.Session["OrderId"].ToString() + "'");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup2);


                    //SqlCommand cmdup4 = new SqlCommand("update coupon set type='USED',orderid='" + HttpContext.Current.Session["OrderId"].ToString() + "',usedate='"+Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"' where no='" + txtCoupon.Text.Trim() + "'");

                    //clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup4);



                    if (txtEmail.Text.Trim() != "")
                    {


                        System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
                        MailAddress SendTo = new MailAddress(txtEmail.Text.Trim());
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

                    }






                    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", string.Concat("window.location='success.aspx?orderid=", HttpContext.Current.Session["OrderId"].ToString(), "';"), true);
                }
                else
                {
                    this.showmessage("Please write cheque details");
                    this.txtCheque.Focus();
                    return;
                }
            }
            catch (Exception exception)
            {
            }
        }

        protected void ddl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.ddl.SelectedItem.Text == "Cheque")
            {
                this.p1.Visible = true;
                return;
            }
            this.p1.Visible = false;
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
                this.p1.Visible = false;
                if (HttpContext.Current.Session["UserID"] == null)
                {
                    base.Response.Redirect("Login.aspx");
                    return;
                }
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from cof where upper(assid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count > 0)
                {
                    this.txt_firstname_p.Text = dataSet1.Tables[0].Rows[0]["name"].ToString();
                    this.txt_Phone_p.Text = dataSet1.Tables[0].Rows[0]["contact"].ToString();
                    this.txt_Street1_p.Text = dataSet1.Tables[0].Rows[0]["address"].ToString();
                    this.txtEmail.Text = dataSet1.Tables[0].Rows[0]["Email"].ToString();
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }




        //protected void txtCoupon_TextChanged(object sender, EventArgs e)
        //{
        //    if (txtCoupon.Text.Trim() != "")
        //    {

        //        SqlCommand cmd2 = new SqlCommand("select per from coupon where   no='" + txtCoupon.Text.Trim() + "'");

        //            DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

        //            if (ds2.Tables[0].Rows.Count > 0)
        //            {
        //                txtPer.Text = ds2.Tables[0].Rows[0]["per"].ToString();

        //            }

        //    }
        //    else
        //    {

        //        txtPer.Text = "";


        //    }





        //}



    }
}