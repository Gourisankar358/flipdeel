using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace purushottamecommerce.Admin.Invoice
{
    public partial class index3 : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private static string OrderId;

        private string amountinword;

        protected void bindInvoice()
        {
            try
            {
                DateTime universalTime = DateTime.Now.ToUniversalTime();
                DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select o.*,p.weight as weight2,isnull(o.mrp,0)-isnull(o.price,0) as disc2 from orderdetails o  left outer join product_details p on o.productid=p.product_code where o.orderid='", index3.OrderId.Trim(), "'"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select isnull(invoiceno,'') as invoiceno  from OrderDetails where orderid='", index3.OrderId.Trim(), "'"));
                    DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                    if (dataSet1.Tables[0].Rows[0]["invoiceno"].ToString() == "")
                    {
                        int num = 0;
                        int num1 = 0;
                        int num2 = 0;
                        int num3 = 0;
                        int num4 = 0;
                        int num5 = 0;
                        int num6 = 0;
                        int num7 = 0;
                        int millisecond = DateTime.Now.Millisecond;
                        num = int.Parse(millisecond.ToString());
                        int second = DateTime.Now.Second;
                        num1 = int.Parse(second.ToString()) + 25;
                        int second1 = DateTime.Now.Second;
                        num2 = int.Parse(second1.ToString()) + 112;
                        int second2 = DateTime.Now.Second;
                        num3 = int.Parse(second2.ToString()) + 199;
                        int second3 = DateTime.Now.Second;
                        num4 = int.Parse(second3.ToString()) + 161;
                        int second4 = DateTime.Now.Second;
                        num5 = int.Parse(second4.ToString()) + 12;
                        int second5 = DateTime.Now.Second;
                        num6 = int.Parse(second5.ToString()) + 15;
                        int millisecond1 = DateTime.Now.Millisecond;
                        num7 = int.Parse(millisecond1.ToString());
                        int num8 = (new Random()).Next(1111, 9999);
                        string str = num8.ToString();
                        object[] objArray = new object[] { str, num7, num, num1, num2, num3, num4, num5, num6 };
                        string str1 = string.Concat(objArray);
                        string upper = str1.Substring(0, 6).ToUpper();
                        string str2 = string.Concat("INV", upper);
                        this.lblInv.Text = str2;
                        string[] text = new string[] { "update OrderDetails set invoiceno='", this.lblInv.Text, "' where orderid='", index3.OrderId.Trim(), "'" };
                        SqlCommand sqlCommand2 = new SqlCommand(string.Concat(text));
                        clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand2);
                    }
                    else
                    {
                        this.lblInv.Text = dataSet1.Tables[0].Rows[0]["invoiceno"].ToString();
                    }
                    Label label = this.lblDate;
                    DateTime dateTime1 = Convert.ToDateTime(dateTime);
                    label.Text = dateTime1.ToString("dd-MMM-yyyy");
                    this.lblOrder.Text = dataSet.Tables[0].Rows[0]["OrderId"].ToString();
                    this.lblName.Text = dataSet.Tables[0].Rows[0]["FullName"].ToString();
                    this.lblAddress.Text = dataSet.Tables[0].Rows[0]["Address"].ToString();
                    this.rpt.DataSource = dataSet.Tables[0];
                    this.rpt.DataBind();
                    decimal num9 = new decimal(0);
                    decimal num10 = new decimal(0);
                    foreach (RepeaterItem item in this.rpt.Items)
                    {
                        Label label1 = (Label)item.FindControl("Label1");
                        Label label2 = (Label)item.FindControl("Label2");
                        Label str3 = (Label)item.FindControl("Label3");
                        Label label3 = (Label)item.FindControl("Label4");
                        Label label4 = (Label)item.FindControl("Label5");

                        Label Label7 = (Label)item.FindControl("Label7");

                        SqlCommand sqlCommand3 = new SqlCommand(string.Concat("select gst  from product_details where product_code='", label4.Text.Trim(), "'"));
                        DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand3);
                        decimal num11 = (Convert.ToDecimal(label2.Text) * Convert.ToDecimal(dataSet2.Tables[0].Rows[0]["gst"])) / new decimal(100);
                        str3.Text = num11.ToString("F2");
                        num9 += Convert.ToDecimal(label2.Text);
                        num10 = num10 + (Convert.ToDecimal(label3.Text) * Convert.ToDecimal(label1.Text));



                        Label7.Text = (Convert.ToDecimal(label2.Text) - Convert.ToDecimal(str3.Text)).ToString("F2");


                    }
                    this.lblTotal.Text = num9.ToString("F2");
                    //SqlCommand sqlCommand4 = new SqlCommand(string.Concat("select payable from orderdetails2 where orderid='", index3.OrderId, "'"));
                    //DataSet dataSet3 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand4);
                    //this.Label8.Text = dataSet3.Tables[0].Rows[0]["payable"].ToString();
                    this.Label6.Text = num10.ToString("F2");
                }
                else
                {
                    this.rpt.DataSource = null;
                    this.rpt.DataBind();
                    this.lblTotal.Text = "0";
                }


                SqlCommand cmd2 = new SqlCommand("select payable from orderdetails2 where orderid='"+index3.OrderId.Trim()+"' and isnull(couponno,'')<>''");
                DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

                if (ds2.Tables[0].Rows.Count > 0)
                {
                    panel1.Visible = true;

                    Label8.Text = ds2.Tables[0].Rows[0]["payable"].ToString();

                }

                else
                {
                    panel1.Visible = false;

                }


            }
            catch (Exception exception)
            {
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            index3.OrderId = base.Request.QueryString["OrderId"].ToString();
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