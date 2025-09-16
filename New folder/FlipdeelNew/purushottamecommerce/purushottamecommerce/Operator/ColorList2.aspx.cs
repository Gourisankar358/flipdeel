using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;

using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;



namespace purushottamecommerce.Operator
{
    public partial class ColorList2 : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;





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
                    sqlCommand.CommandText = "select product_name from product_details where operatorid<>'FLIPDEEL' and  product_name like @Search + '%'";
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










        public void bindgrid()
        {
       



            string query="select * from procolor2 where operatorid<>'FLIPDEEL'";


    

            if(txtNo.Text.Trim()!="")
            {

           query +=" and upper(proname)='"+txtNo.Text.Trim().ToString().ToUpper()+"'";

            }



                query +=" order by id desc";




            SqlCommand cmd=new SqlCommand(query);

            DataSet ds=clsDataElements.SelectStatement_passing_sqlcmd(cmd);


            if(ds.Tables[0].Rows.Count>0)
            {

                grid1.DataSource=ds.Tables[0];
                grid1.DataBind();


            }

            else
            {

           grid1.DataSource=null;
                grid1.DataBind();
            }



        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            GridViewRow namingContainer = (GridViewRow)((Button)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("lblId");
            Label label1 = (Label)namingContainer.FindControl("lblAssId");
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from Officer where id='", label.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat("delete from tbl_login where userid='", label1.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Deleted successfully');window.location='OfficerView.aspx';", true);
        }

        protected void btnEd_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Label label = (Label)((GridViewRow)button.NamingContainer).FindControl("lblId");
            base.Response.Redirect(string.Concat("OfficerEdit.aspx?id=", label.Text));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            bindgrid();
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("ColorList2.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["fologin"] == null)
            {
                Response.Redirect("../Login/index.html");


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


        protected void grdview_menutype_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            this.grid1.PageIndex = e.NewPageIndex;
            this.bindgrid();
        }




        protected void grdview_menutype_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            Label label = (Label)this.grid1.Rows[e.RowIndex].FindControl("lblId");
            int num = Convert.ToInt32(label.Text);
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from procolor2 where id=", num), this.conn);
            this.conn.Open();
            int num1 = sqlCommand.ExecuteNonQuery();
            this.conn.Close();
            if (num1 > 0)
            {
                base.Response.Write("<script>alert('Record Deleted Successfully');</script>");
                this.bindgrid();
            }
        }



        [ScriptMethod]
        [WebMethod]
        public static List<string> GetCompletionList3(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select mobileno from seller where   mobileno like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["mobileno"].ToString());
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
        public static List<string> GetCompletionList4(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "select distinct name from  seller where  name like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["name"].ToString());
                        }
                    }
                    sqlConnection.Close();
                    strs = strs1;
                }
            }
            return strs;
        }



    }
}