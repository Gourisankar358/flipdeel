using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Collections.Generic;
using System.Web.Script.Serialization;
namespace purushottamecommerce
{
    public partial class cartold : System.Web.UI.Page
    {




        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList10(string prefixText, int count)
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
            if (Request.Cookies["cus"] == null || Request.Cookies["person"] == null)
            {


                Response.Redirect("login.aspx");



            }

            if (!IsPostBack)
            {



                if (Page.Request["fail"] != null)
                {

                    ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Payment Cancelled.Please Try Again.');window.location='Cart.aspx';", true);




                }


                ViewState["change"] = "";



                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();





                if (Request.Cookies["person"].Value.ToString().ToUpper() == "CUSTOMER")
                {


                    SqlCommand cmdadr = new SqlCommand("select address,pincode,city,state,landmark,name,emailid from customerdetails where  mobileno='" + Request.Cookies["cus"].Value.ToString() + "'");


                    DataSet dsadr = clsDataElements.SelectStatement_passing_sqlcmd(cmdadr);

                    if (dsadr.Tables[0].Rows.Count > 0)
                    {
                        lblAddress.Text = dsadr.Tables[0].Rows[0]["address"].ToString();
                       txtAddress.Text = dsadr.Tables[0].Rows[0]["address"].ToString();
                 lblPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();
                        txtPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();


                        lblCity.Text = dsadr.Tables[0].Rows[0]["City"].ToString();
                        txtCity.Text = dsadr.Tables[0].Rows[0]["City"].ToString();

                        lblState.Text = dsadr.Tables[0].Rows[0]["State"].ToString();
                        txtState.Text = dsadr.Tables[0].Rows[0]["State"].ToString();



                        lblLand.Text = dsadr.Tables[0].Rows[0]["landmark"].ToString();
                        txtLand.Text = dsadr.Tables[0].Rows[0]["landmark"].ToString();

                        lblName2.Text = dsadr.Tables[0].Rows[0]["name"].ToString();

                        lblEmail.Text = dsadr.Tables[0].Rows[0]["emailid"].ToString();



                    }

                }
                else   if (Request.Cookies["person"].Value.ToString().ToUpper() == "COF")
                {


                    SqlCommand cmdadr = new SqlCommand("select address,pincode,city,state,land  as  landmark,name,email from cof where  assid='" + Request.Cookies["cus"].Value.ToString() + "'");



                    DataSet dsadr = clsDataElements.SelectStatement_passing_sqlcmd(cmdadr);

                    if (dsadr.Tables[0].Rows.Count > 0)
                    {
                        lblAddress.Text = dsadr.Tables[0].Rows[0]["address"].ToString();
                        txtAddress.Text = dsadr.Tables[0].Rows[0]["address"].ToString();
                        lblPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();
                        txtPin.Text = dsadr.Tables[0].Rows[0]["pincode"].ToString();
                        lblCity.Text = dsadr.Tables[0].Rows[0]["City"].ToString();
                        txtCity.Text = dsadr.Tables[0].Rows[0]["City"].ToString();

                        lblState.Text = dsadr.Tables[0].Rows[0]["State"].ToString();
                        txtState.Text = dsadr.Tables[0].Rows[0]["State"].ToString();

                        lblLand.Text = dsadr.Tables[0].Rows[0]["landmark"].ToString();
                        txtLand.Text = dsadr.Tables[0].Rows[0]["landmark"].ToString();
                        lblName2.Text = dsadr.Tables[0].Rows[0]["name"].ToString();
                        lblEmail.Text = dsadr.Tables[0].Rows[0]["email"].ToString();
                    }

                }









                SqlCommand cmd = new SqlCommand("select c.quantity,c.id as id2,p.*,p.price*c.quantity as price2,c.productid,c.size as size2,c.age as age2,c.color as color2 from cartdetails c inner join product_details p on c.productid=p.id where c.userid='" + Request.Cookies["cus"].Value.ToString() + "' and upper(isnull(p.status,''))<>'PENDING' order by c.id desc");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {

                    rpt.DataSource = ds.Tables[0];
                    rpt.DataBind();


                }

                else
                {


                    rpt.DataSource = null;
                    rpt.DataBind();

                }


                SqlCommand cmdtot = new SqlCommand("select isnull(sum(c.quantity),0) as tquantity,isnull(sum(p.price*c.quantity),0) as tprice from cartdetails  c inner join product_details p on c.productid=p.id where  upper(isnull(p.status,''))<>'PENDING' and c.userid='" + Request.Cookies["cus"].Value.ToString() + "'");

                DataSet dstot = clsDataElements.SelectStatement_passing_sqlcmd(cmdtot);

                if (dstot.Tables[0].Rows.Count > 0)
                {
                    lblT1.Text = dstot.Tables[0].Rows[0]["tquantity"].ToString();
                    lblT2.Text = dstot.Tables[0].Rows[0]["tprice"].ToString();



                }


                SqlCommand cmdr1 = new SqlCommand("select * from submenu where menu_id=5 order by submenu_id desc");

                DataSet dsr1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr1);

                if (dsr1.Tables[0].Rows.Count > 0)
                {
                    rpt1.DataSource = dsr1.Tables[0];
                    rpt1.DataBind();



                }
                else
                {
                    rpt1.DataSource = null;
                    rpt1.DataBind();





                }


                SqlCommand cmdr2 = new SqlCommand("select * from submenu where menu_id=6 order by submenu_id desc");

                DataSet dsr2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr2);

                if (dsr2.Tables[0].Rows.Count > 0)
                {
                    rpt2.DataSource = dsr2.Tables[0];
                    rpt2.DataBind();



                }
                else
                {
                    rpt2.DataSource = null;
                    rpt2.DataBind();






                }


                SqlCommand cmdr3 = new SqlCommand("select * from submenu where menu_id=7 order by submenu_id desc");

                DataSet dsr3 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr3);

                if (dsr3.Tables[0].Rows.Count > 0)
                {
                    rpt3.DataSource = dsr3.Tables[0];
                    rpt3.DataBind();

                }
                else
                {
                    rpt3.DataSource = null;
                    rpt3.DataBind();

                }




                SqlCommand cmdr4 = new SqlCommand("select * from submenu where menu_id=8 order by submenu_id desc");

                DataSet dsr4 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr4);

                if (dsr4.Tables[0].Rows.Count > 0)
                {
                    rpt4.DataSource = dsr4.Tables[0];
                    rpt4.DataBind();

                }
                else
                {
                    rpt4.DataSource = null;
                    rpt4.DataBind();


                }




                SqlCommand cmdr5 = new SqlCommand("select * from submenu where menu_id=9 order by submenu_id desc");

                DataSet dsr5 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr5);

                if (dsr5.Tables[0].Rows.Count > 0)
                {
                    rpt5.DataSource = dsr5.Tables[0];
                    rpt5.DataBind();

                }
                else
                {
                    rpt5.DataSource = null;
                    rpt5.DataBind();


                }



                SqlCommand cmdr6 = new SqlCommand("select * from submenu where menu_id=10 order by submenu_id desc");

                DataSet dsr6 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr6);

                if (dsr6.Tables[0].Rows.Count > 0)
                {
                    rpt6.DataSource = dsr6.Tables[0];
                    rpt6.DataBind();

                }
                else
                {
                    rpt6.DataSource = null;
                    rpt6.DataBind();

                }






                SqlCommand cmdr7 = new SqlCommand("select * from submenu where menu_id=11 order by submenu_id desc");

                DataSet dsr7 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr7);

                if (dsr7.Tables[0].Rows.Count > 0)
                {
                    rpt7.DataSource = dsr7.Tables[0];
                    rpt7.DataBind();

                }
                else
                {
                    rpt7.DataSource = null;
                    rpt7.DataBind();

                }



                SqlCommand cmdr8 = new SqlCommand("select * from submenu where menu_id=12 order by submenu_id desc");

                DataSet dsr8 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr8);

                if (dsr8.Tables[0].Rows.Count > 0)
                {
                    rpt8.DataSource = dsr8.Tables[0];
                    rpt8.DataBind();

                }
                else
                {
                    rpt8.DataSource = null;
                    rpt8.DataBind();


                }





                SqlCommand cmdr9 = new SqlCommand("select * from submenu where menu_id=13 order by submenu_id desc");

                DataSet dsr9 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr9);

                if (dsr9.Tables[0].Rows.Count > 0)
                {
                    rpt9.DataSource = dsr9.Tables[0];
                    rpt9.DataBind();

                }
                else
                {
                    rpt9.DataSource = null;
                    rpt9.DataBind();


                }



                SqlCommand cmdr10 = new SqlCommand("select * from submenu where menu_id=14 order by submenu_id desc");

                DataSet dsr10 = clsDataElements.SelectStatement_passing_sqlcmd(cmdr10);

                if (dsr10.Tables[0].Rows.Count > 0)
                {
                    rpt10.DataSource = dsr10.Tables[0];
                    rpt10.DataBind();

                }
                else
                {
                    rpt10.DataSource = null;
                    rpt10.DataBind();


                }





                if (Request.Cookies["cus"] == null)
                {


                    div1.Visible = true;
                    div2.Visible = true;





                    div3.Visible = false;
                    div4.Visible = false;







                }

                else
                {
                    div1.Visible = false;
                    div2.Visible = false;





                    div3.Visible = true;
                    div4.Visible = true;







                }








            }

        }


        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }



        protected void lnk_click(object sender, EventArgs e)
        {

            LinkButton btn = (LinkButton)sender;

            string a = btn.CommandArgument;

            SqlCommand cmddel = new SqlCommand("delete from cartdetails where id='" + a.ToString() + "'");

            clsDataElements.SelectStatement_passing_sqlcmd(cmddel);





            SqlCommand cmd = new SqlCommand("select c.quantity,c.id as id2,p.*,p.price*c.quantity as price2,c.productid,c.size as size2,c.age as age2 from cartdetails c inner join product_details p on c.productid=p.id where c.userid='" + Request.Cookies["cus"].Value.ToString() + "' and upper(isnull(p.status,''))<>'PENDING' order by c.id");

            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

            if (ds.Tables[0].Rows.Count > 0)
            {

                rpt.DataSource = ds.Tables[0];
                rpt.DataBind();


            }

            else
            {


                rpt.DataSource = null;
                rpt.DataBind();

            }

            showmessage("Removed Successfully.");


        }

        protected void change_click(object sender, EventArgs e)
        {
            ViewState["change"] = "YES";
            txtAddress.Visible = true;
            lblAddress.Visible = false;


            txtPin.Visible = true;
            lblPin.Visible = false;



            txtCity.Visible = true;
            lblCity.Visible = false;


            txtState.Visible = true;
            lblState.Visible = false;


            txtLand.Visible = true;
            lblLand.Visible = false;


        }




        protected void txt_change(object sender, EventArgs e)
        {

            TextBox txt = (TextBox)sender;

            RepeaterItem it = (RepeaterItem)txt.NamingContainer;


            Label lblPrice = (Label)it.FindControl("lblPrice");

            Label Label1 = (Label)it.FindControl("Label1");



            if (txt.Text.Trim() != "" && lblPrice.Text.Trim() != "")
            {




                Label1.Text = (Convert.ToDecimal(txt.Text) * Convert.ToDecimal(lblPrice.Text)).ToString("F2");



            }

            else
            {

                Label1.Text = "0.00";

            }



            decimal d1 = 0, d2 = 0;


            foreach (RepeaterItem rt in rpt.Items)
            {

                TextBox txtQty2 = (TextBox)rt.FindControl("txtQty");

                Label Label2 = (Label)rt.FindControl("Label1");


                d1 = d1 + Convert.ToDecimal(txtQty2.Text.Trim());
                d2 = d2 + Convert.ToDecimal(Label2.Text.Trim());



            }

            lblT1.Text =d1.ToString("F2");
            lblT2.Text = d2.ToString("F2");
















        }



        protected async void bt_click(object sender, EventArgs e)
        {
            
            SqlCommand cmdnewcheck = new SqlCommand("select batchid from batch where  batchid='" + lblBatch.Text.Trim() + "'");

                DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

                if (dsnewcheck.Tables[0].Rows.Count == 0)
                {

            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

            if (Request.Cookies["cus"] == null || Request.Cookies["person"] == null)
            {


                Response.Redirect("login.aspx");



            }

            if (ViewState["change"].ToString().ToUpper() == "YES")
            {

     

                    if (txtAddress.Text.Trim() == "")
                    {

                        showmessage("Please write delivery address");
                        txtAddress.Focus();
                        return;


                    }




                    if (txtPin.Text.Trim() == "")
                    {

                        showmessage("Please write  pin code");
                        txtPin.Focus();
                        return;


                    }


                    if (txtPin.Text.Trim().Length!=6)
                    {

                        showmessage("Please write 6 digit pin code");
                        txtPin.Focus();
                        return;


                    }




                    if (txtCity.Text.Trim() == "")
                {

        

                        showmessage("Please write  city");
                        txtCity.Focus();
                        return;


           


                }




                    if (txtState.Text.Trim() == "")
                {

            

                        showmessage("Please write  state");
                        txtState.Focus();
                        return;


        


                }


            }






            if (Convert.ToDecimal(lblT2.Text.Trim()) == 0)
            {

                showmessage("Total amount must be greater than 0");
                lblT2.Focus();
                return;

            }


            string address = "", pincode = "", landmark = "", city = "", state = "";

            if (ViewState["change"].ToString().ToUpper() == "YES")
            {


                address = txtAddress.Text.Trim();


                pincode = txtPin.Text.Trim();


                landmark = txtLand.Text.Trim();

                city = txtCity.Text.Trim();
                state = txtState.Text.Trim();

            }

            else
            {

                address = lblAddress.Text.Trim();


                pincode = lblPin.Text.Trim();


                landmark = lblLand.Text.Trim();

                city = lblCity.Text.Trim();
                state = lblState.Text.Trim();


            }







            SqlCommand cmdin = new SqlCommand("insert into batch(batchid) values('" + lblBatch.Text.Trim() + "')");


            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



            if (ddlMode.SelectedItem.Value == "1")
            {





                string str = "O" + Convert.ToString(CommonMethod.GenerateRandomNo());



                SqlCommand cmdorder = new SqlCommand("select orderid from orderdetails where orderid='" + str.ToString() + "'");

                DataSet dsorder = clsDataElements.SelectStatement_passing_sqlcmd(cmdorder);



                if (dsorder.Tables[0].Rows.Count > 0)
                {
                    str = "O" + Convert.ToString(CommonMethod.GenerateRandomNo());

                }

                string invno = "INV" + Convert.ToString(CommonMethod.GenerateRandomNo());

                foreach (RepeaterItem rt in rpt.Items)
                {

                    TextBox txtQty = (TextBox)rt.FindControl("txtQty");

                    Label lblSize = (Label)rt.FindControl("lblSize");
                    Label lblColor = (Label)rt.FindControl("lblColor");
                    Label Label32 = (Label)rt.FindControl("Label32");

                    Label lblSeller = (Label)rt.FindControl("lblSeller");

                    Label lblName = (Label)rt.FindControl("lblName");

                    Label lblPr = (Label)rt.FindControl("lblPr");



                    Label lblOpId = (Label)rt.FindControl("lblOpId");




                    Label lblPrice = (Label)rt.FindControl("lblPrice");



                    Label lblMrp = (Label)rt.FindControl("lblMrp");


                    Label Label1 = (Label)rt.FindControl("Label1");


                    Label lblGst = (Label)rt.FindControl("lblGst");



                    string query = "insert into orderdetails(orderid,userid,fullname,address,city,state,pincode,landmark,proname,quantity,price,operatorid,opname,tprice,invno,productid,status,emailid,type,bookingdate,mrp,gst,size,age,color) values('" + str.ToString() + "','" + Request.Cookies["cus"].Value.ToString() + "','" + lblName2.Text.ToString() + "','" + address + "','" + city + "','" + state + "','" + pincode + "','" + landmark + "','" + lblName.Text.Trim() + "','" + txtQty.Text.Trim() + "','" + lblPrice.Text.Trim() + "','" + lblOpId.Text.Trim() + "','" + lblSeller.Text.Trim() + "','" + Label1.Text.Trim() + "','" + invno.ToString() + "','" + lblPr.Text.Trim() + "','PENDING','" + lblEmail.Text.Trim() + "','" + Request.Cookies["person"].Value.ToString() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + Convert.ToDecimal(lblMrp.Text.Trim()) * Convert.ToDecimal(txtQty.Text.Trim()) + "','" + lblGst.Text.Trim() + "','"+lblSize.Text.Trim()+"','"+Label32.Text.Trim()+"','"+lblColor.Text.Trim()+"')";

                    SqlCommand cmdin2 = new SqlCommand(query);

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);












                }











                SqlCommand cmddel2 = new SqlCommand("delete from cartdetails where userid='" + Request.Cookies["cus"].Value.ToString() + "'");


                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel2);





            }


            else if (ddlMode.SelectedItem.Value == "2")
            {
                string paymentUrl = "";
                string apiUrl = "https://api.ekqr.in/api/create_order";
                string apiKey = "ec067d20-2425-42c1-bacf-6f2ea1b0ac2b";
                string txn_id = GenerateUniqueTransactionId();
                string amt = lblT2.Text.Trim();
                string p_info = "QR";



                var requestData = new
                {
                    key = apiKey,
                    client_txn_id = txn_id,
                    amount = amt,
                    p_info = p_info,
                    customer_name =lblName2.Text.Trim(),
                    customer_email = "test@gmail.com",
                    customer_mobile = Request.Cookies["cus"].Value.ToString(),
                    redirect_url = "https://flipdeel.com/success2.aspx",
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


                            if (jsonResponse.status)
                            {
                                //resLabel.Text = jsonResponse.msg;
                                //resLabel.Visible = true;
                                //SqlCommand cmdin2 = new SqlCommand("insert into investment5(assid,name,entrydate,batchid,amount,filename,tranid,status,operatorid,rs,mode,cltranid) values('" + txtId.Text.Trim() + "','" + txtName.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + lblBatch.Text.Trim() + "','" + txtAmt.Text.Trim() + "','','','PENDING','" + Request.Cookies["bslogin"].Value.ToString() + "','" + txtRs.Text.Trim() + "','" + ddlMode.SelectedItem.Text + "','" + txn_id.ToString() + "')");
                                //clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);




                                foreach (RepeaterItem rt in rpt.Items)
                                {

                                    TextBox txtQty = (TextBox)rt.FindControl("txtQty");

                                    Label lblId = (Label)rt.FindControl("lblId");
                                


                                    Label lblPrice = (Label)rt.FindControl("lblPrice");



                                    Label lblMrp = (Label)rt.FindControl("lblMrp");


                            


                                    Label lblGst = (Label)rt.FindControl("lblGst");


                                    SqlCommand cmdup = new SqlCommand("update cartdetails set mrp='" + lblMrp.Text.Trim() + "',gst='" + lblGst.Text.Trim() + "',price='" + lblPrice.Text.Trim() + "',quantity='" + txtQty.Text.Trim() + "' where id='"+lblId.Text.Trim()+"'");

                                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);





                                }





                                 paymentUrl = jsonResponse.data.payment_url;
                                //HyperLink1.NavigateUrl = paymentUrl;
                                //HyperLink1.Visible = true;




                                Response.Write("<script>window.location.href='" + paymentUrl.ToString() + "';</script>");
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


                Response.Redirect(paymentUrl.ToString());


            }


   


                }





                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Order placed successfully.');window.location='Cart.aspx';", true);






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