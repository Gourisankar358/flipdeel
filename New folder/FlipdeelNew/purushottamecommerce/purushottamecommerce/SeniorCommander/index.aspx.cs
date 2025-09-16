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
    public partial class index : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["fclogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {



                Label23.Text = "https://flipdeel.com/ReferEntry.aspx?id=" + Request.Cookies["fclogin"].Value.ToString() + "";
                div1.Attributes.Add("data-url", "https://flipdeel.com/ReferEntry.aspx?id=" + Request.Cookies["fclogin"].Value.ToString() + "");



                //SqlCommand sqlCommand = new SqlCommand(string.Concat("select top 1 * from target where assid='", this.Session["CofId"].ToString(), "' order by id desc"));
                //DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                //if (dataSet.Tables[0].Rows.Count > 0)
                //{
                //    this.div1.Visible = true;
                //    this.lblYear.Text = dataSet.Tables[0].Rows[0]["yearname"].ToString();
                //    this.lblMonth.Text = dataSet.Tables[0].Rows[0]["monthname"].ToString();
                //    this.lblPrice.Text = dataSet.Tables[0].Rows[0]["price"].ToString();
                //}
                //else
                //{
                //    this.div1.Visible = false;
                //}
                //SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select count(id) as count from manager where cofid='", this.Session["CofId"].ToString(), "'"));
                //DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                //if (dataSet1.Tables[0].Rows.Count > 0)
                //{
                //    this.lbl7.Text = dataSet1.Tables[0].Rows[0]["count"].ToString();
                //}
                //else
                //{
                //    this.lbl7.Text = "0";
                //}
                //SqlCommand sqlCommand2 = new SqlCommand(string.Concat("select count(id) as count from sr where cofid='", this.Session["CofId"].ToString(), "'"));
                //DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand2);
                //if (dataSet2.Tables[0].Rows.Count > 0)
                //{
                //    this.Label1.Text = dataSet2.Tables[0].Rows[0]["count"].ToString();
                //}
                //else
                //{
                //    this.Label1.Text = "0";
                //}
                decimal num = new decimal(0);
                SqlCommand sqlCommand3 = new SqlCommand(string.Concat("select isnull(sum(com),0) as com from comm where assid='", Request.Cookies["fclogin"].Value.ToString(), "' and isnull(active,'')='YES'"));
                DataSet dataSet3 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand3);
                if (dataSet3.Tables[0].Rows.Count > 0)
                {
                    num += Convert.ToDecimal(dataSet3.Tables[0].Rows[0]["com"]);
                }
                SqlCommand sqlCommand4 = new SqlCommand(string.Concat("select isnull(sum(amount),0) as com from withdraw where assid='", Request.Cookies["fclogin"].Value.ToString(), "'"));
                DataSet dataSet4 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand4);
                if (dataSet4.Tables[0].Rows.Count > 0)
                {
                    num -= Convert.ToDecimal(dataSet4.Tables[0].Rows[0]["com"]);
                }
                this.lblCom.Text = num.ToString("F2");



        

                //decimal num1 = new decimal(0);
                //SqlCommand sqlCommand5 = new SqlCommand(string.Concat("select isnull(sum(com),0) as com from bon where assid='", this.Session["CofId"].ToString(), "'"));
                //DataSet dataSet5 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand5);
                //if (dataSet5.Tables[0].Rows.Count > 0)
                //{
                //    num1 += Convert.ToDecimal(dataSet5.Tables[0].Rows[0]["com"]);
                //}
                //SqlCommand sqlCommand6 = new SqlCommand(string.Concat("select isnull(sum(amount),0) as com from withdraw2 where assid='", this.Session["CofId"].ToString(), "'"));
                //DataSet dataSet6 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand6);
                //if (dataSet6.Tables[0].Rows.Count > 0)
                //{
                //    num1 -= Convert.ToDecimal(dataSet6.Tables[0].Rows[0]["com"]);
                //}
                //this.lblBon.Text = num1.ToString("F2");


                //lblTotal.Text = (Convert.ToDecimal(lblCom.Text) + Convert.ToDecimal(lblBon.Text)).ToString("F2");





            }
        }
    }
}