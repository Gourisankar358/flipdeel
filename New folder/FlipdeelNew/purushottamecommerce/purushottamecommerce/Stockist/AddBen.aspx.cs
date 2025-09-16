using Credimond.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text.RegularExpressions;

namespace Credimond.Stockist
{
    public partial class AddBen : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["StockId"] == null || this.Session["StockId"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }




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
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }



        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            SqlCommand cmdcheck = new SqlCommand("select * from ben where batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);
            if (dscheck.Tables[0].Rows.Count == 0)
            {


                        DateTime serverTime = DateTime.Now;

                    DateTime utcTime = serverTime.ToUniversalTime();

                    // convert it to Utc using timezone setting of server computer

                    TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                    DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

              
                if (txtContact.Text.Trim() == "")
                {
                    showmessage("Please write mobile no");

                    txtContact.Focus();
                    return;


                }


                if (txtContact.Text.Trim() != "")
                {

                    if (txtContact.Text.Trim().Length != 10)
                    {
                        showmessage("Please write 10 digit mobile no.");

                        txtContact.Focus();
                        return;

                    }
                }


                if (txtEmail.Text.Trim() == "")
                {
                    showmessage("Please write email id");

                    txtEmail.Focus();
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

                if (TextBox1.Text.Trim() == "")
                {
                    showmessage("Please write bank name");

                    TextBox1.Focus();
                    return;


                }

                if (TextBox2.Text.Trim() == "")
                {
                    showmessage("Please write account holder name");

                    TextBox2.Focus();
                    return;


                }



                if (TextBox3.Text.Trim() == "")
                {
                    showmessage("Please write account no.");

                    TextBox3.Focus();
                    return;


                }
                SqlCommand cmdac = new SqlCommand("select acno from ben where acno='" + TextBox3.Text.Trim() + "'");

                DataSet dsac = clsDataElements.SelectStatement_passing_sqlcmd(cmdac);

                if (dsac.Tables[0].Rows.Count > 0)
                {

                    showmessage("Account no. already exists.");

                    TextBox3.Focus();
                    return;

                }

                if (TextBox4.Text.Trim() == "")
                {
                    showmessage("Please write ifsc code");

                    TextBox4.Focus();
                    return;


                }




                if (TextBox5.Text.Trim() == "")
                {
                    showmessage("Please write bank branch");

                    TextBox5.Focus();
                    return;


                }


        





                string ResponseString = "";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://api.bharatpays.in/api/va/create_payout_account?token=12ada6a0c8ddbf6caa8636b5442dcb37&bene_account_number=" + TextBox3.Text.Trim() + "&ifsc_code=" + TextBox4.Text.Trim() + "&recepient_name=" + TextBox2.Text.Trim() + "&email_id=" + txtEmail.Text.Trim() + "&mobile_number=" + txtContact.Text.Trim() + "");
                request.Method = "GET";
                request.Accept = "application/json"; //"application/xml";
                request.ContentType = "application/json"; //"application/xml";


               ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                WebResponse webResponse = request.GetResponse();
                Stream webStream = webResponse.GetResponseStream();
                StreamReader responseReader = new StreamReader(webStream);
                ResponseString = responseReader.ReadToEnd();
                responseReader.Close();

               string response = ResponseString;
                AddBenRespose responsedata = new JavaScriptSerializer().Deserialize<AddBenRespose>(response);





                SqlCommand cmdin = new SqlCommand("insert into ben(bankname,acname,acno,ifs,branch,batchid,userid,mobile,email,entrydate,benid) values('" + TextBox1.Text.Trim() + "','" + TextBox2.Text.Trim() + "','" + TextBox3.Text.Trim() + "','" + TextBox4.Text.Trim() + "','" + TextBox5.Text.Trim() + "','" + lblBatch.Text.Trim() + "','" + Session["StockId"].ToString() + "','" + txtContact.Text.Trim() + "','" + txtEmail.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + responsedata.data.bank_account_id.ToString() + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Entered successfully.');window.location='AddBen.aspx';", true);






        }







    }
}