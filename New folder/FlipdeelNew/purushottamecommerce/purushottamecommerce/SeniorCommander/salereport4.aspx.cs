using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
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
    public partial class salereport4 : System.Web.UI.Page
    {

        public void bindgrid()
        {
            string str = "select t.*,p.product_name,p.size from transfer2 t inner join product_details p  on t.productcode=p.product_code  where 1=1";
            str = string.Concat(str, " and t.toid='", this.Session["CofId"].ToString(), "'");
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and (cast(t.date as date) between '", null, null, null, null };
                string[] strArrays1 = strArrays;
                DateTime dateTime = Convert.ToDateTime(this.txtFrom.Text);
                strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                strArrays1[3] = "' and '";
                DateTime dateTime1 = Convert.ToDateTime(this.txtTo.Text);
                strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays1[5] = "')";
                str = string.Concat(strArrays1);
            }
            str = string.Concat(str, " order by t.id desc");
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(str));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.grid1.DataSource = null;
                this.grid1.DataBind();
                this.showmessage("No records found");
                this.lblTotal.Text = "0.00";
                return;
            }
            this.grid1.DataSource = dataSet.Tables[0];
            this.grid1.DataBind();
            decimal num = new decimal(0);
            foreach (GridViewRow row in this.grid1.Rows)
            {
                Label lblPan = (Label)row.FindControl("lblPan");

                num = num + (Convert.ToDecimal(lblPan.Text));
            }
            this.lblTotal.Text = num.ToString("F2");
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            GridViewRow namingContainer = (GridViewRow)((Button)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("lblId");
            Label label1 = (Label)namingContainer.FindControl("lblAssId");
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from CEO where id='", label.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat("delete from tbl_login where userid='", label1.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Deleted successfully');window.location='CeoView.aspx';", true);
        }

        protected void btnEd_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Label label = (Label)((GridViewRow)button.NamingContainer).FindControl("lblId");
            base.Response.Redirect(string.Concat("ExEdit.aspx?id=", label.Text));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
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
                this.bindgrid();
                return;
            }
            this.showmessage("From date can't be greater than to date");
            this.txtFrom.Focus();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("SaleReport.aspx");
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["CofId"] == null || this.Session["CofId"].ToString() == "")
            {
                base.Response.Redirect("../Login/Index.html");
                return;
            }
            if (!base.IsPostBack)
            {
                this.bindgrid();
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}