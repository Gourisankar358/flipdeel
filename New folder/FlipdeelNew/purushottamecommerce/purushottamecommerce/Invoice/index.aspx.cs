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

namespace purushottamecommerce.Admin4.Invoice
{
    public partial class index : System.Web.UI.Page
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
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select *,isnull(mrp,0)-isnull(tprice,0) as disc2 from orderdetails where orderid='", index.OrderId.Trim(), "' and userid='" + Request.Cookies["cus"].Value.ToString() + "'"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet.Tables[0].Rows.Count > 0)
                {
             
                        this.lblInv.Text = dataSet.Tables[0].Rows[0]["invno"].ToString();
               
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
                    

                        Label Label7 = (Label)item.FindControl("Label7");
                        Label Label8 = (Label)item.FindControl("Label8");

                        Panel pnlColor = (Panel)item.FindControl("pnlColor");
                        Label lblColor = (Label)item.FindControl("lblColor");

                        if (lblColor.Text.Trim() != "")
                        {
                            pnlColor.Visible = true;
                        }

                        else
                        {

                            pnlColor.Visible = false;
                        }

                        decimal num11 = (Convert.ToDecimal(label2.Text) * Convert.ToDecimal(Label8.Text)) / new decimal(100);
                        str3.Text = num11.ToString("F2");
                        num9 += Convert.ToDecimal(label2.Text);
                    

                        Label7.Text = (Convert.ToDecimal(label2.Text) - Convert.ToDecimal(str3.Text)).ToString("F2");




                    }
                    this.lblTotal.Text = num9.ToString("F2");
                 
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
            index.OrderId = base.Request.QueryString["OrderId"].ToString();
            if (Request.Cookies["cus"] == null || Request.Cookies["person"] == null)
            {


                Response.Redirect("login.aspx");



            }

            if (!base.IsPostBack)
            {
                this.bindInvoice();
            }
        }
    }
}