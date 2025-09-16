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
namespace purushottamecommerce.Admin
{
    public partial class ImpsTransfer : System.Web.UI.Page
    {
        private Boolean IsPageRefresh;
        StringBuilder sb = new StringBuilder();
        string dateformat = "yyyy-MM-dd HH:mm:ss";

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();

            }

        }

        protected void txtAmount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                SqlCommand cmdid = new SqlCommand("select * from netbankingcharges where TransType='" + ddlMode.SelectedItem.Text + "' and '" + Convert.ToString(txtAmount.Text) + "' between AmountFrom and AmountTo");

                DataSet dsid = clsDataElements.SelectStatement_passing_sqlcmd(cmdid);

                if (dsid.Tables[0].Rows.Count > 0)
                {
                    txtCharges.Text = dsid.Tables[0].Rows[0]["Charges"].ToString();
                    hfCharges.Value = dsid.Tables[0].Rows[0]["Charges"].ToString();
                }
                else
                {
                    txtCharges.Text = "0.00";
                    hfCharges.Value = "0.00";
                }
            }
            catch (Exception ex)
            {
                txtCharges.Text = "0.00";
                hfCharges.Value = "0.00";
            }
        }
        protected void btnTransfer_Click(object sender, EventArgs e)
        {

            SqlCommand cmdnewcheck = new SqlCommand("select batchid from batch where batchid='" + lblBatch.Text.Trim() + "'");

            DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

            if (dsnewcheck.Tables[0].Rows.Count == 0)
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

                else if (txtNote.Text.ToString() == "")
                {
                    fnDisplayMessage("Note Can`t be blank!");
                    return;
                }
                else
                {


                    SqlCommand cmdac = new SqlCommand("select acno,entrydate from ben where acno='" + txtBankAccNo.Text.Trim() + "'");

                    DataSet dsac = clsDataElements.SelectStatement_passing_sqlcmd(cmdac);

                    if (dsac.Tables[0].Rows.Count == 0)
                    {

                        fnDisplayMessage("Please write valid beneficiary account no.");


                        return;

                    }



                    decimal d1 = 0;

                    SqlCommand cmdwall2 = new SqlCommand("select isnull(sum(case when type = 'Credit' then amount else amount*-1 end),0) as amount from transfer4 where walletfor='NETBANKING' and upper(transferid)='ADMIN'");
                    DataSet dswall2 = clsDataElements.SelectStatement_passing_sqlcmd(cmdwall2);
                    if (dswall2.Tables[0].Rows.Count > 0)
                    {

                        d1 = d1 + Convert.ToDecimal(dswall2.Tables[0].Rows[0]["amount"].ToString());
                        hfMainBalance.Value = d1.ToString("F2");
                    }

                    float avalablebalance = hfMainBalance.Value.ToString() == "" ? 0 : float.Parse(hfMainBalance.Value);
                    float transferamo = float.Parse(txtAmount.Text);

                    float transferamo2 = float.Parse(txtAmount.Text) + float.Parse(txtCharges.Text);

                    //float transferableamo = float.Parse(hfWalletBalance.Value);

                    if (transferamo2 > avalablebalance)
                    {
                        showmessage("Main Available Balance is less than total of transfer amount and charges!");
                        return;
                    }







                }

                #endregion

                DateTime serverTime = DateTime.Now;

                DateTime utcTime = serverTime.ToUniversalTime();

                // convert it to Utc using timezone setting of server computer

                TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);





                SqlCommand cmdin4 = new SqlCommand("insert into batch(batchid) values('"+lblBatch.Text.Trim()+"')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin4);



                SqlCommand cmdin2 = new SqlCommand("insert into withdrawwallet2(date,amount,batchid,mode,active,ac_holder_name,bank_name,account_no,ac_branch_name,ifcs_code,charges) values('" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy") + "','" + Convert.ToDecimal(txtAmount.Text.Trim()) + "','" + lblBatch.Text.Trim() + "','" + ddlMode.SelectedItem.Text + "','INITIATE','" + txtBen.Text.Trim() + "','" + txtBname.Text.Trim() + "','" + txtBankAccNo.Text.Trim() + "','" + txtBBranch.Text.Trim() + "','" + txtBankIfscCode.Text.Trim() + "','" + txtCharges.Text.Trim() + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin2);

                SqlCommand cmdin = new SqlCommand("insert into transfer4(transferid, date, batchid, amount, type, walletfor,charges) values('admin','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "','" + lblBatch.Text.Trim() + "','" + Convert.ToDecimal(Convert.ToDecimal(txtAmount.Text.Trim()) + Convert.ToDecimal(txtCharges.Text.Trim())) + "','Debit','NETBANKING','" + txtCharges.Text.Trim() + "')");

                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);






            }






            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Payment Initiated Successfully.');window.location='ImpsTransfer.aspx';", true);




        }



        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }


        //public string fnTransfer(clsImpsNetBanking obj)
        //{
        //    string ResponseString = "";
        //    try
        //    {
        //        JavaScriptSerializer jss = new JavaScriptSerializer();
        //        // serialize into json string
        //        string DATA = jss.Serialize(obj);

        //        HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://api.bharatpays.in/api/aeps3/payout");
        //        request.Method = "POST";
        //        request.Accept = "application/json"; //"application/xml";
        //        request.ContentType = "application/json"; //"application/xml";
        //        request.ContentLength = DATA.Length;
        //        request.Headers["Authorization"] = "46c977af599f39869b1cf8c7e8d61a8a";

        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        //        StreamWriter requestWriter = new StreamWriter(request.GetRequestStream(), System.Text.Encoding.ASCII);
        //        requestWriter.Write(DATA);
        //        requestWriter.Close();

        //        try
        //        {
        //            WebResponse webResponse = request.GetResponse();
        //            Stream webStream = webResponse.GetResponseStream();
        //            StreamReader responseReader = new StreamReader(webStream);
        //            ResponseString = responseReader.ReadToEnd();
        //            responseReader.Close();
        //        }
        //        catch (WebException ex)
        //        {
        //            using (WebResponse response = ex.Response)
        //            {
        //                HttpWebResponse httpResponse = (HttpWebResponse)response;
        //                using (Stream data = response.GetResponseStream())
        //                {
        //                    ResponseString = new StreamReader(data).ReadToEnd();
        //                }
        //            }
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        ResponseString = "Error occured: " + ex.Message.ToString();
        //    }

        //    return ResponseString;
        //}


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


        protected void txtBankAccNo_TextChanged(object sender, EventArgs e)
        {

            SqlCommand cmdben = new SqlCommand("select acname,ifs,bankname,branch from ben where acno='" + txtBankAccNo.Text.Trim() + "'");

            DataSet dsben = clsDataElements.SelectStatement_passing_sqlcmd(cmdben);
            if (dsben.Tables[0].Rows.Count > 0)
            {
                txtBen.Text = dsben.Tables[0].Rows[0]["acname"].ToString();

                txtBankIfscCode.Text = dsben.Tables[0].Rows[0]["ifs"].ToString();

                txtBname.Text = dsben.Tables[0].Rows[0]["bankname"].ToString();
                txtBBranch.Text = dsben.Tables[0].Rows[0]["branch"].ToString();
            }

            else
            {
                txtBen.Text = "";

                txtBankIfscCode.Text = "";
                hd.Value = "";
                txtBname.Text = "";
                txtBBranch.Text = "";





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
                    com.CommandText = "select distinct acno from ben where  " + " acno like @Search + '%'";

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
    }
}