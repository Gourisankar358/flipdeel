using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Operator
{
    public partial class StockEdit : System.Web.UI.Page
    {

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            DateTime universalTime = DateTime.Now.ToUniversalTime();
            TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            if (this.txtId.Text.Trim() == "")
            {
                this.showmessage("Please write seller mobile no.");
                this.txtId.Focus();
                return;
            }
            if (this.txtPass.Text.Trim() == "")
            {
                this.showmessage("Please write password");
                this.txtPass.Focus();
                return;
            }
            if (this.txtName.Text.Trim() == "")
            {
                this.showmessage("Please write shop name");
                this.txtName.Focus();
                return;
            }
            if (this.txtDate.Text.Trim() == "")
            {
                this.showmessage("Please write date");
                this.txtDate.Focus();
                return;
            }
 
            if (this.txtEmail.Text.Trim() != "" && !(new Regex("^([\\w\\.\\-]+)@([\\w\\-]+)((\\.(\\w){2,3})+)$")).Match(this.txtEmail.Text.Trim()).Success)
            {
                this.showmessage("Please write valid email id");
                this.txtEmail.Focus();
                return;
            }



            SqlCommand cmdup = new SqlCommand("update seller set name='"+txtName.Text.Trim()+"',emailid='"+txtEmail.Text.Trim()+"',city='"+txtCity.Text.Trim()+"',state='"+txtState.Text.Trim()+"',password='"+txtPass.Text.Trim()+"',gstno='"+txtGst.Text.Trim()+"',address='"+txtAddress.Text.Trim()+"' where userid='"+ViewState["id"].ToString()+"'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup);

            SqlCommand cmdup2 = new SqlCommand("update product_details set opname='" + txtName.Text.Trim() + "' where operatorid='" + txtId.Text.Trim() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup2);


            SqlCommand cmdup4 = new SqlCommand("update procolor2 set opname='" + txtName.Text.Trim() + "' where operatorid='" + txtId.Text.Trim() + "'");

            clsDataElements.InsertUpdateDelete_passing_sqlcmd(cmdup4);



            string[] strArrays = new string[] { "update tbl_login set password='", this.txtPass.Text.Trim(), "' where userid='", this.txtId.Text.Trim(), "'" };
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat(strArrays));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Updated successfully');window.location='StockView.aspx';", true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.Cookies["fologin"] == null)
            {
                Response.Redirect("../Login/index.html");


            }
            if (!base.IsPostBack)
            {
                if (this.Page.Request["id"] == null)
                {
                    base.Response.Redirect("StockView.aspx");
                    return;
                }
                this.ViewState["id"] = this.Page.Request["id"];
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select * from seller where userid='", this.ViewState["id"].ToString(), "'"));
                DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet.Tables[0].Rows.Count > 0)
                {
                    this.txtId.Text = dataSet.Tables[0].Rows[0]["mobileno"].ToString();
                    this.txtName.Text = dataSet.Tables[0].Rows[0]["name"].ToString();
                    this.txtAddress.Text = dataSet.Tables[0].Rows[0]["ADDRESS"].ToString();
                    this.txtPass.Text = dataSet.Tables[0].Rows[0]["password"].ToString();
                    TextBox str = this.txtDate;
                    DateTime dateTime = Convert.ToDateTime(dataSet.Tables[0].Rows[0]["joindate"]);
                    str.Text = dateTime.ToString("dd-MMM-yyyy");
            
                    this.txtEmail.Text = dataSet.Tables[0].Rows[0]["emailid"].ToString();

          txtGst.Text = dataSet.Tables[0].Rows[0]["gstno"].ToString();

          txtCity.Text = dataSet.Tables[0].Rows[0]["city"].ToString();

          txtState.Text = dataSet.Tables[0].Rows[0]["state"].ToString();


     
                }
            }
        }

        private void showmessage(string message)
        {
            string str = message.Replace("'", "\\'");
            ScriptManager.RegisterStartupScript(this, typeof(Page), "showmessage", string.Concat("alert('", str, "');"), true);
        }
    }
}