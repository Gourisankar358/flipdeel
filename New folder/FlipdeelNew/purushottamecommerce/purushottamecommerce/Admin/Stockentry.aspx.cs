using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Admin
{
    public partial class Stockentry : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from stockist where batchid='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                if (this.txtId.Text.Trim() == "")
                {
                    this.showmessage("Please write  id");
                    this.txtId.Focus();
                    return;
                }
                if (this.txtPass.Text.Trim() == "")
                {
                    this.showmessage("Please write password");
                    this.txtPass.Focus();
                    return;
                }
                if (this.txtName.Text.Trim() == "")
                {
                    this.showmessage("Please write name");
                    this.txtName.Focus();
                    return;
                }
                if (this.txtDate.Text.Trim() == "")
                {
                    this.showmessage("Please write date");
                    this.txtDate.Focus();
                    return;
                }
         

                if (this.txtContact.Text.Trim() != "" && this.txtContact.Text.Trim().Length != 10)
                {
                    this.showmessage("Please write 10 digit mobile no");
                    this.txtContact.Focus();
                    return;
                }



                if (this.txtEmail.Text.Trim() != "" && !(new Regex("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$")).Match(this.txtEmail.Text.Trim()).Success)
                {
                    this.showmessage("Please write valid email id");
                    this.txtEmail.Focus();
                    return;
                }
                if (txtPan.Text.Trim() != "")
                {

                    if (this.txtPan.Text.Trim().Length != 10)
                    {
                        this.showmessage("Please write 10 digit pan no");
                        this.txtPan.Focus();
                        return;
                    }


                }
                if (txtAadhaar.Text.Trim() != "")
                {

                    if (this.txtAadhaar.Text.Trim().Length != 12)
                    {
                        this.showmessage("Please write 12 digit aadhaar No.");
                        this.txtAadhaar.Focus();
                        return;
                    }


                }
              









                //string[] str = new string[35];
                //str[0] = "insert into cof( assid, password, name, date, batchid, status, address, contact, email, pan_no, aadhaar_no, account_no, account_type, ac_holder_name, bank_name, bank_branch, ifsc_code,ceoid) values('";
                //str[1] = this.txtId.Text.Trim();
                //str[2] = "','";
                //str[3] = this.txtPass.Text.Trim();
                //str[4] = "','";
                //str[5] = this.txtName.Text.Trim();
                //str[6] = "','";
                //DateTime dateTime1 = Convert.ToDateTime(dateTime);
                //str[7] = dateTime1.ToString("dd-MMM-yyyy");
                //str[8] = "','";
                //str[9] = this.lblBatch.Text.Trim();
                //str[10] = "','ACTIVE','";
                //str[11] = this.txtAddress.Text.Trim();
                //str[12] = "','";
                //str[13] = this.txtContact.Text.Trim();
                //str[14] = "','";
                //str[15] = this.txtEmail.Text.Trim();
                //str[16] = "','";
                //str[17] = this.txtPan.Text.Trim();
                //str[18] = "','";
                //str[19] = this.txtAadhaar.Text.Trim();
                //str[20] = "','";
                //str[21] = this.txtAccountNo.Text.Trim();
                //str[22] = "','";
                //str[23] = this.txtAccountType.Text.Trim();
                //str[24] = "','";
                //str[25] = this.txtAcHolderName.Text.Trim();
                //str[26] = "','";
                //str[27] = this.txtBankName.Text.Trim();
                //str[28] = "','";
                //str[29] = this.txtBranch.Text.Trim();
                //str[30] = "','";
                //str[31] = this.txtIFSCCode.Text.Trim();
                //str[32] = "','";
                //str[33] = this.txtSpId.Text.Trim();
                //str[34] = "')";
                //SqlCommand sqlCommand = new SqlCommand(string.Concat(str));
                //clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
                //string[] strArrays = new string[] { "insert into tbl_login(userid,password,loginperson,status) values('", this.txtId.Text.Trim(), "','", this.txtPass.Text.Trim(), "','COF','1')" };
                //SqlCommand sqlCommand1 = new SqlCommand(string.Concat(strArrays));
                //clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);







                SqlCommand cmd = new SqlCommand("stockentry");


                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@assid", txtId.Text.Trim());


                cmd.Parameters.AddWithValue("@password", txtPass.Text.Trim());

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@date", Convert.ToDateTime(dateTime).ToString("dd-MMM-yyyy"));
                cmd.Parameters.AddWithValue("@batchid", lblBatch.Text.Trim());

                cmd.Parameters.AddWithValue("@status", "ACTIVE");
                cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@contact", txtContact.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@pan_no", txtPan.Text.Trim());
                cmd.Parameters.AddWithValue("@aadhaar_no", txtAadhaar.Text.Trim());
                cmd.Parameters.AddWithValue("@account_no", txtAccountNo.Text.Trim());
                cmd.Parameters.AddWithValue("@account_type", txtAccountType.Text.Trim());
                cmd.Parameters.AddWithValue("@ac_holder_name", txtAcHolderName.Text.Trim());
                cmd.Parameters.AddWithValue("@bank_name", txtBankName.Text.Trim());
                cmd.Parameters.AddWithValue("@bank_branch", txtBranch.Text.Trim());
                cmd.Parameters.AddWithValue("@ifsc_code", txtIFSCCode.Text.Trim());



                cmd.Parameters.AddWithValue("@ceoid", "");

                cmd.Parameters.AddWithValue("@rankid", "");
                cmd.Parameters.AddWithValue("@rankname", "");



                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);




                int num = 0;
                int num1 = 0;
                int num2 = 0;
                int num3 = 0;
                int num4 = 0;
                int num5 = 0;
                int num6 = 0;
                int num7 = 0;
                int millisecond = DateTime.Now.Millisecond;
                num = int.Parse(millisecond.ToString());
                int second = DateTime.Now.Second;
                num1 = int.Parse(second.ToString()) + 25;
                int second1 = DateTime.Now.Second;
                num2 = int.Parse(second1.ToString()) + 112;
                int second2 = DateTime.Now.Second;
                num3 = int.Parse(second2.ToString()) + 199;
                int second3 = DateTime.Now.Second;
                num4 = int.Parse(second3.ToString()) + 161;
                int second4 = DateTime.Now.Second;
                num5 = int.Parse(second4.ToString()) + 12;
                int second5 = DateTime.Now.Second;
                num6 = int.Parse(second5.ToString()) + 15;
                int millisecond1 = DateTime.Now.Millisecond;
                num7 = int.Parse(millisecond1.ToString());
                int num8 = (new Random()).Next(1111, 9999);
                string str = num8.ToString();
                object[] objArray = new object[] { str, num7, num, num1, num2, num3, num4, num5, num6 };
                string str1 = string.Concat(objArray);
                string upper = str1.Substring(0, 6).ToUpper();
                string str2 = string.Concat("INV", upper);

        

                SqlCommand cmdup = new SqlCommand("update stockist set invoiceno='" + str2.ToString() + "' where assid='" + txtId.Text.Trim() + "'");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);






                if (txtEmail.Text.Trim() != "")
                {


                    System.Net.Mail.MailAddress SendFrom = new MailAddress("info@purushottamayurved.in");
                    MailAddress SendTo = new MailAddress(txtEmail.Text.Trim());
                    MailMessage MyMessage = new MailMessage(SendFrom, SendTo);
                    MyMessage.IsBodyHtml = true;
                    MyMessage.Subject = "Joining Details of Pururshottam Ayurveda";
                    string strBody = "<table><tr><td><b>WELCOME TO PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";


                    strBody += "<tr><td><b> Your  id:" + txtId.Text.Trim() + ",Password:" + txtPass.Text.Trim() + ".</b></td></tr>";

                    strBody += "<tr><td><b> Click the below link to go to our website.</b></td></tr>";

                    strBody += "<tr><td><b> http://purushottamayurved.in</b></td></tr>";

                    strBody += "<tr><td><b> Thank you for choosing PURUSHOTTAM AYURVED BUSINESS.</b></td></tr>";

                    strBody += "<tr><td><b> This is sytem generated email.Plz don't reply to this mail id.</b></td></tr>";

                    strBody += "<tr><td><b>Any query feel free to call us:7001471431</b></td></tr>";
                    strBody += "<tr><td><b>Email:support@purushottamayurved.in</b></td></tr>";
                    strBody += "</table>";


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









            }


       


            Response.Write("<script>alert('Entered successfully.Your id and password has been sent to your mail.');window.location='StockEntry.aspx';</script>");

        
        
        
        
        }












        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select assid from cof where   assid like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["assid"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }






        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList2(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select product_name from product_details where   product_name like @Search + '%'";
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
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            if (!base.IsPostBack)
            {
            

                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                TextBox str = this.txtDate;
                DateTime dateTime1 = Convert.ToDateTime(dateTime);
                str.Text = dateTime1.ToString("dd-MMM-yyyy");
                int num = 0;
                int num1 = 0;
                int num2 = 0;
                int num3 = 0;
                int num4 = 0;
                int num5 = 0;
                int num6 = 0;
                int num7 = 0;
                int millisecond = DateTime.Now.Millisecond;
                num = int.Parse(millisecond.ToString());
                int second = DateTime.Now.Second;
                num1 = int.Parse(second.ToString()) + 25;
                int second1 = DateTime.Now.Second;
                num2 = int.Parse(second1.ToString()) + 112;
                int second2 = DateTime.Now.Second;
                num3 = int.Parse(second2.ToString()) + 199;
                int second3 = DateTime.Now.Second;
                num4 = int.Parse(second3.ToString()) + 161;
                int second4 = DateTime.Now.Second;
                num5 = int.Parse(second4.ToString()) + 12;
                int second5 = DateTime.Now.Second;
                num6 = int.Parse(second5.ToString()) + 15;
                int millisecond1 = DateTime.Now.Millisecond;
                num7 = int.Parse(millisecond1.ToString());
                int num8 = (new Random()).Next(1111, 9999);
                string str1 = num8.ToString();
                object[] objArray = new object[] { str1, num7, num, num1, num2, num3, num4, num5, num6 };
                string str2 = string.Concat(objArray);
                string upper = str2.Substring(0, 6).ToUpper();
                string str3 = string.Concat("ST", upper);
                this.txtId.Text = str3.ToString();
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                this.ViewState["id"] = "";
     
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }




     


    }
}