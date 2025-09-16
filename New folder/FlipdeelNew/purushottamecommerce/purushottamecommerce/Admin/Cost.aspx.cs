using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

using System.Net;
using System.Net.Mail;
namespace purushottamecommerce.Admin
{
    public partial class Cost : System.Web.UI.Page
    {

        private SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString);


        protected void btn_Search_Click(object sender, EventArgs e)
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

                SqlCommand cmd = new SqlCommand("cost");
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@fromdate",Convert.ToDateTime(txtFrom.Text).ToString("dd-MMM-yyyy"));
                cmd.Parameters.AddWithValue("@todate", Convert.ToDateTime(txtTo.Text).ToString("dd-MMM-yyyy"));

                DataSet ds = clsDataElements.SelectStatement_passing_sqlcmd(cmd);

                if(ds.Tables[0].Rows.Count>0)
                {

                    lbl1.Text = ds.Tables[0].Rows[0]["amount1"].ToString();
                    lbl2.Text = ds.Tables[0].Rows[0]["amount2"].ToString();
                    lbl3.Text = ds.Tables[0].Rows[0]["amount3"].ToString();
                    lbl4.Text = ds.Tables[0].Rows[0]["amount4"].ToString();
                }



                return;
            }
            this.showmessage("From date can't be greater than to date");
            this.txtFrom.Focus();
            
            
            
            
           
        }



        protected void Button1_Click(object sender, EventArgs e)
        {
            base.Response.Redirect("Cost.aspx");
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
           






            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}