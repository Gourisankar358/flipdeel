using System;
using System.Collections;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

using System.Web.Script.Services;


using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class products_image1 : System.Web.UI.Page
    {

        private static string page1;

        private static string page2;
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








        [WebMethod]
        public static string GetValue(string str)
        {
            (new Page()).Session["qty"] = str;
            return str;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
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
                products_image1.page1 = base.Request.QueryString["page1"].ToString();
                products_image1.page2 = base.Request.QueryString["page2"].ToString();
                string[] upper = new string[] { "select * from product_details where upper(menu_name)='", products_image1.page1.ToString().ToUpper(), "' and upper(sub_menu)='", products_image1.page2.ToString().ToUpper(), "'" };
                SqlCommand sqlCommand = new SqlCommand(string.Concat(upper));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count <= 0)
                {
                    this.rpt.DataSource = null;
                    this.rpt.DataBind();
                    return;
                }
                this.rpt.DataSource = dataSet1.Tables[0];
                this.rpt.DataBind();
                foreach (RepeaterItem repeaterItem in this.rpt.Items)
                {
                    decimal num = new decimal(0);
                    Panel panel = (Panel)repeaterItem.FindControl("mrpanel1");
                    Panel panel1 = (Panel)repeaterItem.FindControl("mrpanel2");
                    Label label = (Label)repeaterItem.FindControl("Label3");
                    Label label1 = (Label)repeaterItem.FindControl("lblStock");
                    Label label2 = (Label)repeaterItem.FindControl("lblStock2");
                    Label label3 = (Label)repeaterItem.FindControl("lblAv");
                    num = (num + Convert.ToDecimal(label1.Text)) + Convert.ToDecimal(label2.Text);
                    DataTable dataTable = new DataTable();
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select isnull(sum(quantity),0) as qty from orderdetails where productid='", label.Text.Trim(), "' and  Status='Delivered'"), this.conn);
                    sqlDataAdapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        num -= Convert.ToDecimal(dataTable.Rows[0]["qty"]);
                    }
                    DataTable dataTable1 = new DataTable();
                    SqlDataAdapter sqlDataAdapter1 = new SqlDataAdapter(string.Concat("select isnull(sum(qty),0) as qty from transfer where productcode='", label.Text.Trim(), "'"), this.conn);
                    sqlDataAdapter1.Fill(dataTable1);
                    if (dataTable1.Rows.Count > 0)
                    {
                        num -= Convert.ToDecimal(dataTable1.Rows[0]["qty"]);
                    }
                    if (num <= new decimal(0))
                    {
                        label3.Text = "(Not Available)";
                    }
                    else
                    {
                        label3.Text = "";
                    }
                    if (HttpContext.Current.Session["UserID"] == null)
                    {
                        panel1.Visible = false;
                        //panel1.Visible = false;
                        //panel.Visible = true;
                    }
                    else if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from tbl_login where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "' and loginperson='COF'"))).Tables[0].Rows.Count > 0)
                    {
                        panel1.Visible = false;
                        //panel1.Visible = true;
                
                    }
                    else
                    {
                        panel1.Visible = false;
                        //panel1.Visible = false;
           
                    }
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void Unnamed_ServerClick(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["UserID"] == null)
            {
                base.Response.Redirect("Login.aspx");
                return;
            }
            if (HttpContext.Current.Session["OrderId"] == null)
            {
                string str = Convert.ToString(CommonMethod.GenerateRandomNo());
                HttpContext.Current.Session["OrderId"] = str;
            }
            RepeaterItem namingContainer = (RepeaterItem)((HtmlAnchor)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("Label1");
            Label label1 = (Label)namingContainer.FindControl("Label2");
            Label label2 = (Label)namingContainer.FindControl("Label3");
            Label label3 = (Label)namingContainer.FindControl("Label4");
            string ipAddress = CommonMethod.GetIpAddress();
            if (((Label)namingContainer.FindControl("lblAv")).Text.Trim() == "(Not Available)")
            {
                this.showmessage("This product is not available");
                return;
            }
            if (HttpContext.Current.Session["qty"] == null || HttpContext.Current.Session["qty"] == "")
            {
                HttpContext.Current.Session["qty"] = "1";
            }
            SqlCommand sqlCommand = new SqlCommand("ProCart")
            {
                CommandType = CommandType.StoredProcedure
            };
            sqlCommand.Parameters.AddWithValue("@Action", "AddCart");
            sqlCommand.Parameters.AddWithValue("@UserID", this.Session["UserID"].ToString().Trim());
            sqlCommand.Parameters.AddWithValue("@ProductId", label2.Text.Trim());
            sqlCommand.Parameters.AddWithValue("@Quantity", Convert.ToInt32(HttpContext.Current.Session["qty"]));
            sqlCommand.Parameters.AddWithValue("@IpAddress", ipAddress);
            sqlCommand.Parameters.AddWithValue("@Size", label.Text.Trim());
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from tbl_login where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "' and loginperson='COF'"))).Tables[0].Rows.Count > 0)
            {
                sqlCommand.Parameters.AddWithValue("@Price", Convert.ToDecimal(label1.Text.Trim()));
            }
            else
            {
                sqlCommand.Parameters.AddWithValue("@Price", Convert.ToDecimal(label1.Text.Trim()));
            }
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            Type type = base.GetType();


            Label lblAmt = (Label)this.Master.FindControl("lblAmt");
            Label lblQty = (Label)this.Master.FindControl("lblQty");

            SqlCommand cmdnew = new SqlCommand(string.Concat("select sum(price*quantity) as price,sum(quantity) as quantity from cartdetails where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "'"));
            DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(cmdnew);
            if (dataSet1.Tables[0].Rows.Count > 0)
            {
                lblAmt.Text = dataSet1.Tables[0].Rows[0]["price"].ToString();
                lblQty.Text = dataSet1.Tables[0].Rows[0]["quantity"].ToString();
            }
            else
            {
                lblAmt.Text = "0.00";
                lblQty.Text = "0";
            }






            showmessage("Added to cart successfully");


            //string[] strArrays = new string[] { "window.location='products_image1.aspx?page1=", products_image1.page1, "&page2=", products_image1.page2, "';" };
            //string[] strArrays1 = strArrays;
            //ScriptManager.RegisterStartupScript(this, type, "redirect", string.Concat(strArrays1), true);
        }

        protected void Unnamed_ServerClick1(object sender, EventArgs e)
        {
            if (HttpContext.Current.Session["UserID"] == null)
            {
                base.Response.Redirect("Login.aspx");
                return;
            }
            if (HttpContext.Current.Session["OrderId"] == null)
            {
                string str = Convert.ToString(CommonMethod.GenerateRandomNo());
                HttpContext.Current.Session["OrderId"] = str;
            }
            RepeaterItem namingContainer = (RepeaterItem)((HtmlAnchor)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("Label1");
            Label label1 = (Label)namingContainer.FindControl("Label2");
            Label label2 = (Label)namingContainer.FindControl("Label3");
            Label label3 = (Label)namingContainer.FindControl("Label4");
            if (((Label)namingContainer.FindControl("lblAv")).Text.Trim() == "(Not Available)")
            {
                this.showmessage("This product is not available");
                return;
            }
            if (HttpContext.Current.Session["qty"] == null || HttpContext.Current.Session["qty"] == "")
            {
                HttpContext.Current.Session["qty"] = "1";
            }
            string ipAddress = CommonMethod.GetIpAddress();
            SqlCommand sqlCommand = new SqlCommand("ProCart")
            {
                CommandType = CommandType.StoredProcedure
            };
            sqlCommand.Parameters.AddWithValue("@Action", "AddCart");
            sqlCommand.Parameters.AddWithValue("@UserID", this.Session["UserID"].ToString().Trim());
            sqlCommand.Parameters.AddWithValue("@ProductId", label2.Text.Trim());
            sqlCommand.Parameters.AddWithValue("@Quantity", Convert.ToInt32(HttpContext.Current.Session["qty"]));
            sqlCommand.Parameters.AddWithValue("@IpAddress", ipAddress);
            sqlCommand.Parameters.AddWithValue("@Size", label.Text.Trim());
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from tbl_login where upper(userid)='", HttpContext.Current.Session["UserID"].ToString().ToUpper(), "' and loginperson='COF'"))).Tables[0].Rows.Count > 0)
            {
                sqlCommand.Parameters.AddWithValue("@Price", Convert.ToDecimal(label1.Text.Trim()));
            }
            else
            {
                sqlCommand.Parameters.AddWithValue("@Price", Convert.ToDecimal(label1.Text.Trim()));
            }
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "window.location='cart.aspx';", true);
        }
    }
}