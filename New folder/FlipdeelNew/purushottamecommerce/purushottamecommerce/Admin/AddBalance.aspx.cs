using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Web.Script.Serialization;
using System.Text.RegularExpressions;
namespace purushottamecommerce.Admin
{
    public partial class AddBalance : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {




                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();

                if (Page.Request["fail"] != null)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Cancelled successfully');window.location='AddBalance.aspx';", true);




                }





            }


        }


        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }



        protected async void btnSubmit_Click(object sender, EventArgs e)
        {

            SqlCommand cmdcheck = new SqlCommand("select * from transfer5 where batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);
            if (dscheck.Tables[0].Rows.Count == 0)
            {


                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);


                //if (txtContact.Text.Trim() == "")
                //{
                //    showmessage("Please write mobile no");

                //    txtContact.Focus();
                //    return;


                //}


                //if (txtContact.Text.Trim() != "")
                //{

                //    if (txtContact.Text.Trim().Length != 10)
                //    {
                //        showmessage("Please write 10 digit mobile no.");

                //        txtContact.Focus();
                //        return;

                //    }
                //}


                //if (txtEmail.Text.Trim() == "")
                //{
                //    showmessage("Please write email id");

                //    txtEmail.Focus();
                //    return;


                //}


                //if (txtEmail.Text.Trim() != "")
                //{
                //    if (!Regex.IsMatch(this.txtEmail.Text.Trim(), "\\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\\Z"))
                //    {

                //        showmessage("Please write valid email id");
                //        txtEmail.Focus();
                //        return;
                //    }


                //}

                if (txtName.Text.Trim() == "")
                {
                    showmessage("Please write customer name");

                    txtName.Focus();
                    return;


                }

                if (txtEmail.Text.Trim() == "")
                {
                    showmessage("Please write customer email id");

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


                if (txtMob.Text.Trim() == "")
                {
                    showmessage("Please write customer mobile no.");

                    txtMob.Focus();
                    return;


                }



                if (txtMob.Text.Trim().Length != 10)
                {
                    showmessage("Please write 10 digit customer mobile no.");

                    txtMob.Focus();
                    return;


                }



                if (txtAmt.Text.Trim() == "")
                {
                    showmessage("Please write amount");

                    txtAmt.Focus();
                    return;


                }



                string apiUrl = "https://api.ekqr.in/api/create_order";


                string apiKey = "ec067d20-2425-42c1-bacf-6f2ea1b0ac2b";
                string txn_id = GenerateUniqueTransactionId();
                string amt = txtAmt.Text.Trim();
                string p_info = "QR";

                SqlCommand cmdnewcheck2 = new SqlCommand("select cltranid from transfer4 where  isnull(cltranid,'')='" + txn_id.ToString() + "'");

                DataSet dsnewcheck2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck2);

                if (dsnewcheck2.Tables[0].Rows.Count > 0)
                {



                    Response.Redirect("AddBalance.aspx");


                }


                var requestData = new
                {
                    key = apiKey,
                    client_txn_id = txn_id,
                    amount = amt,
                    p_info = p_info,
                    customer_name = txtName.Text.Trim(),
                    customer_email = txtEmail.Text.Trim(),
                    customer_mobile = txtMob.Text.Trim(),
                    redirect_url = "https://flipdeel.com/admin/success.aspx",
                    udf1 = "user defined field 1",
                    udf2 = "user defined field 2",
                    udf3 = "user defined field 3"
                };






                //  ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls;

                // ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                //ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;


                ServicePointManager.ServerCertificateValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                {
                    return true;
                };


                var serializer = new JavaScriptSerializer();
                string jsonPayload = serializer.Serialize(requestData);


                using (HttpClient client = new HttpClient())
                {
                    try
                    {

                        var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");


                        HttpResponseMessage response = await client.PostAsync(apiUrl, content);


                        if (response.IsSuccessStatusCode)
                        {

                            string responseBody = await response.Content.ReadAsStringAsync();



                            var jsonResponse = serializer.Deserialize<YourResponseType>(responseBody);


                            if (jsonResponse.status.ToString().ToUpper() == "TRUE")
                            {
                                //resLabel.Text = jsonResponse.msg;
                                //resLabel.Visible = true;

                                SqlCommand cmdin2 = new SqlCommand("insert into transfer5(cusname,cusemail,cusmob,amount,batchid,cltranid,type,walletfor,source) values('" + txtName.Text.Trim() + "','" + txtEmail.Text.Trim() + "','" + txtMob.Text.Trim() + "','" + txtAmt.Text.Trim() + "','" + lblBatch.Text.Trim() + "','" + txn_id.ToString() + "','Credit','NETBANKING','ADD BALANCE')");

                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);



                                string paymentUrl = jsonResponse.data.payment_url;
                                //HyperLink1.NavigateUrl = paymentUrl;
                                //HyperLink1.Visible = true;




                                Response.Write("<script>window.location='" + paymentUrl.ToString() + "';</script>");
                            }
                            else
                            {
                                //resLabel.Text = jsonResponse.msg;
                                //resLabel.Visible = true;
                            }
                        }
                        else
                        {

                            string errorResponse = await response.Content.ReadAsStringAsync();

                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }

            }
        }



        private string GenerateUniqueTransactionId()
        {
            Random random = new Random();
            int uniqueId = random.Next(10000000, 99999999);
            return uniqueId.ToString();
        }

        public class YourResponseType
        {
            public bool status { get; set; }
            public string msg { get; set; }
            public YourDataResponseType data { get; set; }
        }

        public class YourDataResponseType
        {
            public int order_id { get; set; }
            public string payment_url { get; set; }
            public string upi_id_hash { get; set; }
        }


    }
}