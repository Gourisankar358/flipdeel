using System;
using System.Collections;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace purushottamecommerce.Admin
{
    public partial class PaidBonusList : System.Web.UI.Page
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

        //public void bindadmin4()
        //{
        //    DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select assid from sr order by id"));
        //    if (dataSet.Tables[0].Rows.Count <= 0)
        //    {
        //        this.ddlRet.DataSource = null;
        //        this.ddlRet.DataBind();
        //        return;
        //    }
        //    this.ddlRet.DataSource = dataSet.Tables[0];
        //    this.ddlRet.DataTextField = "assid";
        //    this.ddlRet.DataValueField = "assid";
        //    this.ddlRet.DataBind();
        //}

        public void bindgrid()
        {
            string str = "select *  from payment2    where 1=1";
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
            //if (this.ddlRet.SelectedItem.Text != "Select Retailer")
            //{
            //    str = (this.ddlRet.SelectedItem.Text != "Select All" ? string.Concat(str, " and assid='", this.ddlRet.SelectedItem.Text, "'") : string.Concat(str, " and assid in(select assid from sr)"));
            //}
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and (cast(date as date) between '", null, null, null, null };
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
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.grid1.DataSource = null;
                this.grid1.DataBind();
                this.showmessage("No records found");
                this.lblTotal.Text = "0";
                return;
            }
            this.grid1.DataSource = dataSet.Tables[0];
            this.grid1.DataBind();
            decimal num = new decimal(0);
            foreach (GridViewRow row in this.grid1.Rows)
            {
                Label label = (Label)row.FindControl("lblPayable");
                num += Convert.ToDecimal(label.Text);
                Label label1 = (Label)row.FindControl("lblName");
                Label label2 = (Label)row.FindControl("lblAssid");
                SqlCommand sqlCommand = new SqlCommand(string.Concat("select name from  ceo where assid='", label2.Text.Trim(), "'"));
                DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
                if (dataSet1.Tables[0].Rows.Count > 0)
                {
                    label1.Text = dataSet1.Tables[0].Rows[0]["name"].ToString();
                }
                SqlCommand sqlCommand1 = new SqlCommand(string.Concat("select name from  cof where assid='", label2.Text.Trim(), "'"));
                DataSet dataSet2 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand1);
                if (dataSet2.Tables[0].Rows.Count > 0)
                {
                    label1.Text = dataSet2.Tables[0].Rows[0]["name"].ToString();
                }
                SqlCommand sqlCommand2 = new SqlCommand(string.Concat("select name from  manager where assid='", label2.Text.Trim(), "'"));
                DataSet dataSet3 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand2);
                if (dataSet3.Tables[0].Rows.Count > 0)
                {
                    label1.Text = dataSet3.Tables[0].Rows[0]["name"].ToString();
                }
                SqlCommand sqlCommand3 = new SqlCommand(string.Concat("select name from  sr where assid='", label2.Text.Trim(), "'"));
                DataSet dataSet4 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand3);
                if (dataSet4.Tables[0].Rows.Count <= 0)
                {
                    continue;
                }
                label1.Text = dataSet4.Tables[0].Rows[0]["name"].ToString();
            }
            this.lblTotal.Text = num.ToString("F2");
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
            base.Response.Redirect("PaidBonusList.aspx");
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string str = "";
            if (this.ddlEx.SelectedItem.Text != "Select Business Head")
            {
                str = (this.ddlEx.SelectedItem.Text != "Select All" ? string.Concat(str, "&ex2=", this.ddlEx.SelectedItem.Text) : string.Concat(str, "&ex1=1"));
            }
            if (this.ddlSc.SelectedItem.Text != "Select Senior Commander")
            {
                str = (this.ddlSc.SelectedItem.Text != "Select All" ? string.Concat(str, "&sc2=", this.ddlSc.SelectedItem.Text) : string.Concat(str, "&sc1=1"));
            }
            if (this.ddlCom.SelectedItem.Text != "Select Commander")
            {
                str = (this.ddlCom.SelectedItem.Text != "Select All" ? string.Concat(str, "&com2=", this.ddlCom.SelectedItem.Text) : string.Concat(str, "&com1=1"));
            }
            //if (this.ddlRet.SelectedItem.Text != "Select Retailer")
            //{
            //    str = (this.ddlRet.SelectedItem.Text != "Select All" ? string.Concat(str, "&ret2=", this.ddlRet.SelectedItem.Text) : string.Concat(str, "&ret1=1"));
            //}
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, "&fromdate=", this.txtFrom.Text.Trim(), "&todate=", this.txtTo.Text.Trim() };
                str = string.Concat(strArrays);
            }
            ScriptManager.RegisterStartupScript(this, base.GetType(), "alert", string.Concat("window.open('Invoice/PaidBonusList.aspx?", str, "','_blank');"), true);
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
                //this.bindadmin4();
                //this.ddlRet.Items.Insert(0, "Select All");
                //this.ddlRet.Items.Insert(0, "Select Retailer");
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