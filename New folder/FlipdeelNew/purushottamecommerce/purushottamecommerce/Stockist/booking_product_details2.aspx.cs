using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Stockist.ajax
{
    public partial class booking_product_details2 : System.Web.UI.Page
    {
        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        private static string OrderId;
        public void fillproductBookingHistory()
        {

            if (Page.Request["invno"] != null)
            {
                decimal num = new decimal(0);
                decimal num2 = new decimal(0);

                string str = string.Concat("SELECT A.*, B.ProPhoto1 FROM sale A inner join product_details B on A.Productcode=B.product_code  where A.invoiceno = '", Page.Request["invno"].ToString(), "' and  A.stockid='", Session["StockId"].ToString(), "'");
                DataTable dataTable = new DataTable();
                (new SqlDataAdapter(str, this.conn)).Fill(dataTable);
                if (dataTable.Rows.Count > 0)
                {
                    this.grdview_menutype.DataSource = dataTable;
                    this.grdview_menutype.DataBind();
                    foreach (GridViewRow row in this.grdview_menutype.Rows)
                    {
                        Label label = (Label)row.FindControl("lblWeight");
                        Label label1 = (Label)row.FindControl("lblQuantity");
                        Label lblPrice = (Label)row.FindControl("lblPrice");

                        num = num + (Convert.ToDecimal(label.Text) * Convert.ToDecimal(label1.Text));


                        num2 = num2 + (Convert.ToDecimal(lblPrice.Text));
                    }
                }
                else
                {
                    this.grdview_menutype.DataSource = null;
                    this.grdview_menutype.DataBind();
                }
                this.lblTotal.Text = num.ToString("F2");

                this.lblTotal2.Text = num2.ToString("F2");
            }
        }

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.fillproductBookingHistory();
        }

        protected void Page_Load(object sender, EventArgs e)
        {

            if (this.Session["StockId"] == null || this.Session["StockId"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            if (!base.IsPostBack)
            {


                this.fillproductBookingHistory();



            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}