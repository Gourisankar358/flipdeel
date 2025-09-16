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
    public partial class target : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        public void bindadmin()
        {
            SqlCommand sqlCommand = new SqlCommand(string.Concat("select assid from manager where cofid='", this.Session["CofId"].ToString(), "' order by id"));
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.ddlAdmin.DataSource = null;
                this.ddlAdmin.DataBind();
                return;
            }
            this.ddlAdmin.DataSource = dataSet.Tables[0];
            this.ddlAdmin.DataTextField = "assid";
            this.ddlAdmin.DataValueField = "assid";
            this.ddlAdmin.DataBind();
        }

        protected void BindGrid()
        {
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select t.*,c.name from target t inner join manager c on t.assid=c.assid where isnull(t.opid,'')='", this.Session["CofId"].ToString(), "' order by id desc"), this.conn);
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
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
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
                for (int i = 2021; i <= 2041; i++)
                {
                    this.ddlYear.Items.Add(Convert.ToInt32(i).ToString());
                }
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(new SqlCommand("update batchhits set hitcount=hitcount+1"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select hitcount from batchhits"));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    this.lblBatch.Text = dataSet.Tables[0].Rows[0]["hitcount"].ToString();
                }
                this.bindadmin();
                this.ddlAdmin.Items.Insert(0, "Select Distributor");
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void sub_menu_Click(object sender, EventArgs e)
        {
            try
            {
                if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from target where batchid='", this.lblBatch.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
                {
                    if (this.ddlAdmin.SelectedItem.Text == "Select Distributor")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Select distributor Id !!');", true);
                        this.ddlAdmin.Focus();
                        return;
                    }
                    else if (this.txtTar.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Target Price !!');", true);
                        this.txtTar.Focus();
                        return;
                    }
                    else
                    {
                        DataTable dataTable = new DataTable();
                        string[] text = new string[] { "select * from target where assid='", this.ddlAdmin.SelectedItem.Text, "' and yearname='", this.ddlYear.SelectedItem.Text, "' and monthname='", this.ddlMonth.SelectedItem.Text, "'" };
                        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(text), this.conn);
                        sqlDataAdapter.Fill(dataTable);
                        if (dataTable.Rows.Count > 0)
                        {
                            this.showmessage("Target for this  commander id for this year and month already exists");
                            this.ddlAdmin.Focus();
                            return;
                        }
                        else
                        {
                            string[] strArrays = new string[] { "insert into target(assid,yearname,monthname,price,batchid,opid) values('", this.ddlAdmin.SelectedItem.Text, "','", this.ddlYear.SelectedItem.Text, "','", this.ddlMonth.SelectedItem.Text, "','", this.txtTar.Text.Trim(), "','", this.lblBatch.Text.Trim(), "','", this.Session["CofId"].ToString(), "')" };
                            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays));
                            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
                        }
                    }
                }
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Record inserted successfully');window.location ='Target.aspx';", true);
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", string.Concat("alert('", exception.Message, "');"), true);
            }
        }
    }
}