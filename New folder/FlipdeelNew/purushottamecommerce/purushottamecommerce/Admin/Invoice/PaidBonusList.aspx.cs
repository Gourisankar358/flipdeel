using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Admin.Invoice
{
    public partial class PaidBonusList : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private static string OrderId;

        private string amountinword;

        protected void bindInvoice()
        {
            try
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                string str = "select *  from payment2    where 1=1";
                if (this.Page.Request["ex1"] != null && this.Page.Request["ex1"] != "")
                {
                    str = string.Concat(str, " and assid in(select assid from ceo)");
                }
                if (this.Page.Request["ex2"] != null && this.Page.Request["ex2"] != "")
                {
                    str = string.Concat(str, " and assid='", this.Page.Request["ex2"].ToString(), "'");
                }
                if (this.Page.Request["sc1"] != null && this.Page.Request["sc1"] != "")
                {
                    str = string.Concat(str, " and assid in(select assid from cof)");
                }
                if (this.Page.Request["sc2"] != null && this.Page.Request["sc2"] != "")
                {
                    str = string.Concat(str, " and assid='", this.Page.Request["sc2"].ToString(), "'");
                }
                if (this.Page.Request["com1"] != null && this.Page.Request["com1"] != "")
                {
                    str = string.Concat(str, " and assid in(select assid from manager)");
                }
                if (this.Page.Request["com2"] != null && this.Page.Request["com2"] != "")
                {
                    str = string.Concat(str, " and assid='", this.Page.Request["com2"].ToString(), "'");
                }
                if (this.Page.Request["ret1"] != null && this.Page.Request["ret1"] != "")
                {
                    str = string.Concat(str, " and assid in(select assid from sr)");
                }
                if (this.Page.Request["ret2"] != null && this.Page.Request["ret2"] != "")
                {
                    str = string.Concat(str, " and assid='", this.Page.Request["ret2"].ToString(), "'");
                }
                if (this.Page.Request["fromdate"] != "" && this.Page.Request["todate"] != "" && this.Page.Request["fromdate"] != null && this.Page.Request["todate"] != null)
                {
                    string str1 = str;
                    string[] strArrays = new string[] { str1, " and (cast(date as date) between '", null, null, null, null };
                    string[] strArrays1 = strArrays;
                    DateTime dateTime = Convert.ToDateTime(this.Page.Request["fromdate"]);
                    strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                    strArrays1[3] = "' and '";
                    DateTime dateTime1 = Convert.ToDateTime(this.Page.Request["todate"]);
                    strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                    strArrays1[5] = "')";
                    str = string.Concat(strArrays1);
                }
                str = string.Concat(str, " order by id desc");
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(str));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    this.rpt.DataSource = dataSet.Tables[0];
                    this.rpt.DataBind();
                    decimal num = new decimal(0);
                    foreach (RepeaterItem item in this.rpt.Items)
                    {
                        Label label = (Label)item.FindControl("lblPayable");
                        num += Convert.ToDecimal(label.Text);
                        Label label1 = (Label)item.FindControl("lblName");
                        Label label2 = (Label)item.FindControl("lblAssid");
                        SqlCommand sqlCommand = new SqlCommand(string.Concat("select name from  ceo where assid='", label2.Text.Trim(), "'"));
                        DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                        if (dataSet1.Tables[0].Rows.Count > 0)
                        {
                            label1.Text = dataSet1.Tables[0].Rows[0]["name"].ToString();
                        }
                        SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select name from  cof where assid='", label2.Text.Trim(), "'"));
                        DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                        if (dataSet2.Tables[0].Rows.Count > 0)
                        {
                            label1.Text = dataSet2.Tables[0].Rows[0]["name"].ToString();
                        }
                        SqlCommand sqlCommand2 = new SqlCommand(string.Concat("select name from  manager where assid='", label2.Text.Trim(), "'"));
                        DataSet dataSet3 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand2);
                        if (dataSet3.Tables[0].Rows.Count > 0)
                        {
                            label1.Text = dataSet3.Tables[0].Rows[0]["name"].ToString();
                        }
                        SqlCommand sqlCommand3 = new SqlCommand(string.Concat("select name from  sr where assid='", label2.Text.Trim(), "'"));
                        DataSet dataSet4 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand3);
                        if (dataSet4.Tables[0].Rows.Count <= 0)
                        {
                            continue;
                        }
                        label1.Text = dataSet4.Tables[0].Rows[0]["name"].ToString();
                    }
                    this.lblTotal.Text = num.ToString("F2");
                }
                else
                {
                    this.rpt.DataSource = null;
                    this.rpt.DataBind();
                    this.lblTotal.Text = "0";
                }
            }
            catch (Exception exception)
            {
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {
                this.bindInvoice();
            }
        }
    }
}