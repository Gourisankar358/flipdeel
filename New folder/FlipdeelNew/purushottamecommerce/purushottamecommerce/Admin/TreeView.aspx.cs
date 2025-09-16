using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Admin
{
    public partial class TreeView : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);
        protected void btnSubmit_Click(object sender, EventArgs e)
        {


            if (txtAssid.Text != "")
            {
                tvwItems.Nodes.Clear();
                BindRoots(txtAssid.Text);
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






        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {

                BindRoots("99999");
              
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }

        protected void txtSpId_TextChanged(object sender, EventArgs e)
        {


            SqlCommand cmd28 = new SqlCommand("select name from  cof where assid='" + txtAssid.Text.Trim() + "'");


            DataSet ds28 = clsDataElements.SelectStatement_passing_sqlcmd(cmd28);
            if (ds28.Tables[0].Rows.Count > 0)
            {
                txtName.Text = ds28.Tables[0].Rows[0]["name"].ToString();

            }

            else
            {

                showmessage("Please write valid member id.");
                txtAssid.Text = "";
                txtName.Text = "";
            }


        }
        private void BindRoots(string assid)
        {
            try
            {

                string str = "select assid,name from cof" +
                "  where  ceoid='" + assid + "' order by id";
                SqlDataReader reader = GetData(str);

                while (reader.Read())
                {
                    string p = reader[0].ToString();
                    string p1 = reader[1].ToString();

                    string p2 = "";



                    SqlCommand cmd = new SqlCommand("select isnull(status,'') as status from cof where assid='" + p + "'");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                    if (ds.Tables[0].Rows[0]["status"].ToString().ToUpper() == "ACTIVE")
                    {
                        p2 = p1 + "(" + p + ")";
                    }
                    else
                    {

                        p2 = p1 + "(" + p + ")";

                    }

                    TreeNode rootNode = new TreeNode(p2.ToString(), reader[0].ToString());
                    tvwItems.Nodes.Add(rootNode);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        private void BindChilds(TreeNode node, string parentNodeID)
        {
            try
            {
                string str = "select assid,name from cof " +
                 "  where  ceoid='" + parentNodeID + "' order by id";
                SqlDataReader reader = GetData(str);
                while (reader.Read())
                {

                    string p = reader[0].ToString();
                    string p1 = reader[1].ToString();


                    string p2 = "";



                    SqlCommand cmd = new SqlCommand("select isnull(status,'') as status from cof where assid='" + p + "'");

                    DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                    if (ds.Tables[0].Rows[0]["status"].ToString().ToUpper() == "ACTIVE")
                    {
                        p2 = p1 + "(" + p + ")";
                    }
                    else
                    {

                        p2 = p1 + "(" + p + ")";

                    }



                    TreeNode childNode = new TreeNode(p2.ToString(), reader[0].ToString());
                    node.ChildNodes.Add(childNode);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
            }
        }

        protected void tvwItems_SelectedNodeChanged(object sender, EventArgs e)
        {
            if (!(tvwItems.SelectedNode.ChildNodes.Count > 0))
            {
                BindChilds(tvwItems.SelectedNode, Convert.ToString(tvwItems.SelectedNode.Value));
                tvwItems.SelectedNode.Expand();
            }
        }

        private SqlDataReader GetData(string commandText)
        {
            string s = ConfigurationManager.AppSettings["con"];


            SqlConnection con = new SqlConnection(s);
            con.Open();
            SqlCommand sqlcmd = new SqlCommand(commandText, con);
            SqlDataReader dr = sqlcmd.ExecuteReader();

            return dr;
        }




    }
}