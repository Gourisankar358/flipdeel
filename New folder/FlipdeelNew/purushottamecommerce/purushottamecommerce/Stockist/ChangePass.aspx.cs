using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;


namespace purushottamecommerce.Stockist
{
    public partial class ChangePass : System.Web.UI.Page
    {
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DateTime universalTime = DateTime.Now.ToUniversalTime();
            TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            if (this.txtPass.Text.Trim() == "")
            {
                this.showmessage("Please write password");
                this.txtPass.Focus();
                return;
            }
            string[] strArrays = new string[] { "update tbl_login set password='", this.txtPass.Text.Trim(), "' where userid='", Request.Cookies["fslogin"].Value.ToString(), "'" };
            SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);



            SqlCommand cmdup2 = new SqlCommand("update seller set password='" + txtPass.Text.Trim() + "' where mobileno='"+Request.Cookies["fslogin"].Value.ToString()+"'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup2);


            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Updated successfully');window.location='ChangePass.aspx';", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {


            if (Request.Cookies["fslogin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}