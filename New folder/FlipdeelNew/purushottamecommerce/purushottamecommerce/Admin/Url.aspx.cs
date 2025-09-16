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
    public partial class Url : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);

        private DataSet ds;

        private SqlDataAdapter da;

        private SqlCommand cmd;
     

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["filogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {

                SqlCommand cmd1 = new SqlCommand("select url from himurl");

                DataSet ds1 = clsDataElements.SelectStatement_passing_sqlcmd(cmd1);

                if (ds1.Tables[0].Rows.Count > 0)
                {

                    txtHim.Text = ds1.Tables[0].Rows[0]["url"].ToString();


                }



                SqlCommand cmd2 = new SqlCommand("select url from herurl");

                DataSet ds2 = clsDataElements.SelectStatement_passing_sqlcmd(cmd2);

                if (ds2.Tables[0].Rows.Count > 0)
                {

                    txtHer.Text = ds2.Tables[0].Rows[0]["url"].ToString();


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

            if (txtHim.Text.Trim() == "")
            {
                showmessage("Please write him URL");
                txtHim.Focus();
                return;

            }

            if (txtHer.Text.Trim() == "")
            {
                showmessage("Please write her URL");
                txtHer.Focus();
                return;

            }



            SqlCommand cmdup1 = new SqlCommand("update himurl set url='"+txtHim.Text.Trim()+"'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup1);



            SqlCommand cmdup2 = new SqlCommand("update herurl set url='" + txtHer.Text.Trim() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup2);


            showmessage("Updated successfully");


        }







    }
}