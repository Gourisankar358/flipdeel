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

namespace Credimond.Admin
{
    public partial class NetBankingTransferList : System.Web.UI.Page
    {
        #region [Variable]
        StringBuilder sb = new StringBuilder();
        string dateformat = "yyyy-MM-dd HH:mm:ss";
        #endregion
        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            else
            {
                if (!Page.IsPostBack)
                {
                    fnBindGrid(Convert.ToString(txtSearch.Text));
                }
            }

        }

        protected void grvTransfer_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                try
                {
                    //Label lblCharges = (Label)e.Row.FindControl("lblCharges");
                    Label lblDate = (Label)e.Row.FindControl("lblDate");
                    LinkButton lbStatus = (LinkButton)e.Row.FindControl("lbStatus");
                    LinkButton lbPrint = (LinkButton)e.Row.FindControl("lbPrint");

                    decimal charges = 0;
                    if ((e.Row.DataItem as DataRowView).Row["res_success"].ToString() == "1")
                    {
                        lblDate.Text = (e.Row.DataItem as DataRowView).Row["res_txn_time"].ToString();
                        lbStatus.Text = (e.Row.DataItem as DataRowView).Row["res_status"].ToString();

                        //if ((e.Row.DataItem as DataRowView).Row["bank_charges"].ToString() == "")
                        //{
                        //    charges = Convert.ToDecimal((e.Row.DataItem as DataRowView).Row["res_charges_gst"]);
                        //    lblCharges.Text = charges.ToString("F2");
                        //}
                        //else
                        //{
                        //    charges = Convert.ToDecimal((e.Row.DataItem as DataRowView).Row["bank_charges"]);
                        //    lblCharges.Text = charges.ToString("F2");
                        //}

                        //lbPrint.Enabled = true;
                    }
                    else
                    {
                        lbStatus.Text = "FAILED";
                        //lblCharges.Text = charges.ToString("F2");
                        //lbPrint.Enabled = false;
                    }
                }
                catch { }
            }
        }

        private void fnBindGrid(string search)
        {
            try
            {
                if (search == "")
                {
                    SqlCommand cmd = new SqlCommand("select * from netbankingtransfer   order by Id desc");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
                    grvTransfer.DataSource = ds.Tables[0].DefaultView;
                    grvTransfer.DataBind();
                }
                else
                {
                    SqlCommand cmd = new SqlCommand("select * from netbankingtransfer where req_reference_number='" + search.Trim() + "' order by Id desc");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);
                    grvTransfer.DataSource = ds.Tables[0].DefaultView;
                    grvTransfer.DataBind();
                }
            }
            catch
            {
            }
        }

        public string fnStatus(string referencenumber)
        {
            string ResponseString = "";
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://partners.hypto.in/api/transfers/status/" + referencenumber);
                request.Method = "GET";
                request.Accept = "application/json"; //"application/xml";
                request.ContentType = "application/json"; //"application/xml";
                request.Headers["Authorization"] = "398a9781-e506-44ba-aed4-94ef1cea702f";

                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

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

   

        protected void grvTransfer_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            try
            {
                grvTransfer.PageIndex = e.NewPageIndex;
                string query = "select * from netbankingtransfer where  1=1";

                if (txtSearch.Text.Trim() != "")
                {
                    query += " and req_reference_number='" + txtSearch.Text.Trim() + "'";
                }
                if (ddlStatus.SelectedItem.Text != "Select Status")
                {
                    query += " and upper(case when res_status is null then 'FAILED' when res_status='' then 'FAILED' else res_status end)='" + ddlStatus.SelectedItem.Text.ToString().ToUpper() + "'";
                }

                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
                {
                    query += " and (cast(res_txn_time as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "')";
                }




                query += "   order by Id desc";
                SqlCommand cmd = new SqlCommand(query);

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {


                    grvTransfer.DataSource = ds.Tables[0].DefaultView;
                    grvTransfer.DataBind();
                }

                else
                {
                    grvTransfer.DataSource = null;
                    grvTransfer.DataBind();

                }
            }
            catch { }
        }
        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {

                if (txtFrom.Text.Trim() == "" && txtTo.Text.Trim() != "")
                {
                    showmessage("Please write both from and to date");
                    txtFrom.Focus();
                    return;

                }


                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() == "")
                {
                    showmessage("Please write both from and to date");
                    txtFrom.Focus();
                    return;

                }





                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
                {

                    DateTime date1 = Convert.ToDateTime(txtFrom.Text);
                    DateTime date2 = Convert.ToDateTime(txtTo.Text);

                    if (date1 > date2)
                    {


                        showmessage("From date can't be greater than to date");
                        txtFrom.Focus();
                        return;



                    }






                }







                string query = "select * from netbankingtransfer where 1=1";

                if (txtSearch.Text.Trim() != "")
                {
                    query += " and req_reference_number='" + txtSearch.Text.Trim() + "'";
                }
                if (ddlStatus.SelectedItem.Text != "Select Status")
                {
                    query += " and upper(case when res_status is null then 'FAILED' when res_status='' then 'FAILED' else res_status end)='" + ddlStatus.SelectedItem.Text.ToString().ToUpper() + "'";
                }

                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
                {
                    query += " and (cast(res_txn_time as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "')";
                }




                query += "   order by Id desc";
                SqlCommand cmd = new SqlCommand(query);

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {


                    grvTransfer.DataSource = ds.Tables[0].DefaultView;
                    grvTransfer.DataBind();
                }

                else
                {
                    grvTransfer.DataSource = null;
                    grvTransfer.DataBind();

                }
            }
            catch { }
        }

        protected void lbStatus_Click(object sender, EventArgs e)
        {
            try
            {
                LinkButton lbStatus = (LinkButton)sender;
                GridViewRow gvr = (GridViewRow)lbStatus.NamingContainer;

                string orderid = Convert.ToString(lbStatus.CommandArgument);



                string ResponseString = "";

                // request.Headers["Authorization"] = "12ada6a0c8ddbf6caa8636b5442dcb37";


                //  ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls;

                // ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(AcceptAllCertifications);
                //ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;


                ServicePointManager.ServerCertificateValidationCallback = (message, cert, chain, sslPolicyErrors) =>
                {
                    return true;
                };



                HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://bharatpays.in/api_user/recharge_get/status_check?token=12ada6a0c8ddbf6caa8636b5442dcb37&order_id=" + orderid + "");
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




                clsNetBankingFetchStatusRespose2 responsedata = new JavaScriptSerializer().Deserialize<clsNetBankingFetchStatusRespose2>(response);


          


                    if (lbStatus.Text.ToString().ToUpper() != "FAILED")
                    {

                        if (responsedata.success.ToString() == "1")
                        {

                            sb.Clear();

                            sb.Append("update netbankingtransfer set");
                            sb.Append("res_status = '" + responsedata.data.status + "'");


                            sb.Append(" where req_reference_number = '" + responsedata.data.reference_id + "'");
                            SqlCommand cmd = new SqlCommand(sb.ToString());

                            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);


                            if (responsedata.data.status.ToString().ToUpper() == "FAILED" || responsedata.data.status.ToString().ToUpper() == "REFUNDED")
                            {
                                SqlCommand cmdup = new SqlCommand("delete from nettransfer where batchid = '" + responsedata.data.reference_id + "'");

                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);

                                SqlCommand cmdup2 = new SqlCommand("delete from withdraw where batchid = '" + responsedata.data.reference_id + "'");

                                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup2);



                            }

                        }


                    }


          

               fnDisplayMessage("Transfer refreshed sucessfully!Reference Number : " + responsedata.data.reference_id.ToString() + ".Status:" + responsedata.data.status.ToString() + "");
          




                string query = "select * from netbankingtransfer where  1=1";

                if (txtSearch.Text.Trim() != "")
                {
                    query += " and req_reference_number='" + txtSearch.Text.Trim() + "'";
                }
                if (ddlStatus.SelectedItem.Text != "Select Status")
                {
                    query += " and upper(case when res_status is null then 'FAILED' when res_status='' then 'FAILED' else res_status end)='" + ddlStatus.SelectedItem.Text.ToString().ToUpper() + "'";
                }

                if (txtFrom.Text.Trim() != "" && txtTo.Text.Trim() != "")
                {
                    query += " and (cast(res_txn_time as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "')";
                }




                query += "   order by Id desc";
                SqlCommand cmdn = new SqlCommand(query);

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmdn);

                if (ds.Tables[0].Rows.Count > 0)
                {


                    grvTransfer.DataSource = ds.Tables[0].DefaultView;
                    grvTransfer.DataBind();
                }

                else
                {
                    grvTransfer.DataSource = null;
                    grvTransfer.DataBind();

                }

            }
            catch { }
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
    }
}