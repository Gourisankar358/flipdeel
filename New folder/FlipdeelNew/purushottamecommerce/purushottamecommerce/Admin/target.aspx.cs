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

namespace purushottamecommerce.Admin
{
    public partial class target : System.Web.UI.Page
    {
        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        protected void BindGrid()
        {
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select t.*,c.name from target t inner join ceo c on t.assid=c.assid where isnull(t.opid,'')='' order by id desc", this.conn);
            DataSet dataSet = new DataSet();
            sqlDataAdapter.Fill(dataSet);
            this.grdview_menutype.DataSource = dataSet;
            this.grdview_menutype.DataBind();
        }

        protected void btndel_click(object sender, EventArgs e)
        {
            LinkButton linkButton = (LinkButton)sender;
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from target where id=", linkButton.CommandArgument), this.conn);
            this.conn.Open();
            int num = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                this.BindGrid();
            }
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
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
                    if (this.txtId.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter Business Head Id !!');", true);
                        this.txtId.Focus();
                        return;
                    }
                    else if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select * from ceo where assid='", this.txtId.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
                    {
                        this.showmessage("Please write valid  Business Head id");
                        this.txtId.Focus();
                        return;
                    }
                    else if (this.txt_Product_Name.Text.Trim() == "")
                    {
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Enter  Name !!');", true);
                        this.txt_Product_Name.Focus();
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
                        string[] strArrays = new string[] { "select * from target where assid='", this.txtId.Text.Trim(), "' and yearname='", this.ddlYear.SelectedItem.Text, "' and monthname='", this.ddlMonth.SelectedItem.Text, "'" };
                        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(strArrays), this.conn);
                        sqlDataAdapter.Fill(dataTable);
                        if (dataTable.Rows.Count > 0)
                        {
                            this.showmessage("Target for this Business Head id for this year and month already exists");
                            this.txtId.Focus();
                            return;
                        }
                        else
                        {
                            string[] strArrays1 = new string[] { "insert into target(assid,yearname,monthname,price,batchid) values('", this.txtId.Text.Trim(), "','", this.ddlYear.SelectedItem.Text, "','", this.ddlMonth.SelectedItem.Text, "','", this.txtTar.Text.Trim(), "','", this.lblBatch.Text.Trim(), "')" };
                            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays1));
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

        protected void txtId_TextChanged(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand(string.Concat("select name from ceo where assid='", this.txtId.Text.Trim(), "'"));
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.txt_Product_Name.Text = "";
                return;
            }
            this.txt_Product_Name.Text = dataSet.Tables[0].Rows[0]["name"].ToString();
        }
    }
}