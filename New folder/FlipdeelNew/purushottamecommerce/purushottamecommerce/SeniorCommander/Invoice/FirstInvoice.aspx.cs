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

namespace purushottamecommerce.Sc.Invoice
{
    public partial class FirstInvoice : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private static string invno;

        private string amountinword;
        protected void bindInvoice()
        {
            try
            {
                if (Page.Request["invno"] != null)
                {

                    invno = Page.Request["invno"].ToString();

                    DateTime universalTime = DateTime.Now.ToUniversalTime();
                    DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                    SqlCommand sqlCommand = new SqlCommand(string.Concat("select assid,id, productid, proname, qty, size, weight, price, totalprice, gst, mrp*qty as mrp, invoiceno,isnull(mrp,0)*qty-isnull(price,0)*qty as disc2,name,address,convert(varchar,date,106) as date from firstpur where invoiceno='" + invno + "' and (isnull(operatorid,'')='" + Session["CofId"].ToString() + "' or assid='" + Session["CofId"].ToString() + "')"));
                    DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                    if (dataSet.Tables[0].Rows.Count > 0)
                    {

                        this.lblInv.Text = invno.ToString();

                        Label label = this.lblDate;


                        DateTime dateTime1 = Convert.ToDateTime(dateTime);
                        label.Text = dateTime1.ToString("dd-MMM-yyyy");
                        ////this.lblOrder.Text = dataSet.Tables[0].Rows[0]["OrderId"].ToString();

                        //SqlCommand cmdname = new SqlCommand("select name,address from cof where assid='" + dataSet.Tables[0].Rows[0]["assid"].ToString() + "'");
                        //DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);


                        this.lblName.Text = dataSet.Tables[0].Rows[0]["name"].ToString();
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
                            Label Label8 = (Label)item.FindControl("Label8");





                            decimal num11 = (Convert.ToDecimal(label2.Text) * Convert.ToDecimal(Label8.Text)) / new decimal(100);
                            str3.Text = num11.ToString("F2");
                            num9 += Convert.ToDecimal(label2.Text);
                            num10 = num10 + (Convert.ToDecimal(label3.Text) * Convert.ToDecimal(label1.Text));


                            Label7.Text = (Convert.ToDecimal(label2.Text) - Convert.ToDecimal(str3.Text)).ToString("F2");




                        }
                        this.lblTotal.Text = num9.ToString("F2");
                        this.Label6.Text = num10.ToString("F2");
                    }
                    else
                    {
                        this.rpt.DataSource = null;
                        this.rpt.DataBind();
                        this.lblTotal.Text = "0";
                    }


                }



            }
            catch (Exception exception)
            {
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            invno = base.Request.QueryString["invno"].ToString();
            if (Session["CofId"] == null || Session["CofId"].ToString() == "")
            {
                Response.Redirect("../../Login/Index.html");

            }
            if (!base.IsPostBack)
            {
                this.bindInvoice();
            }
        }
    }
}