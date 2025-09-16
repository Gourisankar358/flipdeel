using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
namespace purushottamecommerce.SeniorCommander
{
    public partial class ScEdit : System.Web.UI.Page
    {


        string strOutputXml = "";
        string baseUrl = "https://ifsc.razorpay.com/";
        string ifsCode = "";



        public void bindadmin()
        {
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select assid from ceo  order by id"));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.ddlId.DataSource = null;
                this.ddlId.DataBind();
                return;
            }
            this.ddlId.DataSource = dataSet.Tables[0];
            this.ddlId.DataTextField = "assid";
            this.ddlId.DataValueField = "assid";
            this.ddlId.DataBind();
        }

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DateTime universalTime = DateTime.Now.ToUniversalTime();
            TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            if (this.txtId.Text.Trim() == "")
            {
                this.showmessage("Please write co-founder id");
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
           
            if (this.txtEmail.Text.Trim() != "" && !(new Regex("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$")).Match(this.txtEmail.Text.Trim()).Success)
            {
                this.showmessage("Please write valid email id");
                this.txtEmail.Focus();
                return;
            }




            //if (ViewState["ac_holder_name"].ToString() != "")
            //{

            //    if (txtAcHolderName.Text.ToString().Trim().ToUpper() != ViewState["ac_holder_name"].ToString().ToUpper())
            //    {


            //        showmessage("You have already updated account holder name one time. You can't update any more.");
            //        txtAcHolderName.Text = ViewState["ac_holder_name"].ToString();
            //        return;



            //    }
            //}



            //if (ViewState["account_no"].ToString() != "")
            //{


            //    if (txtAccountNo.Text.ToString().Trim().ToUpper() != ViewState["account_no"].ToString().ToUpper())
            //    {


            //        showmessage("You have already updated account no one time. You can't update any more.");
            //        txtAccountNo.Text = ViewState["account_no"].ToString();
            //        return;





            //    }
            //}



            //if (ViewState["ac_type"].ToString() != "")
            //{


            //    if (txtAccountType.Text.ToString().Trim().ToUpper() != ViewState["ac_type"].ToString().ToUpper())
            //    {



            //        showmessage("You have already  account type one time. You can't update any more.");
            //        txtAccountType.Text = ViewState["ac_type"].ToString();
            //        return;




            //    }
            //}





            //if (ViewState["ifsc"].ToString() != "")
            //{


            //    if (txtIFSCCode.Text.ToString().Trim().ToUpper() != ViewState["ifsc"].ToString().ToUpper())
            //    {



            //        showmessage("You have already updated ifsc code one time. You can't update any more.");
            //        txtIFSCCode.Text = ViewState["ifsc"].ToString();
            //        return;





            //    }
            //}




            if (txtIFSCCode.Text.Trim() != "")
            {
                if (lblMessage.Text.Trim() == "Invalid Ifsc Code")
                {

                    showmessage("Please write valid ifsc code");
                    return;

                }
            }

            if (txtIFSCCode.Text.Trim() != "")
            {
                if (txtBankName.Text.Trim() == "")
                {
                    showmessage("Please check ifsc code");
                    return;

                }
            }




            if (ViewState["ifsc"].ToString() != "")
            {

                if (txtIFSCCode.Text.Trim().ToString().ToUpper() != ViewState["ifsc"].ToString().ToUpper())
                {

                    if (lblMessage.Text.Trim() == "")
                    {

                        showmessage("Please check ifsc code");
                        return;

                    }


                }
            }







            string[] str = new string[33];
            str[0] = "update Cof set password='";
            str[1] = this.txtPass.Text.Trim();
            str[2] = "',name='";
            str[3] = this.txtName.Text.Trim();
            str[4] = "',date='";
            DateTime dateTime = Convert.ToDateTime(this.txtDate.Text);
            str[5] = dateTime.ToString("dd-MMM-yyyy");
            str[6] = "',address='";
            str[7] = this.txtAddress.Text.Trim();
            str[8] = "', contact='";
            str[9] = this.txtId.Text.Trim();
            str[10] = "', email='";
            str[11] = this.txtEmail.Text.Trim();
            str[12] = "', pan_no='";
            str[13] = this.txtPan.Text.Trim();
            str[14] = "', aadhaar_no='";
            str[15] = this.txtAadhaar.Text.Trim();
            str[16] = "', account_no='";
            str[17] = this.txtAccountNo.Text.Trim();
            str[18] = "', account_type='";
            str[19] = this.txtAccountType.Text.Trim();
            str[20] = "', ac_holder_name='";
            str[21] = this.txtAcHolderName.Text.Trim();
            str[22] = "', bank_name='";
            str[23] = this.txtBankName.Text.Trim();
            str[24] = "', bank_branch='";
            str[25] = this.txtBranch.Text.Trim();
            str[26] = "', ifsc_code='";
            str[27] = this.txtIFSCCode.Text.Trim();
            str[28] = "',ceoid='";
            str[29] = this.ddlId.SelectedItem.Text;
            str[30] = "' where assid='";
            str[31] = Request.Cookies["fclogin"].Value.ToString();
            str[32] = "'";



            SqlCommand sqlCommand = new SqlCommand(string.Concat(str));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            string[] strArrays = new string[] { "update tbl_login set password='", this.txtPass.Text.Trim(), "' where userid='", this.txtId.Text.Trim(), "'" };
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat(strArrays));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Updated successfully');window.location='ScEdit.aspx';", true);
      
        
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["fclogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from Cof where assid='", Request.Cookies["fclogin"].Value.ToString(), "'"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    this.txtId.Text = dataSet.Tables[0].Rows[0]["assid"].ToString();
                    this.txtName.Text = dataSet.Tables[0].Rows[0]["name"].ToString();
                    this.txtAddress.Text = dataSet.Tables[0].Rows[0]["ADDRESS"].ToString();
                    this.txtPass.Text = dataSet.Tables[0].Rows[0]["password"].ToString();
                    TextBox str = this.txtDate;
                    DateTime dateTime = Convert.ToDateTime(dataSet.Tables[0].Rows[0]["date"]);
                    str.Text = dateTime.ToString("dd-MMM-yyyy");
                 
                    this.txtEmail.Text = dataSet.Tables[0].Rows[0]["email"].ToString();
                    this.txtPan.Text = dataSet.Tables[0].Rows[0]["pan_no"].ToString();
                    this.txtAadhaar.Text = dataSet.Tables[0].Rows[0]["aadhaar_no"].ToString();
                    this.txtAccountNo.Text = dataSet.Tables[0].Rows[0]["account_no"].ToString();
                    this.txtAccountType.Text = dataSet.Tables[0].Rows[0]["account_type"].ToString();
                    this.txtAcHolderName.Text = dataSet.Tables[0].Rows[0]["ac_holder_name"].ToString();
                    this.txtBankName.Text = dataSet.Tables[0].Rows[0]["bank_name"].ToString();
                    this.txtBranch.Text = dataSet.Tables[0].Rows[0]["bank_branch"].ToString();
                    this.txtIFSCCode.Text = dataSet.Tables[0].Rows[0]["ifsc_code"].ToString();
                    ViewState["ifsc"] = txtIFSCCode.Text.Trim();
                    ViewState["ac_holder_name"] = txtAcHolderName.Text.Trim();

                    ViewState["account_no"] = txtAccountNo.Text.Trim();


                    ViewState["bank_name"] = txtBankName.Text.Trim();

                    ViewState["ac_branch_name"] = txtBranch.Text.Trim();


                    ViewState["ac_type"] = txtAccountType.Text.Trim();
                    this.ddlId.Items.Clear();
                    this.bindadmin();
                    this.ddlId.Items.Remove(dataSet.Tables[0].Rows[0]["ceoid"].ToString());
                    this.ddlId.Items.Insert(0, dataSet.Tables[0].Rows[0]["ceoid"].ToString());
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }


        protected void BtnUpdates_Click(object sender, EventArgs e)
        {


            if (txtIFSCCode.Text.Trim() == "")
            {

                showmessage("Please write  ifsc code");
                txtIFSCCode.Focus();
                return;

            }

            #region Start Api

            ifsCode = txtIFSCCode.Text.Trim();

            string[] Success = new string[30];
            char[] CommaSeparator = new char[] { ',' };
            char[] QuesSeparator = new char[] { '?' };
            char[] AndSeparator = new char[] { '&' };
            char[] EqualSeparator = new char[] { '=' };
            string[] result = new string[30];
            string[] resulturl = new string[30];
            string[] Endurl = new string[30];
            string[] Endurl1 = new string[30];

            result = baseUrl.Split(QuesSeparator, StringSplitOptions.None);
            resulturl = result[0].Split(AndSeparator, StringSplitOptions.None);

            string finalurl = result[0] + ifsCode;

            Uri address = new Uri(finalurl);
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            // Create the web request 
            HttpWebRequest request = WebRequest.Create(address) as HttpWebRequest;

            // Set type to POST 
            request.Method = "GET";
            request.ContentType = "text/xml";
            try
            {
                using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
                {
                    // Get the response stream 
                    StreamReader reader = new StreamReader(response.GetResponseStream());

                    // Console application output 
                    strOutputXml = reader.ReadToEnd();
                }



                JObject json = JObject.Parse(strOutputXml);
                string branch = (string)json["BRANCH"];
                string bank = (string)json["BANK"];
                string branchAddress = (string)json["ADDRESS"];
                string state = (string)json["STATE"];


                txtBranch.Text = branch.ToString();
                txtBankName.Text = bank.ToString();
                    lblMessage.Text = "It is valid";

           
            }
            catch
            {
                lblMessage.Text = "Invalid Ifsc Code";
                txtBankName.Text = "";
                txtBranch.Text = "";
            }

            #endregion end Api
        }





    }
}