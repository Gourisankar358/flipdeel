using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace purushottamecommerce.Admin
{
    public partial class StockList : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private string filename1;

        private string imageurl1;

        private string filename2;

        private string imageurl2;

        private string filename3;

        private string imageurl3;

        private string filename4;

        private string imageurl4;
        private void BindDropDownList(DropDownList ddl, string query, string text, string value, string defaultText)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["con"].ConnectionString;
            SqlCommand sqlCommand = new SqlCommand(query);
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter())
                {
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    ddl.DataSource = sqlCommand.ExecuteReader();
                    ddl.DataTextField = text;
                    ddl.DataValueField = value;
                    ddl.DataBind();
                    sqlConnection.Close();
                }
            }
            ddl.Items.Insert(0, new ListItem(defaultText, "0"));
        }

        public void BindGrid()
        {
            string str = "select * from product_details where 1=1";
            if (this.txtCode.Text.Trim() != "")
            {
                str = string.Concat(str, " and product_code='", this.txtCode.Text.Trim(), "'");
            }
            if (this.txtName.Text.Trim() != "")
            {
                str = string.Concat(str, " and product_name='", this.txtName.Text.Trim(), "'");
            }
            if (this.ddl_Menu.SelectedItem.Text != "" && this.ddl_Menu.SelectedItem.Text != "Select Category")
            {
                str = string.Concat(str, " and menu_name='", this.ddl_Menu.SelectedItem.Text, "'");
            }
            if (this.ddl_Submenu.SelectedItem.Text != "" && this.ddl_Submenu.SelectedItem.Text != "Select Sub-Category")
            {
                str = string.Concat(str, " and sub_menu='", this.ddl_Submenu.SelectedItem.Text, "'");
            }
            str = string.Concat(str, " order by id desc");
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
            foreach (GridViewRow row in this.grdview_menutype.Rows)
            {
                Label label = (Label)row.FindControl("lblproduct_code");
                Label label1 = (Label)row.FindControl("lblStock");
                Label label2 = (Label)row.FindControl("lblStock2");
                Label str1 = (Label)row.FindControl("lblStock4");
                Label str2 = (Label)row.FindControl("lblStock5");
                Label label3 = (Label)row.FindControl("lblWeight");


                Label lblStock8 = (Label)row.FindControl("lblStock8");


                if (this.ViewState["edit"].ToString().ToUpper() != "FALSE")
                {
                    continue;
                }

                DataTable dataTable11 = new DataTable();
                SqlDataAdapter sqlDataAdapter11 = new SqlDataAdapter(string.Concat("select isnull(sum(qty),0) as qty from transfer where upper(productcode)='", label.Text.ToString().ToUpper(), "'"), this.conn);
                sqlDataAdapter11.Fill(dataTable11);
                if (dataTable11.Rows.Count > 0)
                {
                    lblStock8.Text = Convert.ToDecimal(dataTable11.Rows[0]["qty"]).ToString("F2");
                }
                else
                {
                    lblStock8.Text = "0";
                }



                DataTable dataTable1 = new DataTable();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select isnull(sum(quantity),0) as qty from orderdetails where productid='", label.Text.Trim(), "' and  Status='Delivered'"), this.conn);
                sqlDataAdapter.Fill(dataTable1);
                if (dataTable1.Rows.Count > 0)
                {
                    decimal num = Convert.ToDecimal(dataTable1.Rows[0]["qty"]);
                    str1.Text = num.ToString("F2");
                }
                else
                {
                    str1.Text = "0";
                }
                decimal num1 = (Convert.ToDecimal(label1.Text) + Convert.ToDecimal(label2.Text)) - Convert.ToDecimal(str1.Text) - Convert.ToDecimal(lblStock8.Text);
                str2.Text = num1.ToString("F2");
            }
        }

        protected void btn_Search_Click(object sender, EventArgs e)
        {
            this.BindGrid();
        }

        protected void btned_click(object sender, EventArgs e)
        {
            string commandArgument = ((LinkButton)sender).CommandArgument;
            base.Response.Redirect(string.Concat("ProductEdit.aspx?id=", commandArgument));
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("stocklist.aspx");
        }

        protected void ddl_Menu_Changed(object sender, EventArgs e)
        {
            this.ddl_Submenu.Items.Clear();
            this.ddl_Submenu.Items.Insert(0, new ListItem("Select Sub-Category", "0"));
            if (this.ddl_Menu.SelectedItem.Value != "Select Category")
            {
                string str = string.Format(string.Concat("select * from Submenu where menu_id = '", this.ddl_Menu.SelectedValue, "'"), new object[0]);
                this.BindDropDownList(this.ddl_Submenu, str, "submenu_name", "submenu_id", "Select Sub-Category");
            }
        }

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select product_code from product_details where   product_code like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["product_code"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList2(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select product_name from product_details where   product_name like @Search + '%'";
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

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }

        protected void grdview_menutype_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            this.grdview_menutype.EditIndex = -1;
            this.BindGrid();
        }

        protected void grdview_menutype_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DataControlRowType rowType = e.Row.RowType;
        }

        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblid");
            Label label1 = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblproduct_code");
            int num = Convert.ToInt32(label.Text);
            string str = label1.Text.Trim();
            this.conn.Open();
            string str1 = string.Concat("select * from CartDetails where ProductId = '", str, "'");
            this.conn.Close();
            DataTable dataTable = new DataTable();
            (new SqlDataAdapter(str1, this.conn)).Fill(dataTable);
            this.conn.Close();
            if (dataTable.Rows.Count >= 1)
            {
                if (dataTable.Rows.Count > 0)
                {
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Unable to delete this product as product is in user cart !!!');window.location ='product_details.aspx';", true);
                    this.BindGrid();
                    return;
                }
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Product Cann't be deleted..');window.location ='product_details.aspx';", true);
                this.BindGrid();
                return;
            }
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from product_details where id='", num, "'"), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                SqlCommand sqlCommand1 = new SqlCommand(string.Concat("delete from product_sizes where product_code='", str, "'"), this.conn);
                this.conn.Open();
                sqlCommand1.ExecuteNonQuery();
                this.conn.Close();
                base.Response.Write("<script>alert('Product Deleted Successfully..');</script>");
                this.BindGrid();
            }
        }

        protected void grdview_menutype_RowEditing(object sender, GridViewEditEventArgs e)
        {
            this.grdview_menutype.EditIndex = e.NewEditIndex;
            this.ViewState["edit"] = true;
            this.BindGrid();
        }

        protected void grdview_menutype_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string text = (this.grdview_menutype.Rows[e.RowIndex].FindControl("lblproduct_code") as Label).Text;
            TextBox textBox5 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtStock");
            TextBox textBox6 = (TextBox)this.grdview_menutype.Rows[e.RowIndex].FindControl("txtStock2");
  

            if (textBox5.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Opening Stock !!');", true);
                textBox5.Focus();
                return;
            }
            if (textBox6.Text == "")
            {
                ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Product Purchased Stock !!');", true);
                textBox6.Focus();
                return;
            }
            this.conn.Open();
            string[] strArrays = new string[] { "update product_details set stock='", textBox5.Text, "',stock2='", textBox6.Text,"'  where product_code='", text, "'" };
            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), this.conn);
            sqlCommand.ExecuteNonQuery();
   
            this.conn.Close();
            this.grdview_menutype.EditIndex = -1;
            this.ViewState["edit"] = false;
            this.BindGrid();
            this.showmessage("Updated successfully");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
            }
            if (!base.IsPostBack)
            {
                this.ViewState["edit"] = false;
                this.BindDropDownList(this.ddl_Menu, "select * from menu", "menu_name", "menu_id", "Select Category");
                this.ddl_Submenu.Items.Insert(0, new ListItem("Select Sub-Category", "0"));
                this.BindGrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}