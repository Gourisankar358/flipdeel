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

namespace FeatureFinix.Admin
{
    public partial class success : System.Web.UI.Page
    {







        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {

                if (Page.Request["client_txn_id"] != null)
                {


                    DateTime serverTime = DateTime.Now;

                    DateTime utcTime = serverTime.ToUniversalTime();

                    // convert it to Utc using timezone setting of server computer

                    TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                    DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

                        string apiUrl = "https://api.ekqr.in/api/check_order_status";

                    var requestData = new
                    {
                        key = "ec067d20-2425-42c1-bacf-6f2ea1b0ac2b",
                        client_txn_id = Page.Request["client_txn_id"].ToString(),
                        txn_date = Convert.ToDateTime(localTime).ToString("dd-MM-yyyy")
                   
                    };


                                //  ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls;

                // ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                //ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;


                ServicePointManager.ServerCertificateValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                {
                    return true;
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


                    var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");


                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);


                    if (response.IsSuccessStatusCode)
                    {

                        string responseBody = await response.Content.ReadAsStringAsync();



                        var jsonResponse = serializer.Deserialize<YourResponseType>(responseBody);


                        if (jsonResponse.data.status.ToString().ToUpper() == "SUCCESS")
                        {







                            SqlCommand cmdamt = new SqlCommand("select amount,cusname,cusemail,cusmob from transfer5 where isnull(cltranid,'')='" + Page.Request["client_txn_id"].ToString() + "'");

                            DataSet dsamt = clsDataElements.SelectStatement_passing_sqlcmd(cmdamt);



                            SqlCommand cmdin = new SqlCommand("insert into transfer4(transferid,amount,date,type,bankname,acname,acno,tranno,walletfor,source,cltranid,cusname,cusemail,cusmob) values('Admin','" + dsamt.Tables[0].Rows[0]["amount"] + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy") + "','Credit','','','','','NETBANKING','ADD BALANCE','" + Page.Request["client_txn_id"].ToString() + "','" + dsamt.Tables[0].Rows[0]["cusname"] + "','" + dsamt.Tables[0].Rows[0]["cusemail"] + "','" + dsamt.Tables[0].Rows[0]["cusmob"] + "')");

                            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);




                            Response.Redirect("ReceiveReport.aspx?success=true");


                        }

                        else
                        {
                            Response.Redirect("AddBalance.aspx?fail=true");

                        }



                    }


                }






                }

            }
        }




        public class YourResponseType
        {
            public bool status { get; set; }
            public string msg { get; set; }
            public YourDataResponseType data { get; set; }
        }

        public class YourDataResponseType
        {
            public int id { get; set; }
            public float amount { get; set; }
            public string client_txn_id { get; set; }
            public string customer_name { get; set; }
            public string customer_email { get; set; }

            public string customer_mobile { get; set; }
            public string p_info { get; set; }

            public string upi_txn_id { get; set; }

            public string status { get; set; }
            public string remark { get; set; }
            public string udf1 { get; set; }
            public string udf2 { get; set; }
            public string udf3 { get; set; }
            public string redirect_url { get; set; }
            public DateTime txnAt { get; set; }
            public DateTime createdAt { get; set; }

        }






    }
}