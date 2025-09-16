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
namespace purushottamecommerce
{
    public partial class Success2 : System.Web.UI.Page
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






                                string str = "O" + Convert.ToString(CommonMethod.GenerateRandomNo());



                                SqlCommand cmdorder = new SqlCommand("select orderid from orderdetails where orderid='" + str.ToString() + "'");

                                DataSet dsorder = clsDataElements.SelectStatement_passing_sqlcmd(cmdorder);



                                if (dsorder.Tables[0].Rows.Count > 0)
                                {
                                    str = "O" + Convert.ToString(CommonMethod.GenerateRandomNo());

                                }

                                string invno = "INV" + Convert.ToString(CommonMethod.GenerateRandomNo());






                                if (Request.Cookies["person"].Value.ToString().ToUpper() == "CUSTOMER")
                                {


                                    SqlCommand cmdadr = new SqlCommand("select address,pincode,city,state,landmark,name,emailid from customerdetails where  mobileno='" + Request.Cookies["cus"].Value.ToString() + "'");


                                    DataSet dsadr = clsDataElements.SelectStatement_passing_sqlcmd(cmdadr);

                                    if (dsadr.Tables[0].Rows.Count > 0)
                                    {
                                        lblAddress.Text = dsadr.Tables[0].Rows[0]["address"].ToString();
                                   
                                        lblPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();
                                    


                                        lblCity.Text = dsadr.Tables[0].Rows[0]["City"].ToString();
                             

                                        lblState.Text = dsadr.Tables[0].Rows[0]["State"].ToString();
                             



                                        lblLand.Text = dsadr.Tables[0].Rows[0]["landmark"].ToString();

                                        lblName.Text = dsadr.Tables[0].Rows[0]["name"].ToString();

                                        lblEmail.Text = dsadr.Tables[0].Rows[0]["emailid"].ToString();


                                    }

                                }
                                else if (Request.Cookies["person"].Value.ToString().ToUpper() == "COF")
                                {


                                    SqlCommand cmdadr = new SqlCommand("select address,pincode,city,state,land  as  landmark,name,email from cof where  assid='" + Request.Cookies["cus"].Value.ToString() + "'");



                                    DataSet dsadr = clsDataElements.SelectStatement_passing_sqlcmd(cmdadr);

                                    if (dsadr.Tables[0].Rows.Count > 0)
                                    {
                                        lblAddress.Text = dsadr.Tables[0].Rows[0]["address"].ToString();
                              
                                        lblPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();
                             
                                        lblCity.Text = dsadr.Tables[0].Rows[0]["City"].ToString();
                                 

                                        lblState.Text = dsadr.Tables[0].Rows[0]["State"].ToString();
                                  

                                        lblLand.Text = dsadr.Tables[0].Rows[0]["landmark"].ToString();
                                        lblName.Text = dsadr.Tables[0].Rows[0]["name"].ToString();
                                        lblEmail.Text = dsadr.Tables[0].Rows[0]["email"].ToString();
                             
                                    }

                                }







                                decimal d = 0;



                                SqlCommand cmd = new SqlCommand("select c.quantity,c.id as id2,p.product_name,p.operatorid,p.opname,c.price*c.quantity as price2,c.productid,c.mrp,c.gst,c.price,c.size as size2,c.age as age2,c.color as color2 from cartdetails c inner join product_details p on c.productid=p.id where c.userid='" + Request.Cookies["cus"].Value.ToString() + "' and upper(isnull(p.status,''))<>'PENDING' order by c.id");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {



                    for (int i = 0; i < ds.Tables[0].Rows.Count;i++ )
                    {




                        string query = "insert into orderdetails(orderid,userid,fullname,address,city,state,pincode,landmark,proname,quantity,price,operatorid,opname,tprice,invno,productid,status,emailid,type,bookingdate,mrp,gst,size,age,color) values('" + str.ToString() + "','" + Request.Cookies["cus"].Value.ToString() + "','" + lblName.Text.Trim() + "','" + lblAddress.Text.Trim() + "','" + lblCity.Text.Trim() + "','" + lblState.Text.Trim() + "','" + lblPin.Text.Trim() + "','" + lblLand.Text.Trim() + "','" + ds.Tables[0].Rows[i]["product_name"] + "','" + ds.Tables[0].Rows[i]["quantity"] + "','" + ds.Tables[0].Rows[i]["price"] + "','" + ds.Tables[0].Rows[i]["operatorid"] + "','" + ds.Tables[0].Rows[i]["opname"] + "','" + ds.Tables[0].Rows[i]["price2"] + "','" + invno.ToString() + "','" + ds.Tables[0].Rows[i]["productid"] + "','PENDING','" + lblEmail.Text.Trim() + "','" + Request.Cookies["person"].Value.ToString() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + Convert.ToDecimal(ds.Tables[0].Rows[i]["mrp"]) * Convert.ToDecimal(ds.Tables[0].Rows[i]["quantity"]) + "','" + ds.Tables[0].Rows[i]["gst"] + "','" + ds.Tables[0].Rows[i]["size2"] + "','" + ds.Tables[0].Rows[i]["age2"] + "','" + ds.Tables[0].Rows[i]["color2"] + "')";

                        SqlCommand cmdin2 = new SqlCommand(query);

                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);



                        d = d + Convert.ToDecimal(ds.Tables[0].Rows[i]["price2"]);








                    }




                }






                                SqlCommand cmddel2 = new SqlCommand("delete from cartdetails where userid='" + Request.Cookies["cus"].Value.ToString() + "'");


                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel2);






                                SqlCommand cmdin = new SqlCommand("insert into transfer4(transferid,amount,date,batchid,type,bankname,acname,acno,tranno,walletfor,source,cltranid) values('Admin','" + d.ToString("F2") + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy") + "','','Credit','','','','','NETBANKING','From order id:" + str.ToString() + "','" + Page.Request["client_txn_id"].ToString() + "')");

                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);




                                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Order placed successfully.');window.location='Cart.aspx';", true);






                            }

                            else
                            {
                                Response.Redirect("cart.aspx?fail=true");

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