using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
namespace purushottamecommerce.Admin
{
    public partial class WithdrawBonusList : System.Web.UI.Page
    {

        public void bindadmin()
        {
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select assid from CEO order by id"));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.ddlEx.DataSource = null;
                this.ddlEx.DataBind();
                return;
            }
            this.ddlEx.DataSource = dataSet.Tables[0];
            this.ddlEx.DataTextField = "assid";
            this.ddlEx.DataValueField = "assid";
            this.ddlEx.DataBind();
        }

        public void bindadmin2()
        {
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select assid from cof order by id"));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.ddlSc.DataSource = null;
                this.ddlSc.DataBind();
                return;
            }
            this.ddlSc.DataSource = dataSet.Tables[0];
            this.ddlSc.DataTextField = "assid";
            this.ddlSc.DataValueField = "assid";
            this.ddlSc.DataBind();
        }

        public void bindadmin3()
        {
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select assid from manager order by id"));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.ddlCom.DataSource = null;
                this.ddlCom.DataBind();
                return;
            }
            this.ddlCom.DataSource = dataSet.Tables[0];
            this.ddlCom.DataTextField = "assid";
            this.ddlCom.DataValueField = "assid";
            this.ddlCom.DataBind();
        }

        public void bindgrid()
        {
            string str = "select * from withdraw2 where active='YES'";


            if (this.ddlEx.SelectedItem.Text != "Select Business Head")
            {
                str = (this.ddlEx.SelectedItem.Text != "Select All" ? string.Concat(str, " and assid='", this.ddlEx.SelectedItem.Text, "'") : string.Concat(str, " and assid in(select assid from ceo)"));
            }
            if (this.ddlSc.SelectedItem.Text != "Select Senior Commander")
            {
                str = (this.ddlSc.SelectedItem.Text != "Select All" ? string.Concat(str, " and assid='", this.ddlSc.SelectedItem.Text, "'") : string.Concat(str, " and assid in(select assid from cof)"));
            }
            if (this.ddlCom.SelectedItem.Text != "Select Commander")
            {
                str = (this.ddlCom.SelectedItem.Text != "Select All" ? string.Concat(str, " and assid='", this.ddlCom.SelectedItem.Text, "'") : string.Concat(str, " and assid in(select assid from manager)"));
            }

            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and (cast(rdate as date) between '", null, null, null, null };
                string[] strArrays1 = strArrays;
                DateTime dateTime = Convert.ToDateTime(this.txtFrom.Text);
                strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                strArrays1[3] = "' and '";
                DateTime dateTime1 = Convert.ToDateTime(this.txtTo.Text);
                strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays1[5] = "')";
                str = string.Concat(strArrays1);
            }
            str = string.Concat(str, " order by id desc");
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(str));
            if (dataSet.Tables[0].Rows.Count > 0)
            {
                this.grid1.DataSource = dataSet.Tables[0];
                this.grid1.DataBind();
                return;
            }
            this.grid1.DataSource = null;
            this.grid1.DataBind();
            this.showmessage("No records found");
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

        protected void btnpay_click(object sender, EventArgs e)
        {
            DateTime universalTime = DateTime.Now.ToUniversalTime();
            DateTime dateTime = TimeZoneInfo.ConvertTimeFromUtc(universalTime, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));
            LinkButton linkButton = (LinkButton)sender;
            GridViewRow namingContainer = (GridViewRow)linkButton.NamingContainer;
            Label label = (Label)namingContainer.FindControl("lblAssid");
            Label label1 = (Label)namingContainer.FindControl("lblWithdraw");
            Label label2 = (Label)namingContainer.FindControl("lblTDS");
            Label label3 = (Label)namingContainer.FindControl("lblPayable");
            string commandArgument = linkButton.CommandArgument;
            string[] str = new string[] { "select assid from payment2 where assid='", label.Text.ToString(), "' and batchid='", commandArgument, "'" };
            if (clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(string.Concat(str))).Tables[0].Rows.Count == 0)
            {
                DateTime dateTime1 = Convert.ToDateTime(dateTime);
                SqlCommand sqlCommand = new SqlCommand(string.Concat("update withdraw2 set active='NO',activedate='", dateTime1.ToString("dd-MMM-yyyy"), "' where id=", linkButton.CommandArgument));
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
                string[] strArrays = new string[] { "insert into payment2(assid,amount,date,payable,batchid,tds) values('", label.Text.ToString(), "','", label1.Text.Trim(), "','", null, null, null, null, null, null, null, null };
                string[] str1 = strArrays;
                DateTime dateTime2 = Convert.ToDateTime(dateTime);
                str1[5] = dateTime2.ToString("dd-MMM-yyyy");
                str1[6] = "','";
                str1[7] = label3.Text.Trim();
                str1[8] = "','";
                str1[9] = commandArgument;
                str1[10] = "','";
                str1[11] = label2.Text.Trim();
                str1[12] = "')";
                SqlCommand sqlCommand1 = new SqlCommand(string.Concat(str1));
                clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            }
            this.bindgrid();
            this.showmessage("Paid successfully");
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
            base.Response.Redirect("WithdrawBonusList.aspx");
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

                this.bindadmin();
                this.ddlEx.Items.Insert(0, "Select All");
                this.ddlEx.Items.Insert(0, "Select Business Head");
                this.bindadmin2();
                this.ddlSc.Items.Insert(0, "Select All");
                this.ddlSc.Items.Insert(0, "Select Senior Commander");
                this.bindadmin3();
                this.ddlCom.Items.Insert(0, "Select All");
                this.ddlCom.Items.Insert(0, "Select Commander");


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