using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.SeniorCommander
{
    public partial class targetlist : System.Web.UI.Page
    {
        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        protected void BindGrid()
        {
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select t.*,c.name from target t inner join cof c on t.assid=c.assid where t.assid='", this.Session["CofId"].ToString(), "' order by t.id desc"), this.conn);
            DataSet dataSet = new DataSet();
            sqlDataAdapter.Fill(dataSet);
            this.grdview_menutype.DataSource = dataSet;
            this.grdview_menutype.DataBind();
        }

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList2(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                sqlConnection.Open();
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select assid from ceo where assid like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["assid"].ToString());
                        }
                    }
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

        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblsubmenu_id");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from target where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Submenu Deleted Successfully');</script>");
                this.BindGrid();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["CofId"] == null || this.Session["CofId"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
            }
            if (!base.IsPostBack)
            {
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