using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Stockist
{
    public partial class SaleReport2 : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);


        protected void btn_Search_Click(object sender, EventArgs e)
        {
            this.fillBookingHistory();
        }



        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("salereport2.aspx");
        }

        public void fillBookingHistory()
        {
            string str = "SELECT  s.*,c.name from salesummary s inner join cof c on s.assid=c.assid where s.stockid='" + Session["StockId"].ToString() + "'";
            if (this.txt_FromDate.Text.Trim() != "" && this.txt_ToDate.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and   (CAST(s.date AS date) between '", null, null, null, null };
                string[] strArrays1 = strArrays;
                DateTime dateTime = Convert.ToDateTime(this.txt_FromDate.Text);
                strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                strArrays1[3] = "' and '";
                DateTime dateTime1 = Convert.ToDateTime(this.txt_ToDate.Text);
                strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays1[5] = "')";
                str = string.Concat(strArrays1);
            }
            str = string.Concat(str, " order by s.id desc");
            DataTable dataTable = new DataTable();
            (new SqlDataAdapter(str, this.conn)).Fill(dataTable);
            if (dataTable.Rows.Count <= 0)
            {
                this.grdview_menutype.DataSource = null;
                this.grdview_menutype.DataBind();
                return;
            }
            this.grdview_menutype.DataSource = dataTable;
            this.grdview_menutype.DataBind();
         
        }

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.fillBookingHistory();
        }

        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            this.grdview_menutype.EditIndex = e.NewEditIndex;
            this.fillBookingHistory();
        }

        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                Label label = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblOrderId");
                DropDownList dropDownList = (DropDownList)this.grdview_menutype.Rows[e.RowIndex].FindControl("ddl_status");
                if (clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update orderdetails set status")) != 0)
                {
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Successfully Updated'); window.location='booking_hist.aspx';", true);
                    this.fillBookingHistory();
                }
                else
                {
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Error in Update'); window.location='booking_hist.aspx';", true);
                    this.fillBookingHistory();
                }
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                ScriptManager.RegisterStartupScript(this, base.GetType(), "Message", string.Concat("alert('Oops!! Error occured : ", exception.Message.ToString(), "');"), true);
            }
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
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select top 1 hitcount from batchhits order by id desc"));
                this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                this.fillBookingHistory();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}