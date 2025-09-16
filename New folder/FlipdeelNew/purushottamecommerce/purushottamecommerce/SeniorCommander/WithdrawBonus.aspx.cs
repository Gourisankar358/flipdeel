using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


namespace purushottamecommerce.SeniorCommander
{
    public partial class WithdrawBonus : System.Web.UI.Page
    {

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from withdraw2 where batchid='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                if (this.txtWallet.Text.Trim() == "")
                {
                    this.showmessage("Please write wallet amount");
                    this.txtWallet.Focus();
                    return;
                }
                if (this.txtWithdraw.Text.Trim() == "")
                {
                    this.showmessage("Please write withdraw amount");
                    this.txtWithdraw.Focus();
                    return;
                }
                if (Convert.ToDecimal(this.txtWithdraw.Text.Trim()) > Convert.ToDecimal(this.txtWallet.Text.Trim()))
                {
                    this.showmessage("Withdraw amount can't be greater than wallet amount");
                    this.txtWithdraw.Focus();
                    return;
                }
                if (this.txtAmt.Text.Trim() == "")
                {
                    this.showmessage("Please select payable amount");
                    this.txtAmt.Focus();
                    return;
                }
                string[] str = new string[] { "insert into withdraw2(assid,rdate,amount,tds,payable,batchid,active) values('", this.Session["CofId"].ToString(), "','", null, null, null, null, null, null, null, null, null, null };
                string[] strArrays = str;
                DateTime dateTime1 = Convert.ToDateTime(dateTime);
                strArrays[3] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays[4] = "','";
                strArrays[5] = this.txtWithdraw.Text.Trim();
                strArrays[6] = "','";
                strArrays[7] = this.txtTds.Text.Trim();
                strArrays[8] = "','";
                strArrays[9] = this.txtAmt.Text.Trim();
                strArrays[10] = "','";
                strArrays[11] = this.lblBatch.Text.Trim();
                strArrays[12] = "','YES')";
                SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays));
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            }
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Record inserted successfully');window.location='withdrawbonus.aspx';", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["CofId"] == null || this.Session["CofId"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            if (!base.IsPostBack)
            {
                decimal num = new decimal(0);
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select isnull(sum(com),0) as com from bon where assid='", this.Session["CofId"].ToString(), "'"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    num += Convert.ToDecimal(dataSet.Tables[0].Rows[0]["com"]);
                }
                SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select isnull(sum(amount),0) as com from withdraw2 where assid='", this.Session["CofId"].ToString(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                if (dataSet1.Tables[0].Rows.Count > 0)
                {
                    num -= Convert.ToDecimal(dataSet1.Tables[0].Rows[0]["com"]);
                }
                this.txtWallet.Text = num.ToString("F2");
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select hitcount from batchhits"));
                if (dataSet2.Tables[0].Rows.Count > 0)
                {
                    this.lblBatch.Text = dataSet2.Tables[0].Rows[0]["hitcount"].ToString();
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void txtWithdraw_TextChanged(object sender, EventArgs e)
        {
            if (this.txtWithdraw.Text.Trim() == "")
            {
                this.txtTds.Text = "";
                this.txtAmt.Text = "";
                return;
            }
            TextBox str = this.txtTds;
            decimal num = (Convert.ToDecimal(this.txtWithdraw.Text.Trim()) * new decimal(5)) / new decimal(100);
            str.Text = num.ToString("F2");
            TextBox textBox = this.txtAmt;
            decimal num1 = Convert.ToDecimal(this.txtWithdraw.Text) - Convert.ToDecimal(this.txtTds.Text);
            textBox.Text = num1.ToString("F2");
        }
    }
}