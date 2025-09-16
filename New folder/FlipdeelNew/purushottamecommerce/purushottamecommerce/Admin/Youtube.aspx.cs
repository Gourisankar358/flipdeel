using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
    public partial class Youtube : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void BindGrid()
        {
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from video order by id desc"));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.grdview_menutype.DataSource = null;
                this.grdview_menutype.DataBind();
                return;
            }
            this.grdview_menutype.DataSource = dataSet.Tables[0];
            this.grdview_menutype.DataBind();
        }

        protected void btndel_click(object sender, EventArgs e)
        {
            LinkButton linkButton = (LinkButton)sender;
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from video where id=", linkButton.CommandArgument), this.conn);
            this.conn.Open();
            int num = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                this.BindGrid();
            }
        }

        protected void btnedit_click(object sender, EventArgs e)
        {
            string commandArgument = ((LinkButton)sender).CommandArgument;
            this.ViewState["id"] = commandArgument;
            SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from video where id='", this.ViewState["id"], "'"));
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            if (dataSet.Tables[0].Rows.Count > 0)
            {
                this.txt1.Text = dataSet.Tables[0].Rows[0]["link"].ToString();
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

        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
            }
            if (!base.IsPostBack)
            {
                this.ViewState["id"] = "";
                this.BindGrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void sub_menu_Click(object sender, EventArgs e)
        {
            byte[] numArray;
            byte[] numArray1;
            try
            {

                if (txt1.Text.Trim() == "")
                {

                    showmessage("Please write url");
                    txt1.Focus();
                    return;

                }



                if (this.ViewState["id"] != null && this.ViewState["id"] != "")
                {
                    this.conn.Open();
                    object[] objArray = new object[] { "update video set link='", this.txt1.Text.Trim(), "' where id='", this.ViewState["id"], "'" };
                    SqlCommand sqlCommand = new SqlCommand(string.Concat(objArray), this.conn);
                    sqlCommand.ExecuteNonQuery();
                
                    this.conn.Close();
                    this.showmessage("Record updated successfully");
                }

                else
                {
                    this.conn.Open();
                    string extension1 = "";
                    string str3 = "";
                    string str4 = "";
      
          
                    DateTime universalTime = DateTime.Now.ToUniversalTime();
                    DateTime dateTime1 = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
                    using (SqlCommand sqlCommand2 = new SqlCommand("INSERT INTO video (link) VALUES(@status)", this.conn))
                    {
              
                        sqlCommand2.Parameters.AddWithValue("@status", this.txt1.Text.Trim());
                        sqlCommand2.ExecuteNonQuery();
                        this.conn.Close();
                        this.showmessage("Record inserted successfully");
                    }
                }
                this.BindGrid();
                this.txt1.Text = "";

                ViewState["id"] = "";

            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", string.Concat("alert('", exception.Message, "');"), true);
            }
        }
    }
}