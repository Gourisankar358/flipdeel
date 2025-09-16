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
using System.Configuration;
namespace Credimond.Stockist
{
    public partial class ImpsTransfer : System.Web.UI.Page
    {
        #region [Variable]
        private Boolean IsPageRefresh;
        StringBuilder sb = new StringBuilder();
        string dateformat = "yyyy-MM-dd HH:mm:ss";
        #endregion

        #region [Page Load]
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (Session["StockId"] == "" || Session["StockId"] == null)
                {
                    Response.Redirect("../Login/Index.html", true);
                }
                else
                {

                    if (!IsPostBack)
                    {



                        SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                        SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                        DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                        lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();


                        ViewState["message"] = "";



                        fnClear();

                        #region [ Check Page Refresh]

                        ViewState["ImpsTransferHitIDs"] = System.Guid.NewGuid().ToString();
                        Session["ImpsTransferHitID"] = ViewState["ImpsTransferHitIDs"].ToString();

                        #endregion

                    }
                    else
                    {
                        if (ViewState["ImpsTransferHitIDs"].ToString() != Session["ImpsTransferHitID"].ToString())
                        {
                            IsPageRefresh = true;
                        }
                        else
                        {
                            IsPageRefresh = false;
                        }
                        Session["ImpsTransferHitID"] = System.Guid.NewGuid().ToString();
                        ViewState["ImpsTransferHitIDs"] = Session["ImpsTransferHitID"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                fnDisplayMessage("Please Contact System Administrator.Error Occured: " + ex.Message.ToString());
            }
        }
        #endregion

        #region [Control Event]
        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            try
            {


              
                decimal num = (Convert.ToDecimal(this.txtAmount.Text.Trim()) * new decimal(5)) / new decimal(100);
                txtTds.Text = num.ToString("F2");

                decimal num1 = Convert.ToDecimal(this.txtAmount.Text) - Convert.ToDecimal(this.txtTds.Text);
                txtFinal.Text = num1.ToString("F2");




                SqlCommand cmdid = new SqlCommand("select * from netbankingcharges where TransType='IMPS' and '" + Convert.ToString(txtFinal.Text) + "' between AmountFrom and AmountTo");

                DataSet dsid = clsDataElements.SelectStatement_passing_sqlcmd(cmdid);

                if (dsid.Tables[0].Rows.Count > 0)
                {
                    //txtCharges.Text = dsid.Tables[0].Rows[0]["Charges"].ToString();
                    hfCharges.Value = dsid.Tables[0].Rows[0]["Charges"].ToString();
                }
                else
                {
                    //txtCharges.Text = "0.00";
                    hfCharges.Value = "0.00";
                }
            }
            catch (Exception ex)
            {
                //txtCharges.Text = "0.00";
                hfCharges.Value = "0.00";
            }
        }
        protected void btnTransfer_Click(object sender, EventArgs e)
        {



                    SqlCommand cmdcheck8 = new SqlCommand("select * from netbankingtransfer where isnull(batchid,'')='" + lblBatch.Text.Trim() + "'");

            DataSet dscheck8 = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck8);


            if (dscheck8.Tables[0].Rows.Count == 0)
            {





            try
            {
                if (!IsPageRefresh)
                {
                    #region [Validation]
                    if (txtBankAccNo.Text.ToString() == "")
                    {
                        fnDisplayMessage("Bank Account Number Can`t be blank!");
                        return;
                    }
                    else if (txtBankIfscCode.Text.ToString() == "")
                    {
                        fnDisplayMessage("Bank IFSC Code Can`t be blank!");
                        return;
                    }
                    else if (txtBen.Text.ToString() == "")
                    {
                        fnDisplayMessage("Benificiary Name Can`t be blank!");
                        return;
                    }
                    else if (txtAmount.Text.ToString() == "")
                    {
                        fnDisplayMessage("Amount Can`t be blank!");
                        return;
                    }
                    else if (txtRefNo.Text.ToString() == "")
                    {
                        fnDisplayMessage("Reference Number Can`t be blank!");
                        return;
                    }
                    else if (txtNote.Text.ToString() == "")
                    {
                        fnDisplayMessage("Note Can`t be blank!");
                        return;
                    }
                    else
                    {
                        try
                        {



                            SqlCommand cmdac = new SqlCommand("select acno,entrydate from ben where acno='" + txtBankAccNo.Text.Trim() + "' and userid='" + Session["StockId"].ToString() + "'");

                            DataSet dsac = clsDataElements.SelectStatement_passing_sqlcmd(cmdac);

                            if (dsac.Tables[0].Rows.Count == 0)
                            {

                                fnDisplayMessage("Please write valid beneficiary account no.");


                                return;

                            }
                            //else
                            //{


                            //    DateTime serverTime = DateTime.Now;

                            //    DateTime utcTime = serverTime.ToUniversalTime();

                            //    // convert it to Utc using timezone setting of server computer

                            //    TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                            //    DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);


                            //    if ((Convert.ToDateTime(localTime) - Convert.ToDateTime(dsac.Tables[0].Rows[0]["entrydate"])).TotalMinutes < 60)
                            //    {






                            //        fnDisplayMessage("Benificiary not activated yet.");


                            //        return;
                            //    }

                            //}




                            decimal d11 = 0;

                            SqlCommand cmdwall12 = new SqlCommand("select isnull(sum(case when type = 'Credit' then amount else amount*-1 end),0) as amount from nettransfer where walletfor='NETBANKING' and upper(transferid)='ADMIN'");
                            DataSet dswall12 = clsDataElements.SelectStatement_passing_sqlcmd(cmdwall12);
                            if (dswall12.Tables[0].Rows.Count > 0)
                            {

                                d11 = d11 + Convert.ToDecimal(dswall12.Tables[0].Rows[0]["amount"].ToString());

                            }
                            hfMainBalance.Value = d11.ToString("F2");
                        }
                        catch
                        {
                
                        }

                        float avalablebalance = hfMainBalance.Value.ToString() == "" ? 0 : float.Parse(hfMainBalance.Value);
                        float transferamo = float.Parse(txtFinal.Text);

                        float transferamo2 = float.Parse(txtAmount.Text);


                        decimal num = new decimal(0);
                        SqlCommand sqlCommand3 = new SqlCommand(string.Concat("select isnull(sum(com),0) as com from comm where assid='", this.Session["StockId"].ToString(), "' and  isnull(active,'')='YES'"));
                        DataSet dataSet3 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand3);
                        if (dataSet3.Tables[0].Rows.Count > 0)
                        {
                            num += Convert.ToDecimal(dataSet3.Tables[0].Rows[0]["com"]);
                        }
                        SqlCommand sqlCommand4 = new SqlCommand(string.Concat("select isnull(sum(amount),0) as com from withdraw where assid='", this.Session["StockId"].ToString(), "'"));
                        DataSet dataSet4 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand4);
                        if (dataSet4.Tables[0].Rows.Count > 0)
                        {
                            num -= Convert.ToDecimal(dataSet4.Tables[0].Rows[0]["com"]);
                        }
                        hfWalletBalance.Value = num.ToString("F2");
                        txtWalletBalance.Text = num.ToString("F2");






                        float transferableamo = float.Parse(hfWalletBalance.Value);


                        if (transferamo2 > transferableamo)
                        {
                            fnDisplayMessage("Wallet Available Balance is less than  transfer amount!");
                            return;
                        }






                        if (transferamo > avalablebalance)
                        {
                            fnDisplayMessage("Main Available Balance is less than finnal payable amount!");
                            return;
                        }

                

                    }

                    SqlCommand cmdcheck = new SqlCommand("select * from netbankingtransfer where req_reference_number='" + Convert.ToString(txtRefNo.Text) + "'");

                    DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);

                    if (dscheck.Tables[0].Rows.Count > 0)
                    {
                        fnDisplayMessage("Reference Number already exist!It will be reset automatically");
                        fnClear();
                        return;
                    }

                    #endregion

                    //clsImpsNetBanking obj = new clsImpsNetBanking
                    //{
                    //    amount = float.Parse(txtAmount.Text.ToString()),
                    //    payment_type = "IMPS",
                    //    ifsc = Convert.ToString(txtBankIfscCode.Text),
                    //    number = Convert.ToString(txtBankAccNo.Text),
                    //    note = Convert.ToString(txtNote.Text),
                    //    udf1 = Convert.ToString(Session["StockId"]),
                    //    udf2 = string.Empty,
                    //    udf3 = string.Empty,
                    //    beneficiary_name = Convert.ToString(txtBen.Text),
                    //    reference_number = Convert.ToString(txtRefNo.Text)
                    //};

                    //JavaScriptSerializer js = new JavaScriptSerializer();
                    //// serialize into json string
                    //string request = js.Serialize(obj);

                    //string response = fnTransfer(obj);


                    string ResponseString = "";

                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls;

                    // ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                    //ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;


                    ServicePointManager.ServerCertificateValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                    {
                        return true;
                    };



                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://api.bharatpays.in/api/va/create_payout?token=12ada6a0c8ddbf6caa8636b5442dcb37&amount=" + float.Parse(txtFinal.Text.ToString()) + "&purpose=" + txtNote.Text.Trim() + "&ref_id=" + Convert.ToString(txtRefNo.Text) + "&txn_type=IMPS&bank_account_id=" + hd.Value.ToString() + "");
                    request.Method = "GET";
                    request.Accept = "application/json"; //"application/xml";
                    request.ContentType = "application/json"; //"application/xml";
                    // request.Headers["Authorization"] = "12ada6a0c8ddbf6caa8636b5442dcb37";


                    WebResponse webResponse = request.GetResponse();
                    Stream webStream = webResponse.GetResponseStream();
                    StreamReader responseReader = new StreamReader(webStream);
                    ResponseString = responseReader.ReadToEnd();
                    responseReader.Close();


                    string response = ResponseString;




                    try
                    {
                        if (!response.Contains("data"))
                        {
                            //clsNetBankingStatusRespose responsedata = new JavaScriptSerializer().Deserialize<clsNetBankingStatusRespose>(response);

                            #region [Save to Db]

                            sb.Clear();//Id,req_amount,req_payment_type,req_ifsc,req_number,req_upi_id,req_note,req_udf1,req_udf2,req_udf3,req_beneficiary_name,req_reference_number,res_success,res_message,res_reason,res_id,res_txn_time,res_txn_type,res_status,res_amount,res_charges_gst,res_settled_amount,res_bank_ref_num,res_closing_balance,res_payment_type,res_reference_number,res_transfer_beneficiary_name,res_transfer_account_number,res_transfer_upi_id,res_transfer_account_ifsc,res_transfer_note,res_transfer_udf1,res_transfer_udf2,res_transfer_udf3,res_transfer_account_holder,res_txn_id,request,response

                            //sb.Append("insert into netbankingtransfer(req_amount,req_payment_type,req_ifsc,req_number,req_upi_id,req_note,req_udf1,req_udf2,req_udf3,");
                            //sb.Append("req_beneficiary_name,req_reference_number,res_success,res_message,res_reason,res_id,res_txn_time,res_txn_type,res_status,");
                            //sb.Append("res_amount,res_charges_gst,res_settled_amount,res_bank_ref_num,res_closing_balance,res_payment_type,res_reference_number,");
                            //sb.Append("res_transfer_beneficiary_name,res_transfer_account_number,res_transfer_upi_id,res_transfer_account_ifsc,res_transfer_note,");
                            //sb.Append("res_transfer_udf1,res_transfer_udf2,res_transfer_udf3,res_transfer_account_holder,res_txn_id,request,response) values ");

                            sb.Append("insert into netbankingtransfer(req_amount,req_payment_type,req_ifsc,req_number,req_note,req_udf1,req_udf2,req_udf3,");
                            sb.Append("req_beneficiary_name,req_reference_number,res_success,res_message,res_reason,request,response,usertype,userid,batchid) values ");
                            sb.Append("(" + float.Parse(txtFinal.Text.ToString()) + ",'IMPS','" + txtBankIfscCode.Text.Trim() + "','" + txtBankAccNo.Text.Trim() + "','" + txtNote.Text.Trim() + "','','','',");
                            sb.Append("'" + txtBen.Text.Trim() + "','" + txtRefNo.Text.Trim() + "','FAILED','','','" + request + "','" + response + "','Stockist','" + Convert.ToString(Session["StockId"]) + "','"+lblBatch.Text.Trim()+"')");
                            SqlCommand cmd = new SqlCommand(sb.ToString());

                            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);

                            fnDisplayMessage("IMPS Transfer Failed!");




                            #endregion

                            fnClear();
                        }
                        else
                        {
                            clsNetBankingRespose2 responsedata = new JavaScriptSerializer().Deserialize<clsNetBankingRespose2>(response);

                            #region [Save to Db]

                            decimal _chargeableamo = 0, _chargesgst = 0, _chargesamo = 0;
                            _chargeableamo = Convert.ToDecimal(hfCharges.Value);
                            try
                            {
                                _chargesgst = Convert.ToDecimal((_chargeableamo * 18) / 100);
                            }
                            catch { }

                            //_chargesamo = _chargeableamo + _chargesgst;
                            _chargesamo = _chargeableamo;

                            sb.Clear();//Id,req_amount,req_payment_type,req_ifsc,req_number,req_upi_id,req_note,req_udf1,req_udf2,req_udf3,req_beneficiary_name,req_reference_number,res_success,res_message,res_reason,res_id,res_txn_time,res_txn_type,res_status,res_amount,res_charges_gst,res_settled_amount,res_bank_ref_num,res_closing_balance,res_payment_type,res_reference_number,res_transfer_beneficiary_name,res_transfer_account_number,res_transfer_upi_id,res_transfer_account_ifsc,res_transfer_note,res_transfer_udf1,res_transfer_udf2,res_transfer_udf3,res_transfer_account_holder,res_txn_id,request,response

                            //sb.Append("insert into netbankingtransfer(req_amount,req_payment_type,req_ifsc,req_number,req_upi_id,req_note,req_udf1,req_udf2,req_udf3,");
                            //sb.Append("req_beneficiary_name,req_reference_number,res_success,res_message,res_reason,res_id,res_txn_time,res_txn_type,res_status,");
                            //sb.Append("res_amount,res_charges_gst,res_settled_amount,res_bank_ref_num,res_closing_balance,res_payment_type,res_reference_number,");
                            //sb.Append("res_transfer_beneficiary_name,res_transfer_account_number,res_transfer_upi_id,res_transfer_account_ifsc,res_transfer_note,");
                            //sb.Append("res_transfer_udf1,res_transfer_udf2,res_transfer_udf3,res_transfer_account_holder,res_txn_id,request,response) values ");


                            sb.Append("insert into netbankingtransfer(req_amount,req_payment_type,req_ifsc,req_number,req_note,req_udf1,req_udf2,req_udf3,");
                            sb.Append("req_beneficiary_name,req_reference_number,res_success,res_message,res_id,res_txn_time,res_txn_type,res_status,");
                            sb.Append("res_amount,res_charges_gst,res_settled_amount,res_bank_ref_num,res_closing_balance,res_payment_type,res_reference_number,");
                            sb.Append("res_transfer_beneficiary_name,res_transfer_account_number,res_transfer_upi_id,res_transfer_account_ifsc,res_transfer_note,");
                            sb.Append("res_transfer_udf1,res_transfer_udf2,res_transfer_udf3,res_transfer_account_holder,res_txn_id,request,response,bank_charges,res_transfer_reason,res_created_at,usertype,userid,orderid,batchid) values ");
                            sb.Append("(" + float.Parse(txtFinal.Text.ToString()) + ",'IMPS','" + txtBankIfscCode.Text.Trim() + "','" + txtBankAccNo.Text.Trim() + "','" + txtNote.Text.Trim() + "','','','',");
                            sb.Append("'" + txtBen.Text.Trim() + "','" + txtRefNo.Text.Trim() + "','" + responsedata.success + "','" + responsedata.message + "','" + responsedata.data.bank_account_id + "','" + responsedata.data.created_at.ToString(dateformat) + "',");
                            sb.Append("'" + responsedata.data.txn_type + "','" + responsedata.data.status + "'," + responsedata.data.amount + ",0," + responsedata.data.amount + ",");
                            sb.Append("'" + responsedata.data.ref_id + "','0','" + responsedata.data.txn_type + "','" + responsedata.data.ref_id + "',");
                            sb.Append("'" + txtBen.Text.Trim() + "','" + txtBankAccNo.Text.Trim() + "','','" + txtBankIfscCode.Text.Trim() + "',");
                            sb.Append("'" + responsedata.data.purpose + "','','','',");
                            sb.Append("'" + txtBen.Text.Trim() + "','" + responsedata.data.ref_id + "','" + request + "','" + response + "','" + Convert.ToString(_chargesamo) + "','" + responsedata.data.purpose + "','" + responsedata.data.created_at.ToString(dateformat) + "','Stockist','" + Convert.ToString(Session["StockId"]) + "','" + responsedata.data.order_id + "','"+lblBatch.Text.Trim()+"')");
                            SqlCommand cmd = new SqlCommand(sb.ToString());

                            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);


                            if (responsedata.success.ToString().ToUpper() == "1" && responsedata.data.status.ToString().ToUpper() != "FAILED")
                            {


                                //SqlCommand cmdin = new SqlCommand("insert into transfer(transferid, date, batchid, amount, type, walletfor,purpose,cramt,dramt,finalamt) values('" + Convert.ToString(Session["StockId"]) + "','" + responsedata.data.created_at.ToString(dateformat) + "','" + responsedata.data.ref_id + "','" + txtAmount.Text.Trim() + "','Debit','NETBANKING','Deducted for Net Banking',0.00,'" + txtAmount.Text.Trim() + "'," + finalamt + ")");

                                //clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);


                                SqlCommand cmdin = new SqlCommand("insert into withdraw(assid,rdate,batchid,amount,tds,otpcharge,payable,actamt,withtype) values('" + Convert.ToString(Session["StockId"]) + "','" + responsedata.data.created_at.ToString(dateformat) + "','" + responsedata.data.ref_id + "','" + Convert.ToDecimal(Convert.ToDecimal(txtAmount.Text.Trim())) + "','" + txtTds.Text.Trim() + "','0','" + txtFinal.Text.Trim() + "','" + txtAmount.Text.Trim() + "','Stockist')");

                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);





                                SqlCommand cmdin2 = new SqlCommand("insert into nettransfer(transferid, date, batchid, amount, type, walletfor) values('Admin','" + responsedata.data.created_at.ToString(dateformat) + "','" + responsedata.data.ref_id + "','" + Convert.ToDecimal(Convert.ToDecimal(txtFinal.Text.Trim()) + Convert.ToDecimal(hfCharges.Value)) + "','Debit','NETBANKING')");

                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);



                            }

                            //StringBuilder sbprint = new StringBuilder();

                            //sbprint.Append("<style type=\"text/css\"> body {  font-family: Arial, sans-serif!important;  font-size: 10px!important;  line-height: 12px!important;  color: #333333;}");
                            //sbprint.Append(" table, th, td {  border: solid 1px #000; padding: 6px;} table {    border-collapse:collapse;    caption-side:bottom;}");
                            //sbprint.Append(" caption {  font-size: 10px;  font-weight: bold;  padding-top: 5px;  text-align: left;}");
                            //sbprint.Append(" .receipt{  background: #F5F5F5;  padding-top: 2px;} .container{  width:700px;  margin: 0 auto;} </style>");

                            //sbprint.Append("<div id=\"printack\" class=\"container\"> <div class=\"receipt\"><center><table><thead><tr><h2>Acknowledgement Receipt</h2></tr></thead>");
                            //sbprint.Append("<tbody><tr><td>BC Name</td><td>:</td><td>" + Convert.ToString(hfRetailerName.Value) + "</td></tr>");
                            //sbprint.Append("<tr><td>BC ADDRESS</td><td>:</td><td>" + Convert.ToString(hfRetailerAddress.Value) + "</td></tr>");
                            //sbprint.Append("<tr><td>Transfer Date</td><td>:</td><td>" + responsedata.data.created_at.ToString(dateformat) + "</td></tr>");
                            //sbprint.Append("<tr><td>Transfer Type</td><td>:</td><td>" + Convert.ToString(responsedata.data.txn_type) + "</td></tr>");
                            //sbprint.Append("<tr><td>Bank Account Number</td><td>:</td><td>" + Convert.ToString(txtBankAccNo.Text) + "</td></tr>");
                            //sbprint.Append("<tr><td>Bank IFSC Code</td><td>:</td><td>" + Convert.ToString(txtBankIfscCode.Text) + "</td></tr>");

                            //sbprint.Append("<tr><td>Benificiary Name</td><td>:</td><td>" + Convert.ToString(txtBen.Text.Trim()) + "</td></tr>");
                            //sbprint.Append("<tr><td>Amount</td><td>:</td><td>Rs:" + Convert.ToString(txtAmount.Text) + "</td></tr>");
                            ////sbprint.Append("<tr><td>Charges</td><td>:</td><td>" + Convert.ToString(hfCharges.Value) + "</td></tr>");
                            //sbprint.Append("<tr><td>Reference Number</td><td>:</td><td>" + Convert.ToString(responsedata.data.ref_id) + "</td></tr>");
                            //sbprint.Append("<tr><td>Status</td><td>:</td><td>" + Convert.ToString(responsedata.data.status) + "</td></tr>");
                            //sbprint.Append("</tbody>");
                            //sbprint.Append("<caption><p>Please Note:</p>");
                            //sbprint.Append("<ul><li>This is a system generated receipt hence does not requireany signature.</li></ul>");
                            //sbprint.Append("</caption></table></center></div></div>");

                            //litPrint.Text = sbprint.ToString();

                            //ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "JS", "ShowPopup();", true);
                            //fnDisplayMessage("IMPS Transfer done sucessfully!Reference Number : " + obj.reference_number.ToString() + ".");

                            #endregion

                            fnClear();

                            ViewState["message"] = "IMPS Transfer Done Successfully";
                        }
                    }
                    catch (Exception ex1)
                    {
                       ViewState["message"] = "IMPS Transfer Failed!" + ex1.Message.ToString();
                    }
                }
                else
                {
                   ViewState["message"] = "IMPS Transfer Failed– Due to Page Refresh!";
                }
            }
            catch (Exception ex)
            {
                ViewState["message"] = "IMPS Transfer Failed!" + ex.Message.ToString();
            }
            }


            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('" + ViewState["message"] + "');window.location='ImpsTransfer.aspx';", true);


        }
        #endregion

        #region [User Define Function]
        public string fnTransfer(clsImpsNetBanking obj)
        {
            string ResponseString = "";
            try
            {
                JavaScriptSerializer jss = new JavaScriptSerializer();
                // serialize into json string
                string DATA = jss.Serialize(obj);

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://partners.hypto.in/api/transfers/initiate");
                request.Method = "POST";
                request.Accept = "application/json"; //"application/xml";
                request.ContentType = "application/json"; //"application/xml";
                request.ContentLength = DATA.Length;
                request.Headers["Authorization"] = "81604284-37db-4051-ab35-f64424faef8e";

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                StreamWriter requestWriter = new StreamWriter(request.GetRequestStream(), System.Text.Encoding.ASCII);
                requestWriter.Write(DATA);
                requestWriter.Close();

                try
                {
                    WebResponse webResponse = request.GetResponse();
                    Stream webStream = webResponse.GetResponseStream();
                    StreamReader responseReader = new StreamReader(webStream);
                    ResponseString = responseReader.ReadToEnd();
                    responseReader.Close();
                }
                catch (WebException ex)
                {
                    using (WebResponse response = ex.Response)
                    {
                        HttpWebResponse httpResponse = (HttpWebResponse)response;
                        using (Stream data = response.GetResponseStream())
                        {
                            ResponseString = new StreamReader(data).ReadToEnd();
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                ResponseString = "Error occured: " + ex.Message.ToString();
            }

            return ResponseString;
        }
      
        public void fnClear()
        {
            try
            {
                bool _duplicate;
                string _refno = string.Empty;

            Check:
                {
                    _refno = CommonUtility.GetUniqueKey2(8);

                    SqlCommand cmdcheck = new SqlCommand("select * from netbankingtransfer where req_reference_number='" + _refno + "'");

                    DataSet dscheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdcheck);

                    if (dscheck.Tables[0].Rows.Count == 0)
                    {
                        _duplicate = false;
                    }
                    else
                    {
                        _duplicate = true;
                    }
                }

                if (_duplicate == true)
                {
                    goto Check;
                }
                else
                {
                    txtRefNo.Text = _refno;
                }

                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

                hfTransferDate.Value = Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy");

                txtBankAccNo.Text = "";

                txtBankIfscCode.Text = "";

                txtAmount.Text = "";

                //txtCharges.Text = "0";

                txtNote.Text = "";

                txtWalletBalance.Text = "0";

                hfMainBalance.Value = "0";

                hfWalletBalance.Value = "0";

                hfCharges.Value = "0";


                decimal num = new decimal(0);
                SqlCommand sqlCommand3 = new SqlCommand(string.Concat("select isnull(sum(com),0) as com from comm where assid='", this.Session["StockId"].ToString(), "'  and isnull(active,'')='YES'"));
                DataSet dataSet3 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand3);
                if (dataSet3.Tables[0].Rows.Count > 0)
                {
                    num += Convert.ToDecimal(dataSet3.Tables[0].Rows[0]["com"]);
                }
                SqlCommand sqlCommand4 = new SqlCommand(string.Concat("select isnull(sum(amount),0) as com from withdraw where assid='", this.Session["StockId"].ToString(), "'"));
                DataSet dataSet4 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand4);
                if (dataSet4.Tables[0].Rows.Count > 0)
                {
                    num -= Convert.ToDecimal(dataSet4.Tables[0].Rows[0]["com"]);
                }
                hfWalletBalance.Value = num.ToString("F2");
                txtWalletBalance.Text = num.ToString("F2");


                decimal d11 = 0;

                SqlCommand cmdwall12 = new SqlCommand("select isnull(sum(case when type = 'Credit' then amount else amount*-1 end),0) as amount from nettransfer where walletfor='NETBANKING' and upper(transferid)='ADMIN'");
                DataSet dswall12 = clsDataElements.SelectStatement_passing_sqlcmd(cmdwall12);
                if (dswall12.Tables[0].Rows.Count > 0)
                {

                    d11 = d11 + Convert.ToDecimal(dswall12.Tables[0].Rows[0]["amount"].ToString());
           
                }
                hfMainBalance.Value = d11.ToString("F2");
                try
                {
                    SqlCommand cmdr = new SqlCommand("select * from stockist where assid='" + Convert.ToString(Session["StockId"]) + "'");

                    DataSet dsr = clsDataElements.SelectStatement_passing_sqlcmd(cmdr);

                    if (dsr.Tables[0].Rows.Count > 0)
                    {
                        hfRetailerName.Value = dsr.Tables[0].Rows[0]["name"].ToString();
                        hfRetailerAddress.Value = dsr.Tables[0].Rows[0]["address"].ToString();
                    }
                    else
                    {
                        hfRetailerName.Value = "";
                        hfRetailerAddress.Value = "";
                    }
                }
                catch { }









            }
            catch (Exception ex)
            {

            }
        }

        protected void txtBankAccNo_TextChanged(object sender, EventArgs e)
        {

            SqlCommand cmdben = new SqlCommand("select acname,ifs,benid from ben where acno='" + txtBankAccNo.Text.Trim() + "' and userid='"+Session["StockId"].ToString()+"'");

            DataSet dsben = clsDataElements.SelectStatement_passing_sqlcmd(cmdben);
            if (dsben.Tables[0].Rows.Count > 0)
            {
                txtBen.Text = dsben.Tables[0].Rows[0]["acname"].ToString();

                txtBankIfscCode.Text = dsben.Tables[0].Rows[0]["ifs"].ToString();

                hd.Value = dsben.Tables[0].Rows[0]["benid"].ToString();

            }

            else
            {
                txtBen.Text = "";

                txtBankIfscCode.Text = "";
                hd.Value = "";
            }


        }




        [System.Web.Script.Services.ScriptMethod()]
        [System.Web.Services.WebMethod]
        public static List<string> GetCompletionList5(string prefixText, int count)
        {
            using (SqlConnection conn = new SqlConnection())
            {
                conn.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;

                using (SqlCommand com = new SqlCommand())
                {
                    com.CommandText = "select distinct acno from ben where  userid='" + HttpContext.Current.Session["StockId"].ToString() + "' and  " + " acno like @Search + '%'";

                    com.Parameters.AddWithValue("@Search", prefixText);
                    com.Connection = conn;
                    conn.Open();
                    List<string> countryNames = new List<string>();
                    using (SqlDataReader sdr = com.ExecuteReader())
                    {
                        while (sdr.Read())
                        {
                            countryNames.Add(sdr["acno"].ToString());
                        }
                    }
                    conn.Close();
                    return countryNames;


                }

            }

        }

        private void fnDisplayMessage(string message)
        {
            try
            {
                string displaymessage = message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + displaymessage + "');", true);
            }
            catch (Exception ex)
            {
                string displaymessage = ex.Message.Replace("'", "\\'");
                ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + displaymessage + "');", true);
            }
        }

        #endregion
    }
}