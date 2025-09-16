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
    public partial class booking_hist : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void btn_Search_Click(object sender, EventArgs e)
        {
            this.fillBookingHistory();
        }

        protected void btn1_click(object sender, EventArgs e)
        {





            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);






            Button button = (Button)sender;
            string a = button.CommandArgument;

            GridViewRow gr = (GridViewRow)button.NamingContainer;


            Label lblType = (Label)gr.FindControl("lblType");


            Label lblUser_Id = (Label)gr.FindControl("lblUser_Id");



                        Label lbltPrice = (Label)gr.FindControl("lbltPrice");



                        Label lblOrderId = (Label)gr.FindControl("lblOrderId");
                        Label lblProName = (Label)gr.FindControl("lblProName");



            SqlCommand cmdup = new SqlCommand("update orderdetails set status='DELIVERED',deldate='"+Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt")+"' where slno='"+a.ToString()+"'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);




            if (lblType.Text.ToString().ToUpper() == "COF")
            {

                SqlCommand cmdref = new SqlCommand("replevel");
                cmdref.CommandType = CommandType.StoredProcedure;

                cmdref.Parameters.AddWithValue("@assid",lblUser_Id.Text.Trim());

                cmdref.Parameters.AddWithValue("@amount", lbltPrice.Text.Trim());

                cmdref.Parameters.AddWithValue("@orderid", lblOrderId.Text.Trim());

                cmdref.Parameters.AddWithValue("@opid", Request.Cookies["fslogin"].Value.ToString());
                cmdref.Parameters.AddWithValue("@proname", lblProName.Text.Trim());
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdref);





            }





            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('Delivered Successfully');window.location='booking_hist.aspx';", true);
        }

        protected void btn2_click(object sender, EventArgs e)
        {




            DateTime serverTime = DateTime.Now;

            DateTime utcTime = serverTime.ToUniversalTime();

            // convert it to Utc using timezone setting of server computer

            TimeZoneInfo tzi = TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

            DateTime localTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, tzi);







            Button button = (Button)sender;
            string a = button.CommandArgument;






            SqlCommand cmdup = new SqlCommand("update orderdetails set status='CANCELLED',candate='" + Convert.ToDateTime(localTime).ToString("dd-MMM-yyyy hh:mm:ss tt") + "' where slno='" + a.ToString() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);






            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('Cancelled Successfully');window.location='booking_hist.aspx';", true);
        }










        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("booking_hist.aspx");
        }

        public void fillBookingHistory()
        {
            string str = "SELECT  * FROM OrderDetails  where status='PENDING' and operatorid='" + Request.Cookies["fslogin"].Value.ToString() + "'";
            if (this.txt_FromDate.Text.Trim() != "" && this.txt_ToDate.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and  (CAST(bookingdate AS date) between '", null, null, null, null };
                string[] strArrays1 = strArrays;
                DateTime dateTime = Convert.ToDateTime(this.txt_FromDate.Text);
                strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                strArrays1[3] = "' and '";
                DateTime dateTime1 = Convert.ToDateTime(this.txt_ToDate.Text);
                strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays1[5] = "')";
                str = string.Concat(strArrays1);
            }
            str = string.Concat(str, " order by slno desc");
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


            if (Request.Cookies["fslogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
           

            if (!base.IsPostBack)
            {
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