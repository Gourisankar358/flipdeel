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


using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;

using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class OrderList : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetPrCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "(select distinct product_name from product_details where   product_name like @Search + '%') union (select sub_menu  from product_details where   sub_menu like @Search + '%') union (select menu_name  from product_details where   menu_name like @Search + '%') ";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_name"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }

        protected void lnk4_click(object sender, EventArgs e)
        {
            if (this.txtFrom.Text.Trim() == "" && this.txtTo.Text.Trim() != "")
            {
                this.showmessage("Please write both from and to date");
                this.txtFrom.Focus();
                return;
            }
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() == "")
            {
                this.showmessage("Please write both from and to date");
                this.txtFrom.Focus();
                return;
            }
            if (!(this.txtFrom.Text.Trim() != "") || !(this.txtTo.Text.Trim() != "") || !(Convert.ToDateTime(this.txtFrom.Text) > Convert.ToDateTime(this.txtTo.Text)))
            {


                string str = string.Concat("SELECT  orderid FROM OrderDetails2  where orderid in(select orderid from orderdetails where  upper(emailid)='" + HttpContext.Current.Session["UserID"].ToString().ToUpper() + "' and (cast(bookingdate as date) between '" + Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy") + "' and '" + Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy") + "'))");
                str = string.Concat(str, " order by id desc");
                DataTable dataTable = new DataTable();
                (new SqlDataAdapter(str, this.conn)).Fill(dataTable);
                if (dataTable.Rows.Count <= 0)
                {
                    this.rpt.DataSource = null;
                    this.rpt.DataBind();
                    return;
                }
                this.rpt.DataSource = dataTable;
                this.rpt.DataBind();
                foreach (RepeaterItem repeaterItem in this.rpt.Items)
                {
                    Label label = (Label)repeaterItem.FindControl("lblOrderId");
                    Label str1 = (Label)repeaterItem.FindControl("lblJoinDate");
                    Label Label1 = (Label)repeaterItem.FindControl("Label1");


                    SqlCommand sqlCommand = new SqlCommand(string.Concat("select top 1 CAST(bookingdate AS datetime) as dates2,status from orderdetails where orderid='", label.Text.Trim(), "'"));
                    DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                    if (dataSet1.Tables[0].Rows.Count <= 0)
                    {
                        continue;
                    }
                    str1.Text = dataSet1.Tables[0].Rows[0]["dates2"].ToString();


                    Label1.Text = dataSet1.Tables[0].Rows[0]["status"].ToString();
                }

                return;
            }
            this.showmessage("From date can't be greater than to date");
            this.txtFrom.Focus();

        }
        protected void lnk_click2(object sender, EventArgs e)
        {




            string str = string.Concat("SELECT  orderid FROM OrderDetails2  where orderid in(select orderid from orderdetails where  upper(emailid)='" + HttpContext.Current.Session["UserID"].ToString().ToUpper() + "')");
            str = string.Concat(str, " order by id desc");
            DataTable dataTable = new DataTable();
            (new SqlDataAdapter(str, this.conn)).Fill(dataTable);
            if (dataTable.Rows.Count <= 0)
            {
                this.rpt.DataSource = null;
                this.rpt.DataBind();
                return;
            }
            this.rpt.DataSource = dataTable;
            this.rpt.DataBind();
            foreach (RepeaterItem repeaterItem in this.rpt.Items)
            {
                Label label = (Label)repeaterItem.FindControl("lblOrderId");
                Label str1 = (Label)repeaterItem.FindControl("lblJoinDate");
                Label Label1 = (Label)repeaterItem.FindControl("Label1");


                SqlCommand sqlCommand = new SqlCommand(string.Concat("select top 1 CAST(bookingdate AS datetime) as dates2,status from orderdetails where orderid='", label.Text.Trim(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count <= 0)
                {
                    continue;
                }
                str1.Text = dataSet1.Tables[0].Rows[0]["dates2"].ToString();


                Label1.Text = dataSet1.Tables[0].Rows[0]["status"].ToString();

                if(  Label1.Text.ToString().ToUpper()==ddlStatus.SelectedItem.Text.ToString().ToUpper())
                {

                    repeaterItem.Visible=true;
                }

                else
                {
   repeaterItem.Visible=false;

                }

            }











        }






        protected void lnk_click(object sender, EventArgs e)
        {

            if (txtOrder.Text.Trim() == "")
            {

                showmessage("Please write order id");
                txtOrder.Focus();
                return;

            }


            string str = string.Concat("SELECT  orderid FROM OrderDetails2  where orderid in(select orderid from orderdetails where  upper(emailid)='"+HttpContext.Current.Session["UserID"].ToString().ToUpper()+"') and orderid='"+txtOrder.Text.Trim()+"'");
            str = string.Concat(str, " order by id desc");
            DataTable dataTable = new DataTable();
            (new SqlDataAdapter(str, this.conn)).Fill(dataTable);
            if (dataTable.Rows.Count <= 0)
            {
                this.rpt.DataSource = null;
                this.rpt.DataBind();
                return;
            }
            this.rpt.DataSource = dataTable;
            this.rpt.DataBind();
            foreach (RepeaterItem repeaterItem in this.rpt.Items)
            {
                Label label = (Label)repeaterItem.FindControl("lblOrderId");
                Label str1 = (Label)repeaterItem.FindControl("lblJoinDate");
                Label Label1 = (Label)repeaterItem.FindControl("Label1");


                SqlCommand sqlCommand = new SqlCommand(string.Concat("select top 1 CAST(bookingdate AS datetime) as dates2,status from orderdetails where orderid='", label.Text.Trim(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count <= 0)
                {
                    continue;
                }
                str1.Text = dataSet1.Tables[0].Rows[0]["dates2"].ToString();


                Label1.Text = dataSet1.Tables[0].Rows[0]["status"].ToString();
            }











        }
        protected void btnp_click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;

            string a = btn.CommandArgument;

            RepeaterItem rt=(RepeaterItem)btn.NamingContainer;

            Label Label1 = (Label)rt.FindControl("Label1");

            if (Label1.Text.ToString().ToUpper() == "DELIVERED")
            {
                //Response.Write("<script>window.open ('Invoice/index2.aspx?orderid=" + a + "','_blank');</script>");


                Response.Redirect("Invoice/index2.aspx?orderid=" + a);
             
            }


            else
            {
                //Response.Write("<script>window.open ('Invoice/index.aspx?orderid=" + a + "','_blank');</script>");

                Response.Redirect("Invoice/index.aspx?orderid=" + a);


            }


        }







        protected void btnc_click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Label Label1 = (Label)((RepeaterItem)button.NamingContainer).FindControl("Label1");
            string commandArgument = button.CommandArgument;

            TextBox textBox = (TextBox)((RepeaterItem)button.NamingContainer).FindControl("textBox");






            if (Label1.Text.Trim().ToString().ToUpper() == "DELIVERED")
            {
                this.showmessage("This order is already delivered. You can cancel only pending orders.");
                
                return;
            }


            if (Label1.Text.Trim().ToString().ToUpper() == "REJECTED")
            {
                this.showmessage("This order is already rejected. You can cancel only pending orders.");

                return;
            }






            DateTime universalTime = DateTime.Now.ToUniversalTime();
            DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            string[] strArrays = new string[] { "update orderdetails set  status='Rejected',allotement_status='", textBox.Text.Trim(), "',returncanceldate='", null, null, null, null };
            string[] str = strArrays;
            DateTime dateTime1 = Convert.ToDateTime(dateTime);
            str[3] = dateTime1.ToString("dd-MMM-yyyy hh:mm:ss");
            str[4] = "' where orderid='";
            str[5] = commandArgument;
            str[6] = "'";
            SqlCommand sqlCommand = new SqlCommand(string.Concat(str));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat("insert into orderdetails5(orderid) values('", commandArgument, "')"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", "alert('Canceled Successfully');window.location='OrderList.aspx';", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["UserID"] == null)
            {
                base.Response.Redirect("Login.aspx");
            }
            if (!base.IsPostBack)
            {
                this.ltrBrand.Text = "";
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from brandlogo_image order by id desc"));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        Literal literal = this.ltrBrand;
                        object text = literal.Text;
                        object[] item = new object[] { text, "<div class='slide' >\t<img src='ProductImg/", dataSet.Tables[0].Rows[i]["files"], "' class='img-responsive' alt='' width='336px' height='174px' >\t</div>" };
                        literal.Text = string.Concat(item);
                    }
                }
                else
                {
                    this.ltrBrand.Text = "";
                }
                string str = string.Concat("SELECT  orderid FROM OrderDetails2  where orderid in(select orderid from orderdetails where  upper(emailid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "')");
                str = string.Concat(str, " order by id desc");
                DataTable dataTable = new DataTable();
                (new SqlDataAdapter(str, this.conn)).Fill(dataTable);
                if (dataTable.Rows.Count <= 0)
                {
                    this.rpt.DataSource = null;
                    this.rpt.DataBind();
                    return;
                }
                this.rpt.DataSource = dataTable;
                this.rpt.DataBind();
                foreach (RepeaterItem repeaterItem in this.rpt.Items)
                {
                    Label label = (Label)repeaterItem.FindControl("lblOrderId");
                    Label str1 = (Label)repeaterItem.FindControl("lblJoinDate");
                    Label Label1 = (Label)repeaterItem.FindControl("Label1");


                    SqlCommand sqlCommand = new SqlCommand(string.Concat("select top 1 CAST(bookingdate AS datetime) as dates2,status from orderdetails where orderid='", label.Text.Trim(), "'"));
                    DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                    if (dataSet1.Tables[0].Rows.Count <= 0)
                    {
                        continue;
                    }
                    str1.Text = dataSet1.Tables[0].Rows[0]["dates2"].ToString();


                    Label1.Text = dataSet1.Tables[0].Rows[0]["status"].ToString();
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}