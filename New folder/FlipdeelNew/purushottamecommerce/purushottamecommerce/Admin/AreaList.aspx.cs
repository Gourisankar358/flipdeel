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
    public partial class AreaList : System.Web.UI.Page
    {
        //public void bindadmin()
        //{
        //    DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand("select assid from cof where assid<>'99999' order by id"));
        //    if (dataSet.Tables[0].Rows.Count <= 0)
        //    {
        //        this.ddlAdmin.DataSource = null;
        //        this.ddlAdmin.DataBind();
        //        return;
        //    }
        //    this.ddlAdmin.DataSource = dataSet.Tables[0];
        //    this.ddlAdmin.DataTextField = "assid";
        //    this.ddlAdmin.DataValueField = "assid";
        //    this.ddlAdmin.DataBind();
        //}

        public void bindgrid()
        {
            string str = "select e.*,c.name from areamanager e inner join cof c  on e.assid=c.assid where e.assid<>'99999'";
            //if (this.ddlAdmin.SelectedItem.Text != "Select Member")
            //{
            //    str = string.Concat(str, " and assid='", this.ddlAdmin.SelectedItem.Text, "'");
            //}
            if (this.txtFrom.Text.Trim() != "" && this.txtTo.Text.Trim() != "")
            {
                string str1 = str;
                string[] strArrays = new string[] { str1, " and (cast(e.date as date) between '", null, null, null, null };
                string[] strArrays1 = strArrays;
                DateTime dateTime = Convert.ToDateTime(this.txtFrom.Text);
                strArrays1[2] = dateTime.ToString("dd-MMM-yyyy");
                strArrays1[3] = "' and '";
                DateTime dateTime1 = Convert.ToDateTime(this.txtTo.Text);
                strArrays1[4] = dateTime1.ToString("dd-MMM-yyyy");
                strArrays1[5] = "')";
                str = string.Concat(strArrays1);
            }
            str = string.Concat(str, " order by e.id desc");
            DataSet dataSet = clsDataElements.SelectStatement_passing_sqlcmd(new SqlCommand(str));
            if (dataSet.Tables[0].Rows.Count <= 0)
            {
                this.grid1.DataSource = null;
                this.grid1.DataBind();









                this.showmessage("No records found");
                return;
            }
            this.grid1.DataSource = dataSet.Tables[0];
            this.grid1.DataBind();
            //foreach (GridViewRow row in this.grid1.Rows)
            //{
            //    Label label = (Label)row.FindControl("lblCeo");
            //    Label label1 = (Label)row.FindControl("lblCeoName");
            //    SqlCommand sqlCommand = new SqlCommand(string.Concat("select name from  cof where assid='", label.Text.Trim(), "'"));
            //    DataSet dataSet1 = clsDataElements.SelectStatement_passing_sqlcmd(sqlCommand);
            //    if (dataSet1.Tables[0].Rows.Count <= 0)
            //    {
            //        continue;
            //    }
            //    label1.Text = dataSet1.Tables[0].Rows[0]["name"].ToString();


            //    Label lblStatus = (Label)row.FindControl("lblStatus");

            //    Button btn = (Button)row.FindControl("btnEdit");

            //    Button btn2 = (Button)row.FindControl("btnDel");

            //    if (lblStatus.Text.ToString().ToUpper() == "" || lblStatus.Text.ToString().ToUpper() == "ACTIVE")
            //    {
            //        btn.Visible = true;
            //        btn2.Visible = false;


            //    }
            //    else
            //    {
            //        btn.Visible = false;
            //        btn2.Visible = true;

            //    }





            //}
        }

        protected void btnDel_Click(object sender, EventArgs e)
        {
            GridViewRow namingContainer = (GridViewRow)((Button)sender).NamingContainer;
            Label label = (Label)namingContainer.FindControl("lblId");
            Label label1 = (Label)namingContainer.FindControl("lblAssId");
            SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from Cof where id='", label.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand);
            SqlCommand sqlCommand1 = new SqlCommand(string.Concat("delete from tbl_login where userid='", label1.Text, "'"));
            clsDataElements.InsertUpdateDelete_passing_sqlcmd(sqlCommand1);
            ScriptManager.RegisterStartupScript(this, base.GetType(), "redirect", "alert('Deleted successfully');window.location='CofView.aspx';", true);
        }

        protected void btnEd_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            Label label = (Label)((GridViewRow)button.NamingContainer).FindControl("lblId");
            base.Response.Redirect(string.Concat("CofEdit.aspx?id=", label.Text));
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
            base.Response.Redirect("AreaList.aspx");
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
                //this.bindadmin();
                //this.ddlAdmin.Items.Insert(0, "Select Member");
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


    }
}