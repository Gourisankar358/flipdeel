using System;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace purushottamecommerce.Admin
{
    public partial class cat : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;
        protected void BindGrid()
        {
            if (this.conn.State == ConnectionState.Closed)
            {
                this.conn.Open();
            }
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter("select * from cat order by id desc", this.conn);
            DataSet dataSet = new DataSet();
            sqlDataAdapter.Fill(dataSet);
            this.grdview_menutype.DataSource = dataSet;
            this.grdview_menutype.DataBind();
        }


        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grdview_menutype.PageIndex = e.NewPageIndex;
            this.BindGrid();
        }

        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblsubmenu_id");

            Label lblsubmenu_name = (Label)this.grdview_menutype.Rows[e.RowIndex].FindControl("lblsubmenu_name");

            if (lblsubmenu_name.Text.Trim() == "Discover Our Latest Product")
            {

                showmessage("You can't delete this category");
                return;



            }


            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from cat where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();


            SqlCommand cmddel2 = new SqlCommand("delete from procat where upper(catname)='" + lblsubmenu_name.Text.Trim().ToString().ToUpper() + "'");


            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel2);






            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Category Deleted Successfully');</script>");
                this.BindGrid();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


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

        protected void sub_menu_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.txt_sub_menu.Text.Trim() == "")
                {
                    this.showmessage("Please write category");
                    this.txt_sub_menu.Focus();
                }
                else
                {
                    DataTable dataTable = new DataTable();
                    string[] upper = new string[] { "select * from cat where upper(catname)='", this.txt_sub_menu.Text.ToString().ToUpper(), "'" };
                    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat(upper), this.conn);
                    sqlDataAdapter.Fill(dataTable);
                    if (dataTable.Rows.Count > 0)
                    {
                        this.showmessage("This category  already exists");
                    }
                    else
                    {
                        string str = this.txt_sub_menu.Text.Trim();
           
                            if (this.conn.State == ConnectionState.Closed)
                            {
                                this.conn.Open();
                            }
                            SqlCommand sqlCommand = new SqlCommand("insert into cat (catname) values(@submenu_name)", this.conn);
                            sqlCommand.Parameters.AddWithValue("@submenu_name", str);

                            if (sqlCommand.ExecuteNonQuery() > 0)
                            {
                                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Category Created Successfully');window.location ='cat.aspx';", true);
                         
                            this.txt_sub_menu.Text = string.Empty;
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", "alert('Please Enter Category name !!');window.location ='cat.aspx';", true);
                        }
                    }
                }
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", string.Concat("alert('", exception.Message, "');"), true);
            }
        }
    }
}