using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Web.Services;
using System.Web.Script.Services;
using System.Collections.Generic;

namespace purushottamecommerce.Admin
{
    public partial class Special : System.Web.UI.Page
    {
    
        public void bindgrid()
        {
            string str = "select id,assid,name from cof where isnull(special,'')='YES'";
           
            str = string.Concat(str, " order by id desc");
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(str));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.grid1.DataSource = null;
                this.grid1.DataBind();









                //this.showmessage("No records found");
                return;
            }
            this.grid1.DataSource = dataSet.Tables[0];
            this.grid1.DataBind();
         
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            GridViewRow namingContainer = (GridViewRow)((Button)sender).NamingContainer;
       
            Label label1 = (Label)namingContainer.FindControl("lblAssId");
            SqlCommand sqlCommand = new SqlCommand(string.Concat("update Cof set special='' where assid='", label1.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);

            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Removed successfully');window.location='Special.aspx';", true);
        }

        protected void btnEd_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Label label = (Label)((GridViewRow)button.NamingContainer).FindControl("lblId");
            base.Response.Redirect(string.Concat("CofEdit.aspx?id=", label.Text));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            if (this.txtId.Text.Trim() == "")
            {
                showmessage("Please write member  id");
                txtId.Focus();
                return;
            }

            //if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat("select assid from  cof where assid='", this.txtId.Text.Trim(), "'"))).Tables[0].Rows.Count == 0)
            //{
            //    this.showmessage("Please write valid member id");
            //    this.txtId.Focus();
            //    return;
            //}


            SqlCommand cmd28 = new SqlCommand("select assid from  cof where assid='" + txtId.Text.Trim() + "'");


            DataSet ds28 = clsDataElements.SelectStatement_passing_sqlcmd(cmd28);
            if (ds28.Tables[0].Rows.Count == 0)
            {
                showmessage("Please write valid member id");
                txtId.Focus();
                return;

            }

            SqlCommand cmd24 = new SqlCommand("select assid from  cof where assid='" + txtId.Text.Trim() + "' and isnull(special,'')='YES'");


            DataSet ds24 = clsDataElements.SelectStatement_passing_sqlcmd(cmd24);
            if (ds24.Tables[0].Rows.Count> 0)
            {
                showmessage("This member id already given permission");
                txtId.Focus();
                return;

            }

            SqlCommand cmdup = new SqlCommand("update cof set special='YES' where assid='" + txtId.Text.Trim() + "'");
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);




            showmessage("Permission given successfully");

            bindgrid();
            txtId.Text = "";
            txtName.Text = "";
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("TransferList.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (this.Session["AdminID"] == null || this.Session["AdminID"].ToString() == "")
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



        protected void btnEd_Click2(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblId");

            SqlCommand cmddel = new SqlCommand("update cof set status='INACTIVE' where id='" + lblId.Text + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Updated successfully');window.location='CofView.aspx';", true);



        }



        protected void btnEd_Click4(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            GridViewRow gr = (GridViewRow)btn.NamingContainer;

            Label lblId = (Label)gr.FindControl("lblId");

            SqlCommand cmddel = new SqlCommand("update cof set status='ACTIVE' where id='" + lblId.Text + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmddel);

            ScriptManager.RegisterStartupScript(this, this.GetType(), "redirect", "alert('Updated successfully');window.location='CofView.aspx';", true);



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
                    sqlCommand.CommandText = "select assid from cof where   assid like @Search + '%'";
                    sqlCommand.Parameters.AddWithValue("@Search", prefixText);
                    sqlCommand.Connection = sqlConnection;
                    sqlConnection.Open();
                    List<string> strs1 = new List<string>();
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        while (sqlDataReader.Read())
                        {
                            strs1.Add(sqlDataReader["assid"].ToString());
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
                    sqlCommand.CommandText = "select distinct name from cof where   name like @Search + '%'";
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




        protected void txtId_TextChanged(object sender, EventArgs e)
        {

            SqlCommand cmdname = new SqlCommand("select name from cof where assid='"+txtId.Text.Trim()+"'");

            DataSet dsname = clsDataElements.SelectStatement_passing_sqlcmd(cmdname);

            if (dsname.Tables[0].Rows.Count > 0)
            {
                txtName.Text = dsname.Tables[0].Rows[0]["name"].ToString();


            }
            else
            {

                showmessage("Please write valid member id.");
                txtId.Text = "";
                txtName.Text = "";
            }



        }







    }
}