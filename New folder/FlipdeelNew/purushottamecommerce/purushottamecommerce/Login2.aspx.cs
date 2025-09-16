using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Web.Script.Services;
using System.Web.Services;using System.Configuration;

using System.Collections.Generic;
namespace purushottamecommerce
{
    public partial class Login20 : System.Web.UI.Page
    {

        private CLSBAL balobj = new CLSBAL();

        [ScriptMethod]
        [WebMethod]
        public static List<string> GetPrCompletionList(string prefixText, int count)
        {
            List<string> strs;
            using (SqlConnection sqlConnection = new SqlConnection())
            {
                sqlConnection.ConnectionString = ConfigurationManager.ConnectionStrings["Con"].ConnectionString;
                using (SqlCommand sqlCommand = new SqlCommand())
                {
                    sqlCommand.CommandText = "(select distinct product_name from product_details where   product_name like @Search + '%') union (select sub_menu  from product_details where   sub_menu like @Search + '%') union (select menu_name  from product_details where   menu_name like @Search + '%') ";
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
        protected void btnSignIn_Click(object sender, EventArgs e)
        {
            string str;
            try
            {
                string str1 = "";
                if (this.txt_login_email.Text.Trim() == "")
                {
                    this.showmessage("Please write  user id");
                    this.txt_login_email.Focus();
                }
                if (this.txt_login_pass.Text.Trim() == "")
                {
                    this.showmessage("Please write  password");
                    this.txt_login_pass.Focus();
                }
                if (this.txt_login_email.Text.Trim() != "")
                {
                    str1 = this.txt_login_email.Text.Trim();
                }
                clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from customerdetails"));
                SqlCommand sqlCommand = new SqlCommand("ProCustomerEntry")
                {
                    CommandType = CommandType.StoredProcedure
                };
                sqlCommand.Parameters.AddWithValue("@Action", "CustomerLogin");
                sqlCommand.Parameters.AddWithValue("@EmailId", str1);
                sqlCommand.Parameters.AddWithValue("@Password", this.txt_login_pass.Text.Trim());
                SqlParameter sqlParameter = new SqlParameter("@msg", SqlDbType.NChar, 50)
                {
                    Direction = ParameterDirection.Output
                };
                sqlCommand.Parameters.Add(sqlParameter);
                if (clsDataElements.Authenticate(sqlCommand).Trim() != "exists")
                {
                    string str2 = str1;
                    string str3 = this.txt_login_pass.Text.Trim();
                    DataTable dataTable = new DataTable();
                    this.balobj.loginnUser(1, str2, str3, out str);
                    str = str.Trim();
                    if (str != "COF")
                    {
                        base.Response.Write("<script> alert('Please write valid id and password');location.href='login.aspx';</script>");
                    }
                    else
                    {


                        SqlCommand cmdsel = new SqlCommand("select isnull(status,'') as status from cof where assid='" + txt_login_email.Text.Trim() + "'");

                    DataSet dssel = clsDataElements.SelectStatement_passing_sqlcmd(cmdsel);

                    if (dssel.Tables[0].Rows[0]["status"].ToString().ToUpper() != "ACTIVE")
                    {


                        base.Response.Write("<script> alert('This  id is inactive');location.href='index.html';</script>");

                    }
                    else
                    {


                        HttpContext.Current.Session["UserID"] = this.txt_login_email.Text.Trim();
                        ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "window.location='index.aspx';", true);

                    }
                    
                    }
                }
                else
                {
                    HttpContext.Current.Session["UserID"] = this.txt_login_email.Text.Trim();
                    ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "window.location='index.aspx';", true);
                }
            }
            catch (Exception exception)
            {
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!base.IsPostBack)
            {
                this.ltrBrand.Text = "";
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select * from brandlogo_image order by id desc"));
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dataSet.Tables[0].Rows.Count; i++)
                    {
                        Literal literal = this.ltrBrand;
                        object text = literal.Text;
                        object[] item = new object[] { text, "<div class='slide' >\t<img src='ProductImg/", dataSet.Tables[0].Rows[i]["files"], "' class='img-responsive' alt='' width='336px' height='174px' >\t</div>" };
                        literal.Text = string.Concat(item);
                    }
                }
                else
                {
                    this.ltrBrand.Text = "";
                }
                if (this.Page.Request["success"] != null)
                {
                    this.panel1.Visible = true;
                    return;
                }
                this.panel1.Visible = false;
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}