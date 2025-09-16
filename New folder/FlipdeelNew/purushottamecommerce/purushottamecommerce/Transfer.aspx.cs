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
using RestSharp;
namespace FeatureFinix.Admin
{
    public partial class Transfer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {


            try
            {
                string balanceresponse = fnBalance();

                clsNetBankingBalanceRespose balanceresponsedata = new JavaScriptSerializer().Deserialize<clsNetBankingBalanceRespose>(balanceresponse);

                if (balanceresponsedata.data != null)
                {
                    hfMainBalance.Value = Convert.ToString(balanceresponsedata.data.payout_balance);
                }
            }
            catch
            {
                string balanceresponse = fnBalance();

                clsNetBankingBalanceRespose balanceresponsedata = new JavaScriptSerializer().Deserialize<clsNetBankingBalanceRespose>(balanceresponse);

                if (balanceresponsedata.data != null)
                {
                    hfMainBalance.Value = Convert.ToString(balanceresponsedata.data.payout_balance);
                }
            }

            float avalablebalance = hfMainBalance.Value.ToString() == "" ? 0 : float.Parse(hfMainBalance.Value);


            lblBalance.Text =Convert.ToDecimal( avalablebalance).ToString();



            if (!IsPostBack)
            {


                SqlCommand cmdupdate = new SqlCommand("update batchhits set hitcount=hitcount+1");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdupdate);

                SqlCommand cmd48 = new SqlCommand("select top 1 hitcount from batchhits order by id desc");

                DataSet ds48 = clsDataElements.SelectStatement_passing_sqlcmd(cmd48);
                lblBatch.Text = ds48.Tables[0].Rows[0]["hitcount"].ToString();
                BindGrid();
            }

            //SqlCommand cmdcount = new SqlCommand("select count(id) as count from transfer where isnull(status,'')='Pending'");

            //DataSet dscount = clsDataElements.SelectStatement_passing_sqlcmd(cmdcount);


            //if (dscount.Tables[0].Rows.Count > 0)
            //{
            //    lblCount.Text = "No. of Pending Withdrawal Requests:" + dscount.Tables[0].Rows[0]["count"].ToString();

            //}




        }


        private void showmessage(string message)
        {
            string cleanmessage = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('" + cleanmessage + "');", true);
        }


        public string fnBalance()
        {
            string ResponseString = "";
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create("https://api.bharatpays.in/api/balance_get?token=12ada6a0c8ddbf6caa8636b5442dcb37");
                request.Method = "GET";
                request.Accept = "application/json"; //"application/xml";
                request.ContentType = "application/json"; //"application/xml";
                // request.Headers["Authorization"] = "12ada6a0c8ddbf6caa8636b5442dcb37";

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




        protected void btnProductCreate_Click(object sender, EventArgs e)
        {
            try
            {






                SqlCommand cmdnewcheck = new SqlCommand("select batchid from nettransfer where  batchid='" + lblBatch.Text.Trim() + "'");

                DataSet dsnewcheck = clsDataElements.SelectStatement_passing_sqlcmd(cmdnewcheck);

                if (dsnewcheck.Tables[0].Rows.Count == 0)
                {




                    DateTime serverTime = DateTime.Now;

                    DateTime utcTime = serverTime.ToUniversalTime();

                    // convert it to Utc using timezone setting of server computer

                    TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                    DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);

                    if (TextBox1.Text.Trim() == "")
                    {
                        showmessage("Please write  password");
                        TextBox1.Focus();
                        return;


                    }
                    if (TextBox1.Text.Trim() !="Welcome@12345678#")
                    {
                        showmessage("Please write valid  password");
                        TextBox1.Focus();
                        return;


                    }
                    if (txt1.Text.Trim() == "")
                    {
                        showmessage("Please write  amount");
                        txt1.Focus();
                        return;


                    }

                    if (Convert.ToDecimal( txt1.Text.Trim()) >Convert.ToDecimal( lblBalance.Text))
                    {
                        showmessage("Transfer  amount can't be greater thean balance");
                        txt1.Focus();
                        return;


                    }
                    SqlCommand cmdin = new SqlCommand("insert into nettransfer(transferid,amount,date,batchid,type,bankname,acname,acno,tranno,walletfor) values('Admin','" + txt1.Text.Trim() + "','" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy") + "','" + lblBatch.Text.Trim() + "','Credit','"+txtBName.Text.Trim()+"','"+txtAcname.Text.Trim()+"','"+txtAcNo.Text.Trim()+"','"+txtTran.Text.Trim()+"','NETBANKING')");

                    clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdin);



                }


                ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Record inserted successfully');window.location='Transfer.aspx';", true);








            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }
        }

        protected void GridView1_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            GridView1.PageIndex = e.NewPageIndex;
            BindGrid();
        }







        private void BindGrid()
        {
            try
            {

                SqlCommand cmd = new SqlCommand("select  * from nettransfer where type='Credit' and transferid='admin' order by id desc");

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    GridView1.DataSource = ds.Tables[0];
                    GridView1.DataBind();
                }
                else
                {
                    GridView1.DataSource = null;
                    GridView1.DataBind();

                }


            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                string ID = GridView1.DataKeys[e.RowIndex].Value.ToString();
                BindDetails(ID);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, this.GetType(), "Message", "alert('Oops!! Error occured : " + ex.Message.ToString() + "');", true);
            }
        }
        protected void BindDetails(string ID)
        {

            //btnUpdate.Visible = true;


            SqlCommand cmd = new SqlCommand("select  * from nettransfer where transferid='admin' order by id desc");
            DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);



            if (ds.Tables[0].Rows.Count > 0)
            {

                txt1.Text = ds.Tables[0].Rows[0]["value"].ToString();




                hdid.Value = ds.Tables[0].Rows[0]["id"].ToString();





            }


        }

        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string ID = GridView1.DataKeys[e.RowIndex].Value.ToString();

            SqlCommand cmd = new SqlCommand("delete from Point where id=" + ID + "");
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmd);


            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Successfully Deleted'); window.location='gst.aspx';", true);
            BindGrid();

        }

        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            BindGrid();
        }



    }
}